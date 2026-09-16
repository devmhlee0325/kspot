using DevExpress.Data;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSPOT_LICENSE.Views.Abstract
{
    interface IClientView
    {
        GridControl gridControl { get; set; }
        GridView gridView { get; set; }
        GridControl customerGridControl { get; set; }
        GridView customerGridView { get; set; }
        //LookUpEdit luManager { get; set; }
        LookUpEdit luAssociationType { get; set; }
        TextEdit tbClientCode { get; set; }
        TextEdit tbBusinessNum { get; set; }
        TextEdit tbClientNm { get; set; }
        TextEdit tbRepresentNm { get; set; }
        TextEdit tbClientAddress { get; set; }
        TextEdit tbClientTel { get; set; }
        TextEdit tbClientFax { get; set; }
        TextEdit tbRemarks { get; set; }
        

        event EventHandler LoadView;
        event RowCellClickEventHandler LoadRowData;
        event SelectionChangedEventHandler GridSelectionChanged;
        event EventHandler NewClientEvent;
        //event EventHandler AddRowEvent;
        event EventHandler SaveEvent;
        event EventHandler DeleteEvent;
        event EventHandler ManagerEditValueChanged;
        event EventHandler CreateClientUidEvent;
        event EventHandler NewCustomerEvent;
        event EventHandler DeleteCustomerEvent;
    }
}
