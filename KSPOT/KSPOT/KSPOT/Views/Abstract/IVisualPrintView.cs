using DevExpress.XtraBars;
using System;

namespace KSPOT.Views.Abstract
{
    interface IVisualPrintView
    {
        System.Windows.Forms.UserControl visualPrintView { get; }
        DevExpress.XtraEditors.PanelControl descriptionPanel { get; set; }

        DevExpress.XtraEditors.TextEdit textEdit_Filename { get; set; }
        DevExpress.XtraEditors.TextEdit textEdit_Binary { get; set; }
        DevExpress.XtraEditors.MemoEdit memoEdit_Directory { get; set; }
        DevExpress.XtraEditors.TextEdit textEdit_Samples { get; set; }
        DevExpress.XtraEditors.TextEdit textEdit_Lines { get; set; }
        DevExpress.XtraEditors.TextEdit textEdit_Bands { get; set; }
        DevExpress.XtraEditors.TextEdit textEdit_WavelengthUnits { get; set; }
        DevExpress.XtraEditors.TextEdit textEdit_ZPlot { get; set; }
        DevExpress.XtraEditors.TextEdit textEdit_PixelSize { get; set; }
        DevExpress.XtraEditors.MemoEdit memoEdit_Description { get; set; }
        DevExpress.XtraBars.Navigation.TabPane navigationTabPage { get; set; }
        DevExpress.XtraEditors.PanelControl spectrumPanel { get; set; }
        DevExpress.XtraBars.Docking.DockPanel dockPanelImageView { get; set; }


        event EventHandler LoadView;
        //event ItemClickEventHandler LoadMosaicEvent;
        //event EventHandler RunAIEvent;
        //event EventHandler RunLibrarySearchEvent;
        event EventHandler ResizePanelEvent;
        event EventHandler OpenDialogEvent;
        event EventHandler TabPaneChangeEvent;

        void rcvOpenDialogEvents(bool rslt);
    }
}
