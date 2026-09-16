using System;
using System.Windows.Forms;
using System.Diagnostics;

namespace KSPOT
{
    static class Program
    {
        public static Form MAIN_FORM = null;
        public static int FORM_WIDTH = 1280;
        public static int FORM_HEIGHT = 850;

        /// <summary>
        /// 해당 애플리케이션의 주 진입점입니다.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // 프로그램 중복실행 방지
            if (!Configuration.IsExistProcessMutex(Process.GetCurrentProcess().ProcessName))
            {
                // 문화권 설정(기본 설정 전 실행)
                Configuration.ApplicationCulture();

                // 기본 설정(필수)
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                // Configuration 설정 #1
                Configuration.LoadingInit(); // Loading 설정
                Configuration.DatabaseInit(); // Database 설정
                Configuration.PreferenceSet(); // 디자인 설정

#if DEBUG
#else
                // License 인증 실패 시 프로그램 종료
                if (Helpers.License.LicenseManager.verificationLicense() == false)
                    return;
#endif

                // Configuration 설정 #2
                DevExpressHelper.StartScreen.Open();
                DevExpressHelper.StartScreen.Text("Preparing analysis environment, please wait...");
                Configuration.InstanceInit(); // Instance 설정
                DevExpressHelper.StartScreen.Text();
                Configuration.InitForm(); // Form 설정
                Configuration.CheckRunTime(); // 실행시간 체크
                DevExpressHelper.StartScreen.Close();

                // 프로그램 실행
                Application.Run(MAIN_FORM);
            }
        }

    }
}
