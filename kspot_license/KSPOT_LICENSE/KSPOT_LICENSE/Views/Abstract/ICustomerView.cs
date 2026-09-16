using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSPOT_LICENSE.Views.Abstract
{
    interface ICustomerView
    {
        GridControl gridControl { get; set; }
        GridView gridView { get; set; }

        event EventHandler LoadView;
        event EventHandler UpdateView;
        event EventHandler RowInfoShowEvent;
    }
}
