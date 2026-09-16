using DevExpress.Data;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraReports.UI;
using KSPOT.Helpers;
using KSPOT.Models;
using KSPOT.Views.Abstract;
using KSPOT.Views.Concrete;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Windows.Forms;
using System.Data;
using DevExpress.XtraEditors;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Columns;
using static DevExpress.XtraEditors.BaseCheckedListBoxControl;
using OpenCvSharp;
using System.IO;
using KSPOT.Helpers.OpenCv;

namespace KSPOT.Presenters
{
    class AnalysisDataPresenter
    {
        private readonly IAnalysisDataView _view;
        internal AnalysisDataModel _model;
        private LogSingleton _logger;
        private int _logNumber = LogNumber.AnalysisPresenter.ToInteger();

        private AnalyzeType _analyzeType;
        private int _enviFileIndex = -1;
        private int _materialIndex = -1;
        //private DataTable _dt_cdmst;

        internal bool isBaseline { get; set; } = true;


        private OpenCvPanel _subPanel;
        private SpectrumView spectrumView;
        private AnalysisResultDetectedView _resultDetectedView;
        string[] particleSeqs = null;

        public AnalysisDataPresenter(IAnalysisDataView view, AnalyzeType type)
        {
            _view = view;
            _analyzeType = type;

            try
            {
                DevExpressHelper.Loading.Open();
                DevExpressHelper.Loading.Text("Open analyze");
                Setup();
                WireViewEvents();
            }
            catch (Exception ex) { _logger.Log(Helpers.LogLevel.Warning, _logNumber, ex); }
            finally { DevExpressHelper.Loading.Close(); }
        }

        #region Settings
        private void Setup()
        {
            InstanceSetting();
            initalizeAnalysisResultDetectedView();
        }

        private void InstanceSetting()
        {
            _model = new AnalysisDataModel();
            _logger = LogSingleton.Instance;
            //_dt_cdmst = _model.loadCodeMaster("MTRL_CLS");

            _view.diagramMenuBar = new DiagramMenuBar();
            _view.diagramMenuBar.InputPointBar.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            _view.diagramMenuBar.BtnAngleFix.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            _view.diagramMenuBar.BtnAreaSelect.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            _view.diagramMenuBar.BtnSave.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            _view.diagramMenuBar.BtnSaves.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            //_view.diagramMenuBar.TransparencyBar.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            _view.diagramMenuBar.ColorTransChanged += ParticleColorTransparentChanged;
            _view.diagramMenuBar.sndInputDrawPoint += rcvInputDrawPoint;
            _view.diagramMenuPanel.Controls.Add(_view.diagramMenuBar);
            _view.diagramMenuBar.Dock = DockStyle.Fill;

            spectrumView = new SpectrumView();
            _view.spectrumPanel.Controls.Clear();
            _view.spectrumPanel.Controls.Add(spectrumView);
            spectrumView.Dock = DockStyle.Fill;

            // convert background button
            changeBackgroundButton(_view.convertBackImgState);
        }

        #endregion

        #region Events
        private void WireViewEvents()
        {
            _view.LoadView += _view_LoadView;
            _view.EnviFileSelectEvent += _view_EnviFileBoxEvent;
            _view.MaterialSelectEvent += _view_MaterialBoxEvent;
            _view.ConvertViedioImageEvent += _view_ConvertViedioImageEvent;
            _view.ConvertHeatmapEvent += _view_ConvertHeatmapEvent;
            _view.ConvertNoneImageEvent += _view_ConvertNoneImageEvent;
            _view.toolStripMenuValueEditEvent += _view_toolStripMenuValueEditEvent;
            _view.toolStripMenuCellMergeEvent += _view_toolStripMenuCellMergeEvent;
            _view.toolStripMenuCellDeleteEvent += _view_toolStripMenuCellDeleteEvent;
            _view.toolStripMenuPointEvent += _view_toolStripMenuPointEvent;
            _view.toolStripMenuZoomEvent += _view_toolStripMenuZoomEvent;
            _view.toolStripMenuRulerEvent += _view_toolStripMenuRulerEvent;

            _view.RowClickEvent += _view_RowClickEvent;
            _view.RowCheckEvent += _view_RowCheckEvent;
            _view.RowCellClickEvent += _view_RowCellClickEvent;
            _view.PlotResizeEvent += _view_ResizePlotEvent;
            _view.ParticleTransparencyChangeEvent += _view_ParticleTransparencyChangeEvent;

            _view.diagramMenuBar.BtnHomeClick += _diagram_BtnHomeClick;
            _view.diagramMenuBar.BtnBackClick += _diagram_BtnBackClick;
            _view.diagramMenuBar.BtnForwardClick += _diagram_BtnForwardClick;
            _view.diagramMenuBar.BtnScrollMouseClick += _diagramMenu_BtnScrollMouseClick;
            _view.diagramMenuBar.BtnZoomClick += _diagramMenu_BtnZoomClick;
            _view.diagramMenuBar.BtnPointClick += _diagramMenu_BtnPointClick;
            _view.diagramMenuBar.BtnRulerClick += _diagramMenu_BtnRulerClick;
            _view.diagramMenuBar.BtnAreaSelectClick += _diagramMenu_BtnAreaSelectClick;
            _view.diagramMenuBar.BtnSaveClick += _diagramMenu_BtnSaveClick;
            _view.diagramMenuBar.sndFocusOnOffEvent += _view_rcvFocusOnOffEvent;

            // 전역 이벤트 초기화
            Helpers.UI.TopMenuManager.clearEvent(ProgramStep.AnalysisData);
            Helpers.UI.RibbonManager.clearEvent(ProgramStep.AnalysisData);

            // 전역 이벤트 선언
            Helpers.UI.TopMenuManager.MenuReportPreviewEvent += _view_OpenReportEvent;
            Helpers.UI.TopMenuManager.MenuReportPrintEvent += _view_OpenPrintEvent;
            Helpers.UI.TopMenuManager.MenuPreferenceEvent += _view_OpenPreferenceEvent;
            Helpers.UI.RibbonManager.RibbonReportEvent += _view_OpenReportEvent;
            Helpers.UI.RibbonManager.RibbonPrintEvent += _view_OpenPrintEvent;
            Helpers.UI.RibbonManager.RibbonPreferenceEvent += _view_OpenPreferenceEvent;

            //_view.imagePanel.TabIndexChanged += (sender, e) => { visibleUI(AnalyzeStep.LoadImage); DevExpressHelper.Loading.Close(); };
            //_view.spectrumPanel.TabIndexChanged += (sender, e) => { visibleUI(AnalyzeStep.LoadSpectrum); };
        }

        #region DiagramMenuBar Events
        private void _diagram_BtnHomeClick(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Diagram Menu Home");
            _subPanel.MouseChangeEvents(MouseState.Home);

            // resize plot
            _view_ResizePlotEvent(_view.imagePanel, null);
        }
        private void _diagram_BtnBackClick(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Diagram Menu Back");
            _subPanel.MouseChangeEvents(MouseState.Back);

            // resize plot
            _view_ResizePlotEvent(_view.imagePanel, null);
        }
        private void _diagram_BtnForwardClick(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Diagram Menu Forward");
            _subPanel.MouseChangeEvents(MouseState.Forward);

            // resize plot
            _view_ResizePlotEvent(_view.imagePanel, null);
        }
        private void _diagramMenu_BtnScrollMouseClick(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Diagram Menu Scroll Mouse");
            _subPanel.MouseChangeEvents(MouseState.Scroll);
        }
        private void _diagramMenu_BtnZoomClick(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Diagram Menu Zoom");
            _subPanel.MouseChangeEvents(MouseState.Zoom);
        }
        private void _diagramMenu_BtnPointClick(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Diagram Menu Point");
            _subPanel.MouseChangeEvents(MouseState.Point);
        }
        private void _diagramMenu_BtnRulerClick(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Diagram Menu Ruler");
            _subPanel.MouseChangeEvents(MouseState.Ruler);
        }

        private void _diagramMenu_BtnAreaSelectClick(object sender, EventArgs e)
        {
            _subPanel.MouseChangeEvents(MouseState.AreaSelect);
        }
        private void _diagramMenu_BtnSaveClick(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Diagram Menu Save");
            _subPanel.MouseChangeEvents(MouseState.Save);
        }
        #endregion

        private void _view_LoadView(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Load View");
            //runAnalyze();
            //initalizeAnalysisResultDetectedView();
            //initializeResultListGridControl();
        }

        private void _view_EnviFileBoxEvent(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "EnviFile Box");
            //string selectFileSeq = _view.enviFileListBox.SelectedValue == null ? null : _view.enviFileListBox.SelectedValue.ToString();
            if (_view.enviFileListBox.SelectedValue != null)
            {
                if (_enviFileIndex != _view.enviFileListBox.SelectedIndex)
                {
                    string selectFileSeq = _view.enviFileListBox.SelectedValue.ToString();
                    loadMaterialList(selectFileSeq);
                    _enviFileIndex = _view.enviFileListBox.SelectedIndex;
                }
            }
        }
        private void _view_MaterialBoxEvent(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Material Box");
            if (_view.enviFileListBox.SelectedValue != null && _view.materialImageBox.ItemCount > 0)
            {
                if ((_enviFileIndex == _view.enviFileListBox.SelectedIndex && _materialIndex != _view.materialImageBox.SelectedIndex)
                    || (_enviFileIndex != _view.enviFileListBox.SelectedIndex && _view.materialImageBox.SelectedIndex == 0)
                    )
                {
                    string selectFileSeq = _view.enviFileListBox.SelectedValue.ToString();
                    //showResultGrid(selectFileSeq);
                    _resultDetectedView.subTitle = _view.materialImageBox.SelectedValue.ToString();
                    _resultDetectedView.DataUpdate(_analyzeType, int.Parse(GlobalVariable.dataSeq), int.Parse(selectFileSeq), GlobalVariable.anlySeq, _view.materialImageBox.SelectedValue.ToString());                    
                    showParticleChart(selectFileSeq);
                    _enviFileIndex = _view.enviFileListBox.SelectedIndex;
                    _materialIndex = _view.materialImageBox.SelectedIndex;
                    loadStatisticsTable(); // 통계 테이블 출력
                }
            }
        }

        private void loadStatisticsTable()
        {
            // materialBox 하단 정보 출력
            var sizePixel = Helpers.UI.GridManager.getMaxValue(_resultDetectedView.resultListGridView, "SIZE");
            var areaMax = Helpers.UI.GridManager.getMaxValue(_resultDetectedView.resultListGridView, "AREA");
            var lengthMax = Helpers.UI.GridManager.getMaxValue(_resultDetectedView.resultListGridView, "LENGTH");
            var widthMax = Helpers.UI.GridManager.getMaxValue(_resultDetectedView.resultListGridView, "WIDTH");
            var matchMax = Helpers.UI.GridManager.getMaxValue(_resultDetectedView.resultListGridView, "MATCH_MAX");
            var matchMin = Helpers.UI.GridManager.getMinValue(_resultDetectedView.resultListGridView, "MATCH_MIN");
            var labelTCount = _view.totalAnalysisTablePanel.Controls.Find("labelControl3", false).FirstOrDefault() as DevExpress.XtraEditors.LabelControl;
            var labelVCount = _view.totalAnalysisTablePanel.Controls.Find("labelControl10", false).FirstOrDefault() as DevExpress.XtraEditors.LabelControl;
            var labelVSize = _view.totalAnalysisTablePanel.Controls.Find("labelControl11", false).FirstOrDefault() as DevExpress.XtraEditors.LabelControl;
            var labelVArea = _view.totalAnalysisTablePanel.Controls.Find("labelControl12", false).FirstOrDefault() as DevExpress.XtraEditors.LabelControl;
            var labelVLength = _view.totalAnalysisTablePanel.Controls.Find("labelControl13", false).FirstOrDefault() as DevExpress.XtraEditors.LabelControl;
            var labelVWidth = _view.totalAnalysisTablePanel.Controls.Find("labelControl14", false).FirstOrDefault() as DevExpress.XtraEditors.LabelControl;
            var labelVMatchMax = _view.totalAnalysisTablePanel.Controls.Find("labelControl15", false).FirstOrDefault() as DevExpress.XtraEditors.LabelControl;
            var labelVMatchMin = _view.totalAnalysisTablePanel.Controls.Find("labelControl16", false).FirstOrDefault() as DevExpress.XtraEditors.LabelControl;
            labelTCount.Text = $"No. of detected particles";
            labelVCount.Text = $"{_resultDetectedView.resultListGridView.DataRowCount.ToString("#,###")}";
            labelVSize.Text = $"{sizePixel.ToString("#,###.##")}";
            labelVArea.Text = $"{areaMax.ToString("#,###.##")}";
            labelVLength.Text = $"{lengthMax.ToString("#,#.##")}";
            labelVWidth.Text = $"{widthMax.ToString("#,#.##")}";
            labelVMatchMax.Text = $"{(matchMax * 100).ToString("#,#.###")}";
            labelVMatchMin.Text = $"{(matchMin * 100).ToString("#,#.###")}";

            // 테두리 그리기
            _view.totalAnalysisTablePanel.Paint += new TablePanelHelper().TablePanelBorder_Paint;
        }

        private void preparingReport()
        {
            // 이미지 경로 초기화
            Helpers.DialogManager.deleteDirectory(GlobalVariable.REPORT_DIR, GlobalVariable.dataSeq);
            Helpers.DialogManager.createDirectory(GlobalVariable.REPORT_DIR, GlobalVariable.dataSeq);

            DevExpressHelper.Loading.Open();
            // 화면 전환되지 않고 이미지 저장
            for (int row = 0; row < _view.enviFileListBox.ItemCount; row++)
            {
                try
                {
                    bool[] isSelectedTypes = new ReportManager().loadSelectedTypes();
                    if (isSelectedTypes[(int)ImageTypeSuffix.Video] == true)
                        preparingReportImage(row, ImageTypeSuffix.Video);
                    if (isSelectedTypes[(int)ImageTypeSuffix.Chemical] == true)
                        preparingReportImage(row, ImageTypeSuffix.Chemical);
                    if (isSelectedTypes[(int)ImageTypeSuffix.None] == true)
                        preparingReportImage(row, ImageTypeSuffix.None);
                }
                catch (Exception ex) { _logger.Log(Helpers.LogLevel.Warning, _logNumber, ex); }
            }
            DevExpressHelper.Loading.Close();
        }
        internal void preparingReportImage(int fileIdx, ImageTypeSuffix imageType, bool isChangedImage = true)
        {
            string fileSeq = (fileIdx + 1).ToString();
            string imagePath = GlobalVariable.REPORT_IMAGE_PATH(GlobalVariable.dataSeq, fileIdx, imageType);

            // 예외처리: 파일이 존재하고 파일변경 권한이 없는 경우(파일 저장이 없는 경우) 종료
            if (File.Exists(imagePath) && isChangedImage == false)
                return;

            DevExpressHelper.Loading.Open();
            DevExpressHelper.Loading.Text($"Preparing {imageType.ToString()} image #{fileIdx + 1}");

            // envi 관련
            EnviHeaderStruct structs = DataFileManager.getEnviStruct(fileSeq);
            int _enviWidth = Convert.ToInt32(structs.samples);
            int _enviHeight = Convert.ToInt32(structs.lines);

            // 레포트 이미지 비율 처리
            // width 가 500 미만인 경우 500 pixel 까지 강제로 확대
            // 크기가 너무 작으면 x,y 범례가 뭉개질 수 있음
            int imageWidth = _enviWidth > 500 ? _enviWidth : 500;
            int imageHeight = _enviWidth > 500 ? _enviHeight : (int)(500 * (_enviHeight / (float)_enviWidth));

            // 레포트 이미지 Plot 호출
            _view.convertBackImgState = (int)imageType;
            OpenCvPanel reportPlot = loadParticleDataChart(fileSeq);
            reportPlot.BackColor = Color.FromArgb(50, 50, 50);
            reportPlot.Width = imageWidth + 30 + 30;
            reportPlot.Height = imageHeight + 30 + 30;

            using (Bitmap bitmap = new Bitmap(reportPlot.Width, reportPlot.Height))
            {
                // 비트맵의 그래픽 객체를 가져옵니다.
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // UserControl의 현재 화면을 비트맵에 그립니다.
                    Rectangle rect = new Rectangle(0, 0, reportPlot.Width, reportPlot.Height);
                    reportPlot.DrawToBitmap(bitmap, rect);
                }

                // 이미지 삭제 및 저장
                if (File.Exists(imagePath))
                {
                    try { File.Delete(imagePath); }
                    catch (IOException ex) { LogSingleton.Instance.Log(Helpers.LogLevel.Error, _logNumber, "Image file replacement error", ex); }
                    catch (Exception ex) { LogSingleton.Instance.Log(Helpers.LogLevel.Error, _logNumber, ex); }
                }

                // 비트맵을 파일로 저장합니다.
                bitmap.Save(imagePath, ImageFormat.Png);
            }
            DevExpressHelper.Loading.Close();
        }
        private void _view_OpenReportEvent(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Open Report");
            // 레포트 출력 준비
            try { preparingReport(); }
            catch (Exception ex) { _logger.Log(Helpers.LogLevel.Warning, _logNumber, ex); }

            new Helpers.ReportManager(_view).showResultReport(_analyzeType);
        }
        string[] fileSeqList = null;
        private void rcvShowReportEvent(CheckedListBoxControl items)
        {
            fileSeqList = new string[items.CheckedItems.Count];
            int rowCnt = 0;
            foreach (DataRowView item in items.CheckedItems)
            {
                string fileSeq = item.Row.ItemArray[1].ToString();
                string fileNm = item.Row.ItemArray[2].ToString();

                fileSeqList[rowCnt] = fileSeq;
                rowCnt++;
            }
        }

        private void _view_OpenPrintEvent(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Open Print");
            // 레포트 출력 준비
            preparingReport();

            // 레포트 출력
            //XtraReport report = new ReportManager().loadResultReport(_analyzeType);
            //ReportPrintTool printTool = new ReportPrintTool(report);
            //printTool.PrintDialog();
            new Helpers.ReportManager().printResultReport(_analyzeType);
        }
        private void _view_OpenPreferenceEvent(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Open Preference");
            //PreferenceForm preferenceForm = new PreferenceForm();
            //preferenceForm.ShowDialog();

            // Preference 창이 끝난 뒤 실행 (현재 이 창이 실행중이면)
            if (_view.analysisDataView.Parent != null)
            {
                if (PreferenceForm.isCloseReload == false)
                    return;

                string selectFileSeq = _view.enviFileListBox.SelectedValue.ToString();
                loadMaterialList(selectFileSeq);
                //showResultGrid(selectFileSeq);
                _resultDetectedView.DataUpdate(_analyzeType, int.Parse(GlobalVariable.dataSeq), int.Parse(selectFileSeq), GlobalVariable.anlySeq, _view.materialImageBox.SelectedValue.ToString());
                showParticleChart(selectFileSeq);
            }
            
        }
        private void _view_ConvertViedioImageEvent(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Convert Video image");
            _view.convertBackImgState = 0;

            string selectFileSeq = _view.enviFileListBox.SelectedValue.ToString();
            showParticleChart(selectFileSeq);
        }
        private void _view_ConvertHeatmapEvent(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Convert Heatmap");
            _view.convertBackImgState = 1;

            string selectFileSeq = _view.enviFileListBox.SelectedValue.ToString();
            showParticleChart(selectFileSeq);

            //if (_view.convertBackgroundButton.Tag == null) // 예외처리
            //    changeBackgroundButton(true);
            //else if (_view.convertBackgroundButton.Tag.Equals("Heatmap")) // heatmap 을 누르면
            //    changeBackgroundButton(true);
            //else if (_view.convertBackgroundButton.Tag.Equals("Mosaic")) // mosaic 를 누르면
            //    changeBackgroundButton(false);
        }
        private void _view_ConvertNoneImageEvent(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Convert None image");
            _view.convertBackImgState = 2;

            string selectFileSeq = _view.enviFileListBox.SelectedValue.ToString();
            showParticleChart(selectFileSeq);
        }
        private void _view_RowClickEvent(object sender, RowClickEventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Row Click");
            //OpenCvPanel Send Msg
            //_subPanel.rcvRowClickEvent(sender, e);
        }
        private void _view_RowCheckEvent(object sender, CustomRowCellEditEventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Row Check");
            //OpenCvPanel Send Msg
            //_subPanel.rcvRowCheckEvent(sender, e);
        }
        private void _view_RowCellClickEvent(object sender, RowCellClickEventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Row Cell");
            //_subPanel.rcvRowCellClickEvent(sender, e);
        }
        private void _view_SelectionChangedEvent(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Selection Changed");
            _subPanel.rcvSelectionChangedEvent(sender, e);
        }

        private void _view_ResizePlotEvent(object sender, EventArgs e)
        {
            if (_subPanel == null)
                return;

            _subPanel.rcvResizePanel(e);
        }
        private void _view_ColumnFilterChangedEvent(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Column Filter Changed");
            // particle chart 반영
            string selectFileSeq = _view.enviFileListBox.SelectedValue.ToString();
            showParticleChart(selectFileSeq);
            loadStatisticsTable(); // 통계 테이블 출력
        }

        private void _view_ParticleTransparencyChangeEvent(object sender, EventArgs e)
        {
            TrackBarControl item = sender as TrackBarControl;
            //_subPanel.TransparencyVal = Convert.ToInt32(item.EditValue);
            _view.diagramMenuBar.TransparencyBar.EditValue = item.EditValue;
        }
        private void ParticleColorTransparentChanged(object sender, EventArgs e)
        {
            DevExpress.XtraBars.BarEditItem item = sender as DevExpress.XtraBars.BarEditItem;
            _subPanel.TransparencyVal = Convert.ToInt32(item.EditValue);

            // 현재 Grid Data 확인
            if(particleSeqs != null)
            {
                //_subPanel.initImage();
                //new Helpers.OpenCv.DrawParticle().drawParticle(_subPanel, _subPanel.srcImage, particleSeqs, _subPanel.TransparencyVal * 25.5);

                // 출력 (로딩 포함)
                string selectFileSeq = _view.enviFileListBox.SelectedValue.ToString();
                //showParticleChart(selectFileSeq);




                //_subPanel.drawPoint(_subPanel.curPoint, _subPanel.zoomAngle);
                //_subPanel.refreshImage();
                // resize plot
                _subPanel.particleRedraw();
            }
        }

        private void rcvInputDrawPoint(double xPoint, double yPoint)
        {
            if (xPoint <= _subPanel.originEndX && xPoint >= _subPanel.originStartX
                && yPoint >= _subPanel.originStartY && yPoint <= _subPanel.originEndY)
            {
                float xTick = _subPanel.srcImage.Width / (float)(_subPanel.originEndX - _subPanel.originStartX);
                float yTick = _subPanel.srcImage.Height / (float)(_subPanel.originEndY - _subPanel.originStartY);
                int xVal = Convert.ToInt32(Math.Abs(_subPanel.originStartX - xPoint) * xTick);
                int yVal = Convert.ToInt32(Math.Abs(_subPanel.originStartY - yPoint) * yTick);
                _subPanel.curPoint = new OpenCvSharp.Point(xVal, _subPanel.srcImage.Height - yVal);
                _subPanel.drawPoint(_subPanel.curPoint, _subPanel.zoomAngle);

                addPointToken(_subPanel.fileSeq, _subPanel.curPoint);
            }
            else
            {
                XtraMessageBox.Show("Enter X, Y values within the range", "notice");
            }
        }
        #endregion

        internal void initalizeAnalysisResultDetectedView(AnalyzeType type = AnalyzeType.Total)
        {
            _view.detectedPanel.Controls.Clear();

            int dataSeq = int.Parse(GlobalVariable.dataSeq);//int.Parse(_view.projectListGridView.GetFocusedRowCellValue("DATA_SEQ").ToString());

            _resultDetectedView = new AnalysisResultDetectedView(type, dataSeq, GlobalVariable.anlySeq) { isEditable = true };
            //_resultDetectedView.subTitle = _view.materialImageBox.SelectedValue.ToString();
            _resultDetectedView.sndSelectionChangedEvent += _view_SelectionChangedEvent;
            _resultDetectedView.sndColumnFilterChangedEvent += _view_ColumnFilterChangedEvent;
            _resultDetectedView.sndComboBoxEditValueChanged += ComboBoxEdit_EditValueChanged;
            _resultDetectedView.sndCellEditValueEvent += _view_toolStripMenuValueEditEvent;
            _resultDetectedView.sndCellMergeEvent += _view_toolStripMenuCellMergeEvent;
            _resultDetectedView.sndCellDeleteEvent += _view_toolStripMenuCellDeleteEvent;
            _resultDetectedView.sndParticleEditHistoryEvent += _view_rcvParticleEditHistoryEvent;
            _resultDetectedView.tokenValueChanged += _view_tokenValueChanged;            
            _resultDetectedView.sndPanelUpdateEvent += _view_PanelUpdateEvent;
            _resultDetectedView.sndTokenValueChangedEvent += _view_rcvTokenValueChangedEvent;
            _resultDetectedView.Dock = DockStyle.Fill;

            _view.detectedPanel.Controls.Add(_resultDetectedView);
            _resultDetectedView.Show();
        }


        //internal bool runAnalyze(double thresholdValue, bool isAnalyze = true)
        //{
        //    bool returnVal = true;
        //    System.Diagnostics.Stopwatch watch = new System.Diagnostics.Stopwatch();
        //    watch.Start();
        //    //Helpers.UI.BarManager.visibleTitle(true);
        //    Helpers.UI.BarStatusManager.visibleStatusLabel(true);

        //    // 분석 실행
        //    VisualPrintModel model = new VisualPrintModel();
        //    System.Data.DataTable dt = model.loadFileList(GlobalVariable.dataSeq);
        //    for (int row = 0; row < dt.Rows.Count; row++)
        //    {
        //        string fileSeq = dt.Rows[row]["FILE_SEQ"].ToString();
        //        if (isAnalyze == true)
        //            returnVal = runAnalyzeResult(fileSeq, thresholdValue);


        //        if (!returnVal)
        //            return returnVal;
        //    }

        //    // 파일 load
        //    loadEnviFileList();

        //    // 물질 load
        //    watch.Stop();
        //    Console.WriteLine(watch.Elapsed);
        //    return returnVal;
        //}
        internal bool runTaskAnalyze(double thresholdValue, bool isAnalyze = true, LoadingType loadingType = LoadingType.Splash)
        {
            bool returnVal = true;
            System.Diagnostics.Stopwatch watch = new System.Diagnostics.Stopwatch();
            watch.Start();
            //Helpers.UI.BarManager.visibleTitle(true);
            Helpers.UI.BarStatusManager.visibleStatusLabel(true);

            // 분석 실행
            VisualPrintModel model = new VisualPrintModel();
            System.Data.DataTable dt = model.loadFileList(GlobalVariable.dataSeq);
            for (int row = 0; row < dt.Rows.Count; row++)
            {
                string fileSeq = dt.Rows[row]["FILE_SEQ"].ToString();
                if (isAnalyze == true)
                    returnVal = runAnalyzeResult(fileSeq, thresholdValue, loadingType);

                if (!returnVal)
                    return returnVal;
            }

            // 파일 load
            loadEnviFileList();

            // 물질 load
            watch.Stop();
            Console.WriteLine(watch.Elapsed);
            return returnVal;
        }
        //internal bool runBatchAnalyze(double thresholdValue, bool isAnalyze = true)
        //{
        //    bool returnVal = true;
        //    VisualPrintModel model = new VisualPrintModel();

        //    // 분석실행 전 데이터 로드 필요!!

        //    // envi 파일 호출
        //    Helpers.EnviManager.initializeFilePath(); // path 초기화
        //    DataTable dt = model.loadFileList(GlobalVariable.dataSeq);
        //    for (int row = 0; row < dt.Rows.Count; row++)
        //    {
        //        string hdrFilePath = System.IO.Path.Combine(dt.Rows[row]["FILE_DIR"].ToString(), dt.Rows[row]["FILE_NM"].ToString() + ".hdr");
        //        string datFilePath = System.IO.Path.Combine(dt.Rows[row]["FILE_DIR"].ToString(), dt.Rows[row]["FILE_NM"].ToString() + ".dat");
        //        string fileSeq = dt.Rows[row]["FILE_SEQ"].ToString();

        //        // 특정 경로에 파일이 있는 지 확인
        //        // 파일이 있으면 진행
        //        if (System.IO.File.Exists(hdrFilePath) == true && System.IO.File.Exists(datFilePath) == true)
        //        {
        //            EnviManager.hdrFilePath.Add(hdrFilePath);
        //            EnviManager.dataFilePath.Add(datFilePath);
        //        }

        //        // envi 3d data load
        //        //VisualHeatmapModel model2 = new VisualHeatmapModel();
        //        //model2.loadEnviData(fileSeq);
        //    }

        //    // 분석 실행
        //    //DataTable dt = model.loadFileList(GlobalVariable.dataSeq);
        //    for (int row = 0; row < dt.Rows.Count; row++)
        //    {
        //        string fileSeq = dt.Rows[row]["FILE_SEQ"].ToString();
        //        if (isAnalyze == true)
        //            returnVal = runAnalyzeResult(fileSeq, thresholdValue);

        //        if (!returnVal)
        //            return returnVal;
        //    }
        //    return returnVal;
        //}

        private bool runAnalyzeResult(string fileSeq, double thresholdValue, LoadingType loadingType = LoadingType.Splash)
        {
            bool returnVal = true;

            if (new DataFileManager().isEnviRunable(GlobalVariable.dataSeq, fileSeq) == false)
            {
                XtraMessageBox.Show("Failed to analyze. The header file is missing essential information required for the analysis.", "notice");
                return false;
            }

            if (_analyzeType == AnalyzeType.AI)
                returnVal = _model.runAIResult(fileSeq, GlobalVariable.anlySeq, _analyzeType, thresholdValue, loadingType);
            if (_analyzeType == AnalyzeType.PS)
                returnVal = _model.runCorrelationResult(fileSeq, GlobalVariable.anlySeq, _analyzeType, thresholdValue, loadingType);

            //if (_analyzeType == AnalyzeType.AI_21)
            //    returnVal = _model.runAIResult(fileSeq, _analyzeType, thresholdValue);
            //if (_analyzeType == AnalyzeType.AI_OOD)
            //    returnVal = _model.runAIResult(fileSeq, _analyzeType, thresholdValue);
            if (_analyzeType == AnalyzeType.AB)
                returnVal = _model.runAIResult(fileSeq, GlobalVariable.anlySeq, _analyzeType, thresholdValue, loadingType);

            return returnVal;
        }

        private void loadEnviFileList()
        {
            // 초기화
            _view.enviFileListBox.Items.Clear();

            VisualPrintModel model = new VisualPrintModel();
            System.Data.DataTable dt = model.loadFileList(GlobalVariable.dataSeq);
            _view.enviFileListBox.DisplayMember = "FILE_NM";
            _view.enviFileListBox.ValueMember = "FILE_SEQ";
            _view.enviFileListBox.DataSource = dt;
            
            //for (int row = 0; row < dt.Rows.Count; row++)
            //{
            //    //string fileSeq = dt.Rows[row]["FILE_SEQ"].ToString();
            //    _view.enviFileListBox.DisplayMember = "FILE_NM";
            //    _view.enviFileListBox.ValueMember = "FILE_SEQ";
            //    _view.enviFileListBox.DataSource = dt;
            //}
        }

        private void loadMaterialList(string fileSeq)
        {
            // image list 초기화
            _view.materialImageBox.Items.Clear();
            ImageList imageList = new ImageList();
            _view.materialImageBox.ImageList = imageList;

            // 초기값(ALL) 입력
            System.Drawing.Bitmap initImage = new System.Drawing.Bitmap(16, 16);
            using (System.Drawing.Graphics gr = System.Drawing.Graphics.FromImage(initImage))
                gr.FillRectangle(new System.Drawing.SolidBrush(System.Drawing.Color.Transparent), new System.Drawing.Rectangle(0, 0, initImage.Width, initImage.Height));
            imageList.Images.Add(initImage);
            _view.materialImageBox.Items.Add("ALL", 0);

            // 데이터 입력
            //System.Data.DataTable dt_material = _model.loadLibraryMaterial();

            // 물질 load
            System.Data.DataTable dt_material = _model.loadMaterial(fileSeq, GlobalVariable.anlySeq, _analyzeType);
            System.Data.DataRow dr_init = dt_material.NewRow();

            for (int row = 0; row < dt_material.Rows.Count; row++)
            {
                string hex = dt_material.Rows[row]["ATTR1"].ToString();
                System.Drawing.Color color = new ChartHelper().convertHexToRgb(hex);

                System.Drawing.Bitmap image = new System.Drawing.Bitmap(16, 16);
                using (System.Drawing.Graphics gr = System.Drawing.Graphics.FromImage(image))
                    gr.FillRectangle(new System.Drawing.SolidBrush(color), new System.Drawing.Rectangle(0, 0, image.Width, image.Height));
                imageList.Images.Add(image);
                _view.materialImageBox.Items.Add(dt_material.Rows[row]["NAME"].ToString(), row + 1);
            }
        }

        private void changeBackgroundButton(int state)
        {
            // convert background button
            //if (state == 0)
            //{
            //    _view.convertBackgroundButton.Tag = "Chemical image";
            //    _view.convertBackgroundButton.ImageOptions.Image = Properties.Resources.Palette_16x16;
            //    _view.convertBackgroundButton.ToolTip = "Change background into heatmap";
            //}
            //else if(state == 1)
            //{
            //    _view.convertBackgroundButton.Tag = "Video image";
            //    _view.convertBackgroundButton.ImageOptions.Image = Properties.Resources.Image_16x16;
            //    _view.convertBackgroundButton.ToolTip = "Change background into video image";
            //}
            //else if(state == 2)
            //{
            //    _view.convertBackgroundButton.Tag = "None";
            //    _view.convertBackgroundButton.ImageOptions.Image = Properties.Resources.ErrorBarsNone_16x16;
            //    _view.convertBackgroundButton.ToolTip = "Change background into none image";
            //}
            _view.convertBackgroundButton.Tag = "Background image";
            _view.convertBackgroundButton.ImageOptions.Image = Properties.Resources.Palette_16x16;
            _view.convertBackgroundButton.ToolTip = "Change background image";
        }

        private void showParticleChart(string fileSeq)
        {
            // 선택 된 물질명 확인
            string materialName = "";
            if (_view.materialImageBox.ItemCount > 0)
                if (_view.materialImageBox.SelectedIndex > 0)
                    materialName = _view.materialImageBox.SelectedValue.ToString();

            try
            {
                DevExpressHelper.Loading.Open();
                DevExpressHelper.Loading.Text("Show particle plot");

                int fileIdx = Convert.ToInt32(fileSeq) - 1;
                DataFileManager.enviStructs[fileIdx] = new DataFileManager().loadEnviInfo(GlobalVariable.dataSeq, fileSeq);

                _subPanel = loadParticleViewChart(fileSeq, materialName);

                _view.openCvPointPanel.Controls.Clear();
                _view.openCvPointPanel.Controls.Add(_subPanel);
                //_subPanel.Dock = System.Windows.Forms.DockStyle.Fill;
                _subPanel.Dock = DockStyle.None;
                _subPanel.Location = new System.Drawing.Point(0, 0);
                _subPanel.Width = _view.openCvPointPanel.Width;
                _subPanel.Height = _view.openCvPointPanel.Height;
                _subPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

                // Background Button 설정
                changeBackgroundButton(_view.convertBackImgState);

                // resize plot
                _view_ResizePlotEvent(_view.imagePanel, null);
            }
            catch (Exception ex) { _logger.Log(Helpers.LogLevel.Warning, _logNumber, ex); }
            finally { DevExpressHelper.Loading.Close(); }
        }

        /// <summary>
        /// particle chart 출력: 데이터베이스 기반으로 출력함
        /// </summary>
        /// <param name="fileSeq"></param>
        /// <param name="materialName"></param>
        /// <returns></returns>
        private OpenCvPanel loadParticleDataChart(string fileSeq, string materialName = null)
        {
            // envi 관련
            EnviHeaderStruct structs = DataFileManager.getEnviStruct(fileSeq);
            int _enviWidth = Convert.ToInt32(structs.samples);
            int _enviHeight = Convert.ToInt32(structs.lines);

            // subPanel 초기화
            OpenCvSharp.Mat resizedImage = new OpenCvSharp.Mat(new OpenCvSharp.Size(_enviWidth, _enviHeight), OpenCvSharp.MatType.CV_8UC3, new OpenCvSharp.Scalar(0, 0, 0));
            OpenCvPanel imagePanel = new OpenCvPanel(_view.diagramMenuBar, _view, resizedImage, GlobalVariable.dataSeq, fileSeq, GlobalVariable.anlySeq, _analyzeType, materialName);

            // mat 설정
            imagePanel.originStartX = (int)Math.Round(structs.start_x);
            imagePanel.originStartY = (int)Math.Round(structs.start_y);
            imagePanel.originEndX = (int)Math.Round(new DataFileManager().convertRealXCoordinate(structs, _enviWidth));
            imagePanel.originEndY = (int)Math.Round(new DataFileManager().convertRealYCoordinate(structs, _enviHeight));
            imagePanel.yMax = structs.samples;
            imagePanel.MouseChangeEvents(MouseState.Point);
            imagePanel.sndPlotSelectAngleEvent += rcvPlotSelectAngleEvent;
            imagePanel.imageState = _view.convertBackImgState;
            //imagePanel.isDataView = _isDataView; // 기본값

            // 현재 Grid Data 확인
            particleSeqs = null;

            DataTable dt = new AnalysisResultDetectedModel().loadParticleResult(_analyzeType, Convert.ToInt32(GlobalVariable.dataSeq), Convert.ToInt32(fileSeq), GlobalVariable.anlySeq);
            for (int row = 0; row < dt.Rows.Count; row++)
            {
                if (particleSeqs == null) { particleSeqs = new string[] { }; }
                Array.Resize(ref particleSeqs, particleSeqs.Length + 1);
                particleSeqs[particleSeqs.Length - 1] = dt.Rows[row]["PTC_SEQ"].ToString();
            }

            // 투명도 지정
            imagePanel.TransparencyVal = Convert.ToInt32(_view.transparencyTrackBar.EditValue);

            // particle 그리기
            imagePanel.particleList = particleSeqs;

            // imagePanel 그리기
            imagePanel.initImage();

            return imagePanel;
        }

        /// <summary>
        /// particle chart 출력: gridview 기반으로 출력함
        /// </summary>
        /// <param name="fileSeq"></param>
        /// <param name="materialName"></param>
        /// <returns></returns>
        private OpenCvPanel loadParticleViewChart(string fileSeq, string materialName = null)
        {
            // envi 관련
            EnviHeaderStruct structs = DataFileManager.getEnviStruct(fileSeq);
            int _enviWidth = Convert.ToInt32(structs.samples);
            int _enviHeight = Convert.ToInt32(structs.lines);
                
            // subPanel 초기화
            OpenCvSharp.Mat resizedImage = new OpenCvSharp.Mat(new OpenCvSharp.Size(_enviWidth, _enviHeight), OpenCvSharp.MatType.CV_8UC3, new OpenCvSharp.Scalar(0, 0, 0));
            OpenCvPanel imagePanel = new OpenCvPanel(_view.diagramMenuBar, _view, resizedImage, GlobalVariable.dataSeq, fileSeq, GlobalVariable.anlySeq, _analyzeType, materialName);
                             
            // mat 설정
            imagePanel.originStartX = (int)Math.Round(structs.start_x);
            imagePanel.originStartY = (int)Math.Round(structs.start_y);
            imagePanel.originEndX = (int)Math.Round(new DataFileManager().convertRealXCoordinate(structs, _enviWidth));
            imagePanel.originEndY = (int)Math.Round(new DataFileManager().convertRealYCoordinate(structs, _enviHeight));
            imagePanel.yMax = structs.samples;
            imagePanel.MouseChangeEvents(MouseState.Point);
            imagePanel.sndPlotSelectAngleEvent += rcvPlotSelectAngleEvent;
            imagePanel.imageState = _view.convertBackImgState;
            //imagePanel.isDataView = _isDataView; // 기본값

            // 현재 Grid Data 확인
            particleSeqs = null;
            for (int row = 0; row < _resultDetectedView.resultListGridView.RowCount; row++)
            {
                if (particleSeqs == null) { particleSeqs = new string[] { }; }
                Array.Resize(ref particleSeqs, particleSeqs.Length + 1);
                particleSeqs[particleSeqs.Length - 1] = _resultDetectedView.resultListGridView.GetRowCellValue(row, "PTC_SEQ").ToString();
            }

            // 투명도 지정
            imagePanel.TransparencyVal = Convert.ToInt32(_view.transparencyTrackBar.EditValue);

            // particle 그리기
            imagePanel.particleList = particleSeqs;

            // imagePanel 그리기
            imagePanel.initImage();

            return imagePanel;
        }

        private void ComboBoxEdit_EditValueChanged(object sender, EventArgs e)
        {
            //RepositoryItemComboBox comboBox = sender as RepositoryItemComboBox;
            DevExpress.XtraEditors.BaseEdit editor = sender as DevExpress.XtraEditors.BaseEdit;
            GridView view = _resultDetectedView.resultListGridView;

            int currentRowHandle = view.FocusedRowHandle;
            string particleSeq = view.GetRowCellValue(currentRowHandle, "PTC_SEQ").ToString();
            string oldClassName = view.GetRowCellValue(currentRowHandle, "CLS_NM").ToString();
            string newClassName = editor.EditValue.ToString();

            // 예외처리
            if (oldClassName.Equals(newClassName))
                return;

            // 데이터 변경
            string question = $"Do you want to convert from {oldClassName} to {newClassName}?";
            if (XtraMessageBox.Show(question, "notice", System.Windows.Forms.MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.Yes)
            {
                // 저장
                string selectFileSeq = _view.enviFileListBox.SelectedValue.ToString();
                _view.materialImageBox.SelectedIndex = 0;
                //_model.updateParticleResult(selectFileSeq, _analyzeType, particleSeq, "CLS_NM", newClassName);
                _model.updateParticleClassName(selectFileSeq, GlobalVariable.anlySeq, _analyzeType, particleSeq, newClassName);

                // grid 초기화
                //showResultGrid(selectFileSeq);
                _resultDetectedView.DataUpdate(_analyzeType, int.Parse(GlobalVariable.dataSeq), int.Parse(selectFileSeq), GlobalVariable.anlySeq, _view.materialImageBox.SelectedValue.ToString());
                showParticleChart(selectFileSeq);
                loadMaterialList(selectFileSeq);
                loadStatisticsTable(); // 통계 테이블 출력
            }
            else
                editor.EditValue = oldClassName;

        }

        private void _view_tokenValueChanged(object sender, EventArgs e)
        {
            showSpectrum(_subPanel.fileSeq, _subPanel.materialName);
        }

        private void rcvPlotSelectAngleEvent(Rect selectAngle)
        {
            _resultDetectedView.plotSelectEvent(selectAngle);
        }

        private void _view_PanelUpdateEvent()
        {
            string selectFileSeq = _view.enviFileListBox.SelectedValue.ToString();
            showParticleChart(selectFileSeq);
            loadStatisticsTable(); // 통계 테이블 출력
        }

        private void _view_rcvTokenValueChangedEvent()
        {
            showSpectrum(_subPanel.fileSeq, _subPanel.materialName);
        }

        public void addPointToken(string fileSeq, OpenCvSharp.Point clickPoint)
        {
            if (clickPoint != new OpenCvSharp.Point(-1, -1))
            {
                // 좌표 원상복구
                EnviHeaderStruct structs = DataFileManager.getEnviStruct(fileSeq);

                // 토큰 추가
                var (posX, posY) = new Helpers.OpenCv.DrawHeatmap().loadPosition(structs, clickPoint);
                System.Drawing.Point clickCvPoint = new System.Drawing.Point(posX, posY);
                var tokenItems = _resultDetectedView.ParticleTokenEdit.SelectedItems;
                bool isSeriesClear = tokenItems.Count == 0 ? true : false;
                var series = showSpectrumPoint(fileSeq, clickPoint, isSeriesClear);
                TokenManager.AddToken(_resultDetectedView.ParticleTokenEdit, clickCvPoint, series.Name);

                // GridView 처리
                if (series.Name.Contains("PID"))
                {
                    int num = Convert.ToInt32(series.Name.Replace("PID", "").Replace(" ", string.Empty));

                    var prevFocus = _resultDetectedView.resultListGridView.GetFocusedDataSourceRowIndex();
                    _resultDetectedView.gridViewFocusedRowChanged(_resultDetectedView.resultListGridView, new FocusedRowChangedEventArgs(prevFocus, num ));
                }
                else
                {                    
                    _resultDetectedView.gridViewFocusedRowChanged(_resultDetectedView.resultListGridView, new FocusedRowChangedEventArgs(-1, -1));
                }
            }
        }

        public void showSpectrum(string fileSeq, string materialName = "")
        {
            // 좌표 원상복구
            //EnviHeaderStruct structs = new DataFileManager().loadEnviInfo(GlobalVariable.dataSeq, fileSeq);
            //EnviHeaderStruct structs = new DataFileManager().loadEnviStruct(fileSeq);
            EnviHeaderStruct structs = DataFileManager.getEnviStruct(fileSeq);
            int fileIdx = Convert.ToInt32(fileSeq) - 1;

            // spectrum 초기화
            spectrumView.spectrumChart.Series.Clear();

            // 선택 된 particle 확인
            string[] materialNames = new string[] { };
            GridView gridView = _resultDetectedView.resultListGridView;
            //gridView.FocusedRowHandle = -1;
            //int[] selectedRowHandles = gridView.GetSelectedRows();
            var tokenItems = _resultDetectedView.ParticleTokenEdit.SelectedItems;

            try
            {
                DevExpressHelper.Loading.Open();
                DevExpressHelper.Loading.Text("Load Spectrum Data");

                // grid points 초기화
                System.Drawing.Point[] gridPoints = new System.Drawing.Point[] { };

                if (tokenItems.Count > 0)
                {
                    foreach (TokenEditToken token in tokenItems)
                    {
                        // 좌표 조회
                        string tokenNm = token.Description;
                        System.Drawing.Point tokenPoint = (System.Drawing.Point)token.Value;

                        // spectrum 데이터 조회
                        //List<string> spectrumData = new PythonDataFormat().pyListToSpectrumList(PythonExecute.Instance.envi3DDatas[fileIdx], tokenPoint.X, tokenPoint.Y);
                        //string seriesName = _model.loadLocationSeq(fileSeq, GlobalVariable.anlySeq, _analyzeType, tokenPoint.X, tokenPoint.Y);
                        List<double> spectrumData = new DataFileManager().loadBandData(GlobalVariable.dataSeq, fileSeq, tokenPoint.X, tokenPoint.Y);
                        string seriesName = _model.loadLocationSeq(fileSeq, GlobalVariable.anlySeq, _analyzeType, tokenPoint.X, tokenPoint.Y);

                        // series 추가
                        Series series = new ChartHelper().loadDetectedSpectrumSeries(spectrumData, structs, seriesName);

                        if(spectrumView.spectrumChart.Series.Any(x => x.Name == series.Name))
                        {
                            spectrumView.spectrumChart.Series.Remove(series);
                        }
                        spectrumView.spectrumChart.Series.Add(series);

                        // 물질 명 추가
                        if (tokenNm.Contains("PID"))
                        {
                            int pid = Convert.ToInt32(tokenNm.Substring(3, tokenNm.Length - 3));
                            string className = GetClassNameByPid(gridView, pid);// gridView.GetRowCellValue(pid - 1, "CLS_NM").ToString(); // class name
                            if (!materialNames.Contains(className))
                            {
                                Array.Resize(ref materialNames, materialNames.Length + 1);
                                materialNames[materialNames.Length - 1] = className;
                            }
                        }
                    }
                }

                // spectrum design
                new ChartHelper().setSpectrumDesign(spectrumView.spectrumChart, DevExpress.XtraCharts.LegendMarkerMode.CheckBox);

                // Library spectrum 관련: series 출력 뒤에 출력해야 secondary axis 적용 가능
                if (String.IsNullOrEmpty(materialName) == false)
                    spectrumView.refBarEditComboBox.EditValue = materialName;
                else if (materialNames.Length == 1)
                    spectrumView.refBarEditComboBox.EditValue = materialNames[0];
                else
                    spectrumView.refBarEditComboBox.EditValue = null;
                spectrumView.showSpectrumLibrary();
            }
            catch (Exception ex) { _logger.Log(Helpers.LogLevel.Warning, _logNumber, ex); }
            finally { DevExpressHelper.Loading.Close(); }
        }

        private string GetClassNameByPid(GridView gridView, int pid)
        {
            // GridView의 모든 행을 순회하여 PTC_SEQ 값이 pid와 일치하는 행을 찾습니다.
            for (int i = 0; i < gridView.RowCount; i++)
            {
                // 현재 행의 PTC_SEQ 값 가져오기
                int currentPid = Convert.ToInt32(gridView.GetRowCellValue(i, "PTC_SEQ"));

                // PTC_SEQ 값이 pid와 일치하면 CLS_NM 값을 반환합니다.
                if (currentPid == pid)
                {
                    return gridView.GetRowCellValue(i, "CLS_NM").ToString();
                }
            }

            // 일치하는 pid가 없을 경우 빈 문자열 반환 또는 null 반환
            return string.Empty;
        }
        //private Point SearchMeasurmentGroup(string fileSeq, Point clickPoint)
        //{
        //    Point returnPoint = new Point(-1, -1);
        //    var val = _model.loadMeasurmentGroup(fileSeq, GlobalVariable.anlySeq, _analyzeType, clickPoint);
        //    return returnPoint;
        //}
        private DevExpress.XtraCharts.Series showSpectrumPoint(string fileSeq, OpenCvSharp.Point point, bool isSeriesClear = true)
        {
            EnviHeaderStruct structs = DataFileManager.getEnviStruct(fileSeq);

            //// 좌표 원상복구
            //int rows = Convert.ToInt32(structs.lines);
            //int posX = point.X;
            //int posY = rows - point.Y; // 직접 클릭했을 때 맞춤
            var (posX, posY) = new Helpers.OpenCv.DrawHeatmap().loadPosition(structs, point);

            // 데이터 호출
            int fileIdx = Convert.ToInt32(fileSeq) - 1;
            //List<string> spectrumData = new PythonDataFormat().pyListToSpectrumList(PythonExecute.Instance.envi3DDatas[fileIdx], posX, posY);
            List<double> spectrumData = new DataFileManager().loadBandData(GlobalVariable.dataSeq, fileSeq, posX, posY);

            // line chart
            string seriesName = _model.loadLocationSeq(fileSeq, GlobalVariable.anlySeq, _analyzeType, posX, posY);

            DevExpress.XtraCharts.Series series = new ChartHelper().loadDetectedSpectrumSeries(spectrumData, structs, seriesName);
            return series;
        }

        private void _view_toolStripMenuValueEditEvent(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Tool Strip Menu Value Edit");
            GridView gridView = _resultDetectedView.resultListGridView;

            // 예외처리
            if (gridView.FocusedColumn == null)
                return;

            // 컬럼 명 확인
            string columnName = gridView.FocusedColumn.FieldName;
            if (!columnName.Contains("WIDTH") && !columnName.Contains("LENGTH"))
            {
                XtraMessageBox.Show("Only width and length can be modified.", "notice");
                return;
            }

            string existData = gridView.GetRowCellValue(gridView.FocusedRowHandle, gridView.FocusedColumn).ToString();
            AnalysisResultEditForm form = new AnalysisResultEditForm(existData, columnName);
            if (form.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                // 데이터 저장
                string selectFileSeq = _view.enviFileListBox.SelectedValue.ToString();
                string particleSeq = gridView.GetRowCellValue(gridView.FocusedRowHandle, "PTC_SEQ").ToString();
                _model.updateParticleResult(selectFileSeq, GlobalVariable.anlySeq, _analyzeType, particleSeq, columnName, form.newValue);

                // grid 초기화
                //showResultGrid(selectFileSeq);
                _resultDetectedView.DataUpdate(_analyzeType, int.Parse(GlobalVariable.dataSeq), int.Parse(selectFileSeq), GlobalVariable.anlySeq, _view.materialImageBox.SelectedValue.ToString());
            }
        }

        private void _view_toolStripMenuCellMergeEvent(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Tool Strip Menu Cell Merge");
            if (_resultDetectedView.resultListGridView.OptionsSelection.MultiSelectMode != GridMultiSelectMode.CellSelect)
            {
                int[] checkedRowList = Helpers.UI.GridManager.loadGridCheckedList(_resultDetectedView.resultListGridView);

                // 예외처리: 선택값이 2개 이상인 경우만 병합
                if (checkedRowList.Length < 2)
                {
                    XtraMessageBox.Show("You must select two or more results to merge them", "notice");
                    return;
                }

                // 예외처리: 선택된 모든 물질이 같은 물질인 경우만 병합
                string materialName = string.Empty;
                foreach (var item in checkedRowList)
                {
                    if (materialName.Equals(string.Empty))
                        materialName = _resultDetectedView.resultListGridView.GetRowCellValue(item, "CLS_NM").ToString();
                    else if (!materialName.Equals(_resultDetectedView.resultListGridView.GetRowCellValue(item, "CLS_NM").ToString()))
                    {
                        XtraMessageBox.Show("The type of material selected must be the same", "notice");
                        return;
                    }
                }

                // 사용자 선택: 선택한 입자를 병합하시겠습니까?
                DialogResult dr = XtraMessageBox.Show("Do you want to merge the selected particles?", "notice", System.Windows.Forms.MessageBoxButtons.YesNo);
                if (dr == System.Windows.Forms.DialogResult.Yes)
                {
                    string selectFileSeq = _view.enviFileListBox.SelectedValue.ToString();
                    int[] selectParticleSeqs = new int[] { };
                    foreach (var item in checkedRowList)
                    {
                        Array.Resize(ref selectParticleSeqs, selectParticleSeqs.Length + 1);
                        selectParticleSeqs[selectParticleSeqs.Length - 1] = Convert.ToInt32(_resultDetectedView.resultListGridView.GetRowCellValue(item, "PTC_SEQ").ToString());
                    }

                    // 데이터 병합
                    _model.mergeParticleResult(selectFileSeq, GlobalVariable.anlySeq, _analyzeType, selectParticleSeqs);

                    // grid 초기화
                    //showResultGrid(selectFileSeq);
                    _resultDetectedView.DataUpdate(_analyzeType, int.Parse(GlobalVariable.dataSeq), int.Parse(selectFileSeq), GlobalVariable.anlySeq, _view.materialImageBox.SelectedValue.ToString());
                    //_view.resultListGridView.FocusedRowHandle = selectParticleSeqs.Min();
                }
            }
        }
        private void _view_toolStripMenuCellDeleteEvent(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Tool Strip Menu Cell Delete");
            if (_resultDetectedView.resultListGridView.OptionsSelection.MultiSelectMode != GridMultiSelectMode.CellSelect)
            {
                int[] checkedRowList = Helpers.UI.GridManager.loadGridCheckedList(_resultDetectedView.resultListGridView);

                // 예외처리: 선택값이 1개 이상인 경우만 삭제
                if (checkedRowList.Length < 1)
                {
                    XtraMessageBox.Show("You must select at least one result to delete.", "notice");
                    return;
                }

                // 사용자 선택: 정말로 삭제 하시겠습니까?
                System.Windows.Forms.DialogResult dr = XtraMessageBox.Show("Are you sure you want to delete it?", "notice", System.Windows.Forms.MessageBoxButtons.YesNo);
                if (dr == System.Windows.Forms.DialogResult.Yes)
                {
                    string selectFileSeq = _view.enviFileListBox.SelectedValue.ToString();
                    int[] selectParticleSeqs = new int[] { };
                    foreach (var item in checkedRowList)
                    {
                        Array.Resize(ref selectParticleSeqs, selectParticleSeqs.Length + 1);
                        selectParticleSeqs[selectParticleSeqs.Length - 1] = Convert.ToInt32(_resultDetectedView.resultListGridView.GetRowCellValue(item, "PTC_SEQ").ToString());
                    }

                    // 데이터 삭제
                    _model.deleteParticleResult(selectFileSeq, GlobalVariable.anlySeq, _analyzeType, selectParticleSeqs);

                    // grid 초기화
                    //showResultGrid(selectFileSeq);
                    _resultDetectedView.DataUpdate(_analyzeType, int.Parse(GlobalVariable.dataSeq), int.Parse(selectFileSeq), GlobalVariable.anlySeq, _view.materialImageBox.SelectedValue.ToString());
                    showParticleChart(selectFileSeq);
                    loadMaterialList(selectFileSeq);
                    loadStatisticsTable(); // 통계 테이블 출력
                }
            }
        }

        private void _view_rcvParticleEditHistoryEvent(object sender, EventArgs e)
        {
            string selectFileSeq = _view.enviFileListBox.SelectedValue.ToString();
            bool isHistory = new AnalysisResultDetectedModel().isEditParticleResult(_analyzeType, GlobalVariable.dataSeq, selectFileSeq, GlobalVariable.anlySeq);
            if (isHistory == false)
            {
                // 입자를 병합하거나 삭제한 기록이 없습니다
                XtraMessageBox.Show("There are no records of merged or deleted particles.", "notice");
                return;
            }

            AnalysisDataHistoryForm form = new AnalysisDataHistoryForm(_analyzeType, GlobalVariable.dataSeq, selectFileSeq, GlobalVariable.anlySeq);
            form.ShowDialog();
            
            // 실행(Undo) 된 내용 반영
            if (form.isRunUndo == true)
            {
                _resultDetectedView.DataUpdate(_analyzeType, int.Parse(GlobalVariable.dataSeq), int.Parse(selectFileSeq), GlobalVariable.anlySeq, _view.materialImageBox.SelectedValue.ToString());
                showParticleChart(selectFileSeq);
                loadMaterialList(selectFileSeq);
                loadStatisticsTable(); // 통계 테이블 출력
            }
        }

        private void _view_toolStripMenuPointEvent(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Tool Strip Menu Point");
            _subPanel.isPoint = true;
            _subPanel.isSelect = false;
            _subPanel.isMeasure = false;
        }
        private void _view_toolStripMenuZoomEvent(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Tool Strip Menu Zoom");
            _subPanel.isPoint = false;
            _subPanel.isSelect = true;
            _subPanel.isMeasure = false;
        }
        private void _view_toolStripMenuRulerEvent(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Tool Strip Menu Ruler");
            _subPanel.isPoint = false;
            _subPanel.isSelect = false;
            _subPanel.isMeasure = true;
        }

        private void _view_rcvFocusOnOffEvent(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var checkItem = e.Item as DevExpress.XtraBars.BarCheckItem;
            //checkItem.ImageOptions.SvgImage = checkItem.Checked ? Properties.Resources.PinButton : Properties.Resources.UnpinButton;
            checkItem.ImageOptions.SvgImage = checkItem.Checked ? Properties.Resources.DisableFocusMove : Properties.Resources.EnableFocusMove;
            _subPanel.isPointFocus = checkItem.Checked ? true : false;
        }
    }
}
