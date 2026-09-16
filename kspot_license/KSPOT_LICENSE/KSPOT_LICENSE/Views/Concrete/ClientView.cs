using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Base;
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
using DevExpress.Data;

namespace KSPOT_LICENSE.Views.Concrete
{
    public partial class ClientView : DevExpress.XtraEditors.XtraUserControl, IClientView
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

        public GridControl customerGridControl
        {
            get { return gridControl2; }
            set { gridControl2 = value; }
        }
        public GridView customerGridView
        {
            get { return gridView2; }
            set { gridView2 = value; }
        }
        //public LookUpEdit luManager
        //{
        //    get { return Manager; }
        //    set { Manager = value; }
        //}
        public LookUpEdit luAssociationType
        {
            get { return AssociationType; }
            set { AssociationType = value; }
        }
        public TextEdit tbClientCode
        {
            get { return ClientCode; }
            set { ClientCode = value; }
        }
        public TextEdit tbBusinessNum
        {
            get { return BusinessNum; }
            set { BusinessNum = value; }
        }
        public TextEdit tbClientNm
        {
            get { return ClientNm; }
            set { ClientNm = value; }
        }
        public TextEdit tbRepresentNm
        {
            get { return RepresentNm; }
            set { RepresentNm = value; }
        }
        public TextEdit tbClientAddress
        {
            get { return ClientAddress; }
            set { ClientAddress = value; }
        }
        public TextEdit tbClientTel
        {
            get { return ClientTel; }
            set { ClientTel = value; }
        }
        public TextEdit tbClientFax
        {
            get { return ClientFax; }
            set { ClientFax = value; }
        }
        public TextEdit tbRemarks
        {
            get { return Remarks; }
            set { Remarks = value; }
        }

        public ClientView()
        {
            InitializeComponent();

            new ClientPresenter(this);
        }
        public event EventHandler LoadView;
        public event RowCellClickEventHandler LoadRowData;
        public event SelectionChangedEventHandler GridSelectionChanged;
        //public event EventHandler AddRowEvent;
        public event EventHandler NewClientEvent;
        public event EventHandler SaveEvent;
        public event EventHandler DeleteEvent;
        public event EventHandler ManagerEditValueChanged;
        public event EventHandler CreateClientUidEvent;
        public event EventHandler NewCustomerEvent;
        public event EventHandler DeleteCustomerEvent;

        private void ClientView_Load(object sender, EventArgs e)
        {
            if (LoadView != null)
                LoadView(sender, e);
        }

        private void gridView1_RowCellClick(object sender, RowCellClickEventArgs e)
        {
            if (e.Column.ColumnHandle == gridView.Columns.Count)
            {
                if (LoadRowData != null)
                    LoadRowData(sender, e);
            }
        }

        private void gridView1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (GridSelectionChanged != null)
                GridSelectionChanged(sender, e);
        }

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            //if (AddRowEvent != null)
            //    AddRowEvent(sender, e);
            if (NewClientEvent != null)
                NewClientEvent(sender, e);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (SaveEvent != null)
                SaveEvent(sender, e);
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (DeleteEvent != null)
                DeleteEvent(sender, e);
        }

        private void Manager_EditValueChanged(object sender, EventArgs e)
        {
            if (ManagerEditValueChanged != null)
                ManagerEditValueChanged(sender, e);
        }

        private void BtnCreateUid_Click(object sender, EventArgs e)
        {
            if (CreateClientUidEvent != null)
                CreateClientUidEvent(sender, e);
        }

        private void BtnCustomerAdd_Click(object sender, EventArgs e)
        {
            if (NewCustomerEvent != null)
                NewCustomerEvent(sender, e);
        }

        private void BtnCustomerRemove_Click(object sender, EventArgs e)
        {
            if (DeleteCustomerEvent != null)
                DeleteCustomerEvent(sender, e);
        }
    }
}
