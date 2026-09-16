using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Threading;
using System.Reflection;
using System.Globalization;
using KSPOT.Helpers;
using KSPOT.Helpers.Database;
using KSPOT.Views.Concrete;
using System.Runtime.InteropServices;
using OpenCvSharp;

namespace KSPOT
{
    static class Configuration
    {
        /// <summary>
        /// 문화권 설정
        /// </summary>
        public static void ApplicationCulture()
        {
            // UI 문화권을 영어(미국)로 설정
            CultureInfo culture = CultureInfo.GetCultureInfo("en-US");
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;
            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;
            //DevExpress.XtraEditors.Controls.Localizer.Active = DevExpress.XtraEditors.Controls.Localizer.CreateDefaultLocalizer();
        }

        /// <summary>
        /// #1 DevExpress Loading 설정
        /// </summary>
        public static void LoadingInit()
        {
            // Loading 설정
            new DevExpressHelper.Loading(Program.MAIN_FORM);
            new DevExpressHelper.StartScreen(Program.MAIN_FORM);
            DevExpressHelper.StartScreen.screen.CloseWaitForm();
            new DevExpressHelper.LoadingScreen(Program.MAIN_FORM);
            DevExpressHelper.LoadingScreen.screen.CloseWaitForm();

            // Toast alert 설정
            var alertInstance = new DevExpressHelper.AlertHelper(Program.MAIN_FORM);
            //DevExpressHelper.AlertHelper.ShowAlert("title", "message"); // Alert 테스트
        }

        /// <summary>
        /// #1 Database 설정
        /// </summary>
        public static void DatabaseInit()
        {
            // SQLite 설정
            var sqliteInstance = SQLiteSingleton.Instance;
            sqliteInstance.Init();
            sqliteInstance.DBUpdate();

            // PostgreSQL 설정
            //var postgresqlInstance = Helpers.License.PostgreSQLSingleton.Instance;
            //postgresqlInstance.DBConnect();
        }

        /// <summary>
        /// #1 DevExpress Skin, Font 설정
        /// </summary>
        public static void PreferenceSet()
        {
            // 스킨 설정 불러오기
            Models.PreferenceModel model = new Models.PreferenceModel();
            string currentTheme = DevExpress.LookAndFeel.UserLookAndFeel.Default.ActiveSvgPaletteName;
            string preferenceTheme = model.loadPreferenceData(Models.PreferenceModel.Environment.Module, Models.PreferenceModel.Environment.Theme, currentTheme);

            // 스킨 적용
            DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle(DevExpress.LookAndFeel.UserLookAndFeel.Default.ActiveSkinName, preferenceTheme);

            // 폰트 적용
            DevExpress.Utils.AppearanceObject.DefaultFont = Helpers.FontManager.customSystemFont();
        }

        /// <summary>
        /// #2 Instance 설정
        /// </summary>
        public static void InstanceInit()
        {
            // 환경변수 설정
            setEnvironment();

            // Python 설정
            PythonDotNet.Instance.Setup();

            // Log 설정
            var loggerInstance = LogSingleton.Instance;
        }

        /// <summary>
        /// 환경변수 설정
        /// </summary>
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool SetDllDirectory(string lpPathName);
        private static void setEnvironment()
        {
            // 실행 파일 위치에서 OpenCvSharpExtern.dll을 로드하도록 설정
            //string currentDir = AppDomain.CurrentDomain.BaseDirectory;
            //SetDllDirectory(currentDir);

            // 프로그램 시작 시 OpenCL 비활성화
            Environment.SetEnvironmentVariable("OPENCV_OPENCL_RUNTIME", "disabled");

            // OpenCvSharp 사용 예제
            string buildInfo = Cv2.GetBuildInformation();
            //LogSingleton.Instance.Log(Helpers.LogLevel.Debug, (int)Helpers.LogNumber.System, buildInfo);
        }

        /// <summary>
        /// #2 Main Form 설정
        /// </summary>
        public static void InitForm()
        {
            Program.MAIN_FORM = new MainView();
            Program.MAIN_FORM.TopLevel = true;
            Program.MAIN_FORM.MinimumSize = new System.Drawing.Size(Convert.ToInt32(Program.FORM_WIDTH * 0.85), Convert.ToInt32(Program.FORM_HEIGHT * 0.85));
            
            // Program Title 설정
            Program.MAIN_FORM.Text = loadAssemblyProduct();
        }
        public static void CloseForm()
        {
            // 파이썬 환경 종료
            PythonExecute.Instance.closePythonExecute();

            // 타이머 종료
            Helpers.License.ExecutionTimeChecker.DisposeTimer();

            // 실행한 날짜를 라이선스 파일에 반영
            Helpers.License.LicenseManager.UpdateLicenseFile();
        }

        /// <summary>
        /// #2 프로그램 실행시간 체크
        /// </summary>
        public static void CheckRunTime()
        {
#if DEBUG
            // 실행 후 10초 부터 10초 간격으로 라이선스 체크: Debug 테스트 전용
            //Helpers.License.ExecutionTimeChecker.SetupTimer(TimeSpan.FromSeconds(10), TimeSpan.FromSeconds(10));
#else
            // 실행 후 10초 부터 1시간 간격으로 라이선스 체크
            Helpers.License.ExecutionTimeChecker.SetupTimer(TimeSpan.FromSeconds(10), TimeSpan.FromHours(1));
#endif
        }

        public static string loadAssemblyTitle()
        {
            string assemblyTitle = "K-SPOT";
            if (Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyTitleAttribute>().Title != null)
                assemblyTitle = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyTitleAttribute>().Title;
            return assemblyTitle;
        }
        public static string loadAssemblyProduct()
        {
            string assemblyProduct = "K-SPOT (Korean Spectrum Profiler of Things)";
            if (Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyProductAttribute>().Product != null)
                assemblyProduct = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyProductAttribute>().Product;
            return assemblyProduct;
        }


        public static bool IsExistProcessMutex(string processName)
        {
            bool createdNew;

            // createdNew  : processName로 이미 명명된 뮤텍스가 있을경우 false반환
            // 신규인경우는 true를반환한다.
            Mutex mutex = new Mutex(true, processName, out createdNew);

            if (createdNew == true)
                return false;
            else
                return true;
        }
    }
}
