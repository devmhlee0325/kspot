using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using System.Data;
using System.IO;

using DevExpress.XtraEditors;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraCharts.Heatmap;
using DevExpress.XtraCharts;
using DevExpress.Utils.Layout;

using Python.Runtime;

using KSPOT.Helpers;
using KSPOT.Models;
using KSPOT.Views.Abstract;
using KSPOT.Views.Concrete;

namespace KSPOT.Presenters
{
    class VisualPrintPresenter
    {
        private readonly IVisualPrintView _view;
        private VisualOpenCvHeatmapView[] visualOpenCvHeatmapView = new VisualOpenCvHeatmapView[10];
        private SpectrumView[] spectrumView = new SpectrumView[10];

        private VisualPrintModel _model;
        private LogSingleton _logger;
        private int _logNumber = LogNumber.VisualPrintPresenter.ToInteger();
        private List<float[]>[] _envi2DList = new List<float[]>[10];
        private OpenCvSharp.Mat[] _mosaicMatList = new OpenCvSharp.Mat[10];
        //private EnviHeaderStruct[] _enviStructs;
        //private int xPoint = 34;
        //private int yPoint = 47;

        public VisualPrintPresenter(IVisualPrintView view)
        {
            _view = view;

            try
            {
                DevExpressHelper.Loading.Open();
                DevExpressHelper.Loading.Text("Open file");
                Setup();
                WireViewEvents();
            }
            catch (Exception ex) { _logger.Log(LogLevel.Warning, _logNumber, ex); }
            finally { DevExpressHelper.Loading.Close(); }
        }

        #region Settings
        private void Setup()
        {
            InstanceSetting();
            TabPageSetting();
        }

        private void InstanceSetting()
        {
            _model = new VisualPrintModel();
            _logger = LogSingleton.Instance;
        }

        private void TabPageSetting()
        {
            //var tabPage = _view.navigationTabPage;
        }
        #endregion

        #region Events
        private void WireViewEvents()
        {
            // VisualPrint Event
            _view.LoadView += _view_LoadView;
            _view.ResizePanelEvent += _view_ResizePanel;
            //_view.LoadMosaicEvent += _view_LoadMosaicEvent;
            _view.OpenDialogEvent += _view_OpenDialogEvent;
            //_view.LoadEnviEvent += _view_LoadEnviEvent;
            _view.TabPaneChangeEvent += _view_TabPaneChangeEvent;

            // 전역 이벤트 초기화
            //Helpers.UI.TopMenuManager.clearEvent(ProgramStep.VisualPrint);
            //Helpers.UI.RibbonManager.clearEvent(ProgramStep.VisualPrint);

            // 전역 이벤트 선언
            Helpers.UI.TopMenuManager.MenuPreferenceEvent += _view_OpenPreferenceEvent;
            Helpers.UI.RibbonManager.RibbonPreferenceEvent += _view_OpenPreferenceEvent;
        }

        private void _view_LoadView(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Load View");
        }
        internal void initializeLoadView()
        {
            // load
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Initialize");
            visualOpenCvHeatmapView[0].tablePanel1_Resize(null, null);
        }

        private void _view_ResizePanel(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Resize Panel");
        }

        private void _view_LoadMosaicEvent(object sender, ItemClickEventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Load Mosaic");
            int nowFileIdx = _view.navigationTabPage.SelectedPageIndex;
            //visualHeatmapView[nowFileIdx].visualHeatmapPresenter.loadMosaicDialog();
        }

        private void _view_OpenDialogEvent(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Open Dialog");
            string lastFileSeq = _model.loadNewFileSeq(GlobalVariable.dataSeq);

            // 예외처리
            if (lastFileSeq.Equals("11"))
            {
                // 추가할 수 있는 파일의 최대값을 초과했습니다. 파일은 최대 10개까지 추가할 수 있습니다
                // You have exceeded the maximum limit for additional files. You can add up to a maximum of 10 files.
                XtraMessageBox.Show("You have exceeded the maximum limit for additional files. You can add up to a maximum of 10 files.", "notice");
                return;
            }

            openEnviDialog(lastFileSeq);
        }
        private void _view_OpenPreferenceEvent(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Open Preference");
            //PreferenceForm preferenceForm = new PreferenceForm();
            //preferenceForm.ShowDialog();

            // Preference 창이 끝난 뒤 실행 (현재 이 창이 실행중이면)
            if (_view.visualPrintView.Parent != null)
            {
                if (PreferenceForm.isCloseReload == false)
                    return;
                
                // 초기화
                initializeEnviHeatmap();
                initializeLoadView();
            }
        }

        //private void _view_LoadEnviEvent(object sender, EventArgs e)
        //{
        //    initializeEnviInfo();
        //}

        private void _view_TabPaneChangeEvent(object sender, EventArgs e)
        {
            TabPane pane = sender as TabPane;
            string fileSeq = (pane.SelectedPageIndex + 1).ToString();
            int fileIdx = pane.SelectedPageIndex;

            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Tab Pane Change");
            // file 별 spectrum 출력
            _view.spectrumPanel.Controls.Clear();
            _view.spectrumPanel.Controls.Add(spectrumView[fileIdx]);
            spectrumView[fileIdx].Dock = DockStyle.Fill;

            // envi 정보 출력
            showEnviInfo(fileSeq);
        }
        #endregion

        private static void setFilePath(string hdrPath, string dataPath, string fileSeq)
        {
            int fileIdx = Convert.ToInt32(fileSeq) - 1;
            //Helpers.EnviManager.hdrFilePath[fileIdx] = hdrPath;
            //Helpers.EnviManager.dataFilePath[fileIdx] = dataPath;
            DataFileManager.headerFilePath.Add(hdrPath);
            DataFileManager.dataFilePath.Add(dataPath);
        }

        public bool runVisualPrint()
        {
            bool isEnviInfo = initializeEnviInfo();
            if (isEnviInfo == true)
                isEnviInfo = initializeEnviHeatmap();
            //_model.updateLoadDate(GlobalVariable.)
            return isEnviInfo;
        }

        //public void initializeClickLocation()
        //{
        //    int nowFileIdx = _view.navigationTabPage.SelectedPageIndex;
        //    string fileSeq = (nowFileIdx + 1).ToString();
        //    EnviHeaderStruct structs = new DataFileManager().loadEnviInfo(GlobalVariable.dataSeq, fileSeq);

        //    int _enviWidth = Convert.ToInt32(structs.samples) / 2;
        //    int _enviHeight = Convert.ToInt32(structs.lines) / 2;

        //    // 중앙 좌표 spectrum 표기
        //    OpenCvSharp.Point centerPoint = new OpenCvSharp.Point(_enviWidth, _enviHeight);
        //    Rectangle newAngle = new Rectangle(0, 0, _enviWidth, _enviHeight);
        //    visualOpenCvHeatmapView[0].showMultipleDrawPoint(1,centerPoint, Rectangle.Empty);
        //    visualOpenCvHeatmapView[0].showMultipleDrawPoint(2,centerPoint, Rectangle.Empty);
        //}

        // Load Envi
        private bool initializeEnviInfo()
        {
            // 초기화
            //Helpers.UI.BarManager.visibleTitle(true); // ui 초기화 > MainPanelPresenter _view_EnviMenuEvent 에서 실행
            Helpers.DataFileManager.initializeFilePath(); // path 초기화

            bool isLoad = false;
            System.Data.DataTable dt = _model.loadFileList(GlobalVariable.dataSeq);
            for (int row = 0; row < dt.Rows.Count; row++)
            {
                //string hdrFilePath = System.IO.Path.Combine(dt.Rows[row]["FILE_DIR"].ToString(), dt.Rows[row]["FILE_NM"].ToString() + ".hdr");
                //string datFilePath = System.IO.Path.Combine(dt.Rows[row]["FILE_DIR"].ToString(), dt.Rows[row]["FILE_NM"].ToString() + ".dat");
                string hdrFilePath = new DataFileManager().findHdrFilePath(dt.Rows[row]["FILE_DIR"].ToString(), dt.Rows[row]["FILE_NM"].ToString());
                string datFilePath = new DataFileManager().findDatFilePath(dt.Rows[row]["FILE_DIR"].ToString(), dt.Rows[row]["FILE_NM"].ToString());
                string fileSeq = dt.Rows[row]["FILE_SEQ"].ToString();

                // 특정 경로에 파일이 있는 지 확인
                // 파일이 있으면 진행
                if (System.IO.File.Exists(hdrFilePath) == true && System.IO.File.Exists(datFilePath) == true)
                {
                    setFilePath(hdrFilePath, datFilePath, fileSeq);
                    isLoad = true;
                }
            }

            // 파일이 있는 경우 정상 종료
            if (isLoad == true)
                return isLoad;

            // 파일이 없거나 데이터가 없으면 Dialog 진행
            XtraMessageBox.Show("There are no registered files, or there is an issue with the path. Please check the files.", "notice");
            _model.clearAllFiles(GlobalVariable.dataSeq);
            return openEnviDialog("1");
        }

        private bool initializeEnviHeatmap()
        {
            bool isLoad = true;

            try
            {
                DevExpressHelper.Loading.Open();

                _view.navigationTabPage.Pages.Clear();

                // load heatmap
                System.Data.DataTable dt = _model.loadFileList(GlobalVariable.dataSeq);
                DataFileManager.enviStructs = new EnviHeaderStruct[dt.Rows.Count];
                for (int row = 0; row < dt.Rows.Count; row++)
                {
                    DevExpressHelper.Loading.Text("Load file #" + (row + 1).ToString());
                    string fileSeq = dt.Rows[row]["FILE_SEQ"].ToString();
                    DataFileManager.enviStructs[row] = new DataFileManager().loadEnviInfo(GlobalVariable.dataSeq, fileSeq);
                    showEnviHeatmap(fileSeq);
                }

                // envi header file 확인
                bool isEnviLocation = true;
                for (int row = 0; row < dt.Rows.Count; row++)
                {
                    string fileSeq = dt.Rows[row]["FILE_SEQ"].ToString();
                    //if (new DataFileManager().isEnviLocationInfo(DataFileManager.enviStructs[row], GlobalVariable.dataSeq, fileSeq) == false)
                    if (new DataFileManager().isEnviLocationInfo(DataFileManager.getEnviStruct(fileSeq), GlobalVariable.dataSeq, fileSeq) == false)
                        isEnviLocation = false;
                }
                // header 파일의 일부 정보가 누락되었습니다. 정확한 좌표가 표시되지 않을 수 있습니다
                if (isEnviLocation == false)
                    XtraMessageBox.Show("Some information in the header file is missing. The coordinates may not be displayed accurately.", "notice");

                // envi 정보 출력 초기화
                //showEnviInfo();
                _view_TabPaneChangeEvent(_view.navigationTabPage, null);
            }
            catch (System.IO.EndOfStreamException ex)
            {
                _logger.Log(LogLevel.Warning, _logNumber, ex);
                XtraMessageBox.Show("There are corrupted files, so the data cannot be displayed.", "notice");
                isLoad = false;
            }
            catch (Exception ex) { _logger.Log(LogLevel.Warning, _logNumber, ex); isLoad = false; }
            finally { DevExpressHelper.Loading.Close(); }

            return isLoad;
        }

        private void showEnviHeatmap(string fileSeq)
        {
            // file index
            int fileIdx = Convert.ToInt32(fileSeq) - 1;

            // Spectrum Initialize
            spectrumView[fileIdx] = new SpectrumView();

            // Heatmap Initialize
            visualOpenCvHeatmapView[fileIdx] = new VisualOpenCvHeatmapView(fileSeq, spectrumView[fileIdx]);

            // EnviHeaderStruct Initialize
            EnviHeaderStruct structs = DataFileManager.getEnviStruct(fileSeq);

            // zplot 표시 여부
            //string opticalProperty = structs.zplot_type.ToLower();
            //if (opticalProperty.Contains(ZPlotType.Unknown.ToDescription().ToLower()))
            //    spectrumView[fileIdx].zplotBar.Visible = true;

            // zplot 변환 이벤트
            spectrumView[fileIdx].sndZPlotChangedEvent += (sender, e) =>
            {
                string zPlotType = spectrumView[fileIdx].zplotBarEditComboBox.EditValue.ToString();
                DataFileManager.enviStructs[fileIdx].zplot_type = zPlotType;
            };

            // 데이터가 존재하는지 확인
            //if (PythonExecute.Instance.envi3DDatas.Length > fileIdx)
            //{
            //    // 데이터 호출
            //    int nowBandIndex = 0; // test 값
            //    Python.Runtime.PyList envi3DData = PythonExecute.Instance.envi3DDatas[fileIdx];
            //    _envi2DList[fileIdx] = new PythonDataFormat().pyListTo2DList(envi3DData, nowBandIndex);
            //}
            //else
            //{
            //    // 데이터 호출
            //    int nowBandIndex = 0; // test 값
            //    Models.VisualHeatmapModel _model = new Models.VisualHeatmapModel();

            //    PyList pyList = _model.loadEnviData(fileSeq);
            //    _envi2DList[fileIdx] = new PythonDataFormat().pyListTo2DList(pyList, nowBandIndex);
            //}

            // TabPage Add
            TabNavigationPage page = new TabNavigationPage();
            _view.navigationTabPage.Pages.Add(page);
            _view.navigationTabPage.Pages[fileIdx].Controls.Add(visualOpenCvHeatmapView[fileIdx]);
            _view.navigationTabPage.Pages[fileIdx].PageVisible = true;
            _view.navigationTabPage.Pages[fileIdx].Caption = $"[#{fileSeq}] {structs.file_name}"; // tab 이름

            int nowBandIndex = 0; // test 값
            _envi2DList[fileIdx] = new DataFileManager().loadEnvi2dData(structs, GlobalVariable.dataSeq, fileSeq, nowBandIndex);
            _mosaicMatList[fileIdx] = new DataFileManager().loadMapImageMat(structs, GlobalVariable.dataSeq, fileSeq);

            visualOpenCvHeatmapView[fileIdx].Dock = DockStyle.Fill;
            visualOpenCvHeatmapView[fileIdx].showHeatmap(_envi2DList[fileIdx], _mosaicMatList[fileIdx]);
        }

        // Open Envi Dialog
        internal bool openEnviDialog(string fileSeq)
        {
            // file index
            int fileIdx = Convert.ToInt32(fileSeq) - 1;

            // envi open
            bool openFlag = false;
            if (DialogManager.openEnviDialog(GlobalVariable.dataSeq, fileSeq))
            {
                DevExpressHelper.Loading.Open();
                int maxIndex = _model.loadFileMaxIndex(GlobalVariable.dataSeq);
                for (int row = fileIdx; row < maxIndex; row++)
                {
                    try
                    {
                        DevExpressHelper.Loading.Text("Load file #" + (row + 1).ToString());
                        //Array.Resize(ref DataFileManager.enviStructs, DataFileManager.enviStructs.Length + 1);
                        //DataFileManager.enviStructs[row] = new DataFileManager().loadEnviInfo(GlobalVariable.dataSeq, fileSeq);
                        DataFileManager.addEnviHeaderStruct(new DataFileManager().loadEnviInfo(GlobalVariable.dataSeq, fileSeq));
                        showEnviHeatmap((row + 1).ToString());
                        openFlag = true;
                    }
                    catch (Exception ex) { _logger.Log(LogLevel.Warning, _logNumber, ex); }
                }                
                DevExpressHelper.Loading.Close();
            }
            return openFlag;
        }

        private void showEnviInfo(string fileSeq)
        {
            // file index
            int fileIdx = Convert.ToInt32(fileSeq) - 1;

            //EnviHeaderStruct structs = new DataFileManager().loadEnviInfo(GlobalVariable.dataSeq, fileSeq);
            //EnviHeaderStruct structs = DataFileManager.enviStructs[fileIdx];
            EnviHeaderStruct structs = DataFileManager.getEnviStruct(fileSeq);
            if (structs.file_name != null)
            {
                // 파일내용 표기
                //_view.textEdit_Filename.Text = structs.file_name + ".hdr";
                //_view.textEdit_Binary.Text = structs.file_name + ".dat";
                _view.textEdit_Filename.Text = new DataFileManager().findHdrFileName(Path.GetDirectoryName(structs.file_directory), structs.file_name);
                _view.textEdit_Binary.Text = new DataFileManager().findDatFileName(Path.GetDirectoryName(structs.file_directory), structs.file_name);
                _view.memoEdit_Directory.Text = structs.file_directory;
                _view.textEdit_Samples.Text = structs.samples.ToString();
                _view.textEdit_Lines.Text = structs.lines.ToString();
                _view.textEdit_Bands.Text = structs.bands.ToString();
                _view.textEdit_WavelengthUnits.Text = structs.wavelength_units;
                _view.textEdit_ZPlot.Text = structs.zplot_type;
                _view.textEdit_PixelSize.Text = structs.pixel_size;
                _view.memoEdit_Description.Text = structs.description;
            }
            else
            {
                // 값 없는 경우 초기화
                _view.textEdit_Filename.Text = "";
                _view.textEdit_Binary.Text = "";
                _view.memoEdit_Directory.Text = "";
                _view.textEdit_Samples.Text = "";
                _view.textEdit_Lines.Text = "";
                _view.textEdit_Bands.Text = "";
                _view.textEdit_WavelengthUnits.Text = "";
                _view.textEdit_ZPlot.Text = "";
                _view.textEdit_PixelSize.Text = "";
                _view.memoEdit_Description.Text = "";
            }
        }
    }
}
