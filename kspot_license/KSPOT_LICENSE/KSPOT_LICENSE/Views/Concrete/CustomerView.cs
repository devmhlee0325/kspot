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
    public partial class CustomerView : XtraUserControl, ICustomerView
    {
        public GridControl gridControl
        {
            get { return gridControl1; }
            set { gridControl1 = value; }
        }
        public GridView gridView
        {
            get { return gridView1; }
            set { gridView1 = value; }
        }
        public CustomerView()
        {
            InitializeComponent();

            new CustomerPresenter(this);
        }

        public event EventHandler LoadView;
        public event EventHandler UpdateView;
        public event EventHandler RowInfoShowEvent;       

        private void CustomerView_Load(object sender, EventArgs e)
        {
            if (LoadView != null)
                LoadView(sender, e);
        }
        internal new void Update()
        {
            if (UpdateView != null)
                UpdateView(this, null);
        }

        private void gridView1_DoubleClick(object sender, EventArgs e)
        {
            if (RowInfoShowEvent != null)
                RowInfoShowEvent(sender, e);
        }
    }
}
