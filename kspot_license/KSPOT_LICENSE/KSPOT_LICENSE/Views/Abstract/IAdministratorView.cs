using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSPOT_LICENSE.Views.Abstract
{
    interface IAdministratorView
    {
        GridControl issuerGridControl { get; set; }
        GridView issuerGridView { get; set; }
        GridControl sellerGridControl { get; set; }
        GridView sellerGridView { get; set; }

        event EventHandler LoadView;
        event EventHandler UpdateView;
    }
}
