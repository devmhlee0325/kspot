using System;
using System.Windows.Forms;
using System.Threading.Tasks;
using DevExpress.XtraEditors;

using Python.Runtime;
using Python.Included;

namespace KSPOT.Helpers
{
    class PythonDotNet
    {
        private static readonly Lazy<PythonDotNet> lazyInstance = new Lazy<PythonDotNet>(() => new PythonDotNet());

        public static PythonDotNet Instance
        {
            get { return lazyInstance.Value; }
        }

        LogSingleton _logger;
        private int _logNumber = LogNumber.Python.ToInteger();

        public string[] hdrFilePath { get; set; } = { null, null, null, null };
        public string[] dataFilePath { get; set; } = { null, null, null, null };

        public void initializeFilePath()
        {
            hdrFilePath = new string[]{ null, null, null, null };
            dataFilePath = new string[] { null, null, null, null };
        }

        //string[] packageNames = { "rasterio",   "PyQT5",  "matplotlib",   "spectral",   "pandas",   "affine",   "wheel",    "yaml",     "numba",    "tqdm",     "sklearn",      "torch", "torchvision", "torchaudio",   "tk",       "cv2",              "feret", "tsai" };
        //string[] InstallNames = { "rasterio",   "PyQT5",  "matplotlib",   "spectral",   "pandas",   "affine",   "wheel",    "PyYAML",   "numba",    "tqdm",     "scikit-learn", "torch", "torchvision", "torchaudio",   "tk",       "opencv-python",    "feret", "tsai" };
        //string[] InstallVersions = { "1.3.9",   "",       "3.8.2",        "0.23.1",     "2.1.4",    "2.4.0",    "0.41.2",   "6.0.1",    "0.58.1",   "4.66.1",   "1.3.2",        "2.0.0", "0.15.0",      "2.0.0",        "0.1.0",    "4.9.0.80",         "1.3.1", "0.3.9" };
        string[] packageNames =     { "feret",  "cv2",          "pandas",   "yaml",     "rasterio", "sklearn",      "spectral", "torchvision",  "tqdm",     "tsai"  , "cryptography" };
        string[] InstallNames =     { "feret",  "opencv-python","pandas",   "PyYAML",   "rasterio", "scikit-learn", "spectral", "torchvision",  "tqdm",     "tsai"  , "cryptography" };
        string[] InstallVersions =  { "1.3.1",  "4.9.0.80",     "2.2.2",    "6.0.1",    "1.3.10",   "1.4.2",        "0.23.1",   "0.17.2",       "4.66.4",   "0.3.9" , "43.0.0"};

        public PythonDotNet()
        {
            //Setup();
            _logger = LogSingleton.Instance;

        }
        #region Settings
        public bool Setup()
        {
            bool returnFlag = true;

            returnFlag = PythonPackageSetting();

            if (!returnFlag)
                return returnFlag;   //Python Package Setting 오류

            returnFlag = PythonDotNetSetting();

            if (!returnFlag)
                return returnFlag;    //PythonDotNet Setting 오류

            PythonExecute.Instance.InitializeBlackboard();
            PythonExecute.Instance.pyStartEnviData(); // 초기로딩 미리 처리

            return returnFlag;
        }

        private bool PythonDotNetSetting()
        {
            bool returnFlag = true;

            try
            {              
                // python engine 시작
                PythonEngine.Initialize();
            }
            catch (Exception ex)
            {
                //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), ex.Message, LogLevel.Warning);
                _logger.Log(LogLevel.Error, _logNumber, $"PythonEngine initialize error", ex);
                returnFlag = false;
            }

            return returnFlag;
        }

        private bool PythonPackageSetting()
        {
            bool returnFlag = true;

            try
            {                
                // python 환경설정
                Installer.SetupPython();
                Installer.TryInstallPip();

                //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), $"{Installer.InstallPath}", LogLevel.Warning);
                InstallPackage();

            }
            catch (Exception ex)
            {
                //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), ex.Message, LogLevel.Warning);
                _logger.Log(LogLevel.Error, _logNumber, $"Python package initialize error", ex);
                returnFlag = false;
            }

            return returnFlag;
        }

        private async void InstallPackage()
        {
            var task1 = Task.Run(() => InstallPackage(packageNames));
            task1.Wait();

            var returnVal = await task1;

            if (!returnVal)
            {
                //XtraMessageBox.Show("Install Error, Exit Program", "notice", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Install Error, Exit Program", LogLevel.Error);

                // 파이썬 패키지가 정상적으로 설치되지 않았습니다. 동봉된 프로그램이 올바로 설치되었는지 확인하십시오
                _logger.Log(LogLevel.Error, _logNumber, "The Python package was not installed correctly. Please verify that the bundled program has been installed properly");
                Application.Exit();                
            }
        }

        private bool InstallPackage(string[] pkgNames)
        {
            bool returnFlag = true;
            string[] installPackages = new string[] { };
            string[] installPackageVersions = new string[] { };

            for (int row = 0; row < pkgNames.Length; row++)
            {
                if (!Installer.IsModuleInstalled(pkgNames[row]))
                {
                    Array.Resize(ref installPackages, installPackages.Length + 1);
                    installPackages[installPackages.Length - 1] = InstallNames[row];

                    Array.Resize(ref installPackageVersions, installPackageVersions.Length + 1);
                    installPackageVersions[installPackageVersions.Length - 1] = InstallVersions[row];
                }
            }

            // 패키지 설치
            if (installPackages.Length > 0)
            {
                string installList = "";
                foreach (var item in installPackages) { installList += item + ","; }
                installList = installList.Substring(0, installList.Length - ",".Length);

                //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), $"Python package not installed: {installList}", KSPOT.Helpers.LogLevel.Error);
                //XtraMessageBox.Show("Python package not installed. Please update the package.", "notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _logger.Log(LogLevel.Error, _logNumber, $"Python package not installed: {installList}\nPlease update the package");
                Application.Exit();
            }

            return returnFlag;
        }
        #endregion
    }
}
