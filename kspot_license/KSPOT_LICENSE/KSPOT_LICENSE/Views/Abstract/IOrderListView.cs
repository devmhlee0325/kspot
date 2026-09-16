using DevExpress.Data;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSPOT_LICENSE.Views.Abstract
{
    interface IOrderListView
    {
        GridControl gridControl { get; set; }
        GridView gridView { get; set; }
        TextEdit tbLicenseType { get; set; }
        TextEdit tbClientName { get; set; }
        SimpleButton btnSearch { get; set; }
        GridControl prodGridControl { get; set; }
        GridView prodGridView { get; set; }

        TextEdit tbProdNum { get; set; }
        LookUpEdit luProdType { get; set; }
        DateEdit dtStartLicense { get; set; }
        DateEdit dtEndLicense { get; set; }
        ComboBoxEdit cbDateUnit { get; set; }
        TextEdit tbVerMajor { get; set; }
        TextEdit tbVerMinor { get; set; }
        TextEdit tbLicenseKey { get; set; }
        SimpleButton btnNewLicenseKey { get; set; }
        TextEdit tbRemark { get; set; }
        ListBoxControl lbOrderList { get; set; }

        event EventHandler LoadView;
        event EventHandler SearchEvent;
        event RowCellClickEventHandler LoadOrderDetailEvent;
        event SelectionChangedEventHandler GridSelectionChanged;

        event EventHandler NewLicenseEvent;
        event RowCellClickEventHandler ProdGridSelectionChanged;
        event EventHandler ProdTypeValueChangedEvent;
        event EventHandler DateUnitSelectedIndexChangedEvent;
        event EventHandler InitNewLicenseKeyEvent;
        event EventHandler SaveEvent;
        event EventHandler DeleteEvent;
        event EventHandler StartDateSelectEvent;
        event EventHandler OrderListSelectEvent;
    }
}
