using DevExpress.XtraBars;
using DevExpress.XtraGrid.Views.Grid;
using System;
using DevExpress.XtraGrid.Views.Tile;
using DevExpress.XtraEditors;
using DevExpress.XtraBars.Docking;

namespace KSPOT.Views.Abstract
{
    interface IThemeListView
    {
        System.Windows.Forms.UserControl themeListView { get; }
        DockPanel themeChartPanel { get; set; }

        DevExpress.XtraGrid.GridControl themeListGridControl { get; set; }
        TileView themeListCardView { get; set; }
        PanelControl dashboardView { get; set; }
        //ComboBoxEdit cbPeriod { get; set; }
        ComboBoxEdit searchDatePeriod { get; set; }
        DateEdit startSearchDate { get; set; }
        DateEdit endSearchDate { get; set; }
        SimpleButton searchButton { get; set; }

        event EventHandler LoadView;
        event ItemClickEventHandler ProjectAddEvent;
        event ItemClickEventHandler ProjectUpdateEvent;
        event ItemClickEventHandler ProjectDeleteEvent;
        event EditFormHiddenEventHandler ProjectInfoUpdateEvent;
        event TileViewItemClickEventHandler ProjectClickEvent;
        event TileViewItemClickEventHandler ProjectDoubleClickEvent;
        event EventHandler PeriodSelectEvent;
        event EventHandler SearchButtonEvent;
        event EventHandler StartCalendarBeforePopupEvent;
        event EventHandler EndCalendarBeforePopupEvent;
        event EventHandler StartCalendarValueChangedEvent;
        event EventHandler EndCalendarValueChangedEvent;
    }
}
