using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KSPOT.Helpers.Database
{
    public sealed class SQLiteSingleton
    {
        private static readonly SQLiteSingleton staticInstance = new SQLiteSingleton();
        private static readonly object padlock = new object();

        // DB 연결
        private SQLQueryExecute conn { get; set; }

        // PATH 관련
        public string RESOURCE_DIR { get; set; }
        public string RESOURCE_SYS_DIR { get; set; }
        private string SYSTEM_DIR { get; set; }
        //private string FORMULA_DIR { get; set; }

        // DATABASE 관련
        public string DATABASE_NAME { get; set; }
        //public string USE_DB_SOURCE { get; set; }
        //public string SYS_DB_SOURCE { get; set; }
        public string DATABASE_SOURCE { get; set; }
        public string DATABASE_SYSTEM { get; set; }
#if DEBUG
        public bool DATABASE_PASSWORD_FLAG = false;
#else
        public bool DATABASE_PASSWORD_FLAG = true;
#endif
        public string DB_PASSWORD_Y = "REDACTED";
        public string DB_PASSWORD_N = "";
        public string[] S_TABLE = {"CODE_MASTER", "LIBRARY_SPECTRUM", "LIBRARY_SPECTRUM_DATA" };

        private SQLiteSingleton()
        {
            Setup();            
        }

        private void Setup()
        {
            RESOURCE_DIR = "../../Database/";
            RESOURCE_SYS_DIR = "../System/Database/";
            SYSTEM_DIR = Application.StartupPath + @"/../System/";

            // DATABASE 관련
            DATABASE_NAME = "KSPOT.db";
            DATABASE_SOURCE = "Data Source=" + Application.StartupPath + @"\" + RESOURCE_DIR + DATABASE_NAME + ";";
            DATABASE_SYSTEM = "Data Source=" + Application.StartupPath + @"\" + RESOURCE_SYS_DIR + DATABASE_NAME + ";";
        }

        public void Init()
        {
            conn = new SQLQueryExecute(DATABASE_SOURCE);
        }

        public void DBUpdate()
        {
            // DB 검색
            //new SQLiteHelper.SQLiteCopyDB().DBCopy();
            new SQLiteCopyDB().DBUpdate();
        }

        public object LoadQuery(string sql)
        {
            try
            {
                var returnVal = conn.LoadQueryTable(sql);
                return returnVal;
            }
            catch (Exception ex) { LogSingleton.Instance.Log(LogLevel.Error, LogNumber.Database.ToInteger(), ex); }
            return new System.Data.DataTable();
        }

        public void SaveQuery(string sql)
        {
            try { conn.SaveQuery(sql); }
            catch (Exception ex) { LogSingleton.Instance.Log(LogLevel.Error, LogNumber.Database.ToInteger(), ex); }
        }

        public void SaveDataTable(System.Data.DataTable dt, string tableName)
        {
            try { conn.SaveQueryDataTable(dt, tableName); }
            catch (Exception ex) { LogSingleton.Instance.Log(LogLevel.Error, LogNumber.Database.ToInteger(), ex); }
        }

        public void SaveDataTable(System.Data.DataTable dt, string tableName, string columnNames)
        {
            try { conn.SaveQueryDataTable(dt, tableName, columnNames); }
            catch (Exception ex) { LogSingleton.Instance.Log(LogLevel.Error, LogNumber.Database.ToInteger(), ex); }
        }

        public void DeleteQuery(string sql)
        {
            try { conn.SaveQuery(sql); }
            catch (Exception ex) { LogSingleton.Instance.Log(LogLevel.Error, LogNumber.Database.ToInteger(), ex); }
        }

        public void UpdateQuery(string sql)
        {
            try { conn.SaveQuery(sql); }
            catch (Exception ex) { LogSingleton.Instance.Log(LogLevel.Error, LogNumber.Database.ToInteger(), ex); }
        }

        public static SQLiteSingleton Instance
        {
            get { return staticInstance; }
        }
    }
}
