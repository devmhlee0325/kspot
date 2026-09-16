using KSPOT_LICENSE.Helpers.Database;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSPOT_LICENSE.Models
{
    class DashboardModel
    {
        //public DataTable loadCurUseUserData()
        //{
        //    var instance = PostgreSQLSingleton.Instance;
        //    string sql = "  SELECT C.CLIENT_NM, count(C.CLIENT_NM) "
        //               + "  FROM LICENSE LC "
        //               + " INNER JOIN LC_PRODUCT P ON LC.PROD_NUM=P.PROD_NUM  "
        //               + " INNER JOIN LC_CLIENT C ON P.CLIENT_UID=C.CLIENT_UID "
        //               + " WHERE LC.DEL_YN='N' GROUP BY C.CLIENT_NM ";
        //    DataTable dt = (DataTable)instance.LoadQueryTable(sql);
        //    return dt;
        //}
        public DataTable loadCurUseUserData()
        {
            var instance = PostgreSQLSingleton.Instance;
            string sql = "  SELECT CM.CD_DESC_KO AS ASSOC_NM, count(CM.CD_DESC_KO) "
                       + "  FROM LICENSE LC "
                       + " INNER JOIN LC_PRODUCT P ON LC.PROD_NUM=P.PROD_NUM  "
                       + " INNER JOIN LC_CLIENT C ON P.CLIENT_UID=C.CLIENT_UID "
                       + " INNER JOIN CODE_MASTER CM ON C.ASSOC_TYPE_CM = CM.CD AND CM.MODULE = 'ASSOC_TYPE' "
                       + " WHERE LC.DEL_YN='N' AND CURRENT_DATE BETWEEN LC.ACTIVE_DT AND LC.EXPIRE_DT " 
                       + " AND P.PROD_TYPE_CM != 'KS-NSP' AND P.PROD_TYPE_CM != 'KS-NST' AND P.PROD_TYPE_CM != 'KS-NSD' "
                       + " GROUP BY CM.CD_DESC_KO ";
            DataTable dt = (DataTable)instance.LoadQueryTable(sql);
            return dt;
        }

        public DataTable loadBarChartData()
        {
            // DB에서 정보 호출
            var instance = PostgreSQLSingleton.Instance;
            string sql = " SELECT"
                       + " (SELECT CD_DESC_REP FROM CODE_MASTER CM WHERE CM.MODULE='LIC_TYPE' AND CM.CD=LC.LIC_TYPE_CM) AS LIC_TYPE, "
                       + " (SELECT CD_DESC_SHT FROM CODE_MASTER CM WHERE CM.MODULE='PROD_TYPE' AND CM.CD=P.PROD_TYPE_CM) AS PROD_TYPE, "
                       + " count(*) "
                       + " FROM LICENSE LC"
                       + " INNER JOIN LC_PRODUCT P ON LC.PROD_NUM=P.PROD_NUM"
                       + " INNER JOIN LC_CLIENT C ON P.CLIENT_UID=C.CLIENT_UID "
                       + " WHERE LC.DEL_YN='N' AND CURRENT_DATE BETWEEN LC.ACTIVE_DT AND LC.EXPIRE_DT" 
                       + " AND P.PROD_TYPE_CM != 'KS-NSP' AND P.PROD_TYPE_CM != 'KS-NST' AND P.PROD_TYPE_CM != 'KS-NSD' "
                       + " GROUP BY LIC_TYPE, PROD_TYPE ORDER BY count DESC";

            DataTable dt = (DataTable)instance.LoadQueryTable(sql);
            return dt;
        }
    }
}
