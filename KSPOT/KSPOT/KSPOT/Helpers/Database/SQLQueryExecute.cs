using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace KSPOT.Helpers.Database
{
    class SQLQueryExecute
    {
        SQLiteSingleton instance;
        //private static SQLQueryExecute staticConn;
        //public static SQLQueryExecute Instance()
        //{
        //    if(staticConn == null)
        //    {
        //        staticConn = new SQLQueryExecute();
        //    }

        //    return staticConn;
        //}

        private string ConnectionPath;

        public SQLQueryExecute()
        {
            instance = SQLiteSingleton.Instance;
            ConnectionPath = instance.DATABASE_SOURCE;
        }

        public SQLQueryExecute(string DBpath)
        {
            instance = SQLiteSingleton.Instance;
            ConnectionPath = DBpath;
        }

        /// <summary>
        /// 암호설정 여부
        /// </summary>
        /// <param name="PW_FLAG">TRUE OR FALSE</param>
        /// <returns></returns>
        public string SetPassword(bool PW_FLAG)
        {
            // 예외처리: DB 암호 설정
            try
            {
                if (PW_FLAG)
                {
                    SQLiteConnection set = new SQLiteConnection(ConnectionPath);
                    set.Open(); set.ChangePassword(instance.DB_PASSWORD_Y); set.Close();
                }
                else
                {
                    SQLiteConnection set = new SQLiteConnection(ConnectionPath + ";" + " Password=REDACTED" + instance.DB_PASSWORD_Y);
                    set.Open(); set.ChangePassword(instance.DB_PASSWORD_N); set.Close();
                }
            }
            catch { }

            if (PW_FLAG) { return instance.DB_PASSWORD_Y; } else { return instance.DB_PASSWORD_N; }
        }

        /// <summary>
        /// SQL QUERY 호출(DATASET)
        /// </summary>
        /// <param name="sql">SQL QUERY 실행문</param>
        /// <returns></returns>
        public object LoadQuery(string sql)
        {
            SQLiteConnection conn = new SQLiteConnection();
            conn.ConnectionString = ConnectionPath;
            conn.SetPassword(SetPassword(instance.DATABASE_PASSWORD_FLAG));

            DataSet ds = new DataSet();
            conn.Open();
            SQLiteDataAdapter sda = new SQLiteDataAdapter(sql, conn);
            sda.Fill(ds);
            conn.Close();
            return ds;
        }

        /// <summary>
        /// SQL QUERY 호출(DATATABLE)
        /// </summary>
        /// <param name="sql">SQL QUERY 실행문</param>
        /// <returns></returns>
        public object LoadQueryTable(string sql)
        {
            SQLiteConnection conn = new SQLiteConnection();
            conn.ConnectionString = ConnectionPath;
            conn.SetPassword(SetPassword(instance.DATABASE_PASSWORD_FLAG));

            DataTable ds = new DataTable();
            conn.Open();
            SQLiteDataAdapter sda = new SQLiteDataAdapter(sql, conn);
            sda.Fill(ds);
            conn.Close();

            return ds;
        }

        /// <summary>
        /// SQL QUERY 실행
        /// </summary>
        /// <param name="sql">SQL QUERY 실행문</param>
        public void RunQuery(string sql)
        {
            SQLiteConnection conn = new SQLiteConnection();
            conn.ConnectionString = ConnectionPath;
            conn.SetPassword(SetPassword(instance.DATABASE_PASSWORD_FLAG));

            conn.Open();
            SQLiteCommand cmd = new SQLiteCommand(sql, conn);
            SQLiteDataReader rdr = cmd.ExecuteReader();
            conn.Close();
        }

        /// <summary>
        /// SQL QUERY 실행(트랜잭션)
        /// </summary>
        /// <param name="sql">SQL QUERY 실행문</param>
        public void SaveQuery(string sql)
        {
            string SQL_BULK = "PRAGMA cache_size = 32768; "
                            + "PRAGMA jounal_mode = WAL; "
                            + "PRAGMA synchronous = NORMAL; "
                            + "PRAGMA temp_store = MEMORY; "
                            + "";
            string SQL_BEGIN = "BEGIN TRANSACTION; ";
            string SQL_COMMIT = ";COMMIT TRANSACTION; ";
            sql = SQL_BULK + SQL_BEGIN + sql + SQL_COMMIT;

            SQLiteConnection conn = new SQLiteConnection();
            conn.ConnectionString = ConnectionPath;
            conn.SetPassword(SetPassword(instance.DATABASE_PASSWORD_FLAG));

            conn.Open();
            SQLiteCommand cmd = new SQLiteCommand(sql, conn);
            SQLiteDataReader rdr = cmd.ExecuteReader();
            conn.Close();
        }

        /// <summary>
        /// SQL QUERY 실행(트랜잭션, 로딩FORM)
        /// </summary>
        /// <param name="main">MAIN FORM</param>
        /// <param name="sql">SQL QUERY 실행문</param>
        public void SaveQuery(Form main, string sql)
        {
            // 트랜잭션 추가
            string SQL_BULK = "PRAGMA cache_size = 32768; "
                            + "PRAGMA jounal_mode = WAL; "
                            + "PRAGMA synchronous = NORMAL; "
                            + "PRAGMA temp_store = MEMORY; "
                            + "";
            string SQL_BEGIN = "BEGIN TRANSACTION; ";
            string SQL_COMMIT = ";COMMIT TRANSACTION; ";
            sql = SQL_BULK + SQL_BEGIN + sql + SQL_COMMIT;

            SQLiteConnection conn = new SQLiteConnection();
            conn.ConnectionString = ConnectionPath;
            conn.SetPassword(SetPassword(instance.DATABASE_PASSWORD_FLAG));

            conn.Open();
            //LoadingForm.OpenForm();
            //LoadingForm.EditText("잠시만 기다려 주세요", "저장중입니다");
            SQLiteCommand cmd = new SQLiteCommand(sql, conn);
            SQLiteDataReader rdr = cmd.ExecuteReader();
            //LoadingForm.CloseForm();

            conn.Close();
        }

        public void SaveQueryDataSet(DataSet ds, string TableName)
        {
            string sql = "";
            for (int row = 0; row < ds.Tables[0].Rows.Count; row++)
            {
                sql += "INSERT OR REPLACE INTO " + TableName + " VALUES(";
                for (int col = 0; col < ds.Tables[0].Columns.Count; col++)
                {
                    if (col != 0) { sql += ", "; }
                    sql += "'" + ds.Tables[0].Rows[row][col].ToString() + "'";
                }
                sql += "); ";
            }

            // 트랜잭션 추가
            string SQL_BEGIN = "BEGIN TRANSACTION; ";
            string SQL_COMMIT = ";COMMIT TRANSACTION; ";
            sql = SQL_BEGIN + sql + SQL_COMMIT;

            SQLiteConnection conn = new SQLiteConnection();
            conn.ConnectionString = ConnectionPath;
            conn.SetPassword(SetPassword(instance.DATABASE_PASSWORD_FLAG));

            conn.Open();
            SQLiteCommand cmd = new SQLiteCommand(sql, conn);
            SQLiteDataReader rdr = cmd.ExecuteReader();
            conn.Close();
        }

        /// <summary>
        /// SQL DataTable 저장
        /// </summary>
        /// <param name="dt">DataTable</param>
        /// <param name="table_name">Table 명</param>
        public void SaveQueryDataTable(DataTable dt, string table_name)
        {
            string sql = "";
            sql += "INSERT OR REPLACE INTO " + table_name + " VALUES ";

            for (int row = 0; row < dt.Rows.Count; row++)
            {
                sql += "(";
                for (int col = 0; col < dt.Columns.Count; col++)
                {
                    sql += "'" + dt.Rows[row][col].ToString() + "',";
                }
                //sql = sql.Substring(0, sql.Length - 1);
                sql += "'N'),";
            }
            sql = sql.Substring(0, sql.Length - 1) + ";";

            // 트랜잭션 추가
            string SQL_BEGIN = "BEGIN TRANSACTION; ";
            string SQL_COMMIT = ";COMMIT TRANSACTION; ";
            sql = SQL_BEGIN + sql + SQL_COMMIT;

            SQLiteConnection conn = new SQLiteConnection();
            conn.ConnectionString = ConnectionPath;
            conn.SetPassword(SetPassword(instance.DATABASE_PASSWORD_FLAG));

            conn.Open();
            SQLiteCommand cmd = new SQLiteCommand(sql, conn);
            SQLiteDataReader rdr = cmd.ExecuteReader();
            conn.Close();
        }

        /// <summary>
        /// SQL DataTable 저장(컬럼 명시)
        /// </summary>
        /// <param name="dt">DataTable</param>
        /// <param name="table_name">Table 명</param>
        /// <param name="column_name">컬럼명 나열</param>
        public void SaveQueryDataTable(DataTable dt, string table_name, string column_name)
        {
            string sql = "";
            sql += "INSERT OR REPLACE INTO " + table_name + " (" + column_name + ") VALUES ";

            for (int row = 0; row < dt.Rows.Count; row++)
            {
                sql += "(";
                for (int col = 0; col < dt.Columns.Count; col++)
                {
                    sql += "'" + dt.Rows[row][col].ToString() + "',";
                }
                sql = sql.Substring(0, sql.Length - 1);
                sql += "),";
            }
            sql = sql.Substring(0, sql.Length - 1) + ";";

            // 트랜잭션 추가
            string SQL_BEGIN = "BEGIN TRANSACTION; ";
            string SQL_COMMIT = ";COMMIT TRANSACTION; ";
            sql = SQL_BEGIN + sql + SQL_COMMIT;

            SQLiteConnection conn = new SQLiteConnection();
            conn.ConnectionString = ConnectionPath;
            conn.SetPassword(SetPassword(instance.DATABASE_PASSWORD_FLAG));

            conn.Open();
            SQLiteCommand cmd = new SQLiteCommand(sql, conn);
            SQLiteDataReader rdr = cmd.ExecuteReader();
            conn.Close();
        }
    }
}
