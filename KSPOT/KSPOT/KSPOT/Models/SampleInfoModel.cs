using KSPOT.Helpers.Database;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSPOT.Models
{
    class SampleInfoModel
    {
        private SQLiteSingleton instance;

        public SampleInfoModel()
        {
            instance = SQLiteSingleton.Instance;
        }

        #region Load Query
        public DataTable loadDataInfo(int projSeq, string d_seq)
        {
            string sql = $" SELECT DATA_SEQ, DATA_NM, DATA_OBJ, DATA_RMK, CATE_SEQ FROM DATA WHERE PROJ_SEQ='{projSeq}'"
                       + $"  AND DATA_SEQ='{d_seq}' AND DEL_YN='N'";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            return dt;
        }

        internal string loadDefaultTitle(string p_seq)
        {
            //string sql = $"SELECT * FROM DATA WHERE PROJ_SEQ='{p_seq}'"
            //           + $" AND DATA_NM LIKE '{GlobalVariable.defaultSampleTitle} %' AND DEL_YN='N' ORDER BY DATA_NM DESC";
            string sql = $" SELECT * FROM DATA WHERE PROJ_SEQ='{p_seq}'"
                       + $"  AND DATA_NM LIKE '{GlobalVariable.defaultSampleTitle} %' AND DEL_YN='N'" 
                       + $" ORDER BY CAST(SUBSTR(DATA_NM, LENGTH('{GlobalVariable.defaultSampleTitle}') + 2) AS INTEGER) DESC"
                       + $" LIMIT 1";
            var dt = (DataTable)instance.LoadQuery(sql);

            string title = string.Empty;
            if (dt.Rows.Count > 0)
            {
                string num = dt.Rows[0]["DATA_NM"].ToString().Replace($"{GlobalVariable.defaultSampleTitle}", "").Trim();
                try { title = (int.Parse(num) + 1).ToString(); }
                catch (FormatException ex)
                {
                    Console.WriteLine($"loadDefaultTitle Error: {ex.Message}");
                    return GlobalVariable.defaultSampleTitle;
                }
                title = $"{GlobalVariable.defaultSampleTitle} {title}";
            }
            else
                title = $"{GlobalVariable.defaultSampleTitle} 1";

            return title;
        }

        public bool isDuplicateTitle(string p_seq, string d_seq, string title)
        {
            if (string.IsNullOrEmpty(title))
                return false;

            string sql = $"SELECT DATA_NM FROM DATA WHERE PROJ_SEQ='{p_seq}' AND DATA_SEQ != '{d_seq}' AND DATA_NM='{title}' AND DEL_YN='N'";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            return dt.Rows.Count > 0 ? true : false;
        }

        public DataTable loadFileList(string d_seq)
        {
            string sql = $"SELECT * FROM FILE WHERE DATA_SEQ = '{d_seq}' AND DEL_YN = 'N'"
                       + $"ORDER BY DATA_SEQ, FILE_SEQ";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public DataTable loadClassificationList(int projSeq)
        {
            string sql = $" SELECT 0 AS CD, CD_DESC_EN FROM CODE_MASTER WHERE MODULE='ITEM_CLS' AND CD='Z' UNION"
                       + $" SELECT CATE_SEQ, CATE_NM FROM DATA_CATEGORY WHERE PROJ_SEQ='{projSeq}' AND DEL_YN='N'";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public DataTable loadThemeList()
        {
            string sql = $"SELECT PROJ_SEQ, PROJ_NM FROM PROJECT WHERE DEL_YN = 'N'";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public DataTable loadCategoryList(string p_seq)
        {
            string sql = $" SELECT 0 AS NO, CATE_SEQ, CATE_NM, CATE_RMK FROM DATA_CATEGORY"
                       + $" WHERE PROJ_SEQ='{p_seq}' AND DEL_YN='N'"
                       + $" ORDER BY CATE_SEQ";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public DataTable loadCategoryInfo(string p_seq, string c_seq)
        {
            string sql = $" SELECT P.PROJ_NM, DC.CATE_NM, DC.CATE_RMK FROM DATA_CATEGORY DC"
                       + $" LEFT OUTER JOIN PROJECT P ON P.PROJ_SEQ=DC.PROJ_SEQ"
                       + $" WHERE DC.PROJ_SEQ='{p_seq}' AND DC.CATE_SEQ='{c_seq}' AND DC.DEL_YN='N'";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            return dt;
        }
        public string createDataSeq(int projSeq)
        {
            //string sql = $"SELECT IFNULL(MAX(DATA_SEQ), 0) + 1 FROM DATA WHERE PROJ_SEQ = '{projSeq}'";
            string sql = $"SELECT IFNULL(MAX(DATA_SEQ), 0) + 1 FROM DATA"; // project에 상관없이 data sequence 처리
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            return dt.Rows[0][0].ToString();
        }

        public string createCategorySeq(string projSeq)
        {
            string sql = $"SELECT IFNULL(MAX(CATE_SEQ), 0) + 1 FROM DATA_CATEGORY WHERE PROJ_SEQ='{projSeq}'";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            return dt.Rows[0][0].ToString();
        }
        #endregion
        #region Save Query
        /// <summary>
        /// Save Sample
        /// </summary>
        /// <param name="arr">LEN(6)</param>
        /// <returns></returns>
        public bool saveDataInfo(string[] arr)
        {
            // validation
            if (arr.Length != 6) { return false; }
            if (string.IsNullOrEmpty(arr[0]) == true) { return false; }
            if (string.IsNullOrEmpty(arr[1]) == true) { return false; }
            if (string.IsNullOrEmpty(arr[2]) == true) { return false; }
            //if (string.IsNullOrEmpty(arr[3]) == true) { return false; }
            //if (string.IsNullOrEmpty(arr[4]) == true) { return false; }
            if (string.IsNullOrEmpty(arr[5]) == true) { return false; }

            string sql = $" INSERT OR REPLACE INTO DATA (PROJ_SEQ, DATA_SEQ, DATA_NM, DATA_OBJ, DATA_RMK, CATE_SEQ, DEL_YN, FRST_REG_DT, FRST_REG_USR, LAST_UPDT_DT, LAST_UPDT_USR) VALUES ("
                       + $"  '{arr[0]}',"
                       + $"  '{arr[1]}',"
                       + $"  '{SQLQueryOption.Equal(arr[2])}',"
                       + $"  '{SQLQueryOption.Equal(arr[3])}',"
                       + $"  '{SQLQueryOption.Equal(arr[4])}',"
                       + $"  '{arr[5]}',"
                       + $"  'N',"
                       + $"  (SELECT FRST_REG_DT FROM DATA WHERE DATA_SEQ = '{arr[1]}'), '{GlobalVariable.programUser}',"
                       + $"  NULL, '{GlobalVariable.programUser}') ";
            sql = sql.Substring(0, sql.Length - 1);
            instance.SaveQuery(sql);
            return true;
        }

        public bool saveFileInfo(string dataSeq, int fileSeq, object fileDir, object fileNm)
        {
            DataTable dt_list1 = loadFileList(dataSeq);
            int fileCount1 = dt_list1.Rows.Count;

            // validation
            string sql = $"INSERT OR REPLACE INTO FILE (DATA_SEQ, FILE_SEQ, FILE_NM, FILE_DIR, SORT_NO, DEL_YN, FRST_REG_DT, FRST_REG_USR, LAST_UPDT_DT, LAST_UPDT_USR) VALUES ("
                       + $" '{dataSeq}',"
                       + $" '{fileSeq}',"
                       + $" '{SQLQueryOption.Equal(fileNm.ToString())}',"
                       + $" '{SQLQueryOption.Equal(fileDir.ToString())}',"
                       + $" '{fileSeq}'," // SORT_NO
                       + $" 'N',"
                       + $" IFNULL((SELECT FRST_REG_DT FROM FILE WHERE DATA_SEQ = '{dataSeq}' AND FILE_SEQ = '{fileSeq}'), datetime('now','localtime')),"
                       + $" '{GlobalVariable.programUser}', NULL, '{GlobalVariable.programUser}') ";
            sql = sql.Substring(0, sql.Length - 1);
            instance.SaveQuery(sql);

            // 파일 추가시 기존 분석 데이터 삭제표시
            DataTable dt_list2 = loadFileList(dataSeq);
            int fileCount2 = dt_list2.Rows.Count;
            if (fileCount1.Equals(fileCount2) == false)
            {
                sql = $" UPDATE DATA_ANALYZE SET DEL_YN='Y',"
                    + $"  LAST_UPDT_DT=datetime('now','localtime'), LAST_UPDT_USR='{GlobalVariable.programUser}'"
                    + $" WHERE DATA_SEQ='{dataSeq}'";
                instance.SaveQuery(sql);
            }

            return true;
        }

        /// <summary>
        /// Save File
        /// </summary>
        /// <param name="arr">LEN(4): DATA_SEQ, FILE_SEQ, FILE_NM, FILE_DIR</param>
        /// <returns></returns>
        public bool saveFileInfo(string[] arr)
        {
            // validation
            if (arr.Length != 4) { return false; }
            if (arr[0].Length == 0) { return false; }
            if (arr[1].Length == 0) { return false; }
            if (arr[2].Length == 0) { return false; }
            if (arr[3].Length == 0) { return false; }

            DataTable dt_list1 = loadFileList(arr[0]);
            int fileCount1 = dt_list1.Rows.Count;

            string sql = $"INSERT OR REPLACE INTO FILE (DATA_SEQ, FILE_SEQ, FILE_NM, FILE_DIR, SORT_NO, DEL_YN, FRST_REG_DT, FRST_REG_USR, LAST_UPDT_DT, LAST_UPDT_USR) VALUES ("
                       + $" '{arr[0]}', "
                       + $" '{arr[1]}', "
                       + $" '{SQLQueryOption.Equal(arr[2])}', "
                       + $" '{SQLQueryOption.Equal(arr[3])}', "
                       + $" '{arr[1]}', " // SORT_NO
                       + $" 'N', "
                       + $" IFNULL((SELECT FRST_REG_DT FROM FILE WHERE DATA_SEQ='{arr[0]}' AND FILE_SEQ='{arr[1]}'), datetime('now','localtime')),"
                       + $" '{GlobalVariable.programUser}', NULL, '" + GlobalVariable.programUser + "') ";
            sql = sql.Substring(0, sql.Length - 1);
            instance.SaveQuery(sql);

            // 파일 추가시 기존 분석 데이터 삭제표시
            DataTable dt_list2 = loadFileList(arr[0]);
            int fileCount2 = dt_list2.Rows.Count;
            if (fileCount1.Equals(fileCount2) == false)
            {
                sql = $" UPDATE DATA_ANALYZE SET DEL_YN='Y',"
                    + $"  LAST_UPDT_DT=datetime('now','localtime'), LAST_UPDT_USR='{GlobalVariable.programUser}'"
                    + $" WHERE DATA_SEQ='{arr[0]}'";
                instance.SaveQuery(sql);
            }

            return true;
        }

        /// <summary>
        /// Save Category
        /// </summary>
        /// <param name="arr">LEN(4): PROJ_SEQ, CATE_SEQ, CATE_NM, CATE_RMK</param>
        /// <returns></returns>
        public bool saveCategoryInfo(string[] arr)
        {
            // validation
            if (arr.Length != 4) { return false; }
            if (arr[0].Length == 0) { return false; }
            if (arr[1].Length == 0) { return false; }
            if (arr[2].Length == 0) { return false; }
            if (arr[3].Length == 0) { }

            string sql = $" INSERT OR REPLACE INTO DATA_CATEGORY (PROJ_SEQ, CATE_SEQ, CATE_NM, CATE_OBJ, CATE_RMK, DEL_YN, FRST_REG_DT, FRST_REG_USR, LAST_UPDT_DT, LAST_UPDT_USR) VALUES ("
                       + $" '{arr[0]}',"
                       + $" '{arr[1]}',"
                       + $" '{SQLQueryOption.Equal(arr[2])}',"
                       + $" '',"
                       + $" '{SQLQueryOption.Equal(arr[3])}',"
                       + $" 'N',"
                       + $" (SELECT FRST_REG_DT FROM DATA_CATEGORY WHERE PROJ_SEQ='{arr[0]}' AND CATE_SEQ='{arr[1]}'),'{GlobalVariable.programUser}',"
                       + $" NULL, '{GlobalVariable.programUser}')";
            instance.SaveQuery(sql);
            return true;
        }

        public void deleteData(string d_seq)
        {
            //string sql = "DELETE FROM DATA WHERE DATA_SEQ = '" + d_seq + "'; "
            //           + "DELETE FROM FILE WHERE DATA_SEQ = '" + d_seq + "'; "
            //           + "DELETE FROM PARTICLE WHERE DATA_SEQ = '" + d_seq + "'; "
            //           + "DELETE FROM PARTICLE_RESULT WHERE DATA_SEQ = '" + d_seq + "'; ";
            string sql = $"UPDATE DATA SET DEL_YN='Y', LAST_UPDT_DT=datetime('now','localtime'), LAST_UPDT_USR='{GlobalVariable.programUser}' WHERE DATA_SEQ = '{d_seq}';"
                       + $"UPDATE FILE SET DEL_YN='Y', LAST_UPDT_DT=datetime('now','localtime'), LAST_UPDT_USR='{GlobalVariable.programUser}' WHERE DATA_SEQ = '{d_seq}';"
                       + $"DELETE FROM PARTICLE WHERE DATA_SEQ = '{d_seq}'; "
                       + $"DELETE FROM PARTICLE_RESULT WHERE DATA_SEQ = '{d_seq}';";
            instance.SaveQuery(sql);
        }

        public void deleteFile(string d_seq, string f_seq)
        {
            //string sql = "DELETE FROM FILE WHERE DATA_SEQ = '" + d_seq + "' AND FILE_SEQ = '" + f_seq + "'; "
            //           + "DELETE FROM PARTICLE WHERE DATA_SEQ = '" + d_seq + "' AND FILE_SEQ = '" + f_seq + "'; "
            //           + "DELETE FROM PARTICLE_RESULT WHERE DATA_SEQ = '" + d_seq + "' AND FILE_SEQ = '" + f_seq + "'; ";
            string sql = $"UPDATE FILE SET DEL_YN='Y', LAST_UPDT_DT=datetime('now','localtime'), LAST_UPDT_USR='{GlobalVariable.programUser}' WHERE DATA_SEQ = '{d_seq}' AND FILE_SEQ = '{f_seq}';"
                       + $"DELETE FROM PARTICLE WHERE DATA_SEQ = '{d_seq}' AND FILE_SEQ = '{f_seq}'; "
                       + $"DELETE FROM PARTICLE_RESULT WHERE DATA_SEQ = '{d_seq}' AND FILE_SEQ = '{f_seq}';";
            instance.SaveQuery(sql);
        }

        public void deleteCategory(string p_seq, string c_seq)
        {
            string sql = $"UPDATE DATA_CATEGORY SET DEL_YN='Y', LAST_UPDT_DT=datetime('now','localtime'), LAST_UPDT_USR='{GlobalVariable.programUser}' WHERE PROJ_SEQ='{p_seq}' AND CATE_SEQ='{c_seq}';";
            instance.SaveQuery(sql);
        }

        public void updateFileSort(string d_seq, string f_seq, int sortNo)
        {
            string sql = $"UPDATE FILE SET SORT_NO='{sortNo}' WHERE DATA_SEQ='{d_seq}' AND FILE_SEQ='{f_seq}';";
            instance.SaveQuery(sql);
        }

        #endregion

    }
}
