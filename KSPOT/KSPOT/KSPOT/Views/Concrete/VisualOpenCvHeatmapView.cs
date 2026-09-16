using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using OpenCvSharp;
using DevExpress.XtraEditors;
using DevExpress.XtraCharts;
using DevExpress.Utils.Layout;
using KSPOT.Helpers;
using KSPOT.Helpers.OpenCv;
using KSPOT.Views.Abstract;
using KSPOT.Presenters;

namespace KSPOT.Views.Concrete
{
    public partial class VisualOpenCvHeatmapView : XtraUserControl, IVisualOpenCvHeatmapView
    {
        //private SpectrumView spectrumView = new SpectrumView();
        //private OpenCvHeatmap _heatmapPlot;
        //private OpenCvHeatmap _mosaicPlot;
        //private LogSingleton _logger;
        //private int _logNumber = LogNumber.Visual.ToInteger();

        internal VisualOpenCvHeatmapPresenter visualOpenCvHeatmapPresenter;

        public Panel heatmapPanel
        {
            get { return HeatmapPanel; }
            set { HeatmapPanel = value; }
        }
        public Panel mosaicPanel
        {
            get { return MosaicPanel; }
            set { MosaicPanel = value; }
        }
        public Panel heatmapParentPanel
        {
            get { return HeatmapParentPanel; }
            set { HeatmapParentPanel = value; }
        }
        public Panel mosaicParentPanel
        {
            get { return MosaicParentPanel; }
            set { MosaicParentPanel = value; }
        }
        public Panel heatmapLegendPanel
        {
            get { return HeatmapLegendPanel; }
            set { HeatmapLegendPanel = value; }
        }
        public PanelControl diagramMenuPanel
        {
            get { return DiagramMenuPanel; }
            set { DiagramMenuPanel = value; }
        }
        public TablePanel visualTablePanel
        {
            get { return tablePanel1; }
            set { tablePanel1 = value; }
        }
        public TrackBarControl bandTrackBar
        {
            get { return trackBarControl1; }
            set { trackBarControl1 = value; }
        }
        public LabelControl bandLabelControl
        {
            get { return labelControl4; }
            set { labelControl4 = value; }
        }

        public string fileSeq { get; set; }
        public DiagramMenuBar diagramMenuBar { get; set; }
        public SpectrumView spectrumView { get; set; }
        public SimpleButton btnLoadImage
        {
            get { return btnLoadMosaic; }
            set { btnLoadMosaic = value; }
        }
        public SimpleButton btnDelImage
        {
            get { return btnDelMosaic; }
            set { btnDelMosaic = value; }
        }

        public VisualOpenCvHeatmapView(string seq, SpectrumView chart)
        {
            InitializeComponent();

            spectrumView = chart;
            fileSeq = seq;

            visualOpenCvHeatmapPresenter = new VisualOpenCvHeatmapPresenter(this);

            // 폰트 적용
            btnLoadMosaic.Font = Helpers.FontManager.customBarFont();
            labelControl4.Font = Helpers.FontManager.customBarFont(9);
        }

        public event EventHandler LoadView;
        public event EventHandler LoadMosaicClickEvent;
        public event EventHandler DelMosaicClickEvent;
        public event EventHandler BandTrackBarMouseCaptureChangedEvent;
        public event EventHandler VisualTablePanelResizeEvent;

        private void VisualPrintHeatmapView_Load(object sender, EventArgs e)
        {
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.VisualHeatmapView.ToInteger(), $"Load heatmap");
            if (LoadView != null)
                LoadView(sender, e);
        }

        private void btnLoadMosaic_Click(object sender, EventArgs e)
        {
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.VisualHeatmapView.ToInteger(), $"Clicked load mosaic");
            if (LoadMosaicClickEvent != null)
                LoadMosaicClickEvent(sender, e);
        }

        private void btnDelMosaic_Click(object sender, EventArgs e)
        {
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.VisualHeatmapView.ToInteger(), $"Click Delete mosaic");
            if (DelMosaicClickEvent != null)
                DelMosaicClickEvent(sender, e);
        }

        private void trackBarControl1_MouseCaptureChanged(object sender, EventArgs e)
        {
            if (BandTrackBarMouseCaptureChangedEvent != null)
                BandTrackBarMouseCaptureChangedEvent(sender, e);
        }

        internal void tablePanel1_Resize(object sender, EventArgs e)
        {
            if (VisualTablePanelResizeEvent != null)
                VisualTablePanelResizeEvent(sender, e);
        }

        private void VisualOpenCvHeatmapView_BackColorChanged(object sender, EventArgs e)
        {
            // 어두운 테마 처리시 강제 처리
            if (this.BackColor.Name.Equals(SystemColors.Control.Name))
            {
                DevExpress.Skins.Skin currentSkin = DevExpress.Skins.CommonSkins.GetSkin(DevExpress.LookAndFeel.UserLookAndFeel.Default);
                this.BackColor = currentSkin.TranslateColor(SystemColors.Control);
            }
        }

        // abstract class
        public void showHeatmap(List<float[]> enviDataList, OpenCvSharp.Mat mosaicMat)
        {
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.VisualHeatmapView.ToInteger(), $"Show heatmap");
            visualOpenCvHeatmapPresenter.showHeatmap(enviDataList, mosaicMat);
        }
        public void showSpectrum(OpenCvSharp.Point point)
        {
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.VisualHeatmapView.ToInteger(), $"Show spectrum");
            visualOpenCvHeatmapPresenter.showSpectrum(point);
        }
        public void showMultipleZoomImage(int angleNum, Rect selectionRect)
        {
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.VisualHeatmapView.ToInteger(), $"Zoom image");
            visualOpenCvHeatmapPresenter.showMultipleZoomImage(angleNum, selectionRect);
        }
        public void showMultipleDrawPoint(int angleNum, OpenCvSharp.Point point, Rect selectRect)
        {
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.VisualHeatmapView.ToInteger(), $"Draw point");
            visualOpenCvHeatmapPresenter.showMultipleDrawPoint(angleNum, point, selectRect);
        }
        public void showMultipleWheelScroll(int angleNum, MouseEventArgs e)
        {
            //LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.VisualHeatmapView.ToInteger(), $"Wheel scroll");
            visualOpenCvHeatmapPresenter.showMultipleWheelScroll(angleNum, e);
        }
        public void multipleRulerClear(int angleNum)
        {
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.VisualHeatmapView.ToInteger(), $"Clear ruler");
            visualOpenCvHeatmapPresenter.multipleRulerClear(angleNum);
        }
    }
}
