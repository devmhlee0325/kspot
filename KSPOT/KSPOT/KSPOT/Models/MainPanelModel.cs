using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

using KSPOT.Helpers.Database;

namespace KSPOT.Models
{
    class MainPanelModel
    {
        private SQLiteSingleton instance;

        public MainPanelModel()
        {
            Setup();
        }

        public void Setup()
        {
            instance = SQLiteSingleton.Instance;
        }

        #region Load Query
        public DataTable loadThemeInfo(int projSeq)
        {
            string sql = $" SELECT PROJ_SEQ, PROJ_NM, PROJ_OBJ, PROJ_RMK FROM PROJECT"
                       + $" WHERE PROJ_SEQ = '{projSeq}' AND DEL_YN = 'N'";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public DataTable loadDataInfo(string dataSeq)
        {
            string sql = $" SELECT P.PROJ_NM, D.DATA_NM, D.DATA_OBJ, D.DATA_RMK FROM DATA D"
                       + $" LEFT OUTER JOIN PROJECT P ON D.PROJ_SEQ = P.PROJ_SEQ"
                       + $" WHERE D.DATA_SEQ = '{dataSeq}' AND D.DEL_YN = 'N'";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public DataTable loadAnalysisInfo(string dataSeq, string anlySeq, AnalyzeType type)
        {
            string sql = $" SELECT P.PROJ_NM, D.DATA_NM, D.DATA_OBJ, D.DATA_RMK,"
                       + $"  (SELECT CD_DESC_REP FROM CODE_MASTER WHERE MODULE = 'ANLY_CLS' AND CD = DA.ANLY_CLS_CM) AS ANLY_NM, DA.THRESHOLD "
                       + $" FROM DATA D"
                       + $" LEFT OUTER JOIN PROJECT P ON D.PROJ_SEQ = P.PROJ_SEQ"
                       + $" LEFT OUTER JOIN DATA_ANALYZE DA ON D.DATA_SEQ = DA.DATA_SEQ"
                       + $" WHERE D.DATA_SEQ = '{dataSeq}' AND DA.ANLY_SEQ = '{anlySeq}' AND DA.ANLY_CLS_CM = '{type.ToDescription()}'";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            return dt;
        }
        #endregion
    }
}
