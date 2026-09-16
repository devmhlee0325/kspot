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
    public class Search
    {
        /// <summary>
        /// SQL QUERY 단어별 조회(단어 분리)
        /// </summary>
        /// <param name="column_name"></param>
        /// <param name="data">검색어</param>
        /// <returns>조건절</returns>
        public static string SearchChar(string column_name, string data)
        {
            string sql = "";

            foreach (var chr in data)
            {
                sql += "AND (";
                for (int idx = 0; idx < (data.Length); idx++)
                {
                    if (idx == 0) { sql += "((" + column_name + " LIKE '%" + chr + "%') "; }
                    else { sql += "OR (" + column_name + " LIKE '%" + chr + "%') "; }

                    if (idx == (data.Length) - 1) { sql += ")"; }
                }
                sql += ")";
            }

            return sql;
        }

        /// <summary>
        /// SQL QUERY 단어별 조회(단어 연결)
        /// </summary>
        /// <param name="column_name"></param>
        /// <param name="data">검색어</param>
        /// <returns>조건절</returns>
        public static string SearchCharAddOne(string column_name, string data)
        {
            string sql = "";
            for (int idx = 0; idx < (data.Length); idx++)
            {
                if (idx == 0 && data.Length == 1) { sql += "AND ((" + column_name + " LIKE '%" + data[idx] + "%') "; }
                else if (idx == 0) { sql += "AND ((" + column_name + " LIKE '%" + data[idx] + data[idx + 1] + "%') "; }
                else { sql += "OR (" + column_name + " LIKE '%" + data[idx - 1] + data[idx] + "%') "; }

                if (idx == (data.Length) - 1) { sql += ")"; }
            }
            return sql;
        }


    }
}
