using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using System;

namespace KSPOT.Views.Abstract
{
    interface ISampleInfoView
    {
        int themeSeq { get; set; }
        string dataSeq { get; set; }
        XtraForm thisForm { get; }
        TextEdit tbSampleName { get; set; }
        TextEdit tbObjective { get; set; }
        TextEdit tbSampleRemark { get; set; }
        LookUpEdit cbClassification { get; set; }
        GridControl dataSettingGrid { get; set; }
        GridView dataSettingGridView { get; set; }
        SimpleButton btnDelete { get; set; }

        event EventHandler loadView;
        event EventHandler btnDeleteClick;
        event EventHandler btnSaveClick;
        event EventHandler setClassificationClick;
        event ItemClickEventHandler btnAddFileClick;
        event ItemClickEventHandler btnRemoveFileClick;
        event InitNewRowEventHandler initNewRowEvent;
    }
}
