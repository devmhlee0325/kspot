using System.Data;
using KSPOT_LICENSE.Helpers.Database;

namespace KSPOT_LICENSE.Models
{
    static class CustomerModel
    {
        public static DataTable loadCustomerTypeList(string type)
        {
            // DB에서 정보 호출
            var instance = PostgreSQLSingleton.Instance;
            string subSql = type == "CU" ? "CD = 'CU001' OR CD = 'CU002'" : "CD = 'UR002' OR CD = 'UR003'";
            string sql = $" SELECT CD, CD_DESC_KO, CD_DESC_EN"
                       + $" FROM CODE_MASTER WHERE MODULE='USER_ROLE' AND DEL_YN='N' AND ({subSql})";
            DataTable dt = (DataTable)instance.LoadQueryTable(sql);
            return dt;
        }

        public static DataTable loadUserIdList()
        {
            var instance = PostgreSQLSingleton.Instance;
            string sql = "SELECT USER_ID FROM USER_MASTER ";
            DataTable dt = (DataTable)instance.LoadQueryTable(sql);
            return dt;
        }

        public static DataTable loadUserIdList(string userId)
        {
            var instance = PostgreSQLSingleton.Instance;
            string sql = $"SELECT * FROM USER_MASTER WHERE USER_ID = '{userId}'";
            DataTable dt = (DataTable)instance.LoadQueryTable(sql);
            return dt;
        }

        public static DataTable loadCustomerList()
        {
            // DB에서 정보 호출
            var instance = PostgreSQLSingleton.Instance;
            string sql = $" SELECT "
                       + " ROW_NUMBER() OVER(ORDER BY USER_ID) AS NO, "
                       + " USER_ID, " 
                       + " USER_NM, "
                       + " cm.CD_DESC_KO, " 
                       + " USER_DEPT_NM, "
                       + " MOBILE, "
                       + " EMAIL, " 
                       + " ADDRESS "
                       + " FROM USER_MASTER um"
                       + " LEFT OUTER JOIN CODE_MASTER cm ON cm.\"module\" = 'USER_ROLE' AND USER_ROLE_CM = cm.CD "
                       + " WHERE USER_ROLE_CM LIKE 'CU%' AND um.DEL_YN='N'";
            DataTable dt = (DataTable)instance.LoadQueryTable(sql);
            return dt;
        }

        public static DataTable loadCustomerLookUpItem(string clientUid)
        {
            var instance = PostgreSQLSingleton.Instance;
            string sql = "SELECT CUST_UID, CUST_NM FROM LC_CUSTOMER WHERE DEL_YN = 'N' ";

            if (clientUid != "")
                sql += $" AND CLIENT_UID = '{clientUid}'";

            DataTable dt = (DataTable)instance.LoadQueryTable(sql);
            return dt;
        }

        public static int saveNewCustomer(StrSaveCustomer str)
        {
            var instance = PostgreSQLSingleton.Instance;
            string sql = $" INSERT INTO USER_MASTER (USER_ID, USER_PWD, USER_NM, USER_ROLE_CM, USER_DEPT_NM, EMAIL, DEL_YN, " 
                       + $" FRST_REG_DT, FRST_REG_USR, LAST_UPDT_DT, LAST_UPDT_USR, ADDRESS, MOBILE ) VALUES("
                       + $" '{str.userId}',"
                       + $" '{str.userPw}',"
                       + $" '{str.userName}',"
                       + $" '{str.userRoleType}',"
                       + $" '{str.userDeptName}',"
                       + $" '{str.email}',"
                       + $" 'N',"
                       + $" '{str.frstRegDate}',"
                       + $" 'SYSTEM',"
                       + $" '{str.lastUpdtDate}',"
                       + $" 'SYSTEM',"
                       + $" '{str.address}'," 
                       + $" '{str.mobile}')"
                       + " ON CONFLICT (USER_ID) DO UPDATE SET " 
                       + " USER_PWD = EXCLUDED.USER_PWD, "
                       + " USER_NM = EXCLUDED.USER_NM, "
                       + " USER_ROLE_CM = EXCLUDED.USER_ROLE_CM, "
                       + " USER_DEPT_NM = EXCLUDED.USER_DEPT_NM, "
                       + " EMAIL = EXCLUDED.EMAIL, "
                       + " DEL_YN = EXCLUDED.DEL_YN, "
                       + " FRST_REG_DT = EXCLUDED.FRST_REG_DT, "
                       + " FRST_REG_USR = EXCLUDED.FRST_REG_USR, "
                       + " LAST_UPDT_DT = EXCLUDED.LAST_UPDT_DT, "
                       + " LAST_UPDT_USR = EXCLUDED.LAST_UPDT_USR, "
                       + " ADDRESS = EXCLUDED.ADDRESS, "
                       + " MOBILE = EXCLUDED.MOBILE ";
            return instance.SaveQuery(sql);
        }

        public static int deleteCustomer(string userId)
        {
            var instance = PostgreSQLSingleton.Instance;
            string sql = $" UPDATE USER_MASTER SET DEL_YN='Y' WHERE USER_ID='{userId}'; "
                       + $" UPDATE LICENSE SET DEL_YN='Y' WHERE CUST_ID='{userId}'; ";
            return instance.SaveQuery(sql);
        }

        public struct StrSaveCustomer
        {
            public string userId { get; set; }
            public string userPw { get; set; }
            public string userName { get; set; }
            public string userRoleType { get; set; }
            public string userDeptName { get; set; }
            public string email { get; set; }
            public string frstRegDate { get; set; }
            public string lastUpdtDate { get; set; }
            public string address { get; set; }
            public string businessNum { get; set; }
            public string mobile { get; set; }
        }
    }
}
