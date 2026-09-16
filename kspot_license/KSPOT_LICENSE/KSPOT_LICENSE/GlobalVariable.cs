using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Reflection;
using System.Configuration;

namespace KSPOT_LICENSE
{
    class GlobalVariable
    {
        public static string userId { get; set; } = "mhlee";
        public static string userPwd { get; set; } = "adstar";
        public static bool isOffline { get; set; } = false;
        public static string programUser { get; set; } = "USER";
        public static string userRoleCode { get; set; }
    }

    public enum SystemViewType
    {
        [Description("Home")] Home = 0, // 홈
        [Description("Client")] Client = 1, // 거래처
        [Description("Order")] Order = 2, // 발주
        [Description("Payment")] Payment = 3, // 결제
        [Description("License")] License = 4, // 라이선스
    }

    public enum SystemUserType
    {
        [Description("UR002")] Issuer = 2, // 발급자
        [Description("UR003")] Seller = 3, // 판매자
    }

    public enum LicenseEventType
    {
        [Description("EV101")] RegLicense = 1, // 라이선스 신규등록
        [Description("EV102")] DelLicense = 2, // 라이선스 삭제
        [Description("EV103")] RegOffline = 3, // 오프라인 발급
        [Description("EV104")] DelOffline = 4, // 오프라인 삭제/초기화
        [Description("EV105")] EdtLicense = 5, // 라이선스 기간 변경
    }

    public static class Utils
    {
        // 확장메서드 사용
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
