using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;
using System.ComponentModel;

namespace KSPOTHelper.License
{
    /// <summary>
    /// LICENSE 파일 구조
    /// </summary>
    public struct LicenseFileStruct
    {
        /// <summary>
        /// 라이선스 키
        /// </summary>
        public string lic_key;

        /// <summary>
        /// 라이선스 타입
        /// </summary>
        public string lic_type_cm;

        /// <summary>
        /// PC 고유번호
        /// </summary>
        public string pc_key;

        /// <summary>
        /// 라이선스 기간 시작일
        /// </summary>
        public DateTime active_dt;

        /// <summary>
        /// 라이선스 기간 종료일
        /// </summary>
        public DateTime expire_dt;

        /// <summary>
        /// 최근 접속일
        /// </summary>
        public DateTime last_updt_dt;

        /// <summary>
        /// 라이선스 상태
        /// </summary>
        public string lic_status;
    }

    /// <summary>
    /// 
    /// </summary>
    public enum LicenseStatus
    {
        /// <summary>
        /// 알 수 없음
        /// </summary>
        [Description("Unknown")] Unknown = 0,

        /// <summary>
        /// 유효
        /// </summary>
        [Description("Valid")] Valid = 1,

        /// <summary>
        /// 비활성화
        /// </summary>
        [Description("Disabled")] Disabled = 2,

        /// <summary>
        /// 만료
        /// </summary>
        [Description("Expired")] Expired = 3,

        /// <summary>
        /// 차단
        /// </summary>
        [Description("Blocked")] Blocked = 4,
    }

    /// <summary>
    /// LICENSE 관련 변수
    /// </summary>
    public static class Variable
    {
        // 라이선스 디렉토리
        //public static string LICENSE_DIR = System.IO.Path.Combine(GlobalVariable.OUTPUT_DIR, "License"); // Output > License
        //public static string LICENSE_PATH = System.IO.Path.Combine(LICENSE_DIR, "Activation.txt");

        // WEB API 사이트 경로
        /// <summary>
        /// WEB API 기본 경로
        /// </summary>
        public const string WEBAPI_BASE_URL = "http://kspotapi.cheminet.webhop.net";
        /// <summary>
        /// WEB API 라이선스 경로
        /// </summary>
        public const string WEBAPI_LICENSE_URL = "http://kspotapi.cheminet.webhop.net/api/license";
        /// <summary>
        /// WEB API 계정정보
        /// </summary>
        public static string WEBAPI_ID = "kspotapi";
        /// <summary>
        /// WEB API 계정정보
        /// </summary>
        public static string WEBAPI_PW = "kspot2024";

        // 네트워크 연결확인 (참조: www.csharpstudy.com/Tip/Tip-network-connectivity.aspx)
        /// <summary>
        /// 네트워크 연결확인 URL
        /// </summary>
        public const string NCSI_TEST_URL = "http://www.msftncsi.com/ncsi.txt";
        /// <summary>
        /// 네트워크 연결확인
        /// </summary>
        public const string NCSI_TEST_RESULT = "Microsoft NCSI";
        /// <summary>
        /// 네트워크 연결확인
        /// </summary>
        public const string NCSI_DNS = "dns.msftncsi.com";
        /// <summary>
        /// 네트워크 연결확인
        /// </summary>
        public const string NCSI_DNS_IP_ADDRESS = "131.107.255.255";

        // AES 알고리즘 KEY: 키로 사용하기 위한 암호 (16자 이상)
        /// <summary>
        /// AES 알고리즘 KEY
        /// </summary>
        public const string AES_KEY = "REDACTED"; //44자
        /// <summary>
        /// AES 알고리즘 KEY
        /// </summary>
        public const string AES_IV = "poliKujmHn54rFdEcwxqav=="; //24자
    }

    /// <summary>
    /// Enum Description
    /// </summary>
    public static class Utils
    {
        /// <summary>
        /// 확장메서드(Description)
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public static string ToDescription(this Enum source)
        {
            // Get the Description attribute value for the enum value
            //FieldInfo fi = value.GetType().GetField(value.ToString());
            //DescriptionAttribute[] attributes = (DescriptionAttribute[])fi.GetCustomAttributes(typeof(DescriptionAttribute), false);
            //return (attributes.Length > 0) ? attributes[0].Description : value.ToString();

            FieldInfo fi = source.GetType().GetField(source.ToString());
            var att = (DescriptionAttribute)fi.GetCustomAttribute(typeof(DescriptionAttribute));
            if (att != null)
                return att.Description;
            else
                return source.ToString();
        }
        /// <summary>
        /// 확장메서드(Integer)
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public static int ToInteger(this Enum source)
        {
            FieldInfo fi = source.GetType().GetField(source.ToString());
            var att = (DescriptionAttribute)fi.GetCustomAttribute(typeof(DescriptionAttribute));
            if (att != null)
                return Convert.ToInt32(att.Description);
            else
                return Convert.ToInt32(source.ToString());
        }
    }
}
