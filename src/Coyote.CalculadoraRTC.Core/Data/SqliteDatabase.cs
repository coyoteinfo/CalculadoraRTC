using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Collections.Generic;

namespace Coyote.CalculadoraRTC.Core.Data
{
    internal sealed class SqliteDatabase : SafeHandle
    {
        internal const string Library = "rtc_sqlite3";
        private const int MinimumVersion = 3055000;
        private const int OpenReadOnly = 1;
        private const int Row = 100;
        private const int Done = 101;
        private const int Null = 5;
        private static readonly Lazy<int> LoadedVersion = new Lazy<int>(LoadVersion);

        private SqliteDatabase(IntPtr database) : base(IntPtr.Zero, true) { SetHandle(database); }
        public override bool IsInvalid { get { return handle == IntPtr.Zero; } }
        protected override bool ReleaseHandle() { return sqlite3_close_v2(handle) == 0; }

        internal static int Version { get { return LoadedVersion.Value; } }

        internal static SqliteDatabase Open(string path)
        {
            if (Version < MinimumVersion)
                throw new InvalidOperationException("SQLite 3.55.0 or newer is required.");

            IntPtr pointer;
            int result = sqlite3_open_v2(Utf8(path), out pointer, OpenReadOnly, IntPtr.Zero);
            var database = new SqliteDatabase(pointer);
            try
            {
                database.Check(result);
                database.Scalar("PRAGMA trusted_schema = OFF");
                return database;
            }
            catch
            {
                database.Dispose();
                throw;
            }
        }

        internal bool IsReadOnly { get { return sqlite3_db_readonly(this, Utf8("main")) == 1; } }

        internal string Scalar(string sql, params object[] parameters)
        {
            bool found;
            return Scalar(sql, out found, parameters);
        }

        internal string Scalar(string sql, out bool found, params object[] parameters)
        {
            IntPtr statement;
            Check(sqlite3_prepare_v2(this, Utf8(sql), -1, out statement, IntPtr.Zero));
            try
            {
                for (int i = 0; i < parameters.Length; i++)
                {
                    int index = i + 1;
                    var value = parameters[i];
                    if (value == null)
                        Check(sqlite3_bind_null(statement, index));
                    else if (value is int)
                        Check(sqlite3_bind_int(statement, index, (int)value));
                    else if (value is long)
                        Check(sqlite3_bind_int64(statement, index, (long)value));
                    else
                    {
                        byte[] bytes = Utf8((string)value);
                        Check(sqlite3_bind_text(statement, index, bytes, bytes.Length - 1, new IntPtr(-1)));
                    }
                }
                int result = sqlite3_step(statement);
                found = result == Row;
                if (result == Done) return null;
                if (result != Row) Check(result);
                if (sqlite3_column_type(statement, 0) == Null) return null;
                IntPtr text = sqlite3_column_text(statement, 0);
                if (text == IntPtr.Zero) throw new IOException("SQLite could not convert the result to text.");
                return Decode(text, sqlite3_column_bytes(statement, 0));
            }
            finally
            {
                sqlite3_finalize(statement);
            }
        }

        internal List<string[]> Query(string sql, params object[] parameters)
        {
            IntPtr statement;
            Check(sqlite3_prepare_v2(this, Utf8(sql), -1, out statement, IntPtr.Zero));
            try
            {
                for (int i = 0; i < parameters.Length; i++)
                {
                    object value = parameters[i]; int index = i + 1;
                    if (value == null) Check(sqlite3_bind_null(statement, index));
                    else if (value is int) Check(sqlite3_bind_int(statement, index, (int)value));
                    else if (value is long) Check(sqlite3_bind_int64(statement, index, (long)value));
                    else
                    {
                        byte[] bytes = Utf8((string)value);
                        Check(sqlite3_bind_text(statement, index, bytes, bytes.Length - 1, new IntPtr(-1)));
                    }
                }
                var rows = new List<string[]>();
                int count = sqlite3_column_count(statement);
                while (true)
                {
                    int result = sqlite3_step(statement);
                    if (result == Done) return rows;
                    if (result != Row) Check(result);
                    var row = new string[count];
                    for (int column = 0; column < count; column++)
                    {
                        if (sqlite3_column_type(statement, column) == Null) continue;
                        IntPtr value = sqlite3_column_text(statement, column);
                        if (value == IntPtr.Zero) throw new IOException("SQLite could not convert the result to text.");
                        row[column] = Decode(value, sqlite3_column_bytes(statement, column));
                    }
                    rows.Add(row);
                }
            }
            finally { sqlite3_finalize(statement); }
        }

        private void Check(int result)
        {
            if (result == 0) return;
            if (IsInvalid) throw new IOException("SQLite error " + result + ".");
            IntPtr message = sqlite3_errmsg(this);
            int length = 0;
            while (Marshal.ReadByte(message, length) != 0) length++;
            throw new IOException("SQLite error " + result + ": " + Decode(message, length));
        }

        private static byte[] Utf8(string value) { return Encoding.UTF8.GetBytes(value + "\0"); }

        private static string Decode(IntPtr pointer, int length)
        {
            var bytes = new byte[length];
            Marshal.Copy(pointer, bytes, 0, length);
            return Encoding.UTF8.GetString(bytes, 0, length);
        }

        private static int LoadVersion()
        {
#if NET45
            string root = AppDomain.CurrentDomain.BaseDirectory;
            string relative = Path.Combine("rtc-sqlite", Environment.Is64BitProcess ? "x64" : "x86", "rtc_sqlite3.dll");
            string path = Path.Combine(root, relative);
            if (!File.Exists(path)) path = Path.Combine(root, "bin", relative);
            // Keep the module loaded for the lifetime of the process.
            // Search the DLL's own directory and System32 for its dependencies.
            if (LoadLibraryEx(path, IntPtr.Zero, 0x900) == IntPtr.Zero)
                throw new DllNotFoundException(path + " (Win32 error " + Marshal.GetLastWin32Error() + ")");
#endif
            return sqlite3_libversion_number();
        }

#if NET45
        [DllImport("kernel32.dll", EntryPoint = "LoadLibraryExW", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr LoadLibraryEx(string path, IntPtr file, uint flags);
#endif
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        private static extern int sqlite3_libversion_number();
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        private static extern int sqlite3_open_v2(byte[] path, out IntPtr database, int flags, IntPtr vfs);
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        private static extern int sqlite3_close_v2(IntPtr database);
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        private static extern IntPtr sqlite3_errmsg(SqliteDatabase database);
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        private static extern int sqlite3_db_readonly(SqliteDatabase database, byte[] schema);
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        private static extern int sqlite3_prepare_v2(SqliteDatabase database, byte[] sql, int length, out IntPtr statement, IntPtr tail);
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        private static extern int sqlite3_bind_null(IntPtr statement, int index);
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        private static extern int sqlite3_bind_int(IntPtr statement, int index, int value);
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        private static extern int sqlite3_bind_int64(IntPtr statement, int index, long value);
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        private static extern int sqlite3_bind_text(IntPtr statement, int index, byte[] value, int length, IntPtr destructor);
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        private static extern int sqlite3_step(IntPtr statement);
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        private static extern int sqlite3_finalize(IntPtr statement);
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        private static extern int sqlite3_column_type(IntPtr statement, int index);
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        private static extern int sqlite3_column_count(IntPtr statement);
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        private static extern IntPtr sqlite3_column_text(IntPtr statement, int index);
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        private static extern int sqlite3_column_bytes(IntPtr statement, int index);
    }
}
