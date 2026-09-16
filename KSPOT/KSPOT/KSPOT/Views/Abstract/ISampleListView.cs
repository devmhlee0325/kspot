using DevExpress.XtraBars;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Tile;
using System;
using DevExpress.XtraBars.Docking;
using DevExpress.XtraGrid.Views.Base;

namespace KSPOT.Views.Abstract
{
    interface ISampleListView
    {
        int themeSeq { get; set; }
        GridControl sampleListGridControl { get; set; }
        DevExpress.XtraGrid.Views.Grid.GridView sampleListGridView { get; set; }
        GridControl dataInfoGridControl { get; set; }
        TileView dataListTileView { get; set; }
        PanelControl gridPanel { get; set; }
        DockPanel dockPanelDataList { get; set; }
        //string moveSampleSeq { get; set; }
        DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit gridButtonEdit { get; set; }

        event EventHandler LoadView;
        event ItemClickEventHandler btnAddClickEvent;
        event ItemClickEventHandler btnUpdateClickEvent;
        event ItemClickEventHandler btnDeleteClickEvent;
        event ItemClickEventHandler btnHistogramClickEvent;
        event RowClickEventHandler gridRowClickEvent;
        event ButtonPressedEventHandler gridEnviMenuButtonEvent;
        event EventHandler gridEnviMenuDoubleEvent;
        event TileViewItemClickEventHandler dataTileClickEvent;
        event EventHandler UpdateLoadDateTime;
        event RowIndicatorCustomDrawEventHandler gridCustomDrawRowIndicator;
        event RowCellCustomDrawEventHandler gridCustomDrawCellEvent;
    }
}
