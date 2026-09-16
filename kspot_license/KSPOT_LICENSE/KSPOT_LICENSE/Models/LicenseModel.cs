using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;
using KSPOT_LICENSE.Helpers.Database;
using static DevExpress.XtraEditors.Mask.MaskSettings;

namespace KSPOT_LICENSE.Models
{
    static class LicenseModel
    {
        public static bool isDatabaseConnection()
        {
            var instance = PostgreSQLSingleton.Instance;

            // DB 연결 확인
            return instance.DBConnect();
        }

        public static DataTable loadLicense()
        {
            var instance = PostgreSQLSingleton.Instance;
            string sql = "SELECT * FROM LICENSE";
            return (DataTable)instance.LoadQueryTable(sql);
        }

        public static DataTable loadLicenseList(string subQuery)
        {
            // DB에서 정보 호출
            var instance = PostgreSQLSingleton.Instance;

            //string sql = " SELECT"
            //           + "  ROW_NUMBER() OVER(ORDER BY LC.PROD_NUM) AS NO,"
            //           + "  C.CLIENT_NM,"
            //           + "  P.PROD_NUM,"
            //           + "  CONCAT(SUBSTRING(LC.LIC_KEY, 1, 5), '-', SUBSTRING(LC.LIC_KEY, 6, 5), '-', SUBSTRING(LC.LIC_KEY, 11, 5), '-', SUBSTRING(LC.LIC_KEY, 16, 5)) AS LIC_KEY,"
            //           + "  (SELECT CD_DESC_REP FROM CODE_MASTER CM WHERE CM.MODULE='LIC_TYPE' AND CM.CD=LC.LIC_TYPE_CM) AS LIC_TYPE,"
            //           + "  (SELECT CD_DESC_SHT FROM CODE_MASTER CM WHERE CM.MODULE='PROD_TYPE' AND CM.CD=P.PROD_TYPE_CM) AS PROD_TYPE,"
            //           + "  LC.ACTIVE_DT," // 시작일
            //           + "  LC.EXPIRE_DT," // 만료일
            //           + "  (CASE WHEN (LC.PC_KEY IS NOT NULL OR LC.PC_KEY != '') THEN (CASE WHEN CURRENT_DATE < LC.EXPIRE_DT THEN '활성화' ELSE '기간만료' END) ELSE '비활성화' END) AS IS_ACTIVE,"
            //           + "  (CASE WHEN (LC.PC_KEY IS NOT NULL OR LC.PC_KEY != '') THEN LC.LAST_UPDT_DT ELSE NULL END)," // 최근 인증일
            //           + "  LC.FRST_REG_DT," // 최초 발급일
            //           + "  P.REMARK"
            //           + " FROM LICENSE LC"
            //           + " INNER JOIN LC_PRODUCT P ON LC.PROD_NUM=P.PROD_NUM"
            //           + " INNER JOIN LC_CLIENT C ON P.CLIENT_UID=C.CLIENT_UID WHERE LC.DEL_YN='N' ";
            string sql = " SELECT"
           + " ROW_NUMBER() OVER(ORDER BY "
           + " CASE WHEN (CASE WHEN (LC.PC_KEY IS NOT NULL OR LC.PC_KEY != '')  "
           + " THEN (CASE WHEN CURRENT_DATE < LC.EXPIRE_DT THEN '활성화' ELSE '기간만료' END) ELSE '비활성화' END) = '활성화' THEN 1 "
           + " WHEN (CASE WHEN (LC.PC_KEY IS NOT NULL OR LC.PC_KEY != '')  "
           + " THEN (CASE WHEN CURRENT_DATE < LC.EXPIRE_DT THEN '활성화' ELSE '기간만료' END) ELSE '비활성화' END) = '비활성화' THEN 2 "
           + " WHEN (CASE WHEN (LC.PC_KEY IS NOT NULL OR LC.PC_KEY != '')  "
           + " THEN (CASE WHEN CURRENT_DATE < LC.EXPIRE_DT THEN '활성화' ELSE '기간만료' END)  "
           + " ELSE '비활성화' END) = '기간만료' THEN 3 ELSE 4 END, LC.PROD_NUM ) AS NO, "
           + "  C.CLIENT_NM,"
           + "  P.PROD_NUM,"
           + "  CONCAT(SUBSTRING(LC.LIC_KEY, 1, 5), '-', SUBSTRING(LC.LIC_KEY, 6, 5), '-', SUBSTRING(LC.LIC_KEY, 11, 5), '-', SUBSTRING(LC.LIC_KEY, 16, 5)) AS LIC_KEY,"
           + "  (SELECT CD_DESC_REP FROM CODE_MASTER CM WHERE CM.MODULE='LIC_TYPE' AND CM.CD=LC.LIC_TYPE_CM) AS LIC_TYPE,"
           + "  (SELECT CD_DESC_SHT FROM CODE_MASTER CM WHERE CM.MODULE='PROD_TYPE' AND CM.CD=P.PROD_TYPE_CM) AS PROD_TYPE,"
           + "  LC.ACTIVE_DT," // 시작일
           + "  LC.EXPIRE_DT," // 만료일
           + "  (CASE WHEN (LC.PC_KEY IS NOT NULL OR LC.PC_KEY != '') THEN (CASE WHEN CURRENT_DATE < LC.EXPIRE_DT THEN '활성화' ELSE '기간만료' END) ELSE '비활성화' END) AS IS_ACTIVE,"
           //+ "  (CASE WHEN (LC.PC_KEY IS NOT NULL OR LC.PC_KEY != '') THEN LC.LAST_UPDT_DT ELSE NULL END)," // 최근 인증일
           //+ "  LC.FRST_REG_DT," // 최초 발급일
           + "  CU.CUST_EMAIL, "
           + "  P.REMARK"
           + " FROM LICENSE LC"
           + " LEFT OUTER JOIN LC_PRODUCT P ON LC.PROD_NUM=P.PROD_NUM "
           + " LEFT OUTER JOIN LC_ORDER LO ON LO.ORDER_NUM = P.ORDER_NUM "
           + " LEFT OUTER JOIN LC_CUSTOMER CU ON CU.CUST_UID = LO.CUST_UID "
           + " LEFT OUTER JOIN LC_CLIENT C ON P.CLIENT_UID = C.CLIENT_UID WHERE LC.DEL_YN='N' ";

            if (subQuery != "")
                sql += $" AND {subQuery} ";

            sql += " ORDER BY "
           + " CASE WHEN (CASE WHEN (LC.PC_KEY IS NOT NULL OR LC.PC_KEY != '')  "
           + " THEN (CASE WHEN CURRENT_DATE < LC.EXPIRE_DT THEN '활성화' ELSE '기간만료' END) ELSE '비활성화' END) = '활성화' THEN 1 "
           + " WHEN (CASE WHEN (LC.PC_KEY IS NOT NULL OR LC.PC_KEY != '')  "
           + " THEN (CASE WHEN CURRENT_DATE < LC.EXPIRE_DT THEN '활성화' ELSE '기간만료' END) ELSE '비활성화' END) = '비활성화' THEN 2 "
           + " WHEN (CASE WHEN (LC.PC_KEY IS NOT NULL OR LC.PC_KEY != '')  "
           + " THEN (CASE WHEN CURRENT_DATE < LC.EXPIRE_DT THEN '활성화' ELSE '기간만료' END)  "
           + " ELSE '비활성화' END) = '기간만료' THEN 3 ELSE 4 END, LC.PROD_NUM ";

            DataTable dt = (DataTable)instance.LoadQueryTable(sql);
            return dt;
        }

        public static DataTable loadLicenseInfo(string key)
        {
            // DB에서 정보 호출
            var instance = PostgreSQLSingleton.Instance;
            string sql = $" SELECT P.PROD_NUM, P.CLIENT_UID, P.ORDER_NUM,"
                       + $"  CONCAT(SUBSTRING(LC.LIC_KEY, 1, 5), '-', SUBSTRING(LC.LIC_KEY, 6, 5), '-', SUBSTRING(LC.LIC_KEY, 11, 5), '-', SUBSTRING(LC.LIC_KEY, 16, 5)) AS LIC_KEY,"
                       + $"  (SELECT CD FROM CODE_MASTER CM WHERE CM.MODULE='LIC_TYPE' AND CM.CD=LC.LIC_TYPE_CM) AS LIC_TYPE,"
                       + $"  P.PROD_TYPE_CM, P.PROD_VER_MAJOR, P.PROD_VER_MINOR,"
                       + $"  (CASE WHEN (LC.PC_KEY IS NOT NULL OR LC.PC_KEY != '') THEN (CASE WHEN CURRENT_DATE < LC.EXPIRE_DT THEN '활성화' ELSE '기간만료' END) ELSE '비활성화' END) AS IS_ACTIVE,"
                       + $"  (CASE WHEN (LC.PC_KEY IS NOT NULL OR LC.PC_KEY != '') THEN LC.LAST_UPDT_DT ELSE NULL END) AS UPDT_DT,"
                       + $"  LC.ACTIVE_DT, LC.EXPIRE_DT,"
                       + $"  NULL, NULL, NULL, P.REMARK"
                       + $" FROM LICENSE LC"
                       + $" INNER JOIN LC_PRODUCT P ON LC.PROD_NUM=P.PROD_NUM"
                       + $" WHERE LC.DEL_YN='N' AND LC.LIC_KEY='{key}'";
            DataTable dt = (DataTable)instance.LoadQueryTable(sql);
            return dt;
        }

        /*
        public static DataTable loadLicenseInfo(string licenseKey)
        {
            // DB에서 정보 호출
            var instance = PostgreSQLSingleton.Instance;
            string sql = $" SELECT LIC_KEY, LIC_TYPE_CM, PC_KEY, ACTIVE_DT, EXPIRE_DT"
                       + $" FROM LICENSE WHERE LIC_KEY='{licenseKey}' AND DEL_YN='N'";
            DataTable dt = (DataTable)instance.LoadQueryTable(sql);
            return dt;
        }*/
        
        public static DataTable loadCertificateInfo(string key)
        {
            // DB에서 정보 호출
            var instance = PostgreSQLSingleton.Instance;
            string sql = $" SELECT"
                       + $"  C.CLIENT_NM AS CUST_NM,"
                       + $"  C.ADDRESS AS ADDRESS,"
                       + $"  U.CUST_EMAIL AS EMAIL,"
                       + $"  (SELECT CD_DESC_EN FROM CODE_MASTER WHERE MODULE='PROD_TYPE' AND CD=P.PROD_TYPE_CM) AS PROD_NM,"
                       + $"  P.PROD_VER_MAJOR AS PROD_VER,"
                       + $"  (SELECT CD FROM CODE_MASTER WHERE MODULE='PROD_TYPE' AND CD=P.PROD_TYPE_CM) AS PROD_CD,"
                       + $"  P.PROD_CNT AS USR_CNT,"
                       + $"  LC.LIC_KEY,"
                       + $"  TO_CHAR(LC.ACTIVE_DT, 'YYYY.MM.DD') AS ACTIVE_DT ,"
                       + $"  TO_CHAR(LC.EXPIRE_DT, 'YYYY.MM.DD') AS EXPIRE_DT"
                       + $" FROM LICENSE LC"
                       + $" INNER JOIN LC_PRODUCT P ON LC.PROD_NUM=P.PROD_NUM"
                       + $" INNER JOIN LC_CLIENT C ON P.CLIENT_UID=C.CLIENT_UID"
                       + $" LEFT OUTER JOIN LC_ORDER O ON P.CLIENT_UID=O.CLIENT_UID AND C.CLIENT_UID=O.CLIENT_UID"
                       + $" LEFT OUTER JOIN LC_CUSTOMER U ON O.CUST_UID=U.CUST_UID"
                       + $" WHERE LC.LIC_KEY='{key}' AND LC.DEL_YN='N'";
            DataTable dt = (DataTable)instance.LoadQueryTable(sql);
            return dt;
        }

        public static DataTable loadOfflineKeyList()
        {
            // DB에서 정보 호출
            var instance = PostgreSQLSingleton.Instance;
            string sql = $" SELECT LC.LIC_KEY,"
                       + $"  LC.PROD_NUM,"
                       + $"  CONCAT(SUBSTRING(LC.LIC_KEY, 1, 5), '-', SUBSTRING(LC.LIC_KEY, 6, 5), '-', SUBSTRING(LC.LIC_KEY, 11, 5), '-', SUBSTRING(LC.LIC_KEY, 16, 5)) AS LIC_KEY_DESC,"
                       + $"  C.CLIENT_NM"
                       + $" FROM LICENSE LC"
                       + $" INNER JOIN LC_PRODUCT P ON LC.PROD_NUM=P.PROD_NUM"
                       + $" INNER JOIN LC_CLIENT C ON P.CLIENT_UID=C.CLIENT_UID"
                       + $" WHERE (LC.PC_KEY='' OR LC.PC_KEY IS NULL) AND LC.DEL_YN='N'"
                       + $" ORDER BY LC.PROD_NUM";
            DataTable dt = (DataTable)instance.LoadQueryTable(sql);
            return dt;
        }

        public static DataTable loadOfflineKeyInfo(string key)
        {
            // DB에서 정보 호출
            var instance = PostgreSQLSingleton.Instance;
            string sql = $" SELECT LC.LIC_TYPE_CM, LC.ACTIVE_DT, LC.EXPIRE_DT, P.REMARK"
                       + $" FROM LICENSE LC"
                       + $" INNER JOIN LC_PRODUCT P ON LC.PROD_NUM=P.PROD_NUM"
                       + $" WHERE LC.LIC_KEY='{key}'";
            DataTable dt = (DataTable)instance.LoadQueryTable(sql);
            return dt;
        }

        public static DataTable loadSystemUserList(SystemUserType type)
        {
            // DB에서 정보 호출
            var instance = PostgreSQLSingleton.Instance;
            string sql = $" SELECT USER_ID, USER_NM, USER_DEPT_NM, EMAIL, ADDRESS"
                       + $" FROM USER_MASTER"
                       + $" WHERE USER_ROLE_CM LIKE '{type.ToDescription()}' AND DEL_YN='N'";
            DataTable dt = (DataTable)instance.LoadQueryTable(sql);
            return dt;
        }

        public static DataTable loadProdTypeList()
        {
            // DB에서 정보 호출
            var instance = PostgreSQLSingleton.Instance;
            string sql = $" SELECT CD, CD_DESC_KO, CD_DESC_EN"
                       + $" FROM CODE_MASTER WHERE MODULE='PROD_TYPE' AND DEL_YN='N'"
                       + $" ORDER BY SORT_NO";
            DataTable dt = (DataTable)instance.LoadQueryTable(sql);
            return dt;
        }

        public static DataTable loadClientList()
        {
            var instance = PostgreSQLSingleton.Instance;
            string sql = $" SELECT CLIENT_UID, CLIENT_NM, REPRESENT_NM"
                       + $" FROM LC_CLIENT WHERE DEL_YN='N'"
                       + $" ORDER BY CLIENT_UID";
            DataTable dt = (DataTable)instance.LoadQueryTable(sql);
            return dt;
        }

        /// <summary>
        /// 제품타입으로 라이선스타입 찾기
        /// </summary>
        /// <param name="prodType">제품타입</param>
        /// <returns></returns>
        public static string loadLicType(string prodType)
        {
            var instance = PostgreSQLSingleton.Instance;
            string sql = $" SELECT ATTR2 FROM CODE_MASTER"
                       + $" WHERE MODULE='PROD_TYPE' AND CD='{prodType}'";
            DataTable dt = (DataTable)instance.LoadQueryTable(sql);
            string licType = dt.Rows[0]["ATTR2"].ToString();
            if (string.IsNullOrEmpty(licType) == true)
                return string.Empty;
            return licType;
        }

        public static string loadNewProdNum()
        {
            var instance = PostgreSQLSingleton.Instance;
            string sql = $" WITH MAX_VALUE AS (SELECT MAX(CAST(SUBSTRING(PROD_NUM FROM 2) AS INTEGER)) AS MAX_NUM FROM LC_PRODUCT)"
                       + $" SELECT 'P' || LPAD((COALESCE(MAX_NUM, 0) + 1)::TEXT, 8, '0') AS NEW_PRODNUM FROM MAX_VALUE";
            DataTable dt = (DataTable)instance.LoadQueryTable(sql);
            string newProdNum = dt.Rows[0]["NEW_PRODNUM"].ToString();
            if (string.IsNullOrEmpty(newProdNum) == true)
                return string.Empty;
            return newProdNum;
        }

        public static DataTable loadMaxVersion()
        {
            // DB에서 정보 호출
            var instance = PostgreSQLSingleton.Instance;
            //string sql = $" SELECT MAX(PROD_MAIN_VER) AS MAIN_VER, MAX(PROD_SUB_VER) AS SUB_VER FROM LICENSE"
            //           + $"  WHERE PROD_MAIN_VER=(SELECT MAX(PROD_MAIN_VER) FROM LICENSE WHERE DEL_YN='N')"
            //           + $"  AND DEL_YN='N'";
            string sql = $" SELECT MAX(PROD_VER_MAJOR) AS PROD_VER_MAJOR, MAX(PROD_VER_MINOR) AS PROD_VER_MINOR FROM LC_PRODUCT"
                       + $" WHERE PROD_VER_MAJOR=(SELECT MAX(PROD_VER_MAJOR) FROM LC_PRODUCT WHERE DEL_YN='N')"
                       + $"  AND DEL_YN='N'";
            DataTable dt = (DataTable)instance.LoadQueryTable(sql);
            return dt;
        }

        public static DataTable loadLicenseLog(string licenseKey)
        {
            // DB에서 정보 호출
            var instance = PostgreSQLSingleton.Instance;
            string sql = $" SELECT LL.LIC_KEY, LL.LIC_EVENT_CM, LL.REMARK, LL.LOG_DT,"
                       + $"  (SELECT CD_DESC_REP FROM CODE_MASTER WHERE MODULE='LIC_EVENT' AND CD=LL.LIC_EVENT_CM) AS LIC_EVENT_REP"
                       + $" FROM LICENSE_LOG LL"
                       + $" WHERE LL.LIC_KEY = '{licenseKey}' ORDER BY LL.LOG_DT DESC";
            DataTable dt = (DataTable)instance.LoadQueryTable(sql);
            return dt;
        }

        public static bool isLicensePCKey(string licenseKey, string pcKey)
        {
            // DB에서 정보 호출
            var instance = PostgreSQLSingleton.Instance;
            string sql = $" SELECT LIC_KEY, LIC_TYPE_CM, PC_KEY, ACTIVE_DT, EXPIRE_DT"
                       + $" FROM LICENSE WHERE LIC_KEY='{licenseKey}' AND DEL_YN='N'";
            DataTable dt = (DataTable)instance.LoadQueryTable(sql);

            if (dt.Rows.Count == 0)
                return false;

            string serverPCKey = dt.Rows[0]["PC_KEY"].ToString();
            // serverPCKey 가 비어져 있거나
            if (string.IsNullOrEmpty(serverPCKey))
                return true;
            // pcKey와 같으면 실행
            if (pcKey.Equals(serverPCKey))
                return true;

            return false;
        }
        public static bool isExistPCKey(string licenseKey)
        {
            // DB에서 정보 호출
            var instance = PostgreSQLSingleton.Instance;
            string sql = $" SELECT LIC_KEY, LIC_TYPE_CM, PC_KEY, ACTIVE_DT, EXPIRE_DT"
                       + $" FROM LICENSE WHERE LIC_KEY='{licenseKey}' AND DEL_YN='N'";
            DataTable dt = (DataTable)instance.LoadQueryTable(sql);

            if (dt.Rows.Count == 0)
                return false;

            string serverPCKey = dt.Rows[0]["PC_KEY"].ToString();
            // serverPCKey 가 비어져 있는지 확인
            if (string.IsNullOrEmpty(serverPCKey))
                return false;

            return true;
        }

        public static int saveNewLicense(SaveLicenseStruct structs)
        {
            var instance = PostgreSQLSingleton.Instance;
            string sql = string.Empty;
            int result_num = 0;
            sql = $" INSERT INTO LICENSE(LIC_KEY, LIC_TYPE_CM, PC_KEY, ACTIVE_DT, EXPIRE_DT, DEL_YN, PROD_NUM, FRST_REG_USR, LAST_UPDT_USR) VALUES("
                + $"  '{structs.lic_key}',"
                + $"  '{structs.lic_type_cm}',"
                + $"  NULL,"
                + $"  '{structs.active_dt}',"
                + $"  '{structs.expire_dt}',"
                + $"  'N',"
                + $"  '{structs.prod_num}',"
                + $"  '{structs.user_id}',"
                + $"  '{structs.user_id}')"
                + $" ON CONFLICT (LIC_KEY) DO UPDATE SET"
                + $"  LIC_TYPE_CM=EXCLUDED.LIC_TYPE_CM,"
                + $"  PC_KEY=COALESCE(EXCLUDED.PC_KEY, LICENSE.PC_KEY), "
                + $"  ACTIVE_DT=EXCLUDED.ACTIVE_DT,"
                + $"  EXPIRE_DT=EXCLUDED.EXPIRE_DT,"
                + $"  DEL_YN=EXCLUDED.DEL_YN,"
                + $"  PROD_NUM=EXCLUDED.PROD_NUM,"
                + $"  FRST_REG_USR=LICENSE.FRST_REG_USR,"
                + $"  LAST_UPDT_USR=EXCLUDED.LAST_UPDT_USR";
            result_num += instance.SaveQuery(sql);

            sql = $" INSERT INTO LC_PRODUCT(PROD_NUM, CLIENT_UID, ORDER_NUM, PROD_TYPE_CM, PROD_VER_MAJOR, PROD_VER_MINOR, PROD_CNT, ACTIVE_DT, EXPIRE_DT, REMARK, DEL_YN, FRST_REG_USR, LAST_UPDT_USR) VALUES("
                + $"  '{structs.prod_num}',"
                + $"  '{structs.client_uid}',"
                + $"  '{structs.order_num}',"
                + $"  '{structs.prod_type_cm}',"
                + $"  '{structs.prod_ver_major}',"
                + $"  '{structs.prod_ver_minor}',"
                + $"  '{structs.prod_cnt}',"
                + $"  '{structs.active_dt}',"
                + $"  '{structs.expire_dt}',"
                + $"  '{structs.prod_remark}',"
                + $"  'N',"
                + $"  '{structs.user_id}',"
                + $"  '{structs.user_id}')"
                + $" ON CONFLICT (PROD_NUM) DO UPDATE SET"
                + $"  PROD_NUM=EXCLUDED.PROD_NUM,"
                + $"  CLIENT_UID=EXCLUDED.CLIENT_UID,"
                + $"  ORDER_NUM=EXCLUDED.ORDER_NUM,"
                + $"  PROD_TYPE_CM=EXCLUDED.PROD_TYPE_CM,"
                + $"  PROD_VER_MAJOR=EXCLUDED.PROD_VER_MAJOR,"
                + $"  PROD_VER_MINOR=EXCLUDED.PROD_VER_MINOR,"
                + $"  PROD_CNT=EXCLUDED.PROD_CNT,"
                + $"  ACTIVE_DT=EXCLUDED.ACTIVE_DT,"
                + $"  EXPIRE_DT=EXCLUDED.EXPIRE_DT,"
                + $"  REMARK=EXCLUDED.REMARK,"
                + $"  DEL_YN=EXCLUDED.DEL_YN,"
                + $"  FRST_REG_USR=LC_PRODUCT.FRST_REG_USR,"
                + $"  LAST_UPDT_USR=EXCLUDED.LAST_UPDT_USR";
            result_num += instance.SaveQuery(sql);

            writeLog(structs.lic_key, LicenseEventType.RegLicense); // 로그 작성
            return result_num;
        }

        public static int savePCKey(string licenseKey, string pcKey)
        {
            var instance = PostgreSQLSingleton.Instance;
            string sql = $" UPDATE LICENSE SET"
                       + $"  PC_KEY='{pcKey}', LAST_UPDT_DT=CURRENT_DATE, LAST_UPDT_USR='{GlobalVariable.userId}'"
                       + $" WHERE LIC_KEY='{licenseKey}'";
            int result = instance.SaveQuery(sql);
            writeLog(licenseKey, LicenseEventType.RegOffline, $"PCKEY:{pcKey}"); // 로그 작성
            return result;
        }

        public static int clearPCKey(string licenseKey)
        {
            var instance = PostgreSQLSingleton.Instance;
            string sql = $" UPDATE LICENSE SET"
                       + $"  PC_KEY=NULL, LAST_UPDT_USR='{GlobalVariable.userId}'"
                       + $" WHERE LIC_KEY='{licenseKey}'";
            int result = instance.SaveQuery(sql);
            writeLog(licenseKey, LicenseEventType.DelOffline, $"USER:{GlobalVariable.userId}"); // 로그 작성
            return result;
        }

        //public static int deleteLicense(string licenseKey)
        //{
        //    var instance = PostgreSQLSingleton.Instance;
        //    string sql = $"UPDATE LICENSE SET DEL_YN='Y' WHERE LIC_KEY='{licenseKey}'";
        //    int result = instance.SaveQuery(sql);
        //    writeLog(licenseKey, LicenseEventType.DelOffline); // 로그 작성
        //    return result;
        //}
        public static int deleteLicense(string prodNum)
        {
            var instance = PostgreSQLSingleton.Instance;
            string sql = $" UPDATE LICENSE SET DEL_YN='Y' WHERE PROD_NUM='{prodNum}';"
                       + $" UPDATE LC_PRODUCT SET DEL_YN='Y' WHERE PROD_NUM='{prodNum}';";
            int result = instance.SaveQuery(sql);
            writeLog(loadLicenseKey(prodNum), LicenseEventType.DelLicense); // 로그 작성
            return result;
        }

        #region private method
        private static string loadLicenseKey(string prodNum)
        {
            // DB에서 정보 호출
            var instance = PostgreSQLSingleton.Instance;
            string sql = $"SELECT LIC_KEY FROM LICENSE WHERE PROD_NUM='{prodNum}'";
            DataTable dt = (DataTable)instance.LoadQueryTable(sql);

            string licKey = dt.Rows[0]["LIC_KEY"].ToString();
            if (string.IsNullOrEmpty(licKey) == true)
                return string.Empty;
            return licKey;
        }
        private static void writeLog(string licenseKey, LicenseEventType type)
        {
            var instance = PostgreSQLSingleton.Instance;
            string sql = $" INSERT INTO LICENSE_LOG (LIC_KEY, LIC_EVENT_CM, LOG_DT) VALUES("
                       + $"  '{licenseKey}',"
                       + $"  '{type.ToDescription()}',"
                       + $"  CURRENT_TIMESTAMP);";
            instance.SaveQuery(sql);
        }
        private static void writeLog(string licenseKey, LicenseEventType type, string remark)
        {
            var instance = PostgreSQLSingleton.Instance;
            string sql = $" INSERT INTO LICENSE_LOG (LIC_KEY, LIC_EVENT_CM, REMARK, LOG_DT) VALUES("
                       + $"  '{licenseKey}',"
                       + $"  '{type.ToDescription()}',"
                       + $"  '{remark}',"
                       + $"  CURRENT_TIMESTAMP);";
            instance.SaveQuery(sql);
        }
        #endregion
    }

    public struct SaveLicenseStruct
    {
        // license
        public string lic_key;
        public string lic_type_cm;
        public string active_dt;
        public string expire_dt;

        // lc_product
        public string prod_num;
        public string client_uid;
        public string order_num;
        public string prod_type_cm;
        public string prod_ver_major;
        public string prod_ver_minor;
        public string prod_cnt;
        public string prod_remark; // remark

        // 공통변수
        public string user_id;
    }
}
