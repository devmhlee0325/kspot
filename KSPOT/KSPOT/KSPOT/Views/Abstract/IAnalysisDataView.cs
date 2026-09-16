using DevExpress.XtraBars.Docking;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using System;

namespace KSPOT.Views.Abstract
{
    public interface IAnalysisDataView
    {
        int convertBackImgState { get; set; }
        System.Windows.Forms.UserControl analysisDataView { get; }
        DevExpress.XtraEditors.PanelControl imagePanel { get; set; }
        DevExpress.XtraEditors.PanelControl spectrumPanel { get; set; }
        DevExpress.XtraEditors.ListBoxControl enviFileListBox { get; set; }
        DevExpress.XtraEditors.ImageListBoxControl materialImageBox { get; set; }
        //DevExpress.XtraGrid.GridControl resultListGridControl { get; set; }
        //DevExpress.XtraGrid.Views.Grid.GridView resultListGridView { get; set; }
        //DevExpress.XtraCharts.ChartControl pointChartControl { get; set; }
        System.Windows.Forms.Panel openCvPointPanel { get; set; }
        //DevExpress.XtraCharts.ChartControl spectrumChartControl { get; set; }
        DevExpress.XtraEditors.PanelControl diagramMenuPanel { get; set; }
        Concrete.DiagramMenuBar diagramMenuBar { get; set; }
        //DevExpress.XtraEditors.MemoEdit materialDataMemoEdit { get; set; }
        DevExpress.Utils.Layout.TablePanel totalAnalysisTablePanel { get; set; }
        DevExpress.XtraEditors.SimpleButton convertBackgroundButton { get; set; }
        TrackBarControl transparencyTrackBar { get; set; }
        //DevExpress.XtraCharts.ChartControl histogramChart { get; set; }
        //DevExpress.XtraEditors.TextEdit sizeRange { get; set; }
        PanelControl detectedPanel { get; set; }
        DockPanel dockPanelPlotView { get; set; }
        DockPanel dockPanelGridView { get; set; }


        event EventHandler LoadView;
        //event EventHandler HomeEvent;
        //event EventHandler GoBackEvent;
        event EventHandler EnviFileSelectEvent;
        event EventHandler MaterialSelectEvent;
        //event EventHandler OpenReportEvent;
        //event EventHandler DownloadExcelEvent;
        event EventHandler toolStripMenuValueEditEvent;
        event EventHandler toolStripMenuCellMergeEvent;
        event EventHandler toolStripMenuCellDeleteEvent;
        event EventHandler toolStripMenuPointEvent;
        event EventHandler toolStripMenuZoomEvent;
        event EventHandler toolStripMenuRulerEvent;
        event EventHandler ConvertViedioImageEvent;
        event EventHandler ConvertHeatmapEvent;
        event EventHandler ConvertNoneImageEvent;
        event EventHandler PlotResizeEvent;
        //event KeyEventHandler sizeRangeEnterEvent;

        event RowClickEventHandler RowClickEvent;
        event CustomRowCellEditEventHandler RowCheckEvent;
        event RowCellClickEventHandler RowCellClickEvent;
        event EventHandler ParticleTransparencyChangeEvent;
        //event RowCellCustomDrawEventHandler RowCellDrawEvent;
        //event SelectionChangedEventHandler SelectionChangedEvent;

        // abstract class
        void addPointToken(string fileSeq, OpenCvSharp.Point point, string materialName = "");
        void preparingReportImage(ImageTypeSuffix imageType, bool isChangedImage = true);

    }
}
