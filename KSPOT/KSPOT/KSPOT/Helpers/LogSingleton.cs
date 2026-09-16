using System;
using System.IO;

using System.Reflection;
using System.ComponentModel;
using System.Diagnostics;
using static DevExpress.Office.PInvoke.Win32;
using DevExpress.XtraEditors;

namespace KSPOT.Helpers
{
    public enum LogLevel
    {
        Temp,
        Debug,
        Info,
        Warning,
        Error
    }

    public enum LogNumber
    {
        [Description("0")] System,
        [Description("100")] Configuration,
        //[Description("1000")] Project,
        [Description("1010")] ProjectView,
        [Description("1020")] ProjectPresenter,
        //[Description("2000")] Sample,
        [Description("2010")] SampleView,
        [Description("2020")] SamplePresenter,
        [Description("2100")] SampleCategory,
        //[Description("3000")] VisualPrint,
        [Description("3010")] VisualPrintView,
        [Description("3020")] VisualPrintPresenter,
        [Description("3110")] VisualHeatmapView,
        //[Description("4000")] Analysis,
        [Description("4010")] AnalysisView,
        [Description("4020")] AnalysisPresenter,
        [Description("4030")] RunAnalysis,
        [Description("4040")] RunBatchAnalysis,
        [Description("4100")] AnalysisResultDetected,
        [Description("5000")] Report,
        [Description("6010")] DiagramMenuBar,
        [Description("6020")] SpectrumView,
        [Description("9000")] Preference,

        [Description("10000")] Helpers,
        [Description("10100")] Database,
        [Description("10200")] License,
        [Description("10210")] LicenseManager,
        [Description("10220")] LicenseAuthManager,
        [Description("10300")] OpenCv,
        [Description("10301")] MatPanelWrapper,
        [Description("10302")] MatPanelZoom,
        [Description("10303")] MatPanelPoint,
        [Description("10304")] MatPanelRuler,
        [Description("10305")] MatPanelParticleSelect,
        [Description("10400")] DataFile,
        [Description("10410")] DataFileManager,
        [Description("10420")] ExtractMap,
        [Description("10500")] UI,
        [Description("10510")] BarManager,
        [Description("10520")] DockPanelManager,
        [Description("10530")] GridManager,

        [Description("20010")] DialogManager,
        [Description("20020")] FontManager,
        [Description("20030")] LibraryManager,
        [Description("20040")] ReportManager,
        [Description("30000")] Python,
    }

    public class LogSingleton
    {
        private static readonly LogSingleton _instance = new LogSingleton();

        private string logFilePath;
        private string errFilePath;
        private string tmpFilePath;
        private LogLevel minLogLevel;
        string documentsPath = Environment.CurrentDirectory + "../../System";

        private readonly object lockObject = new object();

        // 정적 인스턴스 가져오기
        public static LogSingleton Instance
        {
            get { return _instance; }
        }

        // 프라이빗 생성자로 외부에서 인스턴스화 방지
        private LogSingleton()
        {
            // 여기에 초기화 코드 추가
            Setup();
        }

        private void Setup()
        {
            string logDocPath = Path.Combine(documentsPath, "Logs");

            if (!Directory.Exists(logDocPath)) Directory.CreateDirectory(logDocPath);

            //this.Init(logDocPath, LogLevel.Info);

            LogLevel logLevel = LogLevel.Info;
#if DEBUG
            logLevel = LogLevel.Debug;
#endif
            this.Init(logDocPath, logLevel);
        }

        // 초기화 메서드
        private void Init(string filePath, LogLevel minLogLevel = LogLevel.Info)
        {
            this.logFilePath = filePath + "\\KSPOT_" + DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss") + ".log";
            this.errFilePath = filePath + "\\KSPOT_ERROR.log";
            this.tmpFilePath = filePath + "\\KSPOT_TEST.log";
            this.minLogLevel = minLogLevel;
        }

        // 로그를 기록하는 메서드
        /*
        public void Log(int logNumber, MethodBase methodBase, string message, LogLevel logLevel = LogLevel.Info)
        {
            lock (lockObject)
            {
                try
                {
                    // 로그 레벨 확인
                    if (logLevel >= minLogLevel)
                    {
                        // 로그 문자열 생성
                        string logMessage = $"{DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss")} - [{logLevel}] [Log Number: {logNumber}][{methodBase.ReflectedType.Name}.{methodBase.Name}] - [Msg: {message}]";
                        //var logHash = string.Concat(System.Security.Cryptography.MD5.Create().ComputeHash(Encoding.Unicode.GetBytes(logMessage)).Select(x => x.ToString("x2")));

                        // 로그 파일에 메시지 추가
                        using (StreamWriter writer = new StreamWriter(logFilePath, true))
                        {
                            writer.WriteLine(logMessage);
                        }
                    }

                    // 1 프로그램 하단에 로그 표시
                    // 2 Toast 알림 표시
                    // 3 error txt 저장
                    if (logLevel >= LogLevel.Warning)
                    {
                        string methodName = $"{methodBase.ReflectedType.Name}.{methodBase.Name}";
                        DevExpressHelper.AlertHelper.ShowErrorLog(logLevel.ToDescription(), logNumber, message, methodName);
                        using (StreamWriter writer = new StreamWriter(errFilePath, true))
                        {
                            string logMessage = $"{DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss")} - [{logLevel}] [Log Number: {logNumber}][{methodBase.ReflectedType.Name}.{methodBase.Name}] - [Msg: {message}]";
                            writer.WriteLine(logMessage);
                        }
                    }
                }
                catch (Exception ex)
                {
                    // 로그 기록 중 예외가 발생하면 콘솔에 출력
                    Console.WriteLine($"Error occurred while logging: {ex.Message}");
                }
            }
        }*/

        public void Log(LogLevel logLevel, int logNumber, string message)
        {
            writeLog(logLevel, logNumber, message);
        }
        public void Log(LogLevel logLevel, int logNumber, string message, Exception ex)
        {
            writeLog(logLevel, logNumber, message, ex);
        }
        public void Log(LogLevel logLevel, int logNumber, Exception ex)
        {
            writeLog(logLevel, logNumber, ex.Message, ex);
        }

        private void writeLog(LogLevel logLevel, int logNumber, string message, Exception ex = null)
        {
            int frameIndex = 3; // 스택 프레임 설정
            lock (lockObject)
            {
                string methodInfo = LogHelper.loadMethodInfo(frameIndex, false);
                string methodDetail = LogHelper.loadMethodInfo(frameIndex, true);
                string logMessage = $"{DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss")} - [{logLevel}] [Log Number: {logNumber}][{methodDetail}] - [Msg: {message}]";
                if (ex != null)
                    logMessage += $"\n***** Stack Trace *****\n{ex.Message}\n{ex.StackTrace}";

                // 기본Log 작성: 로그 파일에 메시지 추가
                if (logLevel >= minLogLevel)
                {
                    using (StreamWriter writer = new StreamWriter(logFilePath, true))
                    {
                        writer.WriteLine(logMessage);
                    }
                }

                // LogLevel: Warning 이상 처리
                if (logLevel >= LogLevel.Warning)
                {
                    if (logLevel == LogLevel.Warning)
                        DevExpressHelper.AlertHelper.ShowErrorLog(logLevel.ToDescription(), logNumber, message, methodInfo);
                    if (logLevel == LogLevel.Error)
                        XtraMessageBox.Show($"{methodInfo}\n\n{message}", $"{logLevel.ToDescription()} {logNumber}", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);

                    // 에러Log 작성
                    using (StreamWriter writer = new StreamWriter(errFilePath, true))
                    {
                        writer.WriteLine(logMessage);
                    }
                }

                // LogLevel: Test 처리
                if (logLevel == LogLevel.Temp)
                {
                    // 에러Log 작성
                    using (StreamWriter writer = new StreamWriter(tmpFilePath, true))
                    {
                        writer.WriteLine(logMessage);
                    }
                }
            }
        }
    }

    public class LogHelper
    {
        public static string loadMethodInfo(int frameIndex, bool isDetail)
        {
            string logMessage = string.Empty;
            try
            {
                StackTrace stackTrace = new StackTrace(true); // true: 파일 및 줄 번호 포함
                if (stackTrace.FrameCount > 0)
                {
                    StackFrame frame = stackTrace.GetFrame(frameIndex); // 호출자 메서드의 스택 프레임
                    if (frame != null)
                    {
                        string fileName = frame.GetFileName();
                        string className = frame.GetMethod().DeclaringType.Name;
                        string methodName = frame.GetMethod().Name;
                        string lineInfo = (frame.GetFileLineNumber() > 0) ? $"{frame.GetFileLineNumber()}" : string.Empty;

                        logMessage = isDetail == false ? $"{className}" : $"{className}.{methodName}:line {lineInfo}";
                    }
                }
            }
            catch (Exception ex)
            {
                // 로그 기록 중 예외가 발생하면 콘솔에 출력
                logMessage = $"Error occurred while logging: {ex.Message}";
                Console.WriteLine(logMessage);
            }

            return logMessage;
        }
    }
}
