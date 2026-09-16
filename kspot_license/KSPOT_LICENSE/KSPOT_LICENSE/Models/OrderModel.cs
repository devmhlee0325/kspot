using KSPOT_LICENSE.Helpers.Database;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSPOT_LICENSE.Models
{
    class OrderModel
    {
        PostgreSQLSingleton instance = PostgreSQLSingleton.Instance;

        public DataTable loadNewOrderNumber()
        {
            string sql = $" SELECT * FROM ORDERS";
            DataTable dt = (DataTable)instance.LoadQueryTable(sql);
            return dt;
        }

        public DataTable loadOrderInfo(string orderNum)
        {
            string sql = $" SELECT * FROM LC_ORDER WHERE DEL_YN = 'N' AND ORDER_NUM = '{orderNum}' ";
            DataTable dt = (DataTable)instance.LoadQueryTable(sql);
            return dt;
        }

        //public DataTable loadOrderClienList(string orderNum)
        //{
        //    string sql = " SELECT LC.CLIENT_UID, LC.CLIENT_NM, CM.CD_DESC_KO, "
        //               + " (LP.PROD_VER_MAJOR || ' ' || LP.PROD_VER_MINOR) AS PG_VERSION, LP.PROD_CNT "
        //               + " FROM LC_ORDER LO "
        //               + " JOIN LC_CLIENT LC ON LO.CLIENT_UID = LC.CLIENT_UID "
        //               + " JOIN LC_PRODUCT LP ON LO.ORDER_NUM = LP.ORDER_NUM "
        //               + " JOIN LICENSE L ON LP.PROD_NUM = L.PROD_NUM "
        //               + " JOIN CODE_MASTER CM ON CM.CD = LP.PROD_TYPE_CM AND CM.MODULE = 'PROD_TYPE' "
        //               + " WHERE LO.DEL_YN = 'N'";
        //    //if (orderNum != null && orderNum != "")
        //        sql += $" AND LO.ORDER_NUM = '{orderNum}' ";
        //    DataTable dt = (DataTable)instance.LoadQueryTable(sql);
        //    return dt;
        //}
        public DataTable loadOrderClienList(string orderNum)
        {
            string sql = " SELECT ORDER_NUM, CLIENT_UID, CUST_UID, ORDER_DT "
                       + " FROM LC_ORDER "
                       + " WHERE DEL_YN = 'N' ";

            if (orderNum != null && orderNum != "")
                sql += $" AND ORDER_NUM = '{orderNum}' ";
            DataTable dt = (DataTable)instance.LoadQueryTable(sql);
            return dt;
        }

        public DataTable loadOrderTypeList()
        {
            string sql = $" SELECT CD, CD_DESC_KO"
                       + $" FROM CODE_MASTER WHERE MODULE='ORDER_TYPE' AND DEL_YN='N'";
            DataTable dt = (DataTable)instance.LoadQueryTable(sql);
            return dt;
        }

        public string ExchangeLicenseType(string licenseType)
        {
            string sql = $" SELECT CD, CD_DESC_KO"
           + $" FROM CODE_MASTER WHERE MODULE='PROD_TYPE' AND DEL_YN='N' AND CD_DESC_KO = '{licenseType}'";
            DataTable dt = (DataTable)instance.LoadQueryTable(sql);            

            return dt.Rows[0]["CD"].ToString();
        }

        public int saveOrderInfo(StrOrder str)
        {
            var instance = PostgreSQLSingleton.Instance;
            string sql = $" INSERT INTO ORDERS ( ORDER_NUM, ORDER_DT, ORDER_TYPE, CLIENT_CM, DUE_DT, USER_ID, PROD_MAIN_VER, PROD_SUB_VER, LICENSE_CNT ) VALUES("
                       + $" '{str.orderNum}',"
                       + $" '{str.orderDate}',"
                       + $" '{str.orderType}',"
                       + $" '{str.clientCm}',"
                       + $" '{str.dueDate}',"
                       + $" '{str.userId}',"                       
                       + $" '{str.prodMainVer}',"
                       + $" '{str.prodSubVer}',"                       
                       + $" '{str.licenseCnt}')"
                       + " ON CONFLICT (ORDER_NUM) DO UPDATE SET "
                       + " ORDER_DT = EXCLUDED.ORDER_DT, "
                       + " ORDER_TYPE = EXCLUDED.ORDER_TYPE, "
                       + " CLIENT_CM = EXCLUDED.CLIENT_CM, "
                       + " DUE_DT = EXCLUDED.DUE_DT, "
                       + " USER_ID = EXCLUDED.USER_ID, "
                       + " PROD_MAIN_VER = EXCLUDED.PROD_MAIN_VER, "
                       + " PROD_SUB_VER = EXCLUDED.PROD_SUB_VER, "
                       + " LICENSE_CNT = EXCLUDED.LICENSE_CNT ";
            return instance.SaveQuery(sql);
        }
        public int saveOrderInfo(string valueStr)
        {
            var instance = PostgreSQLSingleton.Instance;
            string sql = $" INSERT INTO LC_ORDER ( ORDER_NUM, CLIENT_UID, CUST_UID, ORDER_TYPE_CM, ORDER_DT, DUE_DT, DEL_YN, FRST_REG_DT, FRST_REG_USR, LAST_UPDT_DT, LAST_UPDT_USR ) VALUES"
                       + $" {valueStr} "
                       + " ON CONFLICT (ORDER_NUM) DO UPDATE SET "
                       + " CLIENT_UID = EXCLUDED.CLIENT_UID, "
                       + " CUST_UID = EXCLUDED.CUST_UID, "
                       + " ORDER_TYPE_CM = EXCLUDED.ORDER_TYPE_CM, "
                       + " ORDER_DT = EXCLUDED.ORDER_DT, "
                       + " DUE_DT = EXCLUDED.DUE_DT, "
                       + " DEL_YN = EXCLUDED.DEL_YN, "
                       + " FRST_REG_DT = EXCLUDED.FRST_REG_DT, "
                       + " FRST_REG_USR = EXCLUDED.FRST_REG_USR, "
                       + " LAST_UPDT_DT = EXCLUDED.LAST_UPDT_DT, "
                       + " LAST_UPDT_USR = EXCLUDED.LAST_UPDT_USR ";
            return instance.SaveQuery(sql);
        }

        public struct StrOrder
        {
            public string orderNum { get; set; }
            public string orderDate { get; set; }
            public string orderType { get; set; }
            public string clientCm { get; set; }
            public string dueDate { get; set; }
            public string userId { get; set; }
            public string prodMainVer { get; set; }
            public string prodSubVer { get; set; }
            public string licenseCnt { get; set; }            
        }
    }
}
