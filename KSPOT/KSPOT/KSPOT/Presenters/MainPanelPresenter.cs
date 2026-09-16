using KSPOT.Helpers;
using KSPOT.Models;
using KSPOT.Test;
using KSPOT.Views.Abstract;
using KSPOT.Views.Concrete;
using System;
using System.Data;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraReports.UI;
using DevExpress.XtraEditors;

namespace KSPOT.Presenters
{
    class MainPanelPresenter
    {
        private readonly IMainPanelView _view;
        private MainPanelModel _model;
        private LogSingleton _logger;

        private MainImageView mainImageView;
        private ThemeListView themeListView;
        private SampleListView sampleListView;
        internal VisualPrintView visualPrintView;
        private AnalysisDataView analysisView;
        private AnalysisDataView correlationView;

        // Go Forward 관련
        private AnalyzeType _analyzeType;
        private string _anlySeq;
        private double _thresholdValue;

        public MainPanelPresenter(IMainPanelView view)
        {
            _view = view;

            Setup();
            WireViewEvents();
        }

        #region Settings
        private void Setup()
        {
            InstanceSetting();
        }

        private void InstanceSetting()
        {
            // model
            _model = new MainPanelModel();
            _logger = LogSingleton.Instance;

            // Subview Load
            mainImageView = new MainImageView();
            themeListView = new ThemeListView();
            //projectListView = new ProjectListView();
            visualPrintView = new VisualPrintView();
            //analysisView = new AnalysisDataView(AnalyzeType.AI);
            //correlationView = new AnalysisDataView(AnalyzeType.PS);

            // Start ProjectList
            //Helpers.UI.BarManager.initTitleBar(_view.barTitle);
            //_view_ProjectMenuEvent(null, null);
            //_view_HomeMenuEvent(null, null);
            //_view_ProjectMenuEvent(null, null);
            _view_ThemeMenuEvent(null, null);
        }
        #endregion

        #region Events
        private void WireViewEvents()
        {
            // MainPresenter Event
            _view.LoadView += _view_LoadView;
            _view.ContentViewAdded += _view_ContentViewAdded;
            _view.ContentViewRemoved += _view_ContentViewRemoved;

            // MenuBar Evnet
            //Helpers.UI.BarManager.clearEvent(ProgramStep.Initialize);
            //Helpers.UI.BarManager.BarItemEvent11 += _view_BarItem11;
            //Helpers.UI.BarManager.BarItemEvent211 += _view_BarItem211; // Run > Analyze Single Spec. > Analyze By AI
            //Helpers.UI.BarManager.BarItemEvent212 += _view_BarItem212; // Run > Analyze Single Spec. > Analyze By Corelation
            //Helpers.UI.BarManager.BarItemEvent41 += _view_BarItem41; // Preference > Preference
            //Helpers.UI.BarManager.BarItemEvent42 += _view_BarItem42; // Preference > Standard spec.
            Helpers.UI.TopMenuManager.clearEvent(ProgramStep.Initialize);
            Helpers.UI.TopMenuManager.MenuFileOpenEvent += _view_BarItem11;
            Helpers.UI.TopMenuManager.MenuRunAIEvent += _view_BarItem211; // Run > Analyze Single Spec. > Analyze By AI
            Helpers.UI.TopMenuManager.MenuPreferenceEvent += _view_BarItem41; // Preference > Preference

            //Helpers.UI.BarManager.BarItemEvent91 += _view_BarItem91;
            //Helpers.UI.BarManager.BarItemEvent92 += _view_BarItem92;
            //Helpers.UI.BarManager.BarItemEvent93 += _view_BarItem93;
            //Helpers.UI.BarManager.BarItemEvent94 += _view_BarItem94;
            //Helpers.UI.BarManager.BarItemEvent95 += _view_BarItem95;

            // Ribbon Event
            Helpers.UI.RibbonManager.clearEvent(ProgramStep.Initialize);
            Helpers.UI.RibbonManager.RibbonHomeEvent += _view_HomeEvent;
            Helpers.UI.RibbonManager.RibbonGoBackEvent += _view_GoBackEvent;
            Helpers.UI.RibbonManager.RibbonGoForwardEvent += _view_GoForwardEvent;
            Helpers.UI.RibbonManager.MoveProjectDataListEvent += _view_MoveProjectDataListEvent;
            Helpers.UI.RibbonManager.ProjectListRefreshEvent += _view_ProjectListRefreshEvent;
            Helpers.UI.RibbonManager.RibbonOpenFileEvent += _view_BarItem11;
            Helpers.UI.RibbonManager.RibbonRunAIEvent += _view_AnalyzeAIMenuEvent;
            Helpers.UI.RibbonManager.RibbonRunLSEvent += _view_AnalyzePSMenuEvent;
            Helpers.UI.RibbonManager.RibbonPreferenceEvent += _view_BarItem41;

            Helpers.UI.RibbonManager.RibbonRunAI20Event += _view_AnalyzeAI20MenuEvent;
            Helpers.UI.RibbonManager.RibbonBatchAIButtonEvent += _view_BatchAnalyzeAIMenuEvent;
            Helpers.UI.RibbonManager.RibbonBatchLSButtonEvent += _view_BatchAnalyzeLSMenuEvent;
        }

        // MainPresenter Event
        private void _view_LoadView(object sender, EventArgs e)
        {
            
        }
        private void _view_ContentViewAdded(object sender, System.Windows.Forms.ControlEventArgs e)
        {
            
        }
        private void _view_ContentViewRemoved(object sender, System.Windows.Forms.ControlEventArgs e)
        {
            //if (e.Control.Name == visualPrintView.Name) { visualPrintView.visualPrintPresenter.threadClose(); }
            //if (e.Control.Name == analysisView.Name) { analysisView.analysisDataPresenter.CloseThread(); }
        }

        // MenuBar Evnet
        private void _view_BarItem11(object sender, EventArgs e)
        {
            //// envi file load
            //if (visualPrintView.visualPrintPresenter.openEnviDialog())
            //    _view_EnviMenuEvent(sender, e);

            visualPrintView.OpenDialogEvents();
        }

        private void rcvOpendialogEvent(bool rslt)
        {
            if(rslt)
                _view_EnviMenuEvent(this, null);
        }

        private void _view_HomeEvent(object sender, EventArgs e)
        {
            //_view_HomeMenuEvent(sender, e);
            //_view_ProjectMenuEvent(sender, e);
            _view_ThemeMenuEvent(sender, e);
        }

        private void _view_BarItem211(object sender, EventArgs e)
        {
            _view_AnalyzeAIMenuEvent(sender, e);
        }
        private void _view_BarItem212(object sender, EventArgs e)
        {
            _view_AnalyzePSMenuEvent(sender, e);
        }
        private void _view_BarItem41(object sender, EventArgs e)
        {
            new PreferenceForm().ShowDialog();
        }
        private void _view_BarItem42(object sender, EventArgs e)
        {
            new LibraryView().ShowDialog();
        }
        private void _view_BarItem51(object sender, EventArgs e)
        {
            //new ResultReportView().ShowPreview();
        }
        private void _view_BarItem52(object sender, EventArgs e)
        {
            //
        }
        private void _view_BarItem91(object sender, EventArgs e)
        {
            GlobalVariable.dataSeq = "2";
            GlobalVariable.anlySeq = "1";
            //ResultReportSettingView form = new ResultReportSettingView(AnalyzeType.AI);
            //form.ShowDialog();
            //new Helpers.ReportManager().loadResultReport(AnalyzeType.AI).ShowPreview();
            new Helpers.ReportManager().showResultReport(AnalyzeType.AI);
        }
        private void _view_BarItem92(object sender, EventArgs e)
        {
            //DevExpress.XtraEditors.XtraForm form = new DevExpress.XtraEditors.XtraForm();
            //form.Controls.Add(new Test.EnviHeatmap());
            //form.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            //form.ShowDialog();
        }
        private void _view_BarItem93(object sender, EventArgs e)
        {
            //DevExpress.XtraEditors.XtraForm form = new DevExpress.XtraEditors.XtraForm();
            //form.Controls.Add(new Test.EnviChart());
            //form.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            //form.ShowDialog();
        }
        private void _view_BarItem94(object sender, EventArgs e)
        {
            //MapView view = new MapView();
            //view.IsMdiContainer = true;
            //view.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            //view.Show();
        }

        private void _view_BarItem95(object sender, EventArgs e)
        {
            //DashBoardView view = new DashBoardView();            
            //view.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            //view.Show();
        }

        internal void _view_HomeMenuEvent(object sender, EventArgs e)
        {
            // 현재화면 설정
            setMenuTitle(ProgramStep.Initialize);

            _view.contentPanel.Controls.Clear();
            _view.contentPanel.Controls.Add(mainImageView);
            mainImageView.Dock = System.Windows.Forms.DockStyle.Fill;
            mainImageView.Show();
        }
        internal void _view_ThemeMenuEvent(object sender, EventArgs e)
        {
            try
            {
                DevExpressHelper.Loading.Open();
                DevExpressHelper.Loading.Text("Load project list");
                PythonExecute.Instance.closePythonExecute();

                // 현재화면 설정
                setMenuTitle(ProgramStep.themeList);

                themeListView.ThemeListViewLoad(); // Control Add 전 작업
                _view.contentPanel.Controls.Clear();
                _view.contentPanel.Controls.Add(themeListView);
                themeListView.Dock = System.Windows.Forms.DockStyle.Fill;
                themeListView.Show();
                Helpers.UI.RibbonManager.ProjectListRefresh(sender, e);

                // Python 초기화
                PythonExecute.Instance.InitializeSystemMemory();
            }
            catch (Exception ex) { _logger.Log(LogLevel.Warning, LogNumber.ProjectView.ToInteger(), ex); }
            finally { DevExpressHelper.Loading.Close(); }
        }
        private void _view_MoveProjectDataListEvent(object sender, EventArgs e)
        {
            var dataInfo = sender as System.Data.DataRow;
            if (dataInfo != null)
            {
                int projSeq = int.Parse(dataInfo.ItemArray[0].ToString());
                try
                {
                    DevExpressHelper.Loading.Open();
                    DevExpressHelper.Loading.Text("Load data list");

                    sampleListView = new SampleListView(projSeq);
                    sampleListView.gridEnviMenuButtonEvent += _view_EnviMenuEvent;
                    sampleListView.gridEnviMenuDoubleEvent += _view_EnviMenuEvent;

                    // 현재화면 설정
                    setMenuTitle(ProgramStep.ProjectList);

                    sampleListView.SampleListViewLoad(); // Control Add 전 작업
                    _view.contentPanel.Controls.Clear();
                    _view.contentPanel.Controls.Add(sampleListView);
                    sampleListView.Dock = System.Windows.Forms.DockStyle.Fill;
                    sampleListView.Show();

                    // Python 초기화
                    PythonExecute.Instance.InitializeSystemMemory();
                }
                catch (Exception ex) { _logger.Log(LogLevel.Warning, LogNumber.SampleView.ToInteger(), ex); }
                finally { DevExpressHelper.Loading.Close(); }
            }
        }
        internal void _view_EnviMenuEvent(object sender, EventArgs e)
        {
            // moveProjectSeq 값이 없으면 중단
            if (GlobalVariable.dataSeq == null)
                return;

            try
            {
                DevExpressHelper.Loading.Open();
                DevExpressHelper.Loading.Text("Load file");

                // VisualPrint Event
                visualPrintView = new VisualPrintView();
                visualPrintView.sndOpenDialogMsg += rcvOpendialogEvent;
                
                // 실행
                if (visualPrintView.visualPrintPresenter.runVisualPrint() == true)
                {
                    // 현재화면 설정
                    setMenuTitle(ProgramStep.VisualPrint);

                    _view.contentPanel.Controls.Clear();
                    _view.contentPanel.Controls.Add(visualPrintView);
                    visualPrintView.Dock = System.Windows.Forms.DockStyle.Fill;
                    visualPrintView.Show();
                    //visualPrintView.visualPrintPresenter.initializeClickLocation(); // 초기 좌표 클릭 이벤트
                }
                else
                {
                    // 경고 혹은 log 출력
                    _logger.Log(LogLevel.Warning, LogNumber.VisualPrintView.ToInteger(), "Failed to open file");
                    sampleListView.SampleListViewLoad(); // 초기화
                }
            }
            catch (Exception ex) { _logger.Log(LogLevel.Warning, LogNumber.VisualPrintView.ToInteger(), ex); }
            finally { DevExpressHelper.Loading.Close(); }
        }
        private void _view_AnalyzeAIMenuEvent(object sender, EventArgs e)
        {
            runAnalyzeMenu(AnalyzeType.AI);
        }
        private void _view_AnalyzeAI20MenuEvent(object sender, EventArgs e)
        {
            runAnalyzeMenu(AnalyzeType.AB);
        }
        private void _view_AnalyzePSMenuEvent(object sender, EventArgs e)
        {
            runAnalyzeMenu(AnalyzeType.PS);
        }

        private void _view_BatchAnalyzeAIMenuEvent(object sender, EventArgs e)
        {
            // 예외처리
            GridView gridView = sampleListView.sampleListGridView;
            if (gridView.RowCount == 0)
            {
                XtraMessageBox.Show("There are no samples to analyze.", "notice");
                return;
            }

            try
            {
                // data sequence 입력
                string[] dataSeqs = new string[] { };
                for (int rowHandle = 0; rowHandle < gridView.RowCount; rowHandle++)
                {
                    Array.Resize(ref dataSeqs, dataSeqs.Length + 1);
                    dataSeqs[dataSeqs.Length - 1] = gridView.GetRowCellValue(rowHandle, "DATA_SEQ").ToString();
                }

                // 일괄분석 실행
                runBatchAnalyzeMenu(AnalyzeType.AI);
            }
            catch (Exception ex) { _logger.Log(LogLevel.Warning, LogNumber.RunBatchAnalysis.ToInteger(), ex); }
            finally { }
        }

        private void _view_BatchAnalyzeLSMenuEvent(object sender, EventArgs e)
        {
            try
            {
                // 예외처리
                GridView gridView = sampleListView.sampleListGridView;
                if (gridView.RowCount == 0)
                {
                    XtraMessageBox.Show("There are no samples to analyze.", "notice");
                    return;
                }

                // data sequence 입력
                string[] dataSeqs = new string[] { };
                for (int rowHandle = 0; rowHandle < gridView.RowCount; rowHandle++)
                {
                    Array.Resize(ref dataSeqs, dataSeqs.Length + 1);
                    dataSeqs[dataSeqs.Length - 1] = gridView.GetRowCellValue(rowHandle, "DATA_SEQ").ToString();
                }

                // 일괄분석 실행
                runBatchAnalyzeMenu(AnalyzeType.PS);
            }
            catch (Exception ex) { _logger.Log(LogLevel.Warning, LogNumber.RunBatchAnalysis.ToInteger(), ex); }
            finally { }
        }

        internal void _view_GoBackEvent(object sender, EventArgs e)
        {
            if (_view.contentPanel.Controls[0].Name == "AnalysisDataView")
            {
                try
                {
                    // 현재화면 설정
                    setMenuTitle(ProgramStep.VisualPrint);

                    visualPrintView.VisualPrintViewLoad();
                    _view.contentPanel.Controls.Clear();
                    _view.contentPanel.Controls.Add(visualPrintView);
                    visualPrintView.Dock = System.Windows.Forms.DockStyle.Fill;
                    visualPrintView.Show();
                    Helpers.UI.RibbonManager.enableGoForwardMenu(true);
                }
                catch (Exception ex) { _logger.Log(LogLevel.Warning, LogNumber.VisualPrintView.ToInteger(), ex); }
                finally { }
            }
            else if (_view.contentPanel.Controls[0].Name == "VisualPrintView")
            {
                try
                {
                    // 현재화면 설정
                    setMenuTitle(ProgramStep.ProjectList);

                    _view.contentPanel.Controls.Clear();
                    _view.contentPanel.Controls.Add(sampleListView);
                    sampleListView.Dock = System.Windows.Forms.DockStyle.Fill;
                    sampleListView.Show();

                    // 초기화
                    sampleListView.SampleListViewLoad();

                    // Python 초기화
                    PythonExecute.Instance.InitializeSystemMemory();
                }
                catch (Exception ex) { _logger.Log(LogLevel.Warning, LogNumber.SampleView.ToInteger(), ex); }
                finally { }
            }
        }
        private void _view_GoForwardEvent(object sender, EventArgs e)
        {
            if (_view.contentPanel.Controls[0].Name == "SampleListView")
            {
                _view_EnviMenuEvent(sender, e);
            }
            else if (_view.contentPanel.Controls[0].Name == "VisualPrintView")
            {
                runAnalysis(false, _anlySeq, _analyzeType, _thresholdValue);
            }
        }
        private void _view_ProjectListRefreshEvent(object sender, EventArgs e)
        {
            themeListView.ProjectListRefresh();
        }
        private void _view_SampleListRefreshEvent(object sender, EventArgs e)
        {
            sampleListView.SampleListViewLoad();
        }
        #endregion

        private void runAnalyzeMenu(AnalyzeType type)
        {
            try
            {
                // 데이터가 있는지 확인
                Models.AnalysisDataModel model = new Models.AnalysisDataModel();

                AnalysisSettingForm form = new AnalysisSettingForm(type);
                System.Windows.Forms.DialogResult dr = form.ShowDialog();
                if (dr == System.Windows.Forms.DialogResult.Cancel) { return; }

                // 선택정보 로드
                GlobalVariable.anlySeq = form.anlySeq;
                double thresholdValue = form.thresholdValue;
                bool isAnalysis = form.isRunAnalysis;

                // 분석정보 저장
                if (isAnalysis == true)
                    model.saveThreshold(GlobalVariable.dataSeq, GlobalVariable.anlySeq, type, thresholdValue);

                // 실행
                runAnalysis(isAnalysis, GlobalVariable.anlySeq, type, thresholdValue);

                // Go Forward 정보 저장
                _analyzeType = type;
                _anlySeq = GlobalVariable.anlySeq;
                _thresholdValue = thresholdValue;
            }
            catch (Exception ex) { _logger.Log(LogLevel.Warning, LogNumber.RunAnalysis.ToInteger(), ex); }
            finally { }
        }
        private void runAnalysis(bool isAnalyze, string anlySeq, AnalyzeType analyzeType, double thresholdValue)
        {
            // UserControl 설정
            AnalysisDataView view = null;
            try
            {
                if (analyzeType == AnalyzeType.AI || analyzeType == AnalyzeType.AB)
                {
                    analysisView = new AnalysisDataView(analyzeType);
                    view = analysisView;
                }
                else if (analyzeType == AnalyzeType.PS)
                {
                    correlationView = new AnalysisDataView(AnalyzeType.PS);
                    view = correlationView;
                }
            }
            catch (Exception ex) { _logger.Log(LogLevel.Warning, LogNumber.AnalysisView.ToInteger(), ex); }
            finally { }

            // 분석 및 화면 전환
            try
            {
                DevExpressHelper.LoadingScreen.Open();
                bool returnVal = view.analysisDataPresenter.runTaskAnalyze(thresholdValue, isAnalyze);
                if (returnVal)
                {
                    _view.contentPanel.Controls.Clear();
                    _view.contentPanel.Controls.Add(view);
                    view.Dock = System.Windows.Forms.DockStyle.Fill;
                    view.Show();

                    // 현재화면 설정
                    setMenuTitle(ProgramStep.AnalysisData, anlySeq, analyzeType);
                }
            }
            catch (Exception ex) { _logger.Log(LogLevel.Warning, LogNumber.RunAnalysis.ToInteger(), ex); }
            finally { DevExpressHelper.LoadingScreen.Close(); }
        }
        //private bool runBatch(bool isAnalyze, string anlySeq, AnalyzeType analyzeType, double thresholdValue)
        //{
        //    // UserControl 설정
        //    AnalysisDataView view = null;
        //    if (analyzeType == AnalyzeType.AI || analyzeType == AnalyzeType.AB)
        //    {
        //        analysisView = new AnalysisDataView(analyzeType);
        //        view = analysisView;
        //    }
        //    else if (analyzeType == AnalyzeType.PS)
        //    {
        //        correlationView = new AnalysisDataView(analyzeType);
        //        view = correlationView;
        //    }

        //    DevExpressHelper.LoadingScreen.Open();
        //    bool returnVal = view.analysisDataPresenter.runBatchAnalyze(thresholdValue, isAnalyze);
        //    DevExpressHelper.LoadingScreen.Close();

        //    return returnVal;
        //}
        private void runBatchAnalyzeMenu(AnalyzeType type)
        {
            try
            {
                // Batch form 실행
                int projSeq = sampleListView.themeSeq;
                AnalysisBatchForm form = new AnalysisBatchForm(projSeq, type);
                form.ShowDialog();

                // Batch form 실행 결과
                if (form.isBatchAnalysis == true)
                    sampleListView.SampleListViewLoad();
            }
            catch (Exception ex) { _logger.Log(LogLevel.Warning, LogNumber.RunBatchAnalysis.ToInteger(), ex); }
            finally { }
        }

        private void setMenuTitle(ProgramStep step, string anlySeq = "1", AnalyzeType type = AnalyzeType.AI)
        {
            PythonExecute.Instance.closePythonExecute();

            // 변수 설정
            string bottomText = "";

            // 상단 메뉴버튼
            //Helpers.UI.BarManager.enableButtonMenu(step);
            Helpers.UI.TopMenuManager.enableButtonMenu(step);
            Helpers.UI.RibbonManager.enableButtonMenu(step);

            // 상단 타이틀
            if (step == ProgramStep.Initialize) { }
            else if (step == ProgramStep.themeList)
            {
                // 데이터베이스 관련 최초 알림창 실행
                if (string.IsNullOrEmpty(Helpers.Database.SQLiteCopyDB.alertText) == false)
                    bottomText = Helpers.Database.SQLiteCopyDB.alertText;
            }
            else if (step == ProgramStep.ProjectList)
            {
                // title 설정
                DataTable dt_info = _model.loadThemeInfo(sampleListView.themeSeq);
                bottomText = $"[{dt_info.Rows[0]["PROJ_NM"].ToString()}]";
                sampleListView.dockPanelDataList.Text = $"Sample list of {bottomText} project";
            }
            else if (step == ProgramStep.VisualPrint)
            {
                // title 설정
                DataTable dt_info = _model.loadDataInfo(GlobalVariable.dataSeq);
                bottomText = $"[{dt_info.Rows[0]["PROJ_NM"]}] → [{dt_info.Rows[0]["DATA_NM"]}]";
                visualPrintView.dockPanelImageView.Text = $"Original hyperspectral image {bottomText}";
            }
            else if (step == ProgramStep.AnalysisData)
            {
                // title 설정
                DataTable dt_info = _model.loadAnalysisInfo(GlobalVariable.dataSeq, anlySeq, type);
                if (dt_info.Rows.Count == 0)
                    return;

                if (type == AnalyzeType.AI || type == AnalyzeType.AB)
                {
                    analysisView.dockPanelPlotView.Text = $"Analyzed hyperspectral image [{dt_info.Rows[0]["PROJ_NM"]}] → [{dt_info.Rows[0]["DATA_NM"]}]";
                    analysisView.dockPanelGridView.Text = $"Particle analysis result table [{dt_info.Rows[0]["ANLY_NM"]}] [Threshold: {dt_info.Rows[0]["THRESHOLD"]}]";
                    bottomText = $"[{dt_info.Rows[0]["PROJ_NM"]}] → [{dt_info.Rows[0]["DATA_NM"]}] → {dt_info.Rows[0]["ANLY_NM"]} [Threshold: {dt_info.Rows[0]["THRESHOLD"]}]";
                }
                if (type == AnalyzeType.PS)
                {
                    correlationView.dockPanelPlotView.Text = $"Analyzed hyperspectral image [{dt_info.Rows[0]["PROJ_NM"]}] → [{dt_info.Rows[0]["DATA_NM"]}]";
                    correlationView.dockPanelGridView.Text = $"Particle analysis result table [{dt_info.Rows[0]["ANLY_NM"]}] [Threshold: {dt_info.Rows[0]["THRESHOLD"]}]";
                    bottomText = $"[{dt_info.Rows[0]["PROJ_NM"]}] → [{dt_info.Rows[0]["DATA_NM"]}] → {dt_info.Rows[0]["ANLY_NM"]} [Threshold: {dt_info.Rows[0]["THRESHOLD"]}]";
                }
            }

            // 하단 상태바
            //Helpers.UI.BarManager.visibleTopMenu(true);
            Helpers.UI.TopMenuManager.visibleTopMenu(true);
            Helpers.UI.BarStatusManager.visibleStatusLabel(true); // ui 초기화
            Helpers.UI.BarStatusManager.showStatusLabel(bottomText); // barTitle 작성
        }
    }
}
