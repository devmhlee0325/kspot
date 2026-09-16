using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using KSPOT;
using KSPOT.Helpers;
using System.Windows.Forms;
using DevExpress.XtraSplashScreen;

namespace DevExpressHelper
{
    /// <summary>
    /// 
    /// </summary>
    public class Loading
    {
        public static SplashScreenManager splash;
        public static int splash_cnt = 0;
        public static KSPOT.Helpers.LogSingleton logger;
        private static int _logNumber = KSPOT.Helpers.LogNumber.System.ToInteger();

        /// <summary>
        /// 로딩창 선언
        /// </summary>
        /// <param name="main"></param>
        public Loading(Form main)
        {
            // 로딩 창 구현
            splash = new SplashScreenManager(main, typeof(global::KSPOT.Helpers.UI.Form_Loading), true, true);

            // 스킨 적용
            //Init_SetDevExpressSkin();

            // 로그 선언
            logger = LogSingleton.Instance;
        }

        /// <summary>
        /// 로딩창 시작
        /// </summary>
        public static void Open()
        {
            if (splash_cnt == 0)
            {
                splash.ShowWaitForm();

                // 로그 출력
                //logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Loading: Open", KSPOT.Helpers.LogLevel.Debug);
                logger.Log(LogLevel.Debug, _logNumber, "Loading open");
            }
            else
            {
                if (splash.IsSplashFormVisible) { splash.CloseWaitForm(); }
                splash.ShowWaitForm();
            }
            splash_cnt++;
        }

        /// <summary>
        /// 로딩창 종료
        /// </summary>
        public static void Close()
        {
            splash_cnt--;
            if (splash_cnt < 0) { splash_cnt = 0; }
            else if (splash_cnt == 0)
            {
                if (splash.IsSplashFormVisible) { splash.CloseWaitForm(); }

                // 로그 출력
                //logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Loading: Close", KSPOT.Helpers.LogLevel.Debug);
                logger.Log(LogLevel.Debug, _logNumber, "Loading close");
            }
            else
            {
                if (splash.IsSplashFormVisible) { splash.CloseWaitForm(); }
                splash.ShowWaitForm();
            }
        }

        /// <summary>
        /// 로딩 텍스트 수정
        /// </summary>
        /// <param name="str"></param>
        /// <param name="desc"></param>
        public static void Text(string str = "Please wait a moment", string desc = "Loading ...")
        {
            if (splash.IsSplashFormVisible == false)
                return;

            if (string.IsNullOrEmpty(str)) { } else { splash.SetWaitFormCaption(str); }
            if (string.IsNullOrEmpty(desc)) { } else { splash.SetWaitFormDescription(desc); }

            // 로그 출력
            if (string.IsNullOrEmpty(str) == false)
            {
                //logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), $"Loading: {str}", KSPOT.Helpers.LogLevel.Debug);
                logger.Log(LogLevel.Debug, _logNumber, $"Loading {str}");
            }
        }

        private void Init_SetDevExpressSkin()
        {
            // 스킨 호출
            string APPSKIN = DevExpress.LookAndFeel.UserLookAndFeel.Default.ActiveSkinName;
            string PALETTE = DevExpress.LookAndFeel.UserLookAndFeel.Default.ActiveSvgPaletteName;

            // 저장된 스킨 적용
            DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle(APPSKIN, PALETTE);
        }
    }

    public class StartScreen
    {
        public static SplashScreenManager screen;
        public static int screenCount = 0;
        //public static KSPOT.Helpers.LogSingleton logger;
        //private static int _logNumber = KSPOT.Helpers.LogNumber.System.ToInteger();

        public StartScreen(Form main)
        {
            // 로딩 창 구현
            screen = new SplashScreenManager(main, typeof(global::KSPOT.Helpers.UI.SplashMainView), true, true);
        }

        /// <summary>
        /// 로딩창 시작
        /// </summary>
        public static void Open()
        {
            if (screenCount == 0)
            {
                screen.ShowWaitForm();
            }
            else
            {
                if (screen.IsSplashFormVisible) { screen.CloseWaitForm(); }
                screen.ShowWaitForm();
            }
            screenCount++;
        }
        /// <summary>
        /// 로딩창 종료
        /// </summary>
        public static void Close()
        {
            screenCount--;
            if (screenCount < 0) { screenCount = 0; }
            else if (screenCount == 0)
            {
                if (screen.IsSplashFormVisible) { screen.CloseWaitForm(); }
            }
            else
            {
                if (screen.IsSplashFormVisible) { screen.CloseWaitForm(); }
                screen.ShowWaitForm();
            }
        }
        /// <summary>
        /// 로딩 텍스트 수정
        /// </summary>
        /// <param name="str"></param>
        /// <param name="desc"></param>
        public static void Text(string str = "Starting...")
        {
            //if (str == "" || str == null) { } else { screen.SetWaitFormCaption(str); }
            //if (desc == "" || desc == null) { } else { screen.SetWaitFormDescription(desc); }

            if (!string.IsNullOrEmpty(str)) { screen.SendCommand(KSPOT.Helpers.UI.SplashMainView.SplashScreenCommand.SetLabel, str); }
        }
    }

    public class LoadingScreen
    {
        public static SplashScreenManager screen;
        public static int screenCount = 0;
        public static LogSingleton logger;
        private static int _logNumber = LogNumber.System.ToInteger();

        public LoadingScreen(Form main)
        {
            // 로딩 창 구현
            screen = new SplashScreenManager(main, typeof(global::KSPOT.Helpers.UI.SplashAnalysisView), true, true);

            // 로그 선언
            logger = LogSingleton.Instance;
        }

        /// <summary>
        /// 로딩창 시작
        /// </summary>
        public static void Open()
        {
            if (screenCount == 0)
            {
                screen.ShowWaitForm();

                // 로그 출력
                //logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Loading: Open", KSPOT.Helpers.LogLevel.Debug);
                logger.Log(LogLevel.Debug, _logNumber, "Loading open");
            }
            else
            {
                if (screen.IsSplashFormVisible) { screen.CloseWaitForm(); }
                screen.ShowWaitForm();
            }
            screenCount++;
        }
        /// <summary>
        /// 로딩창 종료
        /// </summary>
        public static void Close()
        {
            screenCount--;
            if (screenCount < 0) { screenCount = 0; }
            else if (screenCount == 0)
            {
                if (screen.IsSplashFormVisible) { screen.CloseWaitForm(); }

                // 로그 출력
                //logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Loading: Close", KSPOT.Helpers.LogLevel.Debug);
                logger.Log(LogLevel.Debug, _logNumber, "Loading close");
            }
            else
            {
                if (screen.IsSplashFormVisible) { screen.CloseWaitForm(); }
                screen.ShowWaitForm();
            }
        }
        /// <summary>
        /// 로딩 텍스트 수정
        /// </summary>
        /// <param name="str"></param>
        /// <param name="desc"></param>
        public static void Text(string str = "Please wait a moment")
        {
            //if (str == "" || str == null) { } else { screen.SetWaitFormCaption(str); }
            //if (desc == "" || desc == null) { } else { screen.SetWaitFormDescription(desc); }

            if (!string.IsNullOrEmpty(str)) { screen.SendCommand(KSPOT.Helpers.UI.SplashAnalysisView.SplashScreenCommand.SetLabel, str); }

            // 로그 출력
            //logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), $"Loading: {str}", KSPOT.Helpers.LogLevel.Debug);
            logger.Log(LogLevel.Debug, _logNumber, $"Loading {str}");
        }

        public static void EnableAbortButton(bool flag = true)
        {
            screen.SendCommand(KSPOT.Helpers.UI.SplashAnalysisView.SplashScreenCommand.isAbortButton, flag);
        }
    }
}
