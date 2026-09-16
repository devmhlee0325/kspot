using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Net;
using System.Net.NetworkInformation;

namespace KSPOTHelper.License
{
    /// <summary>
    /// 네트워크 Helper
    /// </summary>
    public class NetworkHelper
    {
        #region 네트워크 연결
        /// <summary>
        /// 네트워크 연결 확인
        /// </summary>
        /// <returns></returns>
        public static bool isNetworkConnection()
        {
            try
            {
                // Check NCSI test link
                var webClient = new WebClient();
                string result = webClient.DownloadString(Variable.NCSI_TEST_URL);
                if (result != Variable.NCSI_TEST_RESULT)
                {
                    return false;
                }

                // Check NCSI DNS IP
                var dnsHost = Dns.GetHostEntry(Variable.NCSI_DNS);
                if (dnsHost.AddressList.Count() < 0 || dnsHost.AddressList[0].ToString() != Variable.NCSI_DNS_IP_ADDRESS)
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                return false;
            }

            return true;
        }

        /// <summary>
        /// 네트워크 사용가능 여부
        /// </summary>
        /// <returns></returns>
        public static bool isNetworkAvailable()
        {
            return NetworkInterface.GetIsNetworkAvailable();
        }
        #endregion
    }
}
