using KSPOT.Helpers.Database;
using System.Data;

namespace KSPOT.Models
{
    class AllSampleHistogramModel
    {
        private SQLiteSingleton instance;

        public AllSampleHistogramModel()
        {
            Setup();
        }

        private void Setup()
        {
            instance = SQLiteSingleton.Instance;
        }

        public DataTable loadCategory(int projSeq)
        {
            //string sql = $" SELECT CATE_SEQ, CATE_NM FROM DATA_CATEGORY WHERE PROJ_SEQ = '{projSeq}' AND DEL_YN = 'N' " 
            //           + $" UNION SELECT 0, 'ALL' ORDER BY CATE_SEQ ";
            string sql = $" SELECT DC.CATE_SEQ, DC.CATE_NM FROM DATA_CATEGORY DC"
                       + $" INNER JOIN DATA D ON DC.PROJ_SEQ=D.PROJ_SEQ AND DC.CATE_SEQ=D.CATE_SEQ AND D.DEL_YN='N'"
                       + $" WHERE DC.PROJ_SEQ='{projSeq}' AND DC.DEL_YN = 'N'"
                       + $" UNION SELECT 0 AS CATE_SEQ, 'ALL' AS CATE_NM ORDER BY CATE_SEQ ";
            var dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public DataTable loadMaterial(int projSeq, string classSeq, string materialName = "")
        {
            string sql = $" SELECT DISTINCT UPPER(PR.CLS_NM) AS NAME,"
                       + $"  IFNULL((SELECT ATTR1 FROM CODE_MASTER CM WHERE CM.MODULE='MTRL_CLS' AND CM.CD=UPPER(PR.CLS_NM)),'#ffffff') AS ATTR1"
                       + $" FROM PARTICLE_RESULT PR "
                       + $" LEFT OUTER JOIN DATA D ON D.DATA_SEQ=PR.DATA_SEQ "
                       + "  LEFT OUTER JOIN DATA_CATEGORY DC ON D.PROJ_SEQ=DC.PROJ_SEQ AND D.CATE_SEQ=DC.CATE_SEQ "
                       + $" WHERE D.PROJ_SEQ='{projSeq}' AND D.DEL_YN='N'";
            if (!string.IsNullOrEmpty(classSeq))
                sql += " AND DC.CATE_SEQ IN (" + classSeq + ")";
            if (!string.IsNullOrEmpty(materialName))
                sql += "AND UPPER(CLS_NM)='" + materialName + "'";
            var dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }        

        public DataTable loadHistogramData(int projSeq, string classSeq, string materialName = "")
        {
            // particle condition query
            string sql_Condition = new Models.AnalysisResultDetectedModel().loadParticleMergeCondition(projSeq,"PR.");

            string sql = $" SELECT CAST(PR.LENGTH AS DOUBLE) AS 'SIZE', 1 As COUNT FROM PARTICLE_RESULT PR"
                       + $" LEFT OUTER JOIN DATA_ANALYZE DA ON DA.DATA_SEQ=PR.DATA_SEQ AND DA.ANLY_SEQ=PR.ANLY_SEQ AND DA.ANLY_CLS_CM=PR.ANLY_CLS_CM"
                       + $"  LEFT OUTER JOIN DATA D ON D.DATA_SEQ=PR.DATA_SEQ "
                       + $"  LEFT OUTER JOIN DATA_CATEGORY DC ON D.PROJ_SEQ=DC.PROJ_SEQ AND D.CATE_SEQ=DC.CATE_SEQ "
                       + $" WHERE D.PROJ_SEQ='{projSeq}' AND DA.DEL_YN='N'"
                       + $"  {sql_Condition}";
            if(!string.IsNullOrEmpty(classSeq))
                sql += " AND DC.CATE_SEQ IN (" + classSeq + ")";
            if (!string.IsNullOrEmpty(materialName))
                sql += "AND UPPER(PR.CLS_NM)='" + materialName + "'";
            sql += " ORDER BY PR.SIZE ASC ";
            var dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }
    }
}
