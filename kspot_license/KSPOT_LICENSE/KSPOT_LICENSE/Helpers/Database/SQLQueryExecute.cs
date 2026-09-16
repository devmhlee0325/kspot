using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows.Forms;
using System.Data;
using Npgsql;

namespace KSPOT_LICENSE.Helpers.Database
{
    /// <summary>
    /// 
    /// </summary>
    public class SQLQueryExecute
    {
        PostgreSQLSingleton instance;

        /// <summary>
        /// Database 초기화
        /// </summary>
        public SQLQueryExecute()
        {
            instance = PostgreSQLSingleton.Instance;
        }

        /// <summary>
        /// 테이블 조회 및 반환(DataSet 형식)
        /// </summary>
        /// <param name="sql"></param>
        /// <returns></returns>
        public object LoadSetQuery(string sql)
        {
            // DB 연결
            if (instance.DBConnect() == false)
                return null;

            // 데이터 출력
            NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(sql, instance.Connection);
            DataSet ds = new DataSet();
            try { adapter.Fill(ds); } catch (Exception ex) { MessageBox.Show("ERROR: " + ex.ToString()); }

            // DB 종료
            instance.DBClose();

            return ds;
        }

        /// <summary>
        /// 테이블 조회 및 반환(DataTable 형식)
        /// </summary>
        /// <param name="sql"></param>
        /// <returns></returns>
        public object LoadTableQuery(string sql)
        {
            // DB 연결
            if (instance.DBConnect() == false)
                return null;

            // 데이터 출력
            NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(sql, instance.Connection);
            DataTable dt = new DataTable();
            try { adapter.Fill(dt); } catch (Exception ex) { MessageBox.Show("ERROR: " + ex.ToString()); }

            // DB 종료
            instance.DBClose();

            return dt;
        }

        /// <summary>
        /// 테이블 조회 및 반환(List 형식)
        /// </summary>
        /// <param name="sql"></param>
        /// <returns></returns>
        public List<object[]> LoadListQuery(string sql)
        {
            // DB 연결
            if (instance.DBConnect() == false)
                return null;

            // 데이터 출력
            List<object[]> arr = new List<object[]>();
            try
            {
                NpgsqlCommand cmd = new NpgsqlCommand();
                cmd.Connection = instance.Connection;
                cmd.CommandText = sql;

                NpgsqlDataReader rdr = cmd.ExecuteReader();
                object[] rdrRow;
                while (rdr.Read())
                {
                    rdrRow = new object[rdr.FieldCount];
                    rdr.GetValues(rdrRow);
                    arr.Add(rdrRow);
                }
            }
            catch { }
            finally { instance.DBClose(); }

            return arr;
        }

        /// <summary>
        /// 테이블 조회 및 반환(ArrayList 형식)
        /// </summary>
        /// <param name="sql"></param>
        /// <returns></returns>
        public System.Collections.ArrayList LoadArrayQuery(string sql)
        {
            // DB 연결
            if (instance.DBConnect() == false)
                return null;

            // 데이터 출력
            System.Collections.ArrayList arr = new System.Collections.ArrayList();
            try
            {
                NpgsqlCommand cmd = new NpgsqlCommand();
                cmd.Connection = instance.Connection;
                cmd.CommandText = sql;

                NpgsqlDataReader rdr = cmd.ExecuteReader();
                object[] rdrRow;
                while (rdr.Read())
                {
                    rdrRow = new object[rdr.FieldCount];
                    rdr.GetValues(rdrRow);
                    arr.Add(rdrRow);
                }
            }
            catch { }
            finally { instance.DBClose(); }

            return arr;
        }

        /// <summary>
        /// 테이블/데이터 수정 반영
        /// </summary>
        /// <param name="sql"></param>
        /// <returns></returns>
        public int SaveQuery(string sql)
        {
            int result = 0;

            // DB 연결
            if (instance.DBConnect() == false)
                return result;

            try
            {
                NpgsqlCommand cmd = new NpgsqlCommand();
                cmd.Connection = instance.Connection;
                cmd.CommandText = sql;
                result = cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); result = -1; }
            finally { instance.DBClose(); } // DB 종료

            return result;
        }

        /// <summary>
        /// DataSet 저장
        /// </summary>
        /// <param name="ds"></param>
        /// <param name="table_name"></param>
        /// <returns></returns>
        public int SaveDataSet(DataSet ds, string table_name)
        {
            int result = 0;
            string sql = "";

            // Query문 작성
            sql += "INSERT INTO " + table_name + " VALUES ";

            for (int row = 0; row < ds.Tables[0].Rows.Count; row++)
            {
                sql += "(";
                for (int col = 0; col < ds.Tables[0].Columns.Count; col++)
                {
                    sql += "'" + ds.Tables[0].Rows[row][col].ToString() + "',";
                }
                sql = sql.Substring(0, sql.Length - 1);
                sql += "),";
            }
            sql = sql.Substring(0, sql.Length - 1) + "";

            // DB 연결
            if (instance.DBConnect() == false)
                return result;

            try
            {
                NpgsqlCommand cmd = new NpgsqlCommand();
                cmd.Connection = instance.Connection;
                cmd.CommandText = sql;
                result = cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); result = -1; }
            finally { instance.DBClose(); } // DB 종료

            return result;
        }

        /// <summary>
        /// DataTable 저장
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="table_name"></param>
        /// <returns></returns>
        public int SaveDataTable(DataTable dt, string table_name)
        {
            int result = 0;
            string sql = "";

            // Query문 작성
            sql += "INSERT INTO " + table_name + " ";
            for (int row = 0; row < dt.Rows.Count; row++)
            {
                sql += "SELECT ";
                for (int col = 0; col < dt.Columns.Count; col++)
                {
                    sql += "'" + QueryManager.Validation.Insert(dt.Rows[row][col].ToString()) + "',";
                }
                sql = sql.Substring(0, sql.Length - 1);
                sql += " UNION ALL ";
            }
            sql = sql.Substring(0, sql.Length - "UNION ALL ".Length);

            // DB 연결
            if (instance.DBConnect() == false)
                return result;

            try
            {
                NpgsqlCommand cmd = new NpgsqlCommand();
                cmd.Connection = instance.Connection;
                cmd.CommandText = sql;
                result = cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); result = -1; }
            finally { instance.DBClose(); } // DB 종료

            return result;
        }
    }
}
