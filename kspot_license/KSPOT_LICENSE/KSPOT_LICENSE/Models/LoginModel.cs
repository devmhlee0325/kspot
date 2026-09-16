using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;
using KSPOT_LICENSE.Helpers.Database;

namespace KSPOT_LICENSE.Models
{
    class LoginModel
    {
        public static bool isLoginCertification(string id, string pwd)
        {
            // DB에서 정보 호출
            var instance = PostgreSQLSingleton.Instance;
            string sql = $" SELECT USER_ID FROM USER_MASTER"
                       + $" WHERE USER_ID='{id}' AND USER_PWD='REDACTED' AND DEL_YN = 'N'";
            DataTable dt = (DataTable)instance.LoadQueryTable(sql);

            bool isLogin = dt.Rows.Count > 0 ? true : false;
            return isLogin;
        }

        public static string loadUserRoleCode(string id)
        {
            var instance = PostgreSQLSingleton.Instance;
            string sql = $" SELECT USER_ROLE_CM FROM USER_MASTER"
                       + $" WHERE USER_ID='{id}' AND DEL_YN = 'N'";
            DataTable dt = (DataTable)instance.LoadQueryTable(sql);
            string userRoleCd = null;
            if (dt.Rows.Count > 0)
                userRoleCd = dt.Rows[0]["USER_ROLE_CM"].ToString();
            return userRoleCd;
        }
    }
}
