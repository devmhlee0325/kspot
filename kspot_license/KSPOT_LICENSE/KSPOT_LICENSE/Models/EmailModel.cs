using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using KSPOT_LICENSE.Helpers.Database;

namespace KSPOT_LICENSE.Models
{
    static class EmailModel
    {
        public static DataTable senderInfo()
        {
            // DB에서 정보 호출
            var instance = PostgreSQLSingleton.Instance;
            string sql = $" SELECT USER_NM, EMAIL FROM USER_MASTER WHERE USER_ID = '{GlobalVariable.userId}' ";
            return (DataTable)instance.LoadQueryTable(sql);  
        }

        public static DataTable receiverInfo(string[] prodNums)
        {
            var instance = PostgreSQLSingleton.Instance;
            string sql = " select lp.prod_num, lc.cust_nm, (lc.cust_nm || '(' || lc.cust_email || ')') AS email from lc_product lp "
                + " inner join lc_order lo on lp.order_num = lo.order_num "
                + " inner join lc_customer lc on lo.cust_uid = lc.cust_uid where lp.prod_num in (";
            for (int cnt = 0; cnt < prodNums.Length; cnt++)
            {
                if (prodNums[cnt] != null)
                {
                    sql += $" '{prodNums[cnt]}' ";
                    if (cnt != prodNums.Length - 1)
                        sql += ", ";
                }
            }
            sql += ") order by lp.prod_num ";
            return (DataTable)instance.LoadQueryTable(sql);
        }
    }
}
