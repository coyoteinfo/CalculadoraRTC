using System.Runtime.InteropServices;
using System.Text;
using Coyote.CalculadoraRTC.Core.Data;

namespace Coyote.CalculadoraRTC.Core.Tests
{
    public sealed class OfficialDatabaseTests : IDisposable
    {
        private readonly string directory = Path.Combine(Path.GetTempPath(), "rtc-core-" + Guid.NewGuid().ToString("N"));
        private readonly string path;
        private readonly OfficialDatabase database;

        public OfficialDatabaseTests()
        {
            Directory.CreateDirectory(directory);
            path = Path.Combine(directory, "calculadora-pro-á.db");
            database = new OfficialDatabase(path);
            // Official baseline DDL with synthetic rows for the query boundaries.
            ExecuteFixtureSql(path, File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "OfficialSchema.sql")) + @"
                INSERT INTO NCM VALUES ('01012100', ' - Cavalos reprodutores  ', '2026-01-01', '2026-12-31');
                INSERT INTO NCM VALUES ('01', ' - Animais vivos ', '2026-01-01', NULL);
                INSERT INTO NBS VALUES ('101010000', ' - Serviço  ', NULL, '2026-01-01', '2026-12-31');
                INSERT INTO NBS VALUES ('101', ' - Construção  ', NULL, '2026-01-01', NULL);
                INSERT INTO VERSAO_BASE_DADO VALUES (1, '2026-01-01', 'First', '9.0');
                INSERT INTO VERSAO_BASE_DADO VALUES (2, '2026-01-02', 'Latest', '1.0');");
        }

        [Theory]
        [InlineData("2025-12-31", false)]
        [InlineData("2026-01-01", true)]
        [InlineData("2026-06-15", true)]
        [InlineData("2026-12-31", true)]
        [InlineData("2027-01-01", false)]
        public void ValidityIncludesBothBoundaries(string date, bool expected)
        {
            var day = DateTime.ParseExact(date, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
            Assert.Equal(expected, database.NcmExists("01012100", day));
            Assert.Equal(expected, database.NbsExists("101010000", day));
        }

        [Fact]
        public void OpenEndedValidityAndDescriptionPrefixesMatchOfficialQueries()
        {
            var day = new DateTime(2099, 12, 31, 23, 59, 59, DateTimeKind.Utc);
            Assert.True(database.NcmExists("01", day));
            Assert.True(database.NbsExists("101", day));
            Assert.Equal("Animais vivos", database.GetNcmDescription("01012100", 2, day));
            Assert.Equal("Construção", database.GetNbsDescription("101010000", 3, day));
            Assert.Null(database.GetNcmDescription("01012100", 8, day));
            Assert.Null(database.GetNbsDescription("101010000", 9, day));
            var start = new DateTime(2026, 1, 1);
            Assert.Equal("Cavalos reprodutores", database.GetNcmDescription("01012100", 8, start));
            Assert.Equal("Serviço", database.GetNbsDescription("101010000", 9, start));
        }

        [Theory]
        [InlineData("' OR 1=1 --")]
        [InlineData("missing")]
        [InlineData("0101\0extra")]
        [InlineData(null)]
        public void ParametersCannotChangeQueryMeaning(string? code)
        {
            var date = new DateTime(2026, 6, 1);
            Assert.False(database.NcmExists(code, date));
            Assert.False(database.NbsExists(code, date));
            Assert.Null(database.GetNcmDescription(code, 8, date));
            Assert.Null(database.GetNbsDescription(code, 9, date));
        }

        [Fact]
        public void LatestVersionOrdersByIdRatherThanVersionText()
        { Assert.Equal("1.0", database.GetLatestVersion()); }

        [Fact]
        public void ReadOnlyConnectionRejectsWrites()
        {
            using var connection = database.OpenConnection();
            Assert.Equal(3055000, SqliteDatabase.Version);
            Assert.Equal("3.55.0", connection.Scalar("SELECT sqlite_version()"));
            Assert.Equal("0", connection.Scalar("PRAGMA trusted_schema"));
            Assert.True(connection.IsReadOnly);
            Assert.Throws<IOException>(() => connection.Scalar("DELETE FROM NCM"));
            Assert.True(database.NcmExists("01012100", new DateTime(2026, 1, 1)));
        }

        [Fact]
        public void MultiColumnQueryPreservesRowsNullsAnd64BitParameters()
        {
            using var connection = database.OpenConnection();
            var rows = connection.Query("SELECT ?1, ?2, ?3 UNION ALL SELECT ?4, NULL, ?5", 5000000000L, null, "á", -2, "' OR 1=1 --");
            Assert.Equal(2, rows.Count);
            Assert.Equal(new string?[] { "5000000000", null, "á" }, rows[0]);
            Assert.Equal(new string?[] { "-2", null, "' OR 1=1 --" }, rows[1]);
            Assert.Empty(connection.Query("SELECT NCM_CD FROM NCM WHERE NCM_CD = ?1", "' OR 1=1 --"));
            Assert.Throws<IOException>(() => connection.Query("DELETE FROM NCM RETURNING NCM_CD"));
        }

        [Fact]
        public void MissingDatabaseIsNotCreated()
        {
            string missing = Path.Combine(directory, "missing.db");
            Assert.Throws<IOException>(() => new OfficialDatabase(missing).GetLatestVersion());
            Assert.False(File.Exists(missing));
        }

        [Fact]
        public void DatabaseCanBeReplacedBetweenQueries()
        {
            Assert.Equal("1.0", database.GetLatestVersion());
            File.Move(path, path + ".old");
            File.Copy(path + ".old", path);
            ExecuteFixtureSql(path, "DELETE FROM VERSAO_BASE_DADO");
            var error = Assert.Throws<InvalidOperationException>(() => database.GetLatestVersion());
            Assert.Equal("Nenhuma versão de base de dados encontrada", error.Message);
        }

        private static void ExecuteFixtureSql(string file, string sql)
        {
            int result = sqlite3_open_v2(Encoding.UTF8.GetBytes(file + "\0"), out var db, 6, IntPtr.Zero);
            try
            {
                Assert.Equal(0, result);
                Assert.Equal(0, sqlite3_exec(db, Encoding.UTF8.GetBytes(sql + "\0"), IntPtr.Zero, IntPtr.Zero, IntPtr.Zero));
            }
            finally
            {
                sqlite3_close_v2(db);
            }
        }

        [DllImport(SqliteDatabase.Library, CallingConvention = CallingConvention.Cdecl)]
        private static extern int sqlite3_open_v2(byte[] file, out IntPtr db, int flags, IntPtr vfs);
        [DllImport(SqliteDatabase.Library, CallingConvention = CallingConvention.Cdecl)]
        private static extern int sqlite3_exec(IntPtr db, byte[] sql, IntPtr callback, IntPtr context, IntPtr error);
        [DllImport(SqliteDatabase.Library, CallingConvention = CallingConvention.Cdecl)]
        private static extern int sqlite3_close_v2(IntPtr db);

        public void Dispose() { Directory.Delete(directory, true); }
    }
}
