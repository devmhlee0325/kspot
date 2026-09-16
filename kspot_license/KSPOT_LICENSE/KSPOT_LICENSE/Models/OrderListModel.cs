using KSPOT_LICENSE.Helpers.Database;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSPOT_LICENSE.Models
{
    static class OrderListModel
    {
        public static DataTable loadOrderList(string clientNm, string licenseType)
        {
            var instance = PostgreSQLSingleton.Instance;
            string sql = " select lc.client_uid, lc.client_nm, cu.cust_nm "
                       + " from lc_order lo  "
                       + " left outer join lc_customer cu on cu.cust_uid = lo.cust_uid and cu.client_uid = lo.client_uid "
                       + " left outer join lc_client lc  on cu.client_uid = lc.client_uid "
                       + " where 1=1 and lo.del_yn  = 'N' and lc.client_uid notnull ";

            if (clientNm != null && clientNm != "")
                sql += $" and lc.client_nm like '%{clientNm}%'";

            sql += " group by lc.client_uid, lc.client_nm, cu.cust_nm "
                + " order by lc.client_uid desc ";
            DataTable dt = (DataTable)instance.LoadQueryTable(sql);
            return dt;
        }
        //public static DataTable loadOrderList(string clientNm, string licenseType)
        //{
        //    var instance = PostgreSQLSingleton.Instance;
        //    string sql = " SELECT LO.ORDER_NUM, LC.CLIENT_NM, CU.CUST_NM, "
        //               + " COUNT(DISTINCT LP.PROD_NUM) AS ORDER_CNT, LO.ORDER_DT  "
        //               + " FROM LC_ORDER LO "
        //               + " JOIN LC_CLIENT LC ON LO.CLIENT_UID = LC.CLIENT_UID  "
        //               + " LEFT JOIN LC_CUSTOMER CU ON CU.CUST_UID = LO.CUST_UID AND CU.CLIENT_UID = LO.CLIENT_UID "
        //               + " LEFT JOIN LC_PRODUCT LP ON LO.ORDER_NUM = LP.ORDER_NUM "
        //               + " LEFT JOIN LICENSE L ON LP.PROD_NUM = L.PROD_NUM "
        //               + " WHERE 1=1 AND LO.DEL_YN = 'N' ";
        //    if (clientNm != null && clientNm != "")
        //        sql += $" AND LC.CLIENT_NM LIKE '%{clientNm}%'";
        //    //if (licenseType != null && licenseType != "")
        //    //    sql += $" AND CM.CD_DESC_KO LIKE '%{licenseType}%'";
        //    sql += " GROUP BY LO.ORDER_NUM, LC.CLIENT_NM, CU.CUST_NM "
        //        + " ORDER BY LO.ORDER_NUM DESC ";
        //    DataTable dt = (DataTable)instance.LoadQueryTable(sql);
        //    return dt;
        //}
        public static DataTable loadOrderInfo(string clientUid)
        {
            var instance = PostgreSQLSingleton.Instance;
            string sql = " select lo.order_num from lc_order lo "
                       + " where lo.del_yn  = 'N' ";

            if (clientUid != "")
                sql += $" and lo.client_uid = '{clientUid}' ";
            sql += " order by lo.order_num ";

            DataTable dt = (DataTable)instance.LoadQueryTable(sql);
            return dt;
        }


        public static DataTable loadProductInfo(string orderNum)
        {
            var instance = PostgreSQLSingleton.Instance;
            string sql = " select lp.prod_num, cm.cd_desc_ko, lp.prod_ver_major, lp.prod_ver_minor "
                       + " from lc_product lp "
                       + " join code_master cm on cm.cd = lp.prod_type_cm and cm.module = 'PROD_TYPE' where lp.del_yn = 'N' ";

            if (orderNum != "")
                sql += $" and lp.order_num = '{orderNum}' ";
            sql += " order by lp.prod_num ";
            
            DataTable dt = (DataTable)instance.LoadQueryTable(sql);
            return dt;
        }

        public static DataTable loadLicenseInfo(string prodNum)
        {
            var instance = PostgreSQLSingleton.Instance;
            string sql = " select lp.prod_num, lp.client_uid, lp.prod_type_cm, l.active_dt, l.expire_dt, lp.prod_ver_major, lp.prod_ver_minor, l.lic_key, lp.remark "
                       + " from lc_product lp "
                       + " join license l on l.prod_num = lp.prod_num where l.del_yn = 'N' "
                       + $" and lp.prod_num = '{prodNum}' ";
            DataTable dt = (DataTable)instance.LoadQueryTable(sql);
            return dt;
        }
    }
}
