using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using KSPOT_LICENSE.Presenters;
using KSPOT_LICENSE.Views.Abstract;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KSPOT_LICENSE.Views.Concrete
{
    public partial class AdministratorView : XtraUserControl, IAdministratorView
    {
        public GridControl issuerGridControl
        {
            get { return gridControl1; }
            set { gridControl1 = value; }
        }
        public GridView issuerGridView
        {
            get { return gridView1; }
            set { gridView1 = value; }
        }
        public GridControl sellerGridControl
        {
            get { return gridControl2; }
            set { gridControl2 = value; }
        }
        public GridView sellerGridView
        {
            get { return gridView2; }
            set { gridView2 = value; }
        }
        public AdministratorView()
        {
            InitializeComponent();

            new AdministratorPresenter(this);
        }

        public event EventHandler LoadView;
        public event EventHandler UpdateView;

        private void AdministratorView_Load(object sender, EventArgs e)
        {
            if (LoadView != null)
                LoadView(sender, e);
        }

        internal new void Update()
        {
            if (UpdateView != null)
                UpdateView(this, null);
        }
    }
}
