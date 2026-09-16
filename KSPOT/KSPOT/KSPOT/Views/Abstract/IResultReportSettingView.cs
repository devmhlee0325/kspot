using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using System;

namespace KSPOT.Views.Abstract
{
    interface IResultReportSettingView
    {
        CheckedListBoxControl fileListBox { get; set; }
        bool[] isCheckedFiles { get; set; }
        bool[] isSelectedItems { get; set; }
        int intIntervalSize { get; set; }
        bool[] isSelectedTypes { get;set; }

        CheckEdit CheckEdit1 { get; }
        CheckEdit CheckEdit2 { get; }
        CheckEdit CheckEdit3 { get; }
        CheckEdit CheckEdit4 { get; }
        CheckEdit CheckEdit5 { get; }
        CheckEdit CheckEdit31 { get; }
        CheckEdit CheckEdit32 { get; }
        CheckEdit CheckEdit33 { get; }
        TextEdit IntervalSizeBox { get; }
        TextEdit CoverTitle { get; set; }
        TextEdit SubTitle01 { get; set; }
        TextEdit SubTitle02 { get; set; }
        TextEdit SubTitle03 { get; set; }
        TextEdit SubTitle04 { get; set; }
        TextEdit SubTitle05 { get; set; }
        TextEdit SubTitle06 { get; set; }


        event EventHandler LoadView;
        event EventHandler ShowReportClick;

        void showReport();
    }
}
