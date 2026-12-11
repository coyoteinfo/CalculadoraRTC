// Queries adapted from Receita Federal do Brasil (c) 2026, MIT. See THIRD-PARTY-NOTICES.txt.
using System;
using System.Globalization;
using System.IO;

namespace Coyote.CalculadoraRTC.Core.Data
{
    /// <summary>
    /// Reads an externally maintained official database. Does not create files or run migrations.
    /// Connections are short-lived and unpooled so the host can replace the database between queries.
    /// </summary>
    public sealed class OfficialDatabase
    {
        private readonly string path;

        public OfficialDatabase(string path)
        {
            if (path == null) throw new ArgumentNullException("path");
            if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("A database path is required.", "path");
            this.path = Path.GetFullPath(path);
        }

        internal SqliteDatabase OpenConnection() { return SqliteDatabase.Open(path); }

        public bool NcmExists(string code, DateTime date)
        {
            return Exists(@"SELECT EXISTS (SELECT 1 FROM NCM
                WHERE NCM_CD = ?1
                AND ?2 BETWEEN NCM_INICIO_VIGENCIA AND COALESCE(NCM_FIM_VIGENCIA, ?2))", code, date);
        }

        public bool NbsExists(string code, DateTime date)
        {
            return Exists(@"SELECT EXISTS (SELECT 1 FROM NBS
                WHERE NBS_CD = ?1
                AND ?2 BETWEEN NBS_INICIO_VIGENCIA AND COALESCE(NBS_FIM_VIGENCIA, ?2))", code, date);
        }

        public string GetNcmDescription(string code, int prefixLength, DateTime date)
        {
            return Description(@"SELECT LTRIM(RTRIM(NCM_DESCRICAO, ' '), ' -') FROM NCM
                WHERE NCM_CD = SUBSTR(?1, 1, ?3)
                AND ?2 BETWEEN NCM_INICIO_VIGENCIA AND COALESCE(NCM_FIM_VIGENCIA, ?2)", code, prefixLength, date);
        }

        public string GetNbsDescription(string code, int prefixLength, DateTime date)
        {
            return Description(@"SELECT LTRIM(RTRIM(NBS_DESCRICAO, ' '), ' -') FROM NBS
                WHERE NBS_CD = SUBSTR(?1, 1, ?3)
                AND ?2 BETWEEN NBS_INICIO_VIGENCIA AND COALESCE(NBS_FIM_VIGENCIA, ?2)", code, prefixLength, date);
        }

        /// <summary>Returns the version from the row with the largest ID, as in the official repositories.</summary>
        public string GetLatestVersion()
        {
            using (var connection = OpenConnection())
            {
                bool found;
                var version = connection.Scalar("SELECT VRBD_VERSAO_BASE_DADO FROM VERSAO_BASE_DADO ORDER BY VRBD_ID DESC LIMIT 1", out found);
                if (!found) throw new InvalidOperationException("Nenhuma versão de base de dados encontrada");
                return version;
            }
        }

        private bool Exists(string sql, string code, DateTime date)
        {
            using (var connection = OpenConnection())
                return connection.Scalar(sql, code, FormatDate(date)) == "1";
        }

        private string Description(string sql, string code, int prefixLength, DateTime date)
        {
            using (var connection = OpenConnection())
                return connection.Scalar(sql, code, FormatDate(date), prefixLength);
        }

        private static string FormatDate(DateTime date)
        {
            return date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }
    }
}
