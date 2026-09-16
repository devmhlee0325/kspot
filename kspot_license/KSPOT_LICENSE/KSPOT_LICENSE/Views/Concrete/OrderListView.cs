using DevExpress.Data;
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
    public partial class OrderListView : DevExpress.XtraEditors.XtraUserControl, IOrderListView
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
        public TextEdit tbClientName
        {
            get { return ClientName; }
            set { ClientName = value; }
        }
        public TextEdit tbLicenseType
        {
            get { return LicenseType; }
            set { LicenseType = value; }
        }
        public SimpleButton btnSearch
        {
            get { return Search; }
            set { Search = value; }
        }
        public GridControl prodGridControl
        {
            get { return gridControl2; }
            set { gridControl2 = value; }
        }
        public GridView prodGridView
        {
            get { return gridView2; }
            set { gridView2 = value; }
        }


        public TextEdit tbProdNum
        {
            get { return textEdit_ProdNum; }
            set { textEdit_ProdNum = value; }
        }
        public LookUpEdit luProdType
        {
            get { return lookUpEdit_ProdType; }
            set { lookUpEdit_ProdType = value; }
        }
        public DateEdit dtStartLicense
        {
            get { return dateEdit1; }
            set { dateEdit1 = value; }
        }
        public DateEdit dtEndLicense
        {
            get { return dateEdit2; }
            set { dateEdit2 = value; }
        }
        public ComboBoxEdit cbDateUnit
        {
            get { return comboBoxEdit1; }
            set { comboBoxEdit1 = value; }
        }
        public TextEdit tbVerMajor
        {
            get { return textEdit_VerMajor; }
            set { textEdit_VerMajor = value; }
        }
        public TextEdit tbVerMinor
        {
            get { return textEdit_VerMinor; }
            set { textEdit_VerMinor = value; }
        }
        public TextEdit tbLicenseKey
        {
            get { return textEdit_LicKey; }
            set { textEdit_LicKey = value; }
        }
        public SimpleButton btnNewLicenseKey
        {
            get { return btnNewKey; }
            set { btnNewKey = value; }
        }
        public TextEdit tbRemark
        {
            get { return textEdit_Remark; }
            set { textEdit_Remark = value; }
        }
        public ListBoxControl lbOrderList
        {
            get { return listBoxControl1; }
            set { listBoxControl1 = value; }
        }

        public OrderListView()
        {
            InitializeComponent();

            new OrderListPresenter(this);
        }

        public event EventHandler LoadView;
        public event EventHandler SearchEvent;
        public event RowCellClickEventHandler LoadOrderDetailEvent;
        public event SelectionChangedEventHandler GridSelectionChanged;

        public delegate void ShowOrderDetail(string orderNum);
        public event ShowOrderDetail sndShowOrderDetail;

        public event EventHandler NewLicenseEvent;
        public event RowCellClickEventHandler ProdGridSelectionChanged;
        public event EventHandler ProdTypeValueChangedEvent;
        public event EventHandler DateUnitSelectedIndexChangedEvent;
        public event EventHandler InitNewLicenseKeyEvent;
        public event EventHandler SaveEvent;
        public event EventHandler DeleteEvent;
        public event EventHandler StartDateSelectEvent;
        public event EventHandler OrderListSelectEvent;

        private void Search_Click(object sender, EventArgs e)
        {
            if (SearchEvent != null)
                SearchEvent(sender, e);
        }

        private void BtnAddRow_Click(object sender, EventArgs e)
        {
            if (sndShowOrderDetail != null)
                sndShowOrderDetail("");
        }

        private void gridView1_RowCellClick(object sender, RowCellClickEventArgs e)
        {
            if (e.Column.ColumnHandle == gridView.Columns.Count)
            {
                if (LoadOrderDetailEvent != null)
                    LoadOrderDetailEvent(sender, e);
            }
        }

        private void gridView1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (GridSelectionChanged != null)
                GridSelectionChanged(sender, e);
        }

        private void gridView2_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //if (ProdGridSelectionChanged != null)
            //    ProdGridSelectionChanged(sender, e);
        }

        private void BtnNewLicnese_Click(object sender, EventArgs e)
        {
            if (NewLicenseEvent != null)
                NewLicenseEvent(sender, e);
        }

        private void OrderListView_Load(object sender, EventArgs e)
        {
            if (LoadView != null)
                LoadView(sender, e);
        }

        private void gridView2_RowCellClick(object sender, RowCellClickEventArgs e)
        {
            if (ProdGridSelectionChanged != null)
                ProdGridSelectionChanged(sender, e);
        }

        private void lookUpEdit_ProdType_EditValueChanged(object sender, EventArgs e)
        {
            if (ProdTypeValueChangedEvent != null)
                ProdTypeValueChangedEvent(sender, e);
        }

        private void comboBoxEdit1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DateUnitSelectedIndexChangedEvent != null)
                DateUnitSelectedIndexChangedEvent(sender, e);
        }

        private void btnNewKey_Click(object sender, EventArgs e)
        {
            if (InitNewLicenseKeyEvent != null)
                InitNewLicenseKeyEvent(sender, e);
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

        private void dateEdit1_EditValueChanged(object sender, EventArgs e)
        {
            if (StartDateSelectEvent != null)
                StartDateSelectEvent(sender, e);
        }

        private void listBoxControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (OrderListSelectEvent != null)
                OrderListSelectEvent(sender, e);
        }
    }
}
