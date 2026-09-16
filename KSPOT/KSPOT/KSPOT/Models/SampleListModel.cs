using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using KSPOT.Helpers.Database;

namespace KSPOT.Models
{
    class SampleListModel
    {
        private SQLiteSingleton instance;

        public SampleListModel()
        {
            instance = SQLiteSingleton.Instance;
        }

        #region Load Query
        internal DataTable loadTileInfo(int projSeq, int dataSeq)
        {
            // 분석결과 목록
            string sql_list = $" SELECT * FROM DATA D"
                            + $" LEFT OUTER JOIN DATA_ANALYZE DA ON D.DATA_SEQ = DA.DATA_SEQ"
                            + $" WHERE D.PROJ_SEQ='{projSeq}' AND D.DATA_SEQ = '{dataSeq}' AND DA.DEL_YN='N'"
                            + $"  AND DA.ANLY_CLS_CM IN (SELECT CD FROM CODE_MASTER WHERE MODULE='ANLY_CLS' AND DEL_YN='N')"
                            + $" ORDER BY DA.LAST_UPDT_DT DESC";
            var dt_list = (DataTable)instance.LoadQuery(sql_list);
            if (dt_list.Rows.Count == 0)
                return new DataTable();

            //string sql = $" SELECT 0 AS SORTNUM, '' AS ANLY_SEQ, '' AS ANLY_DATE, '' AS DATA_CNT,"
            //           + $"  'ALL' AS ANLY_TYPE, '' AS THRESHOLD"
            //           + $" UNION";
            string sql = "";
            for (int row = 0; row < dt_list.Rows.Count; row++)
            {
                string anlySeq = dt_list.Rows[row]["ANLY_SEQ"].ToString();
                string anly_cls_cm = dt_list.Rows[row]["ANLY_CLS_CM"].ToString();
                string sql_Condition = new Models.AnalysisResultDetectedModel().loadParticleMergeCondition(anly_cls_cm, dataSeq, null, anlySeq);
                sql += $" SELECT {row + 1} AS SORTNUM, "
                     + $"  DA{row}.ANLY_SEQ AS ANLY_SEQ, "
                     + $"  STRFTIME('{SQLiteCultureDateTime.US.ToDescription()}', DA{row}.LAST_UPDT_DT) AS ANLY_DATE,"
                     + $"  COUNT(P{row}.DATA_SEQ) AS DATA_CNT,"
                     + $"  (SELECT CM.CD_DESC_REP FROM CODE_MASTER CM WHERE CM.MODULE='ANLY_CLS' AND CM.CD='{anly_cls_cm}' AND DEL_YN='N') AS ANLY_TYPE,"
                     + $"  ' (' || COALESCE(DA{row}.THRESHOLD, 0) || ')' AS THRESHOLD"
                     + $" FROM DATA D{row} "
                     + $" INNER JOIN DATA_ANALYZE DA{row} ON D{row}.DATA_SEQ=DA{row}.DATA_SEQ AND DA{row}.ANLY_CLS_CM='{anly_cls_cm}'"
                     + $" LEFT OUTER JOIN PARTICLE_RESULT P{row} ON D{row}.DATA_SEQ=P{row}.DATA_SEQ AND DA{row}.ANLY_SEQ=P{row}.ANLY_SEQ AND P{row}.ANLY_CLS_CM='{anly_cls_cm}' {sql_Condition}"
                     + $" WHERE D{row}.PROJ_SEQ='{projSeq}' AND D{row}.DATA_SEQ='{dataSeq}' AND DA{row}.ANLY_SEQ='{anlySeq}' GROUP BY DA{row}.THRESHOLD"
                     + $" UNION";
            }

            sql = sql.Substring(0, sql.Length - "UNION".Length);
            var dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public DataTable loadDataList(int projSeq)
        {
            //string sql = $" SELECT 0 AS NO, D.DATA_SEQ, D.DATA_NM,"
            //           + $"  (SELECT CATE_NM FROM DATA_CATEGORY WHERE PROJ_SEQ=D.PROJ_SEQ AND CATE_SEQ=D.CATE_SEQ AND DEL_YN='N') AS CATE_NM,"
            //           + $"  STRFTIME('%Y-%m-%d', D.FRST_REG_DT) AS FRST_REG_DT,"
            //           + $"  STRFTIME('%Y-%m-%d', D.LAST_UPDT_DT) AS LAST_UPDT_DT,"
            //           + $"  STRFTIME('%Y-%m-%d', D.LAST_LOAD_DT) AS LAST_LOAD_DT,"
            //           + $"  (CASE WHEN (SELECT COUNT(*) FROM DATA_ANALYZE WHERE DATA_SEQ=D.DATA_SEQ AND DEL_YN='N') > 0 THEN '1' ELSE '0' END) AS IS_ANLY "
            //           + $" FROM DATA D"
            //           + $" WHERE D.PROJ_SEQ = '{projSeq}' AND D.DEL_YN = 'N' ORDER BY D.LAST_LOAD_DT DESC";
            string sql = $" SELECT 0 AS NO, D.DATA_SEQ, D.DATA_NM,"
                       + $"  (SELECT CATE_NM FROM DATA_CATEGORY WHERE PROJ_SEQ=D.PROJ_SEQ AND CATE_SEQ=D.CATE_SEQ AND DEL_YN='N') AS CATE_NM,"
                       + $"  STRFTIME('{SQLiteCultureDate.US.ToDescription()}', D.FRST_REG_DT) AS FRST_REG_DT,"
                       + $"  STRFTIME('{SQLiteCultureDate.US.ToDescription()}', D.LAST_UPDT_DT) AS LAST_UPDT_DT,"
                       + $"  STRFTIME('{SQLiteCultureDate.US.ToDescription()}', D.LAST_LOAD_DT) AS LAST_LOAD_DT,"
                       + $"  (CASE WHEN ("
                       + $"   SELECT COUNT(*) FROM DATA_ANALYZE DA"
                       + $"   INNER JOIN PARTICLE_RESULT PR ON DA.DATA_SEQ=PR.DATA_SEQ AND DA.ANLY_CLS_CM=PR.ANLY_CLS_CM AND DA.ANLY_SEQ=PR.ANLY_SEQ"
                       + $"   WHERE DA.DATA_SEQ=D.DATA_SEQ AND DA.DEL_YN='N') > 0 THEN '1' ELSE '0' END) AS IS_ANLY"
                       + $" FROM DATA D"
                       + $" WHERE D.PROJ_SEQ = '{projSeq}' AND D.DEL_YN = 'N' ORDER BY D.LAST_LOAD_DT DESC";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            return dt;
        }
        public int loadSampleListCount()
        {
            string sql = $" SELECT COUNT(*) FROM DATA D"
                       + $" INNER JOIN PROJECT P ON D.PROJ_SEQ=P.PROJ_SEQ"
                       + $" WHERE P.DEL_YN='N' AND D.DEL_YN='N'";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            if (dt.Rows[0][0] == null) { return 0; } // 예외처리
            Int32.TryParse(dt.Rows[0][0].ToString(), out int count);
            return count;
        }

        public DataTable loadDataInfo(int projSeq, string d_seq)
        {
            string sql = $"SELECT * FROM DATA WHERE PROJ_SEQ = '{projSeq}'"
                       + " AND DATA_SEQ = '" + d_seq + "' AND DEL_YN = 'N' ";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public DataTable loadFileList(string d_seq)
        {
            //string sql = $"SELECT * FROM FILE WHERE DATA_SEQ = '{d_seq}' AND DEL_YN = 'N'";
            string sql = $"SELECT * FROM FILE WHERE DATA_SEQ = '{d_seq}' AND DEL_YN = 'N'"
                       + $"ORDER BY DATA_SEQ, FILE_SEQ";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public DataTable loadFileInfo(string d_seq, string f_seq)
        {
            string sql = $" SELECT * FROM FILE WHERE 1=1"
                       + $" AND DATA_SEQ = '{d_seq}' AND FILE_SEQ = '{f_seq}' AND DEL_YN = 'N'";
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

        public DataTable loadBatchList(int projSeq, AnalyzeType analyzeType, string threshold)
        {
            //string sql = $" SELECT 0 AS NO, D.DATA_SEQ, D.DATA_NM, DA.THRESHOLD,"
            //           + $"  (CASE WHEN (SELECT COUNT(*) FROM DATA_ANALYZE WHERE DATA_SEQ=D.DATA_SEQ AND THRESHOLD=DA.THRESHOLD AND DEL_YN='N') > 0 THEN '1' ELSE '0' END) AS IS_ANLY,"
            //           + $"  DA.FRST_REG_DT, DA.LAST_UPDT_DT"
            //           + $" FROM DATA D"
            //           + $" LEFT OUTER JOIN DATA_ANALYZE DA ON D.DATA_SEQ=DA.DATA_SEQ AND DA.THRESHOLD='{threshold}' AND DA.ANLY_CLS_CM='{analyzeType.ToDescription()}' AND DA.DEL_YN='N'"
            //           + $" WHERE D.PROJ_SEQ = '{projSeq}' AND D.DEL_YN = 'N' ORDER BY D.DATA_SEQ";
            string sql = $" SELECT 0 AS NO, D.DATA_SEQ, D.DATA_NM, DA.ANLY_SEQ, DA.THRESHOLD,"
                       + $"  (CASE WHEN ("
                       + $"   SELECT COUNT(*) FROM DATA_ANALYZE DA2"
                       + $"   INNER JOIN PARTICLE_RESULT PR ON DA2.DATA_SEQ=PR.DATA_SEQ AND DA2.ANLY_CLS_CM=PR.ANLY_CLS_CM AND DA2.ANLY_SEQ=PR.ANLY_SEQ"
                       + $"   WHERE DA2.DATA_SEQ=D.DATA_SEQ AND DA2.ANLY_CLS_CM=DA.ANLY_CLS_CM AND DA2.ANLY_SEQ=DA.ANLY_SEQ AND DA2.THRESHOLD=DA.THRESHOLD AND DA2.DEL_YN='N') > 0 THEN '1' ELSE '0' END) AS IS_ANLY,"
                       //+ $"  DA.FRST_REG_DT, DA.LAST_UPDT_DT"
                       + $"  STRFTIME('{SQLiteCultureDate.US.ToDescription()}', DA.FRST_REG_DT) AS FRST_REG_DT,"
                       + $"  STRFTIME('{SQLiteCultureDate.US.ToDescription()}', DA.FRST_REG_DT) AS LAST_UPDT_DT"
                       + $" FROM DATA D"
                       + $" LEFT OUTER JOIN DATA_ANALYZE DA ON D.DATA_SEQ=DA.DATA_SEQ AND DA.THRESHOLD='{threshold}' AND DA.ANLY_CLS_CM='{analyzeType.ToDescription()}' AND DA.DEL_YN='N'"
                       + $" WHERE D.PROJ_SEQ = '{projSeq}' AND D.DEL_YN = 'N' ORDER BY D.DATA_SEQ";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            return dt;
        }

        #endregion
        #region Save Query
        /// <summary>
        /// Save Project
        /// </summary>
        /// <param name="arr">LEN(3): PROJ_SEQ, DATA_SEQ, DATA_NM</param>
        /// <returns></returns>
        public bool saveDataInfo(string[] arr)
        {
            // validation
            if (arr.Length != 3) { return false; }
            if (arr[0].Length == 0) { return false; }
            if (arr[1].Length == 0) { return false; }
            if (arr[2].Length == 0) { return false; }

            string sql = $" INSERT OR REPLACE INTO DATA (PROJ_SEQ, DATA_SEQ, DATA_NM, DEL_YN, FRST_REG_DT, FRST_REG_USR, LAST_UPDT_DT, LAST_UPDT_USR) VALUES ("
                       + $"  '{arr[0]}',"
                       + $"  '{arr[1]}',"
                       + $"  '{SQLQueryOption.Equal(arr[2])}',"
                       + $"  'N',"
                       + $"  (SELECT FRST_REG_DT FROM DATA WHERE DATA_SEQ = '{arr[0]}'),  '{GlobalVariable.programUser}',"
                       + $"  NULL, '{GlobalVariable.programUser}') ";
            sql = sql.Substring(0, sql.Length - 1);
            instance.SaveQuery(sql);
            return true;
        }

        public void deleteData(string d_seq)
        {
            string sql = $"UPDATE DATA SET DEL_YN='Y', LAST_UPDT_DT=datetime('now','localtime'), LAST_UPDT_USR='{GlobalVariable.programUser}' WHERE DATA_SEQ='{d_seq}';"
                       + $"UPDATE FILE SET DEL_YN='Y', LAST_UPDT_DT=datetime('now','localtime'), LAST_UPDT_USR='{GlobalVariable.programUser}' WHERE DATA_SEQ='{d_seq}';"
                       + $"DELETE FROM PARTICLE WHERE DATA_SEQ='{d_seq}'; "
                       + $"DELETE FROM PARTICLE_RESULT WHERE DATA_SEQ='{d_seq}';";
            instance.SaveQuery(sql);
        }

        public void deleteFile(string d_seq, string f_seq)
        {
            string sql = $" UPDATE FILE SET DEL_YN='Y', LAST_UPDT_DT=datetime('now','localtime'), LAST_UPDT_USR='{GlobalVariable.programUser}' WHERE DATA_SEQ='{d_seq}' AND FILE_SEQ='{f_seq}';"
                       + $" DELETE FROM PARTICLE WHERE DATA_SEQ='{d_seq}' AND FILE_SEQ='{f_seq}';"
                       + $" DELETE FROM PARTICLE_RESULT WHERE DATA_SEQ='{d_seq}' AND FILE_SEQ='{f_seq}';";
            instance.SaveQuery(sql);
        }

        public void updateProjectLoadDate(int projSeq)
        {
            string sql = $"UPDATE PROJECT SET LAST_LOAD_DT=datetime('now','localtime') WHERE PROJ_SEQ='{projSeq}'";

            // Assuming instance.UpdateQuery is a method that executes a SQL command
            // and it supports parameterized queries

            instance.UpdateQuery(sql);
        }

        public void updateDataLoadDate(int projSeq, string dataSeq)
        {
            string sql = $"UPDATE DATA SET LAST_LOAD_DT=datetime('now','localtime') WHERE PROJ_SEQ = '{projSeq}' AND DATA_SEQ = '{dataSeq}'";

            // Assuming instance.UpdateQuery is a method that executes a SQL command
            // and it supports parameterized queries

            instance.UpdateQuery(sql);
        }
        #endregion

    }
}
