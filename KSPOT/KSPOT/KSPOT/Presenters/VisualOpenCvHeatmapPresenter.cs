using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using KSPOT.Views.Abstract;
using KSPOT.Views.Concrete;
using KSPOT.Helpers;
using KSPOT.Helpers.OpenCv;
using KSPOT.Models;
using KSPOT.Presenters;
using DevExpress.XtraEditors;
using DevExpress.XtraCharts;
using DevExpress.Utils.Layout;
using OpenCvSharp;
using System.Data;

namespace KSPOT.Presenters
{
    class VisualOpenCvHeatmapPresenter
    {
        private readonly IVisualOpenCvHeatmapView _view;
        private OpenCvHeatmap _heatmapPlot;
        private OpenCvHeatmap _mosaicPlot;
        private VisualPrintModel _model;
        private LogSingleton _logger;
        private int _logNumber = LogNumber.VisualHeatmapView.ToInteger();
        private EnviHeaderStruct _enviStruct;

        public VisualOpenCvHeatmapPresenter(IVisualOpenCvHeatmapView view)
        {
            _view = view;

            Setup();
            WireViewEvents();
        }

        #region Settings
        private void Setup()
        {
            InstanceSetting();
            MenubarSetting();

        }
        private void InstanceSetting()
        {
            _model = new VisualPrintModel();
            _logger = LogSingleton.Instance;
            _enviStruct = new DataFileManager().loadEnviInfo(GlobalVariable.dataSeq, _view.fileSeq);
        }

        private void MenubarSetting()
        {
            _view.diagramMenuBar = new DiagramMenuBar();
            _view.diagramMenuPanel.Controls.Add(_view.diagramMenuBar);
            _view.diagramMenuBar.Dock = System.Windows.Forms.DockStyle.Fill;
            //_view.diagramMenuBar.BtnAngleFix.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            _view.diagramMenuBar.BtnSave.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            _view.diagramMenuBar.BtnSaves.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;

            // 이미지 불러오기 삭제
            bool btnVisibleFlag = false;
            DataFileType dataType = new DataFileManager().loadFileType(GlobalVariable.dataSeq, _view.fileSeq);
            if (dataType == DataFileType.Envi) { btnVisibleFlag = true; }
            _view.btnLoadImage.Visible = btnVisibleFlag;
            _view.btnDelImage.Visible = btnVisibleFlag;
        }
        #endregion
        #region Events
        private void WireViewEvents()
        {
            // Diagram Event
            _view.diagramMenuBar.BtnHomeClick += _diagram_BtnHomeClick;
            _view.diagramMenuBar.BtnBackClick += _diagram_BtnBackClick;
            _view.diagramMenuBar.BtnForwardClick += _diagram_BtnForwardClick;
            _view.diagramMenuBar.BtnScrollMouseClick += _diagramMenu_BtnScrollMouseClick;
            _view.diagramMenuBar.BtnZoomClick += _diagramMenu_BtnZoomClick;
            _view.diagramMenuBar.BtnPointClick += _diagramMenu_BtnPointClick;
            _view.diagramMenuBar.BtnRulerClick += _diagramMenu_BtnRulerClick;
            _view.diagramMenuBar.BtnSaveClick += _diagramMenu_BtnSaveClick;
            _view.diagramMenuBar.BtnSaveVideoClick += _diagramMenu_BtnSaveVideoClick;

            // VisualPrint Event
            _view.LoadView += _view_LoadView;
            _view.LoadMosaicClickEvent += _view_LoadMosaicClickEvent;
            _view.DelMosaicClickEvent += _view_DelMosaicClickEvent;
            _view.BandTrackBarMouseCaptureChangedEvent += _view_BandTrackBarMouseCaptureChangedEvent;
            _view.VisualTablePanelResizeEvent += _view_VisualTablePanelResizeEvent;
        }
        private void _view_LoadView(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Load Heatmap View");

            // Axis Title 작성
            new ChartHelper().drawAxisOpenCvLabel(_view.heatmapParentPanel);
            new ChartHelper().drawAxisOpenCvLabel(_view.mosaicParentPanel);

            // trackbar control
            //EnviHeaderStruct structs = new DataFileManager().loadEnviInfo(GlobalVariable.dataSeq, _view.fileSeq);
            int bands = Convert.ToInt32(_enviStruct.bands) - 1;
            _view.bandTrackBar.Properties.Minimum = 0;
            _view.bandTrackBar.Properties.Maximum = bands;
            _view.bandTrackBar.Properties.TickFrequency = bands / 5;
            _view.bandTrackBar.Properties.ShowValueToolTip = true;
            _view.bandTrackBar.Properties.AllowFocused = true;
            loadBandTrackBarLabel(_view.bandTrackBar);
        }
        private void _view_LoadMosaicClickEvent(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Load Mosaic");
            showMosaicDialog();
        }
        private void _view_DelMosaicClickEvent(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Delete Mosaic");
            delMosaicImage();
        }
        private void _view_BandTrackBarMouseCaptureChangedEvent(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Band track bar mouse capture");
            TrackBarControl trackBar = sender as TrackBarControl;
            loadBandTrackBarLabel(trackBar);
            reloadHeatmap();
        }
        private void loadBandTrackBarLabel(TrackBarControl trackBar)
        {
            //EnviHeaderStruct structs = new DataFileManager().loadEnviInfo(GlobalVariable.dataSeq, _view.fileSeq);
            double wavelength = _enviStruct.wavelength[trackBar.Value];
            _view.bandLabelControl.Text = $"Wavelength: {wavelength.ToString("#,##0.##")}";
        }
        private void _view_VisualTablePanelResizeEvent(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Table Panel Resize");

            if (_heatmapPlot == null)
                return;
            if (_mosaicPlot == null)
                return;

            //resizePanelRatio(heatmapPanel, _heatmapPlot);
            //resizePanelRatio(mosaicPanel, _mosaicPlot);
            _heatmapPlot.rcvResizePanel(e);
            _mosaicPlot.rcvResizePanel(e);
        }
        #endregion
        #region Recive Events
        private void rcvMouseDown(int angleNum, MouseEventArgs e)
        {
            if (angleNum == 1)
            {
                _mosaicPlot.rcvMouseDown(e);
            }
            else if (angleNum == 2)
            {
                _heatmapPlot.rcvMouseDown(e);
            }
        }
        private void rcvMouseMove(int angleNum, MouseEventArgs e)
        {
            if (angleNum == 1)
            {
                _mosaicPlot.rcvMouseMove(e);
            }
            else if (angleNum == 2)
            {
                _heatmapPlot.rcvMouseMove(e);
            }
        }
        private void rcvHeatmapImageUpdate(int angleNum, MouseEventArgs e)
        {
            if (angleNum == 1)
            {
                _mosaicPlot.rcvMouseUp(e);
            }
            else if (angleNum == 2)
            {
                _heatmapPlot.rcvMouseUp(e);
            }
        }
        #endregion
        #region DiagramMenuBar Events
        private void _diagram_BtnHomeClick(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Diagram Menu Home");

            _heatmapPlot.MouseChangeEvents(MouseState.Home);
            _mosaicPlot.MouseChangeEvents(MouseState.Home);

            // resize plot
            _view_VisualTablePanelResizeEvent(_view.visualTablePanel, null);
        }
        private void _diagram_BtnBackClick(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Diagram Menu Back");

            _heatmapPlot.MouseChangeEvents(MouseState.Back);
            _mosaicPlot.MouseChangeEvents(MouseState.Back);

            // resize plot
            _view_VisualTablePanelResizeEvent(_view.visualTablePanel, null);
        }
        private void _diagram_BtnForwardClick(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Diagram Menu Forward");

            _heatmapPlot.MouseChangeEvents(MouseState.Forward);
            _mosaicPlot.MouseChangeEvents(MouseState.Forward);

            // resize plot
            _view_VisualTablePanelResizeEvent(_view.visualTablePanel, null);
        }
        private void _diagramMenu_BtnScrollMouseClick(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Diagram Menu Scroll Mouse");

            _heatmapPlot.MouseChangeEvents(MouseState.Scroll);
            _mosaicPlot.MouseChangeEvents(MouseState.Scroll);
        }
        private void _diagramMenu_BtnZoomClick(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Diagram Menu Zoom");

            _heatmapPlot.MouseChangeEvents(MouseState.Zoom);
            _mosaicPlot.MouseChangeEvents(MouseState.Zoom);
        }
        private void _diagramMenu_BtnPointClick(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Diagram Menu Point");

            _heatmapPlot.MouseChangeEvents(MouseState.Point);
            _mosaicPlot.MouseChangeEvents(MouseState.Point);
        }
        private void _diagramMenu_BtnRulerClick(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Diagram Menu Ruler");

            _heatmapPlot.MouseChangeEvents(MouseState.Ruler);
            _mosaicPlot.MouseChangeEvents(MouseState.Ruler);
        }
        private void _diagramMenu_BtnSaveClick(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Diagram Menu Save");

            _heatmapPlot.MouseChangeEvents(MouseState.Save);
            //_mosaicPlot.MouseChangeEvents(MouseState.Save);
        }
        private void _diagramMenu_BtnSaveVideoClick(object sender, EventArgs e)
        {
            _mosaicPlot.MouseChangeEvents(MouseState.Save);
        }
        #endregion
        #region Public Method
        public void showHeatmap(List<float[]> enviDataList, OpenCvSharp.Mat mosaicMat)
        {
            try
            {
                DevExpressHelper.Loading.Open();
                showHeatmapPlot(enviDataList);
                showMosaic(mosaicMat);
            }
            catch (Exception ex) { _logger.Log(Helpers.LogLevel.Warning, _logNumber, ex); }
            finally { DevExpressHelper.Loading.Close(); }
        }
        public void showSpectrum(OpenCvSharp.Point point)
        {
            //EnviHeaderStruct structs = new DataFileManager().loadEnviInfo(GlobalVariable.dataSeq, _view.fileSeq);

            // 좌표 원상복구
            //int rows = Convert.ToInt32(_enviStruct.lines);
            //int posX = point.X;
            //int posY = rows - 1 - point.Y;
            var (posX, posY) = new Helpers.OpenCv.DrawHeatmap().loadPosition(_enviStruct, point);

            try
            {
                DevExpressHelper.Loading.Open();

                // 데이터 호출
                DevExpressHelper.Loading.Text("Load Spectrum Data");
                int fileIdx = Convert.ToInt32(_view.fileSeq) - 1;
                //List<string> spectrumData = new PythonDataFormat().pyListToSpectrumList(PythonExecute.Instance.envi3DDatas[fileIdx], posX, posY);
                List<double> spectrumData = new DataFileManager().loadBandData(GlobalVariable.dataSeq, _view.fileSeq, posX, posY);

                // line chart
                DevExpressHelper.Loading.Text("Draw Spectrum");
                Models.VisualPrintModel model = new Models.VisualPrintModel();
                string seriesName = model.loadPositionLegend(_enviStruct, posX, posY);

                DevExpress.XtraCharts.Series series = new ChartHelper().loadUnknownSpectrumSeries(spectrumData, _enviStruct, seriesName);
                _view.spectrumView.spectrumChart.Series.Clear();
                _view.spectrumView.spectrumChart.Series.Add(series);
                _view.spectrumView.refBarEditComboBox.EditValue = null;
                new ChartHelper().setSpectrumDesign(_view.spectrumView.spectrumChart, DevExpress.XtraCharts.LegendMarkerMode.CheckBox); // spectrum design

                // z plot, axis 지정
                _enviStruct = new DataFileManager().setZPlotStruct(_view.spectrumView.zplotBarEditComboBox, _enviStruct);
                new DataFileManager().setZPlotBox(_view.spectrumView.zplotBarEditComboBox, _enviStruct.zplot_type);
                ((XYDiagram)_view.spectrumView.spectrumChart.Diagram).AxisY.Title.Text = new DataFileManager().loadZPlotAxis(_view.spectrumView.zplotBarEditComboBox.EditValue.ToString());

                _view.spectrumView.spectrumChart.PaletteName = "Grayscale"; // default palette
            }
            catch (Exception ex) { _logger.Log(Helpers.LogLevel.Warning, _logNumber, ex); }
            finally { DevExpressHelper.Loading.Close(); }
        }
        public void showMultipleZoomImage(int angleNum, Rect selectionRect)
        {
            if (angleNum == 1)
            {
                _mosaicPlot.showZoomImage(selectionRect);
            }
            else if (angleNum == 2)
            {
                _heatmapPlot.showZoomImage(selectionRect);
            }
        }
        public void showMultipleDrawPoint(int angleNum, OpenCvSharp.Point point, Rect selectRect)
        {
            if (angleNum == 1)
            {
                _mosaicPlot.drawPoint(point, selectRect);
            }
            else if (angleNum == 2)
            {
                _heatmapPlot.drawPoint(point, selectRect);
            }
            // show spectrum
            showSpectrum(point);
        }

        public void showMultipleWheelScroll(int angleNum, MouseEventArgs e)
        {
            if (angleNum == 1)
            {
                _mosaicPlot.MouseWheelScroll(e);
            }
            else if (angleNum == 2)
            {
                _heatmapPlot.MouseWheelScroll(e);
            }
        }

        public void multipleRulerClear(int angleNum)
        {
            if (angleNum == 1)
            {
                _mosaicPlot.rulerClear();
            }
            else if (angleNum == 2)
            {
                _heatmapPlot.rulerClear();
            }
        }
        #endregion

        private void showHeatmapPlot(List<float[]> enviDataList)
        {
            // envi 관련
            //Helpers.EnviHeaderStruct structs = new Helpers.DataFileManager().loadEnviInfo(GlobalVariable.dataSeq, _view.fileSeq);
            int _enviWidth = Convert.ToInt32(_enviStruct.samples);
            int _enviHeight = Convert.ToInt32(_enviStruct.lines);

            // OpenCvHeatmap 처리
            OpenCvSharp.Mat heatmapMat = new OpenCvSharp.Mat(new OpenCvSharp.Size(_enviWidth, _enviHeight), OpenCvSharp.MatType.CV_8UC3, new OpenCvSharp.Scalar(0, 0, 0));
            _heatmapPlot = new OpenCvHeatmap(_view.diagramMenuBar, _view, heatmapMat, _view.fileSeq, enviDataList);
            _heatmapPlot.angleNumber = 1;
            _heatmapPlot.originStartX = (int)Math.Round(_enviStruct.start_x);
            _heatmapPlot.originStartY = (int)Math.Round(_enviStruct.start_y);
            _heatmapPlot.originEndX = (int)Math.Round(new DataFileManager().convertRealXCoordinate(_enviStruct, _enviWidth));
            _heatmapPlot.originEndY = (int)Math.Round(new DataFileManager().convertRealYCoordinate(_enviStruct, _enviHeight));
            _heatmapPlot.yMax = _enviStruct.samples;
            _heatmapPlot.MouseChangeEvents(MouseState.Point);
            _heatmapPlot.sndMouseDown += rcvMouseDown;
            _heatmapPlot.sndMouseMove += rcvMouseMove;
            _heatmapPlot.sndHeatmapImageUpdate += rcvHeatmapImageUpdate;
            //_heatmapPlot.isDataView = true; // 기본값: heatmap 표시
            _heatmapPlot.imageState = 1;

            // particle 그리기
            //_heatmapPlot.initImage(); // heatmap 표시
            _heatmapPlot.srcImage = new DrawHeatmap().drawHeatmap(enviDataList, _enviStruct);
            new DrawHeatmap().drawHeatmapLegend(_view.heatmapLegendPanel, enviDataList);

            _view.heatmapPanel.Controls.Clear();
            _view.heatmapPanel.Controls.Add(_heatmapPlot);
            //_heatmapPlot.Dock = DockStyle.Fill;
            _heatmapPlot.Dock = DockStyle.None;
            _heatmapPlot.Location = new System.Drawing.Point(0, 0);
            _heatmapPlot.Width = _view.heatmapPanel.Width;
            _heatmapPlot.Height = _view.heatmapPanel.Height;
            _heatmapPlot.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        }
        private void reloadHeatmap()
        {
            try
            {
                DevExpressHelper.Loading.Open();
                DevExpressHelper.Loading.Text("Envi file is being reloaded.");

                // 데이터 호출 with band
                int nowBandIndex = _view.bandTrackBar.Value;
                int fileIdx = Convert.ToInt32(_view.fileSeq) - 1;
                //List<string[]> enviDataList = new PythonDataFormat().pyListTo2DList(PythonExecute.Instance.envi3DDatas[fileIdx], nowBandIndex);
                List<float[]> enviDataList = new DataFileManager().loadEnvi2dData(_enviStruct, GlobalVariable.dataSeq, _view.fileSeq, nowBandIndex);
                showHeatmapPlot(enviDataList);

                // resize plot
                _view_VisualTablePanelResizeEvent(_view.visualTablePanel, null);
            }
            catch (Exception ex) { _logger.Log(Helpers.LogLevel.Warning, _logNumber, ex); }
            finally { DevExpressHelper.Loading.Close(); }
        }

        private void showMosaic()
        {
            // envi 관련
            //Helpers.EnviHeaderStruct structs = new Helpers.DataFileManager().loadEnviInfo(GlobalVariable.dataSeq, _view.fileSeq);
            int _enviWidth = Convert.ToInt32(_enviStruct.samples);
            int _enviHeight = Convert.ToInt32(_enviStruct.lines);

            // mosaic 관련
            string imagePath = GlobalVariable.MOSAIC_PATH(GlobalVariable.dataSeq, _view.fileSeq);

            //OpenCvSharp.Mat mosaicMat = OpenCvSharp.Cv2.ImRead(imagePath, OpenCvSharp.ImreadModes.Color);
            OpenCvSharp.Mat mosaicMat;
            if (System.IO.File.Exists(imagePath) == true)
            {
                mosaicMat = OpenCvSharp.Cv2.ImRead(imagePath, OpenCvSharp.ImreadModes.Color);
                _view.btnDelImage.Visible = true;
            }
            else
            {
                mosaicMat = new OpenCvSharp.Mat(new OpenCvSharp.Size(_enviWidth, _enviHeight), OpenCvSharp.MatType.CV_8UC3, new OpenCvSharp.Scalar(0, 0, 0));
                _view.btnDelImage.Visible = false;
            }

            //OpenCvSharp.Mat resizeMat = new OpenCvSharp.Mat();
            //OpenCvSharp.Cv2.Resize(mosaicMat, resizeMat, new OpenCvSharp.Size(_enviWidth, _enviHeight));
            //OpenCvSharp.Mat resizeMat = new Helpers.OpenCv.DrawHeatmap().ResizeMat(mosaicMat);
            //OpenCvSharp.Mat resizeMat = new Helpers.OpenCv.DrawHeatmap().ResizeMat(mosaicMat, new OpenCvSharp.Size(_enviWidth, _enviHeight));
            OpenCvSharp.Mat resizeMat = new Helpers.OpenCv.DrawHeatmap().ResizeMat(mosaicMat, _enviStruct);
            _mosaicPlot = new OpenCvHeatmap(_view.diagramMenuBar, _view, resizeMat, _view.fileSeq, null);
            _mosaicPlot.angleNumber = 2;
            _mosaicPlot.originStartX = (int)Math.Round(_enviStruct.start_x);
            _mosaicPlot.originStartY = (int)Math.Round(_enviStruct.start_y);
            _mosaicPlot.originEndX = (int)Math.Round(new DataFileManager().convertRealXCoordinate(_enviStruct, _enviWidth));
            _mosaicPlot.originEndY = (int)Math.Round(new DataFileManager().convertRealYCoordinate(_enviStruct, _enviHeight));
            _mosaicPlot.yMax = _enviStruct.samples;
            _mosaicPlot.MouseChangeEvents(MouseState.Point);
            _mosaicPlot.sndMouseDown += rcvMouseDown;
            _mosaicPlot.sndMouseMove += rcvMouseMove;
            _mosaicPlot.sndHeatmapImageUpdate += rcvHeatmapImageUpdate;
            //_mosaicPlot.isDataView = false; // 기본값: mosaic 표시
            _mosaicPlot.imageState = 0;

            // panel 처리
            _view.mosaicPanel.Controls.Clear();
            _view.mosaicPanel.Controls.Add(_mosaicPlot);
            //_mosaicPlot.Dock = DockStyle.Fill;
            _mosaicPlot.Dock = DockStyle.None;
            _mosaicPlot.Location = new System.Drawing.Point(0, 0);
            _mosaicPlot.Width = _view.mosaicPanel.Width;
            _mosaicPlot.Height = _view.mosaicPanel.Height;
            _mosaicPlot.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        }
        private void showMosaic(OpenCvSharp.Mat mosaicMat)
        {
            // envi 관련
            //Helpers.EnviHeaderStruct structs = new Helpers.DataFileManager().loadEnviInfo(GlobalVariable.dataSeq, _view.fileSeq);
            int _enviWidth = Convert.ToInt32(_enviStruct.samples);
            int _enviHeight = Convert.ToInt32(_enviStruct.lines);

            // mosaic 관련
            //OpenCvSharp.Mat mosaicMat = new OpenCvSharp.Mat(new OpenCvSharp.Size(_enviWidth, _enviHeight), OpenCvSharp.MatType.CV_8UC3, new OpenCvSharp.Scalar(0, 0, 0));

            DevExpressHelper.Loading.Text($"Load image #{_view.fileSeq}");

            // 데이터 호출
            //int fileIdx = Convert.ToInt32(_view.fileSeq) - 1;
            //mosaicMat = new DataFileManager().loadMapImageMat(_enviStruct, GlobalVariable.dataSeq, _view.fileSeq);

            //OpenCvSharp.Mat resizeMat = new OpenCvSharp.Mat();
            //OpenCvSharp.Cv2.Resize(mosaicMat, resizeMat, new OpenCvSharp.Size(_enviWidth, _enviHeight));
            //OpenCvSharp.Mat resizeMat = new Helpers.OpenCv.DrawHeatmap().ResizeMat(mosaicMat);
            //OpenCvSharp.Mat resizeMat = new Helpers.OpenCv.DrawHeatmap().ResizeMat(mosaicMat, new OpenCvSharp.Size(_enviWidth, _enviHeight));
            OpenCvSharp.Mat resizeMat = new Helpers.OpenCv.DrawHeatmap().ResizeMat(mosaicMat, _enviStruct);
            _mosaicPlot = new OpenCvHeatmap(_view.diagramMenuBar, _view, resizeMat, _view.fileSeq, null);
            _mosaicPlot.angleNumber = 2;
            _mosaicPlot.originStartX = (int)Math.Round(_enviStruct.start_x);
            _mosaicPlot.originStartY = (int)Math.Round(_enviStruct.start_y);
            _mosaicPlot.originEndX = (int)Math.Round(new DataFileManager().convertRealXCoordinate(_enviStruct, _enviWidth));
            _mosaicPlot.originEndY = (int)Math.Round(new DataFileManager().convertRealYCoordinate(_enviStruct, _enviHeight));
            _mosaicPlot.yMax = _enviStruct.samples;
            _mosaicPlot.MouseChangeEvents(MouseState.Point);
            _mosaicPlot.sndMouseDown += rcvMouseDown;
            _mosaicPlot.sndMouseMove += rcvMouseMove;
            _mosaicPlot.sndHeatmapImageUpdate += rcvHeatmapImageUpdate;
            //_mosaicPlot.isDataView = false; // 기본값: mosaic 표시
            _mosaicPlot.imageState = 0;

            // panel 처리
            _view.mosaicPanel.Controls.Clear();
            _view.mosaicPanel.Controls.Add(_mosaicPlot);
            //_mosaicPlot.Dock = DockStyle.Fill;
            _mosaicPlot.Dock = DockStyle.None;
            _mosaicPlot.Location = new System.Drawing.Point(0, 0);
            _mosaicPlot.Width = _view.mosaicPanel.Width;
            _mosaicPlot.Height = _view.mosaicPanel.Height;
            _mosaicPlot.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        }

        private void showMosaicDialog()
        {
            OpenFileDialog dialog = DialogManager.openImageDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                string mosaicImagePath = GlobalVariable.MOSAIC_PATH(GlobalVariable.dataSeq, _view.fileSeq);

                string dirPath = System.IO.Path.Combine(GlobalVariable.ENVI_DIR, GlobalVariable.dataSeq);
                // 폴더가 존재하지 않으면 생성
                if (!System.IO.Directory.Exists(dirPath))                
                    System.IO.Directory.CreateDirectory(dirPath);
                
                // 파일 복사
                System.IO.File.Copy(dialog.FileName, mosaicImagePath, true);

                // PictureEdit 에서 Edit 처리
                PictureEdit pictureEdit = new PictureEdit();

                // 대체 코드: FromFile 이 아닌 Stream 에서 로드 후 사용할 것
                using (System.IO.FileStream fs = new System.IO.FileStream(mosaicImagePath, System.IO.FileMode.Open, System.IO.FileAccess.Read, System.IO.FileShare.Read))
                {
                    // 이미지 자동 맞춤
                    Image image = Image.FromStream(fs);
                    Mat cropped = editMosaicImageRedbox(mosaicImagePath);
                    pictureEdit.Image = OpenCvSharp.Extensions.BitmapConverter.ToBitmap(cropped);
                }

                // 이미지 저장 및 반영
                savePictureEditImage(pictureEdit, mosaicImagePath);

                // 이미지 편집 dialog 호출
                DialogResult dr = pictureEdit.ShowImageEditorDialog();

                // 이미지 변경 시 pictureEdit Dialog 변경 내용 반영
                if (dr == DialogResult.OK)
                    savePictureEditImage(pictureEdit, mosaicImagePath);
            }
        }
        private void delMosaicImage()
        {
            DialogResult dr = XtraMessageBox.Show("Do you want to delete the video image?", "notice", MessageBoxButtons.YesNo);

            if(dr == DialogResult.Yes)
            {
                try
                {
                    string mosaicImagePath = GlobalVariable.MOSAIC_PATH(GlobalVariable.dataSeq, _view.fileSeq);
                    System.IO.File.Delete(mosaicImagePath);
                }
                catch(Exception ex)
                {
                    _logger.Log(Helpers.LogLevel.Warning, _logNumber, ex);
                }
                finally
                {
                    showMosaic();
                    _view_VisualTablePanelResizeEvent(_view.visualTablePanel, null); // resize plot
                }
            }
        }
        private void savePictureEditImage(PictureEdit pictureEdit, string mosaicImagePath)
        {
            // 이미지 파일 저장: 최초 저장된 파일 load 시 권한문제 발생
            try { pictureEdit.Image.Save(mosaicImagePath); } catch { }

            // 이미지 반영
            showMosaic();
            _view_VisualTablePanelResizeEvent(_view.visualTablePanel, null); // resize plot
        }

        private Mat editMosaicImageRedbox(string imagePath)
        {
            // 이미지 로드
            Mat src = Cv2.ImRead(imagePath, ImreadModes.Color);

            // 붉은색 박스 감지
            Mat hsv = new Mat();
            Cv2.CvtColor(src, hsv, ColorConversionCodes.BGR2HSV);

            Scalar lowerRed = new Scalar(0, 50, 50);
            Scalar upperRed = new Scalar(10, 255, 255);
            Mat mask1 = new Mat();
            Cv2.InRange(hsv, lowerRed, upperRed, mask1);

            lowerRed = new Scalar(170, 50, 50);
            upperRed = new Scalar(180, 255, 255);
            Mat mask2 = new Mat();
            Cv2.InRange(hsv, lowerRed, upperRed, mask2);

            Mat mask = new Mat();
            Cv2.Add(mask1, mask2, mask);

            // 경계 찾기
            OpenCvSharp.Point[][] contours;
            HierarchyIndex[] hierarchy;
            Cv2.FindContours(mask, out contours, out hierarchy, RetrievalModes.External, ContourApproximationModes.ApproxSimple);

            // 가장 큰 경계 찾기
            Rect boundingBox = new Rect();
            double maxArea = 0;
            foreach (var contour in contours)
            {
                double area = Cv2.ContourArea(contour);
                if (area > maxArea)
                {
                    maxArea = area;
                    boundingBox = Cv2.BoundingRect(contour);
                }
            }

            // 이미지의 해당 영역을 자름
            if (boundingBox.Width > 100 && boundingBox.Height > 100)
            {
                Mat cropped = new Mat(src, boundingBox);
                return cropped;
            }
            return editMosaicImageAxis(imagePath);
        }
        private Mat editMosaicImageAxis(string imagePath)
        {
            // 이미지 로드
            Mat src = Cv2.ImRead(imagePath, ImreadModes.Color);

            // 흰색 배경 감지
            Mat gray = new Mat();
            Cv2.CvtColor(src, gray, ColorConversionCodes.BGR2GRAY);
            Mat binary = new Mat();
            Cv2.Threshold(gray, binary, 240, 255, ThresholdTypes.BinaryInv);

            // 경계 찾기
            OpenCvSharp.Point[][] contours;
            HierarchyIndex[] hierarchy;
            Cv2.FindContours(binary, out contours, out hierarchy, RetrievalModes.External, ContourApproximationModes.ApproxSimple);

            // 가장 큰 경계 찾기
            Rect boundingBox = new Rect();
            double maxArea = 0;
            foreach (var contour in contours)
            {
                double area = Cv2.ContourArea(contour);
                if (area > maxArea)
                {
                    maxArea = area;
                    boundingBox = Cv2.BoundingRect(contour);
                }
            }

            // 이미지의 해당 영역을 자름
            // 이미지의 해당 영역을 자름
            if (boundingBox.Width > 100 && boundingBox.Height > 100)
            {
                Mat cropped = new Mat(src, boundingBox);
                return cropped;
            }
            return src;
        }

    }
}
