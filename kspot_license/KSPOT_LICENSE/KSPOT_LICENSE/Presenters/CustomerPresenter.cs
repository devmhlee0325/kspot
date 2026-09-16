using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using KSPOT_LICENSE.Models;
using KSPOT_LICENSE.Views.Abstract;
using KSPOT_LICENSE.Views.Concrete;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KSPOT_LICENSE.Presenters
{
    class CustomerPresenter
    {
        private readonly ICustomerView _view;

        public CustomerPresenter(ICustomerView view)
        {
            _view = view;

            Setup();
            WireViewEvents();
        }

        #region Settings
        private void Setup()
        {
            if (GlobalVariable.isOffline == true)
                return;

            GridDataSet();
            GridDesignSet();
        }

        private void GridDataSet()
        {
            // 데이터 로드
            DataTable dt = CustomerModel.loadCustomerList();

            // Grid Data 반영
            _view.gridView.Columns.Clear();
            _view.gridControl.DataSource = dt;

        }
        private void GridDesignSet()
        {
            // Grid Design 반영
            Helpers.GridViewHelper.gridCheckRowDesign(_view.gridView, false);
            _view.gridView.Columns[0].Caption = "NO";
            _view.gridView.Columns[1].Caption = "고객 아이디";
            _view.gridView.Columns[2].Caption = "고객명";

            _view.gridView.Columns[3].Caption = "사용자 권한"; // PC 고유번호
            _view.gridView.Columns[4].Caption = "소속명";
            _view.gridView.Columns[5].Caption = "전화번호";
            _view.gridView.Columns[6].Caption = "이메일";
            _view.gridView.Columns[7].Caption = "주소";

            //gridView2.Columns[0].Width = 200;
            _view.gridView.Columns[0].Width = 50;
            //_view.gridView.Columns[1].Width = 100;
            _view.gridView.Columns[2].Width = 100;

            _view.gridView.Columns[3].Width = 100;
            _view.gridView.Columns[4].Width = 150;
            _view.gridView.Columns[5].Width = 200;
            _view.gridView.Columns[6].Width = 200;
            _view.gridView.Columns[7].Width = 300;

            _view.gridView.Columns[1].Visible = false;
        }
        #endregion

        #region Events
        private void WireViewEvents()
        {
            _view.LoadView += _view_LoadView;
            _view.UpdateView += _view_UpdateView;
            _view.RowInfoShowEvent += _view_RowInfoShowEvent;
            //_view.RowInfoDeleteEvent += _view_RowInfoDeleteEvent;
        }

        private void _view_LoadView(object sender, EventArgs e)
        {

        }

        private void _view_UpdateView(object sender, EventArgs e)
        {
            GridDataSet();
            GridDesignSet();
        }

        private void _view_RowInfoShowEvent(object sender, EventArgs e)
        {
            //DXMouseEventArgs ea = e as DXMouseEventArgs;
            //GridView gridView = sender as GridView;
            //GridHitInfo info = gridView.CalcHitInfo(ea.Location);

            //Point pt = _view.gridControl.PointToClient(Control.MousePosition);
            //GridHitInfo info = _view.gridView.CalcHitInfo(pt);
            //if (info.InRow || info.InRowCell)
            //{
            //    var rowData = _view.gridView.GetDataRow(info.RowHandle);
            //    string userId = rowData.ItemArray[1].ToString();

            //    var customerView = new CustomerInfoView("CU", userId);
            //    customerView.ShowDialog();

            //    GridDataSet();
            //    GridDesignSet();
            //}
            int rowHandle = _view.gridView.FocusedRowHandle;

            if(rowHandle >= 0)
            {
                var rowData = _view.gridView.GetDataRow(rowHandle);
                string userId = rowData.ItemArray[1].ToString();

                var customerView = new CustomerInfoView("CU", userId);
                customerView.ShowDialog();

                GridDataSet();
                GridDesignSet();
            }
        }

        private void _view_RowInfoDeleteEvent(object sender, EventArgs e)
        {
            //Point pt = _view.gridControl.PointToClient(Control.MousePosition);
            //GridHitInfo info = _view.gridView.CalcHitInfo(pt);
            //if (info.InRow || info.InRowCell)
            //{
            //    var rowData = _view.gridView.GetDataRow(info.RowHandle);
            //    string userId = rowData.ItemArray[1].ToString();

            //    string msg = $"NO.[{rowData.ItemArray[0].ToString()} {rowData.ItemArray[5]} ({rowData.ItemArray[2]})] 사용자를 삭제하시겠습니까?";
            //    var rsult = MessageBox.Show(msg, "[알 림]", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            //    if (rsult == DialogResult.Yes)
            //    {
            //        CustomerModel.deleteCustomer(userId);
            //        MessageBox.Show("삭제되었습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //        GridDataSet();
            //        GridDesignSet();
            //    }
            //}

            int rowHandle = _view.gridView.FocusedRowHandle;
            if(rowHandle >= 0)
            {
                var rowData = _view.gridView.GetDataRow(rowHandle);
                string userId = rowData.ItemArray[1].ToString();

                string msg = $"NO.{rowData.ItemArray[0].ToString()} [{rowData.ItemArray[5]} ({rowData.ItemArray[2]})] 사용자를 삭제하시겠습니까?";
                var rsult = MessageBox.Show(msg, "[알 림]", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (rsult == DialogResult.Yes)
                {
                    CustomerModel.deleteCustomer(userId);
                    MessageBox.Show("삭제되었습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    GridDataSet();
                    GridDesignSet();
                }
            }
        }
        #endregion
    }
}
