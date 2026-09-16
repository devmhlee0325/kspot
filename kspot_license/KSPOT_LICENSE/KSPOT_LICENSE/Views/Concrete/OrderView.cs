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
    public partial class OrderView : DevExpress.XtraEditors.XtraUserControl, IOrderView
    {
        public string OrderNumber { get; set; }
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
        public DateEdit dtOrderDt
        {
            get { return OrderDt; }
            set { OrderDt = value; }
        }
        public LookUpEdit luOrderType
        {
            get { return OrderType; }
            set { OrderType = value; }
        }
        public DateEdit dtDueDt
        {
            get { return DueDt; }
            set { DueDt = value; }
        }

        public OrderView(string orderNum)
        {
            InitializeComponent();
            OrderNumber = orderNum;
            new OrderPresenter(this);
        }

        public event EventHandler LoadView;
        public event EventHandler CancelClick;
        public event EventHandler AddClientEvent;
        public event EventHandler SaveEvent;

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            if (CancelClick != null)
                CancelClick(sender, e);
        }

        private void OrderView_Load(object sender, EventArgs e)
        {
            if (LoadView != null)
                LoadView(sender, e);
        }

        private void BtnAddRow_Click(object sender, EventArgs e)
        {
            if (AddClientEvent != null)
                AddClientEvent(sender, e);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (SaveEvent != null)
                SaveEvent(sender, e);
        }

        public void CancelEvent()
        {
            if (CancelClick != null)
                CancelClick(this, null);
        }
    }
}
