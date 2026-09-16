using DevExpress.XtraBars;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.BandedGrid;
using DevExpress.XtraEditors.Repository;
using KSPOT.Views.Concrete;
using System;
using DevExpress.Utils.Layout;
using DevExpress.XtraTab;

namespace KSPOT.Views.Abstract
{
    interface IAnalysisResultDetectedView
    {
        AnalyzeType analyzeType { get; set; }
        int dataSeq { get; set; }
        int fileSeq { get; set; }
        string anlySeq { get; set; }
        string materialName { get; set; }
        bool isEditable { get; set; }
        string subTitle { get; set; }

        NoDataView noDataView { get; set; }

        XtraTabControl tabPanel { get; set; }

        GridControl resultListGridControl { get; set; }
        GridView resultListGridView { get; set; }
        ChartControl histogramChart { get; set; }
        BarManager barManager { get; set; }
        DevExpress.XtraBars.BarEditItem sizeRange { get; set; }
        //DevExpress.XtraBars.Bar toolBarEditControl { get; set; }
        DevExpress.XtraBars.Bar toolBarControl { get; set; }
        BarButtonItem toolBarEditItem1 { get; set; }
        BarButtonItem toolBarEditItem2 { get; set; }
        BarButtonItem toolBarEditItem3 { get; set; }
        BarButtonItem toolBarEditItem4 { get; set; }
        BarSubItem toolBarEditItem5 { get; set; }
        BarEditItem cbMaterialClass { get; set; }
        BarSubItem shapeTypeMenu { get; set; }
        TokenEdit ParticleTokenEdit { get; set; }
        TablePanel mainTablePanel { get; set; }
        BandedGridView bandedGridView { get; set; }
        RepositoryItemButtonEdit gridButtonEdit { get; set; }
        RepositoryItemComboBox materialComboEdit { get; set; }
        RepositoryItemLookUpEdit shapeLookupEdit { get; set; }
        BarButtonItem editDataBarButton { get; set; }
        BarButtonItem mergeParticleBarButton { get; set; }
        BarButtonItem deleteParticleBarButton { get; set; }

        event EventHandler LoadView;
        event EventHandler DownloadExcelEvent;
        event EventHandler rangeEnterEvent;
        event EventHandler savePlotImageEvent;
        event RowCellCustomDrawEventHandler RowCellDrawEvent;
        event FocusedRowChangedEventHandler FocusRowChangedEvent;
        event EventHandler ShapeTypeChangedEvent;
        event ItemClickEventHandler BarManagerItemClickEvent;
        event EventHandler selectParticleEvent;

        void DataUpdate(AnalyzeType type, int dataseq, int fileseq, string anlyseq, string materialname = "");
        void DataUpdate(AnalyzeType type, int dataseq, string anlyseq);

        void cbEditValueChangedEvent(object sender, EventArgs e);
        void selectionChangedEvent(object sender, EventArgs e);
        void columnFilterChangedEvent(object sender, EventArgs e);
        void tokenValueChangedEvent();
    }
}
