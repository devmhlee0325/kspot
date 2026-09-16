using DevExpress.XtraBars.Docking;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using KSPOT.Helpers;
using KSPOT.Presenters;
using KSPOT.Views.Abstract;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace KSPOT.Views.Concrete
{
    public partial class AnalysisDataView : DevExpress.XtraEditors.XtraUserControl, IAnalysisDataView
    {
        internal AnalysisDataPresenter analysisDataPresenter;
        public int convertBackImgState { get; set; } = 0;

        public System.Windows.Forms.UserControl analysisDataView
        {
            get { return this; }
        }

        public PanelControl imagePanel
        {
            get { return ImagePanel; }
            set { ImagePanel = value; }
        }
        public PanelControl spectrumPanel
        {
            get { return SpectrumPanel; }
            set { SpectrumPanel = value; }
        }
        public ListBoxControl enviFileListBox
        {
            get { return EnviFileListBox; }
            set { EnviFileListBox = value; }
        }
        public ImageListBoxControl materialImageBox
        {
            get { return MaterialImageBox; }
            set { MaterialImageBox = value; }
        }
        public System.Windows.Forms.Panel openCvPointPanel
        {
            get { return OpenCvPointPanel; }
            set { OpenCvPointPanel = value; }
        }

        public PanelControl diagramMenuPanel
        {
            get { return DiagramMenuPanel; }
            set { DiagramMenuPanel = value; }
        }

        public DiagramMenuBar diagramMenuBar { get; set; }

        public DevExpress.Utils.Layout.TablePanel totalAnalysisTablePanel
        {
            get { return tablePanel1; }
            set { tablePanel1 = value; }
        }
        public DevExpress.XtraEditors.SimpleButton convertBackgroundButton
        {
            get { return btnConvertBackground; }
            set { btnConvertBackground = value; }
        }

        public PanelControl detectedPanel
        {
            get { return panelControl2; }
            set { panelControl2 = value; }
        }

        public DockPanel dockPanelPlotView
        {
            get { return dockPanel4; }
            set { dockPanel4 = value; }
        }
        public DockPanel dockPanelGridView
        {
            get { return dockPanel1; }
            set { dockPanel1 = value; }
        }
        public TrackBarControl transparencyTrackBar
        {
            get { return trackBarControl1; }
            set { trackBarControl1 = value; }
        }

        public AnalysisDataView(AnalyzeType type)
        {
            InitializeComponent();

            analysisDataPresenter = new AnalysisDataPresenter(this, type);

            //lineDrawer = new LineDrawer(chartControl1);

            // Dock Panel 초기화
            new Helpers.UI.DockPanelManager().initDockManager(dockManager1);
        }

        public event EventHandler LoadView;
        //public event EventHandler HomeEvent;
        //public event EventHandler GoBackEvent;
        public event EventHandler EnviFileSelectEvent;
        public event EventHandler MaterialSelectEvent;
        //public event EventHandler OpenReportEvent;
        //public event EventHandler DownloadExcelEvent;
        public event EventHandler toolStripMenuValueEditEvent;
        public event EventHandler toolStripMenuCellMergeEvent;
        public event EventHandler toolStripMenuCellDeleteEvent;
        public event EventHandler toolStripMenuPointEvent;
        public event EventHandler toolStripMenuZoomEvent;
        public event EventHandler toolStripMenuRulerEvent;
        public event EventHandler ConvertViedioImageEvent;
        public event EventHandler ConvertHeatmapEvent;
        public event EventHandler ConvertNoneImageEvent;
        public event EventHandler PlotResizeEvent;
        //public event KeyEventHandler sizeRangeEnterEvent;

        public event RowClickEventHandler RowClickEvent;
        public event CustomRowCellEditEventHandler RowCheckEvent;
        public event RowCellClickEventHandler RowCellClickEvent;
        //public event RowCellCustomDrawEventHandler RowCellDrawEvent;
        //public event SelectionChangedEventHandler SelectionChangedEvent;
        public event EventHandler ParticleTransparencyChangeEvent;

        private void AnalysisDataView_Load(object sender, EventArgs e)
        {       
            if (LoadView != null)
                LoadView(sender, e);

            // Axis Title 작성
            new ChartHelper().drawAxisOpenCvLabel(OpenCvParentPanel);

            // 폰트 적용
            labelControl1.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
            labelControl2.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
            labelControl17.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
            labelControl3.Font = Helpers.FontManager.customFont(9, Helpers.ExtFontStyle.Default);
        }

        private void EnviFileListBox_SelectedValueChanged(object sender, EventArgs e)
        {
            if (EnviFileSelectEvent != null)
                EnviFileSelectEvent(sender, e);
        }

        private void MaterialListBox_SelectedValueChanged(object sender, EventArgs e)
        {
            if (MaterialSelectEvent != null)
                MaterialSelectEvent(sender, e);
        }

        #region 길이측정 기능
        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //if(lineDrawer != null)
            //    lineDrawer.StartMeasurement();

            if (toolStripMenuPointEvent != null)
                toolStripMenuPointEvent(sender, e);
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            //if (lineDrawer != null)
            //    lineDrawer.EndMeasurement();

            if (toolStripMenuZoomEvent != null)
                toolStripMenuZoomEvent(sender, e);
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            if (toolStripMenuRulerEvent != null)
                toolStripMenuRulerEvent(sender, e);
        }
        #endregion

        private void toolStripMenu_ValueEdit_Click(object sender, EventArgs e)
        {
            if (toolStripMenuValueEditEvent != null)
                toolStripMenuValueEditEvent(sender, e);
        }

        private void toolStripMenu_CellMerge_Click(object sender, EventArgs e)
        {
            if (toolStripMenuCellMergeEvent != null)
                toolStripMenuCellMergeEvent(sender, e);
        }

        private void toolStripMenu_CellDelete_Click(object sender, EventArgs e)
        {
            if (toolStripMenuCellDeleteEvent != null)
                toolStripMenuCellDeleteEvent(sender, e);
        }

        private void gridViewResultList_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (RowClickEvent != null)
                RowClickEvent(sender, e);
        }
        private void gridViewResultList_CustomRowCellEdit(object sender, CustomRowCellEditEventArgs e)
        {
            if (RowCheckEvent != null)
                RowCheckEvent(sender, e);
        }
        private void gridViewResultList_RowCellClick(object sender, RowCellClickEventArgs e)
        {
            if (RowCellClickEvent != null)
                RowCellClickEvent(sender, e);
        }

        //private void gridViewResultList_CustomDrawCell(object sender, RowCellCustomDrawEventArgs e)
        //{
        //    if (RowCellDrawEvent != null)
        //        RowCellDrawEvent(sender, e);
        //}
        public void addPointToken(string fileSeq, OpenCvSharp.Point point, string materialName = "")
        {
            analysisDataPresenter.addPointToken(fileSeq, point);
        }

        //public void showSpectrum(string fileSeq, OpenCvSharp.Point point, string materialName = "")
        //{
        //    analysisDataPresenter.showSpectrum(fileSeq, point, materialName);
        //}
        //private void gridViewResultList_SelectionChanged(object sender, DevExpress.Data.SelectionChangedEventArgs e)
        //{
        //    if (SelectionChangedEvent != null)
        //        SelectionChangedEvent(sender, e);
        //}

        //private void simpleButton1_Click(object sender, EventArgs e)
        //{
        //    if (DownloadExcelEvent != null)
        //        DownloadExcelEvent(sender, e);
        //}

        private void btnHeatmap_Click(object sender, EventArgs e)
        {
            //if (ConvertHeatmapEvent != null)
            //    ConvertHeatmapEvent(sender, e);

        }

        private void ImagePanel_Resize(object sender, EventArgs e)
        {
            if (PlotResizeEvent != null)
                PlotResizeEvent(sender, e);
        }

        private void trackBarControl1_MouseCaptureChanged(object sender, EventArgs e)
        {
            if (ParticleTransparencyChangeEvent != null)
                ParticleTransparencyChangeEvent(sender, e);
        }

        private void btnConvertBackground_MouseUp(object sender, MouseEventArgs e)
        {
            if(e.Button == MouseButtons.Left)
            {
                SimpleButton btn = sender as SimpleButton;
                Point point = new Point(ImagePanel.Location.X + btn.Location.X, ImagePanel.Location.Y + btn.Location.Y);
                contextMenuStrip3.Show(Control.MousePosition);
            }
        }

        private void contextMenuStrip3_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            if (e.ClickedItem.Name == "btnVideoImg")
            {
                if (ConvertViedioImageEvent != null)
                    ConvertViedioImageEvent(sender, e);
            }
            else if (e.ClickedItem.Name == "btnDataImg")
            {
                if (ConvertHeatmapEvent != null)
                    ConvertHeatmapEvent(sender, e);
            }
            else if (e.ClickedItem.Name == "btnNone")
            {
                if (ConvertNoneImageEvent != null)
                    ConvertNoneImageEvent(sender, e);
            }
        }


        public void preparingReportImage(ImageTypeSuffix imageType, bool isChangedImage = true)
        {
            for (int row = 0; row < enviFileListBox.ItemCount; row++)
            {
                analysisDataPresenter.preparingReportImage(row, imageType, isChangedImage);
            }
        }
    }

    public enum MouseState
    {
        Scroll = 0,
        Point = 1,
        Ruler = 2,
        Zoom = 3,
        Home = 4,
        Back = 5,
        Forward = 6,
        Save = 7,
        AreaSelect = 8,
    }
}
