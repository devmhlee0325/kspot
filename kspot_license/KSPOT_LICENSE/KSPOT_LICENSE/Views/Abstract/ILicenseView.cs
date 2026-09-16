using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTab;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KSPOT_LICENSE.Views.Abstract
{
    interface ILicenseView
    {
        GridControl gridControl { get; set; }
        GridView gridView { get; set; }
        GridControl completeGridControl { get; set; }
        GridView completeGridView { get; set; }
        GridControl trialGridControl { get; set; }
        GridView trialGridView { get; set; }
        GridControl noneGridControl { get; set; }
        GridView noneGridView { get; set; }
        SimpleButton btnSendEmail { get; set; }

        event EventHandler LoadView;
        event EventHandler UpdateView;
        event EventHandler RowInfoShowEvent;
        event EventHandler ExcelDownloadEvent;
        event EventHandler SendEmailEvent;
        event EventHandler RowClickEvent;
        event TabPageChangedEventHandler TabPageChangedEvent;
        event KeyEventHandler ClipboardEvent;
    }
}
