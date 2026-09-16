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
    interface IOrderView
    {
        string OrderNumber { get; set; }
        GridControl gridControl { get; set; }
        GridView gridView { get; set; }
        DateEdit dtOrderDt { get; set; }
        LookUpEdit luOrderType { get; set; }
        DateEdit dtDueDt { get; set; }

        event EventHandler LoadView;
        event EventHandler AddClientEvent;
        event EventHandler SaveEvent;

        void CancelEvent();
    }
}
