using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSPOT.Helpers.Database
{
    class SQLQueryOption
    {
        /// <summary>
        /// SQL QUERY 반영 VALIDATION
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static string Insert(string data)
        {
            string str = data;
            str = str.Replace("'", "''");

            return str;
        }

        /// <summary>
        /// SQL QUERY 반영 기본값 VALIDATION
        /// </summary>
        /// <param name="data"></param>
        /// <param name="def_value"></param>
        /// <returns></returns>
        public static string InsertDefault(string data, string def_value)
        {
            string str = data;
            str = str.Replace("'", "''");

            // 값이 없으면 def_value로 변경
            if (str == "") { str = def_value; }

            return str;
        }

        /// <summary>
        /// SQL QUERY 조회(EQUAL) VALIDATION
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static string Equal(string data)
        {
            string str = data;
            str = str.Replace("'", "''");

            return str;
        }

        /// <summary>
        /// SQL QUERY 조회(LIKE) VALIDATION
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static string Like(string data)
        {
            string str = data;
            str = str.Replace("'", "''");
            str = str.Replace("[", "").Replace("]", "");

            return str;
        }

        /// <summary>
        /// SQL QUERY 단어별 조회(단어 연결)
        /// </summary>
        /// <param name="column_name"></param>
        /// <param name="str"></param>
        /// <returns></returns>
        public static string SearchCharacter(string column_name, string str)
        {
            string sql = "";
            for (int idx = 0; idx < (str.Length); idx++)
            {
                if (idx == 0 && str.Length == 1) { sql += "AND ((" + column_name + " LIKE '%" + str[idx] + "%') "; }
                else if (idx == 0) { sql += "AND ((" + column_name + " LIKE '%" + str[idx] + str[idx + 1] + "%') "; }
                else { sql += "OR (" + column_name + " LIKE '%" + str[idx - 1] + str[idx] + "%') "; }

                if (idx == (str.Length) - 1) { sql += ")"; }
            }
            return sql;
        }

        /// <summary>
        /// SQL QUERY 단어별 조회(단어 분리)
        /// </summary>
        /// <param name="column_name"></param>
        /// <param name="str"></param>
        /// <returns></returns>
        public static string SearchCharacterCHR(string column_name, string str)
        {
            string sql = "";

            foreach (var chr in str)
            {
                sql += "AND (";
                for (int idx = 0; idx < (str.Length); idx++)
                {
                    if (idx == 0) { sql += "((" + column_name + " LIKE '%" + chr + "%') "; }
                    else { sql += "OR (" + column_name + " LIKE '%" + chr + "%') "; }

                    if (idx == (str.Length) - 1) { sql += ")"; }
                }
                sql += ")";
            }

            return sql;
        }

        /// <summary>
        /// Array의 내용을 WHERE IN 구문으로 변환
        /// </summary>
        /// <param name="arr"></param>
        /// <returns></returns>
        private static string ConvertArrToIn(System.Array arr)
        {
            string str_cond = "";
            foreach (var item in arr)
            {
                str_cond += "'" + item + "',";
            }
            str_cond = "(" + str_cond.Substring(0, str_cond.Length - 1) + ")";
            return str_cond;
        }
        public static string ConditionArrToIn(Array arr)
        {
            return ConvertArrToIn(arr);
        }
        public static string ConditionArrToIn(string[] arr)
        {
            return ConvertArrToIn(arr);
        }
        public static string ConditionArrToIn(int[] arr)
        {
            return ConvertArrToIn(arr);
        }
        public static string ConditionArrToIn(List<String> arr)
        {
            return ConvertArrToIn(arr.ToArray());
        }

        public static string ConditionInToText(string data)
        {
            string str = data;
            str = str.Replace("'", "''");
            str = str.Replace("(", "").Replace(")", "");
            return str;
        }
    }
}
