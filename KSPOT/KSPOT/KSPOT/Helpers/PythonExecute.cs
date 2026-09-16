using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Python.Runtime;
using Python.Included;
using System.Timers;
using DevExpress.Utils.Drawing;

namespace KSPOT.Helpers
{
    class PythonExecute
    {
        private static readonly Lazy<PythonExecute> lazyInstance = new Lazy<PythonExecute>(() => new PythonExecute());
        //PyObject pyEnviData = null;
        Python.Runtime.PyList pyParticleList = null;
        Python.Runtime.PyList pyParticleResult = null;

        //public Python.Runtime.PyList[] envi3DDatas = new PyList[] { };
        //public List<string[]> envi2DList(string fileSeq, int band = 0)
        //{
        //    int fileIdx = Convert.ToInt32(fileSeq) - 1;
        //    return new Helpers.PythonDataFormat().pyListTo2DList(envi3DDatas[fileIdx], band);
        //}

        private LogSingleton _logger;
        private int _logNumber = LogNumber.Python.ToInteger();

        public static PythonExecute Instance
        {
            get { return lazyInstance.Value; }
        }

        internal static int runStep = 1;
        internal static bool isPlotExecute = true; // plot 실행여부
        //private static bool isGpuAnalysis = true; // gpu 분석 실행여부 (기본: true)
        private static bool isDataCreated = false; // baseline 실행이력 (기본: false)


        public PythonExecute()
        {
            Setup();
        }

        private void Setup()
        {
            _logger = LogSingleton.Instance;
        }

        public dynamic runPython(string pythonFilePath)
        {
            // python code 설정
            dynamic os = Python.Runtime.Py.Import("os");
            dynamic sys = Python.Runtime.Py.Import("sys");
            sys.path.append(os.path.dirname(os.path.expanduser(pythonFilePath)));

            // python code 실행
            return Python.Runtime.Py.Import(System.IO.Path.GetFileNameWithoutExtension(pythonFilePath));
        }

        public bool InitializeSystemMemory()
        {
            //envi3DDatas = null;
            //envi3DDatas = new PyList[] { };
            
            System.GC.Collect();
            System.GC.WaitForPendingFinalizers(); // 가비지 컬렉션이 객체를 해제할때까기 대기 상태유지

            InitializeBlackboard();

            return true;
        }

        public bool InitializeBlackboard()
        {
            bool returnFlag = true;
            dynamic dynamicInstance = null;
            using (Py.GIL())
            {
                // python code 실행
                string pythonFilePath = System.IO.Path.Combine(GlobalVariable.PYCODE_DIR, "blackboardManager", "blackboard.py");
                dynamicInstance = runPython(pythonFilePath);

                var runClass = dynamicInstance.InitBlackboard();
                var func1 = runClass.Initialize();
            }
            return returnFlag;
        }

        public void pyStartEnviData()
        {
            using (Py.GIL())
            {
                // python code 실행
                string pythonFilePath = System.IO.Path.Combine(GlobalVariable.PYCODE_DIR, "csharpWrapper", "enviImageCSharp.py");
                dynamic dynamicInstance = runPython(pythonFilePath);
            }
        }

        public void pyOpenEnviData(string hdrPath, string datPath, string fileSeq)
        {
            try
            {
                dynamic dynamicInstance = null;
                using (Py.GIL())
                {
                    // python code 실행
                    //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), $"Import Python #{fileSeq}");
                    _logger.Log(LogLevel.Info, _logNumber, $"Load File #{fileSeq}");
                    string pythonFilePath = System.IO.Path.Combine(GlobalVariable.PYCODE_DIR, "csharpWrapper", "enviImageCSharp.py");
                    dynamicInstance = runPython(pythonFilePath);

                    int fileIdx = Convert.ToInt32(fileSeq) - 1;
                    var runClass = dynamicInstance.EnviImageCSharp(fileIdx);

                    // Load ENVI Data
                    //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), $"Load ENVI Data #{fileSeq}");
                    //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), $"File Path: {hdrPath}");
                    //DataFileType type = new DataFileManager().loadFileType(GlobalVariable.dataSeq, fileSeq);
                    //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), $"Data file type: {type.ToDescription()}");

                    DataFileType type = new DataFileManager().loadFileType(GlobalVariable.dataSeq, fileSeq);
                    string logDataType = type.ToDescription();
                    if (type == DataFileType.Envi)
                    {
                        dynamic func1 = runClass.loadEnviData(hdrPath, datPath);
                    }
                    if (type == DataFileType.Map)
                    {
                        logDataType += $"/{DataFileManager.getEnviStruct(fileSeq).zplot_type}";
                        dynamic func2 = runClass.loadMapData(hdrPath);
                    }
                    _logger.Log(LogLevel.Info, _logNumber, $"File #{fileSeq}: {hdrPath}({logDataType})");
                }
            }
            catch (Exception ex)
            {
                _logger.Log(LogLevel.Error, _logNumber, ex);
            }

        }

        public bool runAIResult(string fileSeq, string anlySeq, AnalyzeType analyzeType, double thresholdValue, LoadingType loadingType = LoadingType.None)
        {
            try
            {
                //System.Data.DataTable dt_result = null;
                dynamic dynamicInstance = null;
                using (Py.GIL())
                {
                    // python code 실행
                    //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), $"Import Python #{fileSeq}");
                    string pythonFilePath = System.IO.Path.Combine(GlobalVariable.PYCODE_DIR, "csharpWrapper", "analyzeCSharp.py");
                    dynamicInstance = runPython(pythonFilePath);

                    int fileIdx = Convert.ToInt32(fileSeq) - 1;
                    var runClass = dynamicInstance.AnalyzeCSharp(GlobalVariable.PYWORK_DIR, fileIdx);

                    // 분석 및 데이터 저장
                    //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), $"Analysis by AI #{fileSeq}");
                    _logger.Log(LogLevel.Info, _logNumber, $"Analysis by AI #{fileSeq}");
                    Models.AnalysisDataModel _model = new Models.AnalysisDataModel();
                    string sampleName = _model.loadSampleName();
                    if (loadingType == LoadingType.Splash)
                    {
                        DevExpressHelper.LoadingScreen.EnableAbortButton(true); // Abort 버튼 활성화
                        DevExpressHelper.LoadingScreen.Text($"Analyze by AI... [{sampleName}] #{fileSeq}");
                    }

                    // 파일 형태 확인
                    DataFileType dataFileType = new DataFileManager().loadFileType(GlobalVariable.dataSeq, fileSeq);
                    //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), $"Data file type: {dataFileType.ToDescription()}");
                    _logger.Log(LogLevel.Info, _logNumber, $"File type: {dataFileType.ToDescription()}");

                    //if (analyzeType == AnalyzeType.AI)
                    //    pyParticleList = runClass.runAnalyzeAIUpdateMLPv4(thresholdValue);
                    //if (analyzeType == AnalyzeType.AB)
                    //    pyParticleList = runClass.runAnalyzeAIUpdateMLPv3(thresholdValue);
                    if (analyzeType == AnalyzeType.AI)
                    {
                        if (dataFileType == DataFileType.Envi)
                            pyParticleList = runClass.runAnalyzeAIUpdateMLPv4(thresholdValue, DataFileType.Envi.ToDescription());
                        if (dataFileType == DataFileType.Map)
                            pyParticleList = runClass.runAnalyzeAIUpdateMLPv4(thresholdValue, DataFileType.Map.ToDescription());
                    }
                    if (analyzeType == AnalyzeType.AB)
                        pyParticleList = runClass.runAnalyzeAIUpdateMLPv3(thresholdValue);

                    if (loadingType == LoadingType.Splash)
                        DevExpressHelper.LoadingScreen.EnableAbortButton(false); // Abort 버튼 비활성화

                    // 결과 데이터로 길이 측정 진행
                    if (pyParticleList != null)
                    {
                        //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), $"Calculation length by AI");
                        _logger.Log(LogLevel.Info, _logNumber, "Calculation length by AI");

                        string[] arrColumn = new string[] { "Material", "Row", "Match", "Coordinates" };
                        System.Data.DataTable dt_particle = new Helpers.PythonDataFormat().pyListToTable(pyParticleList, arrColumn);
                        _model.saveParticle(dt_particle, fileSeq, anlySeq, analyzeType);

                        if (loadingType == LoadingType.Splash)
                            DevExpressHelper.LoadingScreen.Text($"Calculation length by AI... [{sampleName}] #{fileSeq}");

                        // 길이 측정
                        string type = dataFileType.ToDescription();
                        pyParticleResult = runClass.runCalculationLengthAI(type);

                        if (pyParticleResult != null)
                        {
                            //string[] arrColumnResult = new string[] { "Material", "Size", "Area", "CentX", "CentY", "Length", "Width", "MatchMax", "MatchMin", "MatchAvg" };
                            string[] arrColumnResult = new string[] { "Material", "Size", "Area", "CentX", "CentY", "Length", "Width", "MatchMax", "MatchMin", "MatchAvg", "PointLocs", "PointSeqs", "PointLocRep" };
                            System.Data.DataTable dt_result = new Helpers.PythonDataFormat().pyListToTable(pyParticleResult, arrColumnResult);
                            _model.saveParticleResult(dt_result, fileSeq, anlySeq, analyzeType);
                        }
                        else
                        {
                            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "No measured data available", LogLevel.Warning);
                            _logger.Log(LogLevel.Error, _logNumber, "No measured data available");
                            throw new Exception("runCalculationLengthAI method fail");
                        }
                    }
                    else
                    {
                        //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "No analyzed data available", LogLevel.Warning);
                        _logger.Log(LogLevel.Error, _logNumber, "No analyzed data available");
                        return false;
                    }
                }
                //return dt_result;
            }
            catch (Exception ex)
            {
                //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), ex.Message, LogLevel.Warning);
                _logger.Log(LogLevel.Error, _logNumber, ex);
                return false;
            }
            return true;
        }

        public void stopAIResult(object sender, EventArgs e)
        {
            try
            {
                dynamic dynamicInstance = null;
                using(Py.GIL())
                {
                    // python code 실행
                    string pythonFilePath = System.IO.Path.Combine(GlobalVariable.PYCODE_DIR, "csharpWrapper", "analyzeCSharp.py");
                    dynamicInstance = runPython(pythonFilePath);

                    int fileIdx = 0;
                    var runClass = dynamicInstance.AnalyzeCSharp(GlobalVariable.PYWORK_DIR, fileIdx);
                    var val = runClass.sendStopSignal();
                }
            }
            catch(Exception ex)
            {
                //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Aborting Fail " + ex.Message, LogLevel.Warning);
                _logger.Log(LogLevel.Error, _logNumber, $"Aborting Fail", ex);
            }
        }

        public bool runCorrelationResult(string fileSeq, string anlySeq, AnalyzeType analyzeType, double thresholdValue, LoadingType loadingType = LoadingType.None)
        {            
            try
            {
                dynamic dynamicInstance = null;
                using (Py.GIL())
                {
                    // python code 실행
                    string pythonFilePath = System.IO.Path.Combine(GlobalVariable.PYCODE_DIR, "csharpWrapper", "analyzeCSharp.py");
                    dynamicInstance = runPython(pythonFilePath);

                    int fileIdx = Convert.ToInt32(fileSeq) - 1;
                    var runClass = dynamicInstance.AnalyzeCSharp(GlobalVariable.PYWORK_DIR, fileIdx);

                    // 분석 및 데이터 저장
                    KSPOT.Models.AnalysisDataModel _model = new Models.AnalysisDataModel();
                    string sampleName = _model.loadSampleName();

                    if (isDataCreated == false)
                    {
                        if (loadingType == LoadingType.Splash)
                        {
                            if (DevExpressHelper.LoadingScreen.screen.IsSplashFormVisible == false)
                            {
                                DevExpressHelper.LoadingScreen.EnableAbortButton(true);
                                DevExpressHelper.LoadingScreen.screen.ShowWaitForm();
                            }
                            DevExpressHelper.LoadingScreen.Text($"Baseline adjust... [{sampleName}] #{fileSeq}");
                        }
                        var runBaseline = runClass.runBaseline();
                        //isDataCreated = true;
                        if (runBaseline == false)
                        {
                            //Baseline 중단 Msg
                            Console.WriteLine("Baseline adjust compulsory termination success");
                            return false; 
                        } 
                    }

                    if (loadingType == LoadingType.Splash)
                    {
                        if (DevExpressHelper.LoadingScreen.screen.IsSplashFormVisible == false)
                        {
                            DevExpressHelper.LoadingScreen.EnableAbortButton(false);
                            DevExpressHelper.LoadingScreen.screen.ShowWaitForm();
                        }
                        DevExpressHelper.LoadingScreen.Text($"Library Searching... [{sampleName}] #{fileSeq}");
                    }
                    //dynamic reval = runClass.runCorrelation(); // 분석

                    new Helpers.Database.SQLQueryExecute().SetPassword(false);// 암호화 해제
                    runClass.runDatabaseFetcher(); // SQLite 조회
                    new Helpers.Database.SQLQueryExecute().SetPassword(true); // 암호화 처리

                    pyParticleList = runClass.runCorrelation(thresholdValue); // 분석

                    if (pyParticleList != null)
                    {
                        if (loadingType == LoadingType.Splash)
                            DevExpressHelper.LoadingScreen.Text($"Save Data... [{sampleName}] #{fileSeq}");
                        string[] arrColumn = new string[] { "Material", "Row", "Match", "Coordinates" };
                        System.Data.DataTable dt_particle = new Helpers.PythonDataFormat().pyListToTable(pyParticleList, arrColumn);
                        _model.saveParticle(dt_particle, fileSeq, anlySeq, analyzeType);

                        if (loadingType == LoadingType.Splash)
                            DevExpressHelper.LoadingScreen.Text($"Calculation Length... [{sampleName}] #{fileSeq}");
                        pyParticleResult = runClass.runCalculationLengthCorrelation(); // 길이 측정

                        if(pyParticleResult != null)
                        {
                            string[] arrColumnResult = new string[] { "Material", "Size", "Area", "CentX", "CentY", "Length", "Width", "MatchMax", "MatchMin", "MatchAvg", "PointLocs", "PointSeqs", "PointLocRep" };
                            System.Data.DataTable dt_result = new Helpers.PythonDataFormat().pyListToTable(pyParticleResult, arrColumnResult);
                            _model.saveParticleResult(dt_result, fileSeq, anlySeq, analyzeType);
                            return true;
                        }
                        else
                        {
                            throw new Exception("runCalculationLengthCorrelation method fail");
                        }

                    }
                    else
                    {
                        // Library Searching 중단 Msg
                        Console.WriteLine("Library searching compulsory termination success");
                        return false;
                    }

                }
            }
            catch(Exception ex)
            {
                //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), ex.Message, LogLevel.Warning);
                _logger.Log(LogLevel.Error, _logNumber, ex);
                return false;
            }
        
        }
        public PyList getMapData(string mapFilePath)
        {
            try
            {
                dynamic dynamicInstance = null;
                using (Py.GIL())
                {
                    // python code 실행
                    string pythonFilePath = System.IO.Path.Combine(GlobalVariable.PYCODE_DIR, "extractMapManager", "mapExtractor.py");
                    dynamicInstance = runPython(pythonFilePath);

                    var runClass = dynamicInstance.MapExtractor(mapFilePath);
                    PyList data = runClass.getArray();
                    return data;
                }
            }
            catch (Exception ex)
            {
                //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), ex.Message, LogLevel.Warning);
                _logger.Log(LogLevel.Error, _logNumber, ex);
                return null;
            }
        }

        public OpenCvSharp.Mat getImageMat(string mapFilePath)
        {
            try
            {
                dynamic dynamicInstance = null;
                using (Py.GIL())
                {
                    // python code 실행
                    string pythonFilePath = System.IO.Path.Combine(GlobalVariable.PYCODE_DIR, "extractMapManager", "mapExtractor.py");
                    dynamicInstance = runPython(pythonFilePath);

                    var runClass = dynamicInstance.MapExtractor(mapFilePath);
                    PyObject objectData = runClass.getVideoImage();
                    return new PythonDataFormat().PyObjectToMat(objectData);
                }
            }
            catch (Exception ex)
            {
                //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), ex.Message, LogLevel.Warning);
                _logger.Log(LogLevel.Error, _logNumber, ex);
                return null;
            }
        }
        public PyList getImageData(string mapFilePath)
        {
            try
            {
                dynamic dynamicInstance = null;
                using (Py.GIL())
                {
                    // python code 실행
                    string pythonFilePath = System.IO.Path.Combine(GlobalVariable.PYCODE_DIR, "extractMapManager", "mapExtractor.py");
                    dynamicInstance = runPython(pythonFilePath);

                    var runClass = dynamicInstance.MapExtractor(mapFilePath);
                    PyList data = runClass.getVideoImage();
                    return data;
                }
            }
            catch (Exception ex)
            {
                //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), ex.Message, LogLevel.Warning);
                _logger.Log(LogLevel.Error, _logNumber, ex);
                return null;
            }
        }

        //public PyList getEnviSpectrumData(string fileSeq, int posX, int posY)
        //{
        //    dynamic dynamicInstance = null;
        //    using (Py.GIL())
        //    {
        //        // python code 실행
        //        string pythonFilePath = System.IO.Path.Combine(GlobalVariable.PYCODE_DIR, "csharpWrapper", "enviImageCSharp.py");
        //        dynamicInstance = PythonExecute.Instance.runPython(pythonFilePath);

        //        int fileIdx = Convert.ToInt32(fileSeq) - 1;
        //        var runClass = dynamicInstance.EnviImageCSharp(fileIdx);

        //        string hdrFilePath = EnviManager.hdrFilePath[fileIdx];
        //        string datFilePath = EnviManager.dataFilePath[fileIdx];

        //        // blackboard pyobject
        //        runClass.loadEnviData(hdrFilePath, datFilePath, null);
        //        return runClass.getEnviSpectrumList(posX, posY);
        //    }
        //}


        //public bool AIPrint(string materialName)
        //{
        //    bool isReturn = true;
        //    dynamic dynamicInstance = null;
        //    using (Py.GIL())
        //    {
        //        // python code 실행
        //        string pythonFilePath = System.IO.Path.Combine(GlobalVariable.PYCODE_DIR, "csharpWrapper", "analyzeCSharp.py");
        //        dynamicInstance = runPython(pythonFilePath);

        //        // def processPlotAnalyzeAI(self, materialName = ""):
        //        var runClass = dynamicInstance.AnalyzeCSharp(GlobalVariable.PYWORK_DIR);
        //        var returnval = runClass.processPlotAnalyzeAI(materialName);
        //        //var returnval = runClass.showPlotAnalyzeAI(materialName);
        //    }
        //    return isReturn;
        //}

        //public bool CorrelationPrint(string materialName)
        //{
        //    bool isReturn = true;
        //    dynamic dynamicInstance = null;
        //    using (Py.GIL())
        //    {
        //        // python code 실행
        //        string pythonFilePath = System.IO.Path.Combine(GlobalVariable.PYCODE_DIR, "csharpWrapper", "analyzeCSharp.py");
        //        dynamicInstance = runPython(pythonFilePath);

        //        var runClass = dynamicInstance.AnalyzeCSharp(GlobalVariable.PYWORK_DIR);
        //        var returnval = runClass.processPlotCorrelation(materialName);
        //    }
        //    return isReturn;
        //}

        internal void closePythonExecute()
        {
            System.Diagnostics.Process[] processList = System.Diagnostics.Process.GetProcessesByName("pythonw");
            if (processList.Length > 0) { System.Console.WriteLine("pythonw process kill (count: " + processList.Length + ")"); }
            foreach (var item in processList) { item.Kill(); }
        }
    }
}
