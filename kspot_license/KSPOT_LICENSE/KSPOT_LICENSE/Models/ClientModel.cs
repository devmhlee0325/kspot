using KSPOT_LICENSE.Helpers.Database;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSPOT_LICENSE.Models
{
    static class ClientModel
    {
        //public static DataTable loadClientList()
        //{
        //    var instance = PostgreSQLSingleton.Instance;
        //    string sql = " SELECT CL.CLIENT_UID, CL.CLIENT_NM, CM.CD_DESC_KO, CU.CUST_NM " 
        //               + " FROM LC_CLIENT CL " 
        //               + " JOIN LC_CUSTOMER CU on CL.CLIENT_UID = CU.CLIENT_UID "
        //               + " JOIN CODE_MASTER CM ON CM.CD = CL.ASSOC_TYPE_CM AND CM.MODULE = 'ASSOC_TYPE' "
        //               + " WHERE CL.DEL_YN = 'N' AND CU.DEL_YN = 'N' ORDER BY CL.CLIENT_UID DESC, CU.CUST_UID DESC ";
        //    DataTable dt = (DataTable)instance.LoadQueryTable(sql);
        //    return dt;
        //}
        public static DataTable loadClientList()
        {
            var instance = PostgreSQLSingleton.Instance;
            string sql = " SELECT CLIENT_UID, CLIENT_NM FROM LC_CLIENT "
                       + " WHERE DEL_YN = 'N' ORDER BY CLIENT_UID DESC ";
            DataTable dt = (DataTable)instance.LoadQueryTable(sql);
            return dt;
        }
        public static DataTable loadCustomerInfo(string clientUid)
        {
            var instance = PostgreSQLSingleton.Instance;
            string sql = " SELECT CLIENT_UID, CUST_UID, CUST_NM, CUST_TEL, CUST_FAX, CUST_EMAIL FROM LC_CUSTOMER WHERE DEL_YN = 'N' ";
            if (clientUid != "")
                sql += $" AND CLIENT_UID = '{clientUid}' ";
            DataTable dt = (DataTable)instance.LoadQueryTable(sql);
            return dt;
        }

        public static DataTable loadClientLookUpItem()
        {
            var instance = PostgreSQLSingleton.Instance;
            string sql = "SELECT CLIENT_UID, CLIENT_NM FROM LC_CLIENT WHERE DEL_YN = 'N' ";

            DataTable dt = (DataTable)instance.LoadQueryTable(sql);
            return dt;
        }

        public static DataTable loadClientInfo()
        {
            var instance = PostgreSQLSingleton.Instance;
            string sql = "SELECT * FROM LC_CLIENT WHERE DEL_YN = 'N' ";

            DataTable dt = (DataTable)instance.LoadQueryTable(sql);
            return dt;
        }

        public static DataTable loadUserMaster()
        {
            var instance = PostgreSQLSingleton.Instance;
            string sql = " SELECT USER_ID, USER_NM FROM USER_MASTER WHERE DEL_YN = 'N' AND USER_ROLE_CM = 'UR002' ORDER BY USER_ID ";
            DataTable dt = (DataTable)instance.LoadQueryTable(sql);
            return dt;
        }

        public static DataTable loadAssociationType()
        {
            var instance = PostgreSQLSingleton.Instance;
            string sql = " SELECT CD, CD_DESC_REP FROM CODE_MASTER WHERE MODULE = 'ASSOC_TYPE' AND DEL_YN = 'N' ORDER BY SORT_NO ";
            DataTable dt = (DataTable)instance.LoadQueryTable(sql);
            return dt;
        }

        public static int saveClientInfo(StrSaveClient str)
        {
            var instance = PostgreSQLSingleton.Instance;
            string sql = $" INSERT INTO LC_CLIENT ( BUSINESS_NUM, CLIENT_UID, CLIENT_NM, REPRESENT_NM, ADDRESS, TEL, FAX, REMARK, ASSOC_TYPE_CM, "
                       + $" DEL_YN ) VALUES("
                       + $" '{str.businessNum}',"
                       + $" '{str.clientUid}',"
                       + $" '{str.clientName}',"
                       + $" '{str.representName}',"
                       + $" '{str.clientAddress}',"
                       + $" '{str.clientTel}',"
                       + $" '{str.clientFax}',"
                       + $" '{str.remarks}',"
                       + $" '{str.associationType}',"
                       + $" 'N')"
                       + " ON CONFLICT (CLIENT_UID) DO UPDATE SET "
                       + " BUSINESS_NUM = EXCLUDED.BUSINESS_NUM, "
                       + " CLIENT_NM = EXCLUDED.CLIENT_NM, "
                       + " REPRESENT_NM = EXCLUDED.REPRESENT_NM, "
                       + " ADDRESS = EXCLUDED.ADDRESS, "
                       + " TEL = EXCLUDED.TEL, "
                       + " FAX = EXCLUDED.FAX, "
                       + " REMARK = EXCLUDED.REMARK, "
                       + " ASSOC_TYPE_CM = EXCLUDED.ASSOC_TYPE_CM, "
                       + " DEL_YN = EXCLUDED.DEL_YN ";
            return instance.SaveQuery(sql);
        }

        public static int saveCustomerInfo(string valueStr)
        {
            var instance = PostgreSQLSingleton.Instance;
            string sql = $" INSERT INTO LC_CUSTOMER ( CLIENT_UID, CUST_UID, CUST_NM, CUST_TEL, CUST_FAX, CUST_EMAIL, DEL_YN ) "
                       + $" VALUES "
                       + $" {valueStr} "
                       + " ON CONFLICT (CUST_UID) DO UPDATE SET "
                       + " CLIENT_UID = EXCLUDED.CLIENT_UID, "
                       + " CUST_NM = EXCLUDED.CUST_NM, "
                       + " CUST_TEL = EXCLUDED.CUST_TEL, "
                       + " CUST_FAX = EXCLUDED.CUST_FAX, "
                       + " CUST_EMAIL = EXCLUDED.CUST_EMAIL, "
                       + " DEL_YN = EXCLUDED.DEL_YN ";
            return instance.SaveQuery(sql);
        }

        public static int deleteClient(string clientCm)
        {
            var instance = PostgreSQLSingleton.Instance;
            string sql = $" UPDATE LC_CLIENT SET DEL_YN='Y' WHERE CLIENT_UID='{clientCm}'; "
                       + $" UPDATE LC_CUSTOMER SET DEL_YN='Y' WHERE CLIENT_UID='{clientCm}';";
            return instance.SaveQuery(sql);
        }

        public static int deleteCustomer(string clientCm, string customerUid)
        {
            var instance = PostgreSQLSingleton.Instance;
            string sql = $" UPDATE LC_CUSTOMER SET DEL_YN='Y' WHERE CLIENT_UID='{clientCm}' AND CUST_UID = '{customerUid}'; ";
            return instance.SaveQuery(sql);
        }

        public struct StrSaveClient
        {
            public string clientUid { get; set; }
            public string businessNum { get; set; }            
            public string clientName { get; set; }
            public string representName { get; set; }
            public string clientAddress { get; set; }
            public string associationType { get; set; }
            public string clientTel { get; set; }
            public string clientFax { get; set; }
            public string remarks { get; set; }
        }

        public struct StrSaveCustomer
        {
            public string clientUid { get; set; }
            public string custUid { get; set; }
            public string custNm { get; set; }
            public string custTel { get; set; }
            public string custFax { get; set; }
            public string custEmail { get; set; }
        }
    }
}
