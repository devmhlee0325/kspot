using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using KSPOT.Helpers.Database;
using System;
using System.Data;

namespace KSPOT.Models
{
    class ThemeListModel
    {
        private SQLiteSingleton instance;

        public ThemeListModel()
        {
            instance = SQLiteSingleton.Instance;
        }

        #region Load Query
        public DataTable loadThemeList(string subQuery)
        {
            string sql = $" SELECT MP.PROJ_SEQ, MP.PROJ_NM, MP.PROJ_OBJ, MP.PROJ_RMK,"
                       + $"  STRFTIME('{SQLiteCultureDate.US.ToDescription()}', MP.FRST_REG_DT) AS FRST_REG_DT," // DATE(MP.FRST_REG_DT)
                       + $"  STRFTIME('{SQLiteCultureDate.US.ToDescription()}', MP.LAST_LOAD_DT) AS LAST_LOAD_DT" // MP.LAST_LOAD_DT
                       + $" FROM PROJECT MP "
                       + $" LEFT OUTER JOIN DATA D ON MP.PROJ_SEQ = D.PROJ_SEQ "
                       + $" WHERE MP.DEL_YN = 'N'"
                       + $" {subQuery} "
                       + $" GROUP BY MP.PROJ_SEQ"
                       + $" ORDER BY MP.FRST_REG_DT DESC ";
            //+ " UNION"
            //+ " SELECT 0 AS PROJ_SEQ, 'All project' AS PROJ_NM, NULL AS PROJ_OBJ, NULL AS PROJ_RMK, NULL AS FRST_REG_DT, NULL AS LAST_UPDT_DT,"
            //+ "  (SELECT COUNT(ANLY_CNT) || '/' || COUNT(ALL_CNT) FROM ("
            //+ "    SELECT PR.DATA_SEQ AS ANLY_CNT, D.DATA_SEQ AS ALL_CNT FROM PROJECT P"
            //+ "    LEFT OUTER JOIN DATA D ON D.PROJ_SEQ = P.PROJ_SEQ"
            //+ "    LEFT OUTER JOIN ("
            //+ "     SELECT PR2.DATA_SEQ FROM DATA_ANALYZE DA"
            //+ "     INNER JOIN PARTICLE_RESULT PR2 ON DA.DATA_SEQ=PR2.DATA_SEQ AND DA.ANLY_CLS_CM=PR2.ANLY_CLS_CM AND DA.ANLY_SEQ=PR2.ANLY_SEQ"
            //+ "     WHERE DA.DEL_YN='N'"
            //+ "     GROUP BY PR2.DATA_SEQ) PR ON D.DATA_SEQ = PR.DATA_SEQ"
            //+ "    WHERE P.DEL_YN='N' AND D.DEL_YN='N'"
            //+ "   )"
            //+ "  ) , datetime('now','localtime') AS LAST_LOAD_DT "
            //+ " ORDER BY LAST_LOAD_DT DESC, PROJ_SEQ";
            var dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public bool isAnalysisData(int themeSeq)
        {
            //string sql_condition = themeSeq == 0 ? "" : $"AND PROJ_SEQ = '{themeSeq}'";
            string sql_condition = $"AND PROJ_SEQ = '{themeSeq}'";
            string sql = $" SELECT COUNT(PR.PTC_SEQ) FROM DATA D"
                       + $" LEFT OUTER JOIN PARTICLE_RESULT PR ON D.DATA_SEQ=PR.DATA_SEQ"
                       + $" WHERE 1=1 {sql_condition}";
            DataTable dt = (DataTable)instance.LoadQuery(sql);
            if (dt.Rows[0][0] == null) { return false; } // 예외처리
            Int32.TryParse(dt.Rows[0][0].ToString(), out int count);
            if (count > 0)
                return true;
            return false;
        }

        public DataTable loadAnalysisMethod(int themeSeq)
        {
            string sql_condition = themeSeq == 0 ? "" : $"AND PROJ_SEQ = '{themeSeq}'";
            string sql = $" SELECT CM.CD, CM.CD_DESC_EN FROM PARTICLE_RESULT PR"
                       + $" INNER JOIN CODE_MASTER CM ON CM.MODULE = 'ANLY_CLS' AND CM.CD = UPPER(PR.ANLY_CLS_CM)"
                       + $" WHERE PR.DATA_SEQ IN (SELECT DATA_SEQ FROM DATA WHERE 1=1 AND DEL_YN = 'N' {sql_condition})"
                       + $" GROUP BY PR.ANLY_CLS_CM ORDER BY CM.SORT_NO ASC";
            DataTable dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public DataTable loadStatsticsCount(int themeSeq)
        {
            string sql_condition = themeSeq == 0 ? "" : $"AND D.PROJ_SEQ = '{themeSeq}'";
            string sql_condition2 = new Models.AnalysisResultDetectedModel().loadParticleMergeCondition(themeSeq);
            string sql = $"SELECT SUM(S_CNT) AS SAMP_CNT, SUM(F_CNT) AS FILE_CNT, SUM(PTC_CNT) AS PTC_CNT FROM("
                       + $" SELECT D.DATA_SEQ,"
                       + $"  (SELECT COUNT(*) FROM DATA WHERE DATA_SEQ=D.DATA_SEQ) AS S_CNT,"
                       + $"  (SELECT COUNT(*) FROM FILE WHERE DATA_SEQ=D.DATA_SEQ) AS F_CNT,"
                       + $"  (SELECT COUNT(*) FROM PARTICLE_RESULT WHERE DATA_SEQ=D.DATA_SEQ {sql_condition2}) AS PTC_CNT"
                       + $" FROM DATA D WHERE D.DEL_YN='N' {sql_condition}"
                       + $")";
            DataTable dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public DataTable loadStatsticsMostMaterial(int themeSeq)
        {
            string sql_condition = themeSeq == 0 ? "" : $"AND D.PROJ_SEQ = '{themeSeq}'";
            string sql = $" SELECT PR.CLS_NM FROM PARTICLE_RESULT PR"
                       + $" LEFT OUTER JOIN DATA D ON D.DATA_SEQ=PR.DATA_SEQ"
                       + $" WHERE PR.ANLY_CLS_CM IN (SELECT CD FROM CODE_MASTER WHERE MODULE='ANLY_CLS' AND DEL_YN='N') AND D.DEL_YN='N' {sql_condition}"
                       + $" GROUP BY CLS_NM HAVING COUNT(CLS_NM) = ("
                       + $"  SELECT MAX(CNT) FROM ("
                       + $"   SELECT PR.CLS_NM, COUNT(PR.CLS_NM) AS CNT FROM PARTICLE_RESULT PR"
                       + $"   LEFT OUTER JOIN DATA D ON D.DATA_SEQ=PR.DATA_SEQ"
                       + $"   WHERE PR.ANLY_CLS_CM IN (SELECT CD FROM CODE_MASTER WHERE MODULE='ANLY_CLS' AND DEL_YN='N') AND D.DEL_YN='N' {sql_condition}"
                       + $"   GROUP BY PR.CLS_NM"
                       + $"  ) AS CNT"
                       + $" )";
            DataTable dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public DataTable loadMaterialChart(int themeSeq)
        {
            // 입자재질 별 count
            string sql_condition = themeSeq == 0 ? "" : $"AND PROJ_SEQ = '{themeSeq}'";
            string sql = $" SELECT PR.CLS_NM, COUNT(*) AS COUNT FROM PARTICLE_RESULT PR"
                       + $" LEFT OUTER JOIN CODE_MASTER CM ON CM.MODULE = 'MTRL_CLS' AND CM.CD = UPPER(PR.CLS_NM)"
                       + $" WHERE PR.DATA_SEQ IN (SELECT DATA_SEQ FROM DATA WHERE 1=1 AND DEL_YN = 'N' {sql_condition})"
                       + $"  AND CM.ATTR2 LIKE '%{GlobalVariable.licenseType.ToDescription()}%'"
                       + $" GROUP BY PR.CLS_NM "
                       + $" ORDER BY COUNT(*) DESC";
            DataTable dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }
        public DataTable loadParticleLengthChart(int themeSeq)
        {
            // 입자크기 별 count
            string sql_condition = themeSeq == 0 ? "" : $"AND PROJ_SEQ = '{themeSeq}'";
            string sql = $" SELECT CLS_NM, CAST(LENGTH AS INTEGER) AS LENGTH, COUNT(*) AS COUNT FROM PARTICLE_RESULT PR"
                       + $" LEFT OUTER JOIN CODE_MASTER CM ON CM.MODULE = 'MTRL_CLS' AND CM.CD = UPPER(PR.CLS_NM)"
                       + $" WHERE PR.DATA_SEQ IN (SELECT DATA_SEQ FROM DATA WHERE 1=1 AND DEL_YN = 'N' {sql_condition})"
                       + $"  AND CM.ATTR2 LIKE '%{GlobalVariable.licenseType.ToDescription()}%'"
                       + $" GROUP BY PR.CLS_NM, PR.LENGTH ORDER BY CM.SORT_NO ASC, PR.LENGTH ASC";
            DataTable dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }
        public DataTable loadSampleCountAsDateChart(int themeSeq)
        {
            // 시간 별 분석 검출 입자 수
            string sql_condition = themeSeq == 0 ? "" : $"AND D.PROJ_SEQ = '{themeSeq}'";
            string sql = $"SELECT ANLY_DATE, COUNT(DATA_SEQ) AS CNT FROM ("
                       + $" SELECT D.DATA_SEQ, STRFTIME('{SQLiteCultureDate.US.ToDescription()}', D.FRST_REG_DT) AS ANLY_DATE"
                       + $" FROM DATA D"
                       + $" WHERE D.DEL_YN='N' {sql_condition}"
                       + $"  AND DATETIME(D.FRST_REG_DT) >= datetime('now','-7 days')" // 7day
                       + $") GROUP BY ANLY_DATE";
            DataTable dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }
        public DataTable loadSampleCountAsProjectChart()
        {
            string sql = $" SELECT P.PROJ_NM,"
                       + $"  (SELECT COUNT(*) FROM DATA D WHERE D.PROJ_SEQ=P.PROJ_SEQ AND D.DEL_YN='N') AS CNT"
                       + $" FROM PROJECT P WHERE P.DEL_YN='N'";
            DataTable dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }
        public DataTable loadSampleCountAsMonthChart(int themeSeq)
        {
            string sql = $" SELECT REG_DATE, COUNT(DATA_SEQ) AS CNT FROM ("
                       + $"  SELECT D.DATA_SEQ,"
                       + $"   STRFTIME('%Y.%m', D.FRST_REG_DT) AS REG_DATE"
                       //+ $"   (STRFTIME('%Y ', D.FRST_REG_DT) || SUBSTR('JanFebMarAprMayJunJulAugSepOctNovDec', 1 + 3*STRFTIME('%m', date('now')), -3)) AS REG_DATE"
                       + $"  FROM DATA D WHERE D.PROJ_SEQ='{themeSeq}' AND D.DEL_YN='N'"
                       + $" ) GROUP BY REG_DATE";
            DataTable dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }
        //public DataTable loadStatsticsParticleAverage(int themeSeq)
        //{
        //    string sql_condition = themeSeq == 0 ? "" : $"AND D.PROJ_SEQ = '{themeSeq}'";
        //    string sql = $"SELECT ROUND(AVG(CNT), 0) AS CNT FROM("
        //               + $" SELECT COUNT(*) AS CNT FROM PARTICLE_RESULT PR"
        //               + $" LEFT OUTER JOIN DATA D ON D.DATA_SEQ=PR.DATA_SEQ"
        //               + $" WHERE PR.ANLY_CLS_CM IN (SELECT CD FROM CODE_MASTER WHERE MODULE='ANLY_CLS' AND DEL_YN='N') AND D.DEL_YN='N' {sql_condition}"
        //               + $" GROUP BY PR.DATA_SEQ, PR.ANLY_CLS_CM, PR.ANLY_SEQ"
        //               + $")";
        //    DataTable dt = (DataTable)instance.LoadQuery(sql);
        //    return dt;
        //}
        //public DataTable loadStatsticsSizeAverage(int themeSeq)
        //{
        //    string sql_condition = themeSeq == 0 ? "" : $"AND D.PROJ_SEQ = '{themeSeq}'";
        //    string sql = $" SELECT ROUND(AVG(PR.AREA), 0) AS AREA, ROUND(AVG(PR.LENGTH), 0) AS LENGTH FROM PARTICLE_RESULT PR"
        //               + $" LEFT OUTER JOIN DATA D ON D.DATA_SEQ=PR.DATA_SEQ"
        //               + $" WHERE PR.ANLY_CLS_CM IN (SELECT CD FROM CODE_MASTER WHERE MODULE='ANLY_CLS' AND DEL_YN='N') AND D.DEL_YN='N' {sql_condition}";
        //    DataTable dt = (DataTable)instance.LoadQuery(sql);
        //    return dt;
        //}
        //public DataTable loadStatsticsMostShape(int themeSeq)
        //{
        //    string sql_condition = themeSeq == 0 ? "" : $"AND D.PROJ_SEQ = '{themeSeq}'";
        //    string sql = $" SELECT CD_DESC_EN AS SHP_NM FROM CODE_MASTER"
        //               + $" WHERE MODULE='SHP_TYP' AND DEL_YN='N' AND CD IN ("
        //               + $"  SELECT IFNULL(PR.SHP_TYP_CM, 'UNK') FROM PARTICLE_RESULT PR"
        //               + $"  LEFT OUTER JOIN DATA D ON D.DATA_SEQ=PR.DATA_SEQ"
        //               + $"  WHERE PR.ANLY_CLS_CM IN (SELECT CD FROM CODE_MASTER WHERE MODULE='ANLY_CLS' AND DEL_YN='N') AND D.DEL_YN='N' {sql_condition}"
        //               + $"  GROUP BY PR.SHP_TYP_CM HAVING COUNT(PR.SHP_TYP_CM) = ("
        //               + $"   SELECT MAX(CNT) FROM ("
        //               + $"    SELECT PR.SHP_TYP_CM, COUNT(PR.SHP_TYP_CM) AS CNT FROM PARTICLE_RESULT PR"
        //               + $"    LEFT OUTER JOIN DATA D ON D.DATA_SEQ=PR.DATA_SEQ "
        //               + $"    WHERE PR.ANLY_CLS_CM IN (SELECT CD FROM CODE_MASTER WHERE MODULE='ANLY_CLS' AND DEL_YN='N') AND D.DEL_YN='N' {sql_condition}"
        //               + $"    GROUP BY PR.SHP_TYP_CM"
        //               + $"   ) AS CNT"
        //               + $"  )"
        //               + $" )";
        //    DataTable dt = (DataTable)instance.LoadQuery(sql);
        //    return dt;
        //}
        //public DataTable loadParticleDatetimeChart(int themeSeq)
        //{
        //    // 시간 별 분석 검출 입자 수
        //    string sql_condition = themeSeq == 0 ? "" : $"AND D.PROJ_SEQ = '{themeSeq}'";
        //    string sql = $"SELECT ANLY_DATE, SUM(CNT) AS CNT FROM ("
        //               + $" SELECT DA.DATA_SEQ, DA.ANLY_SEQ, DA.ANLY_CLS_CM, STRFTIME('%Y.%m.%d', DA.LAST_UPDT_DT) AS ANLY_DATE,"
        //               + $"  (SELECT COUNT(*) FROM PARTICLE_RESULT WHERE DATA_SEQ=DA.DATA_SEQ AND ANLY_SEQ=DA.ANLY_SEQ AND ANLY_CLS_CM=DA.ANLY_CLS_CM) AS CNT"
        //               + $" FROM DATA_ANALYZE DA"
        //               + $" LEFT OUTER JOIN DATA D ON DA.DATA_SEQ=D.DATA_SEQ"
        //               + $" WHERE DA.ANLY_CLS_CM IN (SELECT CD FROM CODE_MASTER WHERE MODULE='ANLY_CLS' AND DEL_YN='N') AND D.DEL_YN='N' {sql_condition}"
        //               + $"  AND DATETIME(DA.LAST_UPDT_DT) >= DATETIME('now','-7 days')" // 7day
        //               + $") GROUP BY ANLY_DATE";
        //    DataTable dt = (DataTable)instance.LoadQuery(sql);
        //    return dt;
        //}
        //public DataTable loadCategoryChart(int themeSeq)
        //{
        //    // 카테고리 별 분석 횟수
        //    string sql_condition = themeSeq == 0 ? "" : $"AND D.PROJ_SEQ = '{themeSeq}'";
        //    string sql = $" SELECT "
        //               + $"  IFNULL(DC.CATE_NM, (SELECT CD_DESC_EN FROM CODE_MASTER WHERE MODULE='ITEM_CLS' AND CD='Z' AND DEL_YN='N')) AS CATE_NM,"
        //               + $"  COUNT(*) AS CNT"
        //               + $" FROM PROJECT P"
        //               + $" LEFT OUTER JOIN DATA D ON P.PROJ_SEQ=D.PROJ_SEQ"
        //               + $" LEFT OUTER JOIN DATA_ANALYZE DA ON D.DATA_SEQ=DA.DATA_SEQ"
        //               + $" LEFT OUTER JOIN DATA_CATEGORY DC ON P.PROJ_SEQ=DC.PROJ_SEQ AND D.CATE_SEQ=DC.CATE_SEQ"
        //               + $" WHERE DA.ANLY_CLS_CM IN (SELECT CD FROM CODE_MASTER WHERE MODULE='ANLY_CLS' AND DEL_YN='N') AND D.DEL_YN='N' {sql_condition}"
        //               + $" GROUP BY DC.CATE_NM"
        //               + $" ORDER BY COUNT(*) DESC";
        //    DataTable dt = (DataTable)instance.LoadQuery(sql);
        //    return dt;
        //}
        //public DataTable loadShapeChart(int themeSeq)
        //{
        //    // 입자 모양 별 입자 개수
        //    string sql_condition = themeSeq == 0 ? "" : $"AND D.PROJ_SEQ = '{themeSeq}'";
        //    string sql = $" SELECT "
        //               + $"  (SELECT CD_DESC_EN FROM CODE_MASTER WHERE MODULE='SHP_TYP' AND DEL_YN='N' AND CD=IFNULL(PR.SHP_TYP_CM, 'UNK')) AS SHP_NM,"
        //               + $"  COUNT(*) AS CNT"
        //               + $" FROM PARTICLE_RESULT PR"
        //               + $" LEFT OUTER JOIN DATA D ON D.DATA_SEQ=PR.DATA_SEQ"
        //               + $" LEFT OUTER JOIN PROJECT P ON P.PROJ_SEQ=D.PROJ_SEQ"
        //               + $" WHERE PR.ANLY_CLS_CM IN (SELECT CD FROM CODE_MASTER WHERE MODULE='ANLY_CLS' AND DEL_YN='N') AND D.DEL_YN='N' {sql_condition}"
        //               + $" GROUP BY IFNULL(PR.SHP_TYP_CM, 'UNK')"
        //               + $" ORDER BY COUNT(*) DESC";
        //    DataTable dt = (DataTable)instance.LoadQuery(sql);
        //    return dt;
        //}
        #endregion
        #region Save Query
        public void ThemeDelete(int projSeq)
        {
            string sql = $"UPDATE FILE SET DEL_YN='Y', LAST_UPDT_DT=datetime('now','localtime'), LAST_UPDT_USR='{GlobalVariable.programUser}' WHERE DATA_SEQ IN (SELECT DATA_SEQ FROM DATA WHERE PROJ_SEQ='{projSeq}');"
                       + $"UPDATE DATA_ANALYZE SET DEL_YN='Y', LAST_UPDT_DT=datetime('now','localtime'), LAST_UPDT_USR='{GlobalVariable.programUser}' WHERE DATA_SEQ IN (SELECT DATA_SEQ FROM DATA WHERE PROJ_SEQ='{projSeq}');"
                       + $"UPDATE DATA SET DEL_YN='Y', LAST_UPDT_DT=datetime('now','localtime'), LAST_UPDT_USR='{GlobalVariable.programUser}' WHERE PROJ_SEQ='{projSeq}';"
                       + $"UPDATE PROJECT SET DEL_YN='Y', LAST_UPDT_DT=datetime('now','localtime'), LAST_UPDT_USR='{GlobalVariable.programUser}' WHERE PROJ_SEQ='{projSeq}';";
            instance.SaveQuery(sql);
        }

        public void ThemeInfoUpdate(int projSeq, EditFormHiddenEventArgs e)
        {
            TextEdit tbName = e.BindableControls["PROJ_NM"] as TextEdit;
            ComboBoxEdit cbObj = e.BindableControls["PROJ_OBJ"] as ComboBoxEdit;
            TextEdit tbRmk = e.BindableControls["PROJ_RMK"] as TextEdit;

            string projName = tbName?.Text;
            string projObj = cbObj?.SelectedItem?.ToString();
            string projRmk = tbRmk?.Text;

            string sql = $" UPDATE PROJECT" +
                         $" SET PROJ_NM = '{SQLQueryOption.Equal(projName)}', " +
                         $"    PROJ_OBJ = '{SQLQueryOption.Equal(projObj)}', " +
                         $"    PROJ_RMK = '{SQLQueryOption.Equal(projRmk)}', " +
                         $"    LAST_UPDT_DT=datetime('now','localtime'), LAST_UPDT_USR='{GlobalVariable.programUser}'" +
                         $" WHERE PROJ_SEQ = '{projSeq}'";
            instance.UpdateQuery(sql);
        }
        #endregion

    }
}
