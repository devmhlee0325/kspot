using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows.Forms;
using System.Data;
using Npgsql;
using DevExpress.XtraEditors;

namespace KSPOT_LICENSE.Helpers.Database
{
    class PostgreSQLSingleton
    {
        private static readonly PostgreSQLSingleton staticInstance = new PostgreSQLSingleton();
        private static readonly object padlock = new object();

        internal static string ConnectionPath = string.Empty;
        internal string ConnectionString = string.Empty;
        private string Address = string.Empty;

        // DB 연결
        //private PostgreSQLHelper.SQLQueryExecute conn { get; set; }
        internal NpgsqlConnection Connection { get; private set; }

        public string DATABASE_PATH { get; set; }
        public string DATABASE_PORT { get; set; }
        public string DATABASE_NAME { get; set; }
        public string DATABASE_ID { get; set; }
        public string DATABASE_PW { get; set; }

        private PostgreSQLSingleton()
        {
            Setup();
        }

        private void Setup()
        {
            DATABASE_PATH = "cheminet.webhop.net";
            DATABASE_PORT = "15432";
            DATABASE_NAME = "kspot_license";
            DATABASE_ID = "kspot_license";
            DATABASE_PW = "cheminet";
        }

        public static PostgreSQLSingleton Instance
        {
            get { return staticInstance; }
        }

        public void Init()
        {
            //conn = new PostgreSQLHelper.SQLQueryExecute(DATABASE_PATH);
        }

        private bool ConnectInfoValidation()
        {
            if (DATABASE_PATH == null) { return false; }
            if (DATABASE_PORT == null) { return false; }
            if (DATABASE_NAME == null) { return false; }
            if (DATABASE_ID == null) { return false; }
            if (DATABASE_PW == null) { return false; }
            return true;
        }

        private void SetConnectionString()
        {
            Address = DATABASE_PATH;
            ConnectionString = string.Format("HOST={0};PORT={1};USERNAME={2};PASSWORD=REDACTED;DATABASE={4}", DATABASE_PATH, DATABASE_PORT, DATABASE_ID, DATABASE_PW, DATABASE_NAME);
        }

        internal bool DBConnect()
        {
            try
            {
                // 예외 처리
                if (Connection != null) { DBClose(); }
                if (ConnectionString == string.Empty) { SetConnectionString(); }
                if (!ConnectInfoValidation()) { MessageBox.Show("DB 정보를 입력하세요", "notice"); return false; }

                // 데이터베이스 연결
                Connection = new NpgsqlConnection(ConnectionString);
                if (Address != string.Empty) { Connection.Open(); }
            }
            catch (Exception ex)
            {
                //System.Reflection.MemberInfo info = System.Reflection.MethodInfo.GetCurrentMethod();
                //string id = string.Format("{0}.{1}", info.ReflectedType.Name, info.Name);
                //MessageBox.Show("오류가 발생하였습니다 " + id + "\n" + ex.ToString());
                XtraMessageBox.Show(ex.Message);
                return false;
            }

            if (Connection.State == ConnectionState.Open) { return true; }
            else { return false; }
        }

        internal void DBClose()
        {
            Connection.Close();
            Connection.Dispose();
            Connection = null;
        }


        public object LoadQuery(string sql)
        {
            SQLQueryExecute conn = new SQLQueryExecute();
            return conn.LoadSetQuery(sql);
        }
        public object LoadQueryTable(string sql)
        {
            SQLQueryExecute conn = new SQLQueryExecute();
            return conn.LoadTableQuery(sql);
        }
        public int SaveQuery(string sql)
        {
            SQLQueryExecute conn = new SQLQueryExecute();
            return conn.SaveQuery(sql);
        }
    }
}
