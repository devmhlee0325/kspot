using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSPOT_LICENSE.Helpers.Database.QueryManager
{
    /// <summary>
    /// 
    /// </summary>
    public class Validation
    {
        /// <summary>
        /// SQL QUERY 반영 VALIDATION
        /// </summary>
        /// <param name="str">쿼리문</param>
        /// <returns>변경 쿼리문</returns>
        public static string Insert(string str)
        {
            string sql = str;
            sql = sql.Replace("'", "''");

            return sql;
        }

        /// <summary>
        /// SQL QUERY 반영 기본값 VALIDATION
        /// </summary>
        /// <param name="str">쿼리문</param>
        /// <param name="def_value"></param>
        /// <returns>변경 쿼리문</returns>
        public static string Insert(string str, string def_value)
        {
            string sql = str;
            sql = sql.Replace("'", "''");

            // 값이 없으면 def_value로 변경
            if (sql == "") { sql = def_value; }

            return sql;
        }

        /// <summary>
        /// SQL QUERY 조회(EQUAL) VALIDATION
        /// </summary>
        /// <param name="str">쿼리문</param>
        /// <returns>변경 쿼리문</returns>
        public static string Equal(string str)
        {
            string sql = str;
            sql = sql.Replace("'", "''");

            return sql;
        }

        /// <summary>
        /// SQL QUERY 조회(LIKE) VALIDATION
        /// </summary>
        /// <param name="str">쿼리문</param>
        /// <returns>변경 쿼리문</returns>
        public static string Like(string str)
        {
            string sql = str;
            sql = sql.Replace("'", "''");
            sql = sql.Replace("[", "").Replace("]", "");

            return sql;
        }
    }
}
