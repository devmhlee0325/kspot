using DevExpress.Data;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Helpers;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using KSPOT_LICENSE.Models;
using KSPOT_LICENSE.Views.Abstract;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KSPOT_LICENSE.Presenters
{
    class ClientPresenter
    {
        private readonly IClientView _view;
        //RefreshHelper helper = null;
        public ClientPresenter(IClientView view)
        {
            _view = view;

            Setup();
            WireViewEvents();
        }

        #region Settings
        private void Setup()
        {
            GridDataSet();
            GridDesignSet();
            CustomerGridDataSet("Setup");
            CustomerGridDesignSet();
            ControlSet();
        }

        private void GridDataSet()
        {
            // 데이터 로드
            DataTable dt = ClientModel.loadClientList();

            // Grid Data 반영
            _view.gridView.Columns.Clear();
            _view.gridControl.DataSource = dt;
        }

        private void GridDesignSet()
        {
            // Grid Design 반영
            Helpers.GridViewHelper.gridCheckRowDesign(_view.gridView, false);
            _view.gridView.Columns[0].Caption = "거래처 코드";
            _view.gridView.Columns[1].Caption = "회사명";

            _view.gridView.Columns[0].Width = 150;
            _view.gridView.Columns[1].Width = 200;
        }

        private void CustomerGridDataSet(string clientUid)
        {
            DataTable dt_user = ClientModel.loadCustomerInfo(clientUid);
            //var matchingRow2 = dt_user.AsEnumerable().Where(row => row.Field<string>("client_uid") == clientCode).CopyToDataTable();

            _view.customerGridView.Columns.Clear();
            _view.customerGridControl.DataSource = dt_user;

            //helper = new RefreshHelper(_view.customerGridView, "cust_uid");
        }

        private void CustomerGridDesignSet()
        {
            // Grid Design 반영
            //Helpers.GridManager.gridSimpleDesign(_view.customerGridView);
            _view.customerGridView.Columns[2].Caption = "담당자명*";
            _view.customerGridView.Columns[3].Caption = "전화번호";
            _view.customerGridView.Columns[4].Caption = "팩스";
            _view.customerGridView.Columns[5].Caption = "이메일";

            _view.customerGridView.Columns[2].Width = 150;
            _view.customerGridView.Columns[3].Width = 200;
            _view.customerGridView.Columns[4].Width = 150;
            _view.customerGridView.Columns[5].Width = 150;

            _view.customerGridView.Columns[0].Visible = false;
            _view.customerGridView.Columns[1].Visible = false;
        }

        private void ControlSet()
        {
            //_view.luManager.Properties.NullText = "담당자 선택";
            //_view.luManager.Properties.ShowHeader = false;

            _view.luAssociationType.Properties.NullText = "산학연 선택";
            _view.luAssociationType.Properties.ShowHeader = false;
        }
        private void LookupEditDataSet()
        {
            DataTable dt = ClientModel.loadAssociationType();
            if (dt != null && dt.Rows.Count > 0)
            {
                _view.luAssociationType.Properties.DataSource = dt;
                _view.luAssociationType.Properties.ValueMember = "cd";
                _view.luAssociationType.Properties.DisplayMember = "cd_desc_rep";
                _view.luAssociationType.Properties.PopulateColumns();
                _view.luAssociationType.Properties.Columns["cd"].Visible = false;
            }

            //dt = ClientModel.loadUserMaster();
            //if (dt != null && dt.Rows.Count > 0)
            //{
            //    _view.luManager.Properties.DataSource = dt;
            //    _view.luManager.Properties.ValueMember = "user_id";
            //    _view.luManager.Properties.DisplayMember = "user_nm";
            //    _view.luManager.Properties.PopulateColumns();
            //    _view.luManager.Properties.Columns["user_id"].Visible = false;
            //}
        }
        #endregion

        #region Events
        private void WireViewEvents()
        {
            _view.LoadView += _view_LoadView;
            //_view.LoadRowData += _view_LoadRowData;
            _view.GridSelectionChanged += _view_GridSelectionChanged;
            //_view.AddRowEvent += _view_AddRowEvent;
            //_view.gridView.InitNewRow += _view_InitNewRow;
            _view.NewClientEvent += _view_NewClientEvent;
            _view.SaveEvent += _view_SaveEvent;
            _view.DeleteEvent += _view_DeleteEvent;
            //_view.ManagerEditValueChanged += _view_ManagerEditValueChanged;
            _view.CreateClientUidEvent += _view_CreateClientUidEvent;
            _view.NewCustomerEvent += _view_NewCustomerEvent;
            _view.customerGridView.InitNewRow += _view_InitCustomerNewRow;
            _view.DeleteCustomerEvent += _view_DeleteCustomerEvent;
        }

        private void _view_LoadView(object sender, EventArgs e)
        {
            LookupEditDataSet();
        }

        private void _view_LoadRowData(object sender, RowCellClickEventArgs e)
        {
            var rowData = _view.gridView.GetDataRow(e.RowHandle);

            if (rowData != null)
            {
                DataTable dt = ClientModel.loadClientInfo();

                var clientCode = rowData.Field<string>("client_uid");

                var matchingRow = dt.AsEnumerable()
                    .FirstOrDefault(row => row.Field<string>("client_uid") == clientCode);

                if (matchingRow != null)
                {
                    _view.tbClientCode.Text = matchingRow.Field<string>("client_uid");
                    _view.tbBusinessNum.Text = matchingRow.Field<string>("business_num");
                    _view.tbClientNm.Text = matchingRow.Field<string>("client_nm");
                    _view.tbRepresentNm.Text = matchingRow.Field<string>("represent_nm");
                    _view.tbClientAddress.Text = matchingRow.Field<string>("address");
                    _view.luAssociationType.EditValue = matchingRow.Field<string>("assoc_type_cm");
                    _view.tbClientTel.Text = matchingRow.Field<string>("tel");
                    _view.tbClientFax.Text = matchingRow.Field<string>("fax");
                    _view.tbRemarks.Text = matchingRow.Field<string>("remark");

                    CustomerGridDataSet(_view.tbClientCode.Text);
                    CustomerGridDesignSet();
                }
                else
                {
                    _view.tbClientCode.Text = clientCode;
                    _view.tbBusinessNum.Text = "";
                    _view.tbClientNm.Text = "";
                    _view.tbRepresentNm.Text = "";
                    _view.tbClientAddress.Text = "";
                    _view.tbClientTel.Text = "";
                    _view.tbClientFax.Text = "";
                    _view.tbRemarks.Text = "";
                    _view.luAssociationType.EditValue = null;

                    _view.customerGridControl.DataSource = null;
                }
            }
        }

        private void _view_GridSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            GridView gridView = sender as GridView;

            DataTable dt = ClientModel.loadClientInfo();
            var rowData = _view.gridView.GetDataRow(gridView.FocusedRowHandle);
            var clientCode = rowData.Field<string>("client_uid");
            var matchingRow = dt.AsEnumerable().FirstOrDefault(row => row.Field<string>("client_uid") == clientCode);
            
            _view.tbClientCode.Text = matchingRow.Field<string>("client_uid");
            _view.tbBusinessNum.Text = matchingRow.Field<string>("business_num");
            _view.tbClientNm.Text = matchingRow.Field<string>("client_nm");
            _view.tbRepresentNm.Text = matchingRow.Field<string>("represent_nm");
            _view.tbClientAddress.Text = matchingRow.Field<string>("address");
            _view.luAssociationType.EditValue = matchingRow.Field<string>("assoc_type_cm");
            _view.tbClientTel.Text = matchingRow.Field<string>("tel");
            _view.tbClientFax.Text = matchingRow.Field<string>("fax");
            _view.tbRemarks.Text = matchingRow.Field<string>("remark");

            CustomerGridDataSet(_view.tbClientCode.Text);
            CustomerGridDesignSet();
        }

        private void _view_NewClientEvent(object sender, EventArgs e)
        {
            RefreshData();
        }

        private void _view_SaveEvent(object sender, EventArgs e)
        {            
            bool clientFlag = SaveClientInfo();

            if (clientFlag)
            {
                bool customerFlag = SaveCustomerInfo();

                if(customerFlag)
                {
                    var selectedRow = _view.gridView.GetDataRow(_view.gridView.FocusedRowHandle);
                    string selectedClientUid = selectedRow.Field<string>("client_uid");

                    GridDataSet();
                    GridDesignSet();

                    //Client Focuse 유지
                    for (int i = 0; i < _view.gridView.DataRowCount; i++)
                    {
                        DataRow row = _view.gridView.GetDataRow(i);
                        if (row != null && row.Field<string>("client_uid") == selectedClientUid)
                        {                            
                            _view.gridView.SelectRow(i);
                            _view.gridView.FocusedRowHandle = i;
                        }
                    }
                    XtraMessageBox.Show("저장되었습니다", "알림");
                }
            }
        }

        private void _view_DeleteEvent(object sender, EventArgs e)
        {
            string clientCode = _view.tbClientCode.Text;

            if (clientCode == "")
            {
                XtraMessageBox.Show("거래처를 선택해주세요.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string msg = "거래처를 삭제하시겠습니까?";
            var rsult = MessageBox.Show(msg, "[알 림]", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (rsult == DialogResult.Yes)
            {
                ClientModel.deleteClient(clientCode);
                GridDataSet();
                GridDesignSet();
                XtraMessageBox.Show("삭제되었습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void _view_CreateClientUidEvent(object sender, EventArgs e)
        {
            CreateClientUid();
        }

        private void _view_NewCustomerEvent(object sender, EventArgs e)
        {
            //helper.SaveViewInfo();
            _view.customerGridView.AddNewRow();
            //helper.LoadViewInfo();
        }

        private void _view_InitCustomerNewRow(object sender, InitNewRowEventArgs e)
        {
            //거래처 코드 생성
            GridView view = sender as GridView;

            if (view != null)
            {
                // DataTable 또는 DataSource 추출
                //var dataSource = _view.customerGridControl.DataSource as DataTable;
                var dataSource = ClientModel.loadCustomerInfo("");

                if (dataSource != null && dataSource.Rows.Count > 0)
                {
                    // client_cm 컬럼의 "C"를 제거하고 숫자 변환 후 최댓값 추출
                    var maxValue = dataSource.AsEnumerable().Select(row =>
                    {
                        var custUid = row.Field<string>("cust_uid");
                        if (string.IsNullOrEmpty(custUid) || !custUid.StartsWith("U"))
                            return (int?)null;

                        // "C" 제거하고 숫자로 변환
                        if (int.TryParse(custUid.Substring(1), out int numericValue))
                            return numericValue;
                        return (int?)null; // 변환 실패 시 null 반환
                    }).Where(value => value.HasValue) // 유효한 숫자만 필터링
                                        .Max();

                    if (maxValue.HasValue)
                    {
                        int newVal = maxValue.Value + 1;
                        string formattedValue = "U" + newVal.ToString().PadLeft(8, '0');

                        view.SetRowCellValue(e.RowHandle, view.Columns[0], _view.tbClientCode.Text);
                        view.SetRowCellValue(e.RowHandle, view.Columns[1], formattedValue);
                    }
                }
            }
        }

        private void _view_DeleteCustomerEvent(object sender, EventArgs e)
        {
            GridView view = _view.customerGridView;

            var rowData = view.GetFocusedDataRow();

            if (XtraMessageBox.Show("담당자를 삭제하시겠습니까?", "[알 림]", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                ClientModel.deleteCustomer(rowData.ItemArray[0].ToString(), rowData.ItemArray[1].ToString());
                _view.customerGridView.DeleteRow(view.FocusedRowHandle);
            }
        }
        #endregion
        private bool SaveClientInfo()
        {
            string clientCode = _view.tbClientCode.Text;
            string businessNum = _view.tbBusinessNum.Text;
            string clientName = _view.tbClientNm.Text;
            string representName = _view.tbRepresentNm.Text;
            string clientAddress = _view.tbClientAddress.Text;
            string associationType = _view.luAssociationType.EditValue == null ? "" : _view.luAssociationType.EditValue.ToString();
            string clientTel = _view.tbClientTel.Text;
            string clientFax = _view.tbClientFax.Text;
            string remarks = _view.tbRemarks.Text;

            if(clientCode == "")
            {
                XtraMessageBox.Show("거래처 코드를 생성하세요.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            ClientModel.StrSaveClient structs = new ClientModel.StrSaveClient
            {
                businessNum = businessNum,
                clientUid = clientCode,
                clientName = clientName,
                representName = representName,
                clientAddress = clientAddress,
                clientTel = clientTel,
                clientFax = clientFax,
                associationType = associationType,
                remarks = remarks
            };

            if (ClientModel.saveClientInfo(structs) > 0)
            {
                return true;
            }
            else
                return false;
        }
        private bool SaveCustomerInfo()
        {
            var dataSource = _view.customerGridControl.DataSource as DataTable;

            StringBuilder valueStr = new StringBuilder();

            for(int row = 0; row < dataSource.Rows.Count; row++)
            {
                if(dataSource.Rows[row]["cust_nm"].ToString() == "")
                {
                    XtraMessageBox.Show("담당자명을 입력하세요.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                string subQuery = " ( " 
                    + $"'{_view.tbClientCode.Text}',"
                    + $"'{dataSource.Rows[row]["cust_uid"]}',"
                    + $"'{dataSource.Rows[row]["cust_nm"]}',"
                    + $"'{dataSource.Rows[row]["cust_tel"]}',"
                    + $"'{dataSource.Rows[row]["cust_fax"]}',"
                    + $"'{dataSource.Rows[row]["cust_email"]}',"
                    + "'N') ";
                if (row != dataSource.Rows.Count - 1)
                    subQuery += ",";
                valueStr.Append(subQuery);
            }

            if (ClientModel.saveCustomerInfo(valueStr.ToString()) > 0)
            {
                return true;
            }
            else
                return false;
        }

        private void CreateClientUid()
        {
            if (_view.tbBusinessNum.Text.Trim() != "")
            {
                DataTable clientDt = ClientModel.loadClientInfo();

                var matchingRow = clientDt.AsEnumerable().FirstOrDefault(row => row.Field<string>("business_num") == _view.tbBusinessNum.Text);

                if (matchingRow != null)
                {
                    _view.tbClientCode.Text = matchingRow.Field<string>("client_uid");
                }
                else
                {
                    var maxValue = clientDt.AsEnumerable().Select(row =>
                    {
                        var clientCm = row.Field<string>("client_uid");
                        if (string.IsNullOrEmpty(clientCm) || !clientCm.StartsWith("C"))
                            return (int?)null;

                        // "C" 제거하고 숫자로 변환
                        if (int.TryParse(clientCm.Substring(1), out int numericValue))
                            return numericValue;
                        return (int?)null; // 변환 실패 시 null 반환
                    }).Where(value => value.HasValue) // 유효한 숫자만 필터링
                    .Max();

                    if (maxValue.HasValue)
                    {
                        int newVal = maxValue.Value + 1;
                        string formattedValue = "C" + newVal.ToString().PadLeft(8, '0');

                        _view.tbClientCode.Text = formattedValue;
                    }
                }
            }
            else
                XtraMessageBox.Show("사업자 번호를 입력하세요.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private string CreateCustomerUid()
        {
            DataTable custDt = ClientModel.loadCustomerInfo(_view.tbClientCode.Text);

            if (custDt != null && custDt.Rows.Count > 0)
            {
                var matchingRow2 = custDt.AsEnumerable()
                    .FirstOrDefault(row => row.Field<string>("client_uid") == _view.tbClientCode.Text);
                //&& row.Field<string>("cust_nm") == _view.tbUserNm.Text);

                if (matchingRow2 != null)
                    return matchingRow2.Field<string>("cust_uid");
                else
                {
                    var maxValue = custDt.AsEnumerable().Select(row =>
                    {
                        var clientCm = row.Field<string>("cust_uid");
                        if (string.IsNullOrEmpty(clientCm) || !clientCm.StartsWith("U"))
                            return (int?)null;

                        // "C" 제거하고 숫자로 변환
                        if (int.TryParse(clientCm.Substring(1), out int numericValue))
                            return numericValue;
                        return (int?)null; // 변환 실패 시 null 반환
                    }).Where(value => value.HasValue) // 유효한 숫자만 필터링
                .Max();

                    if (maxValue.HasValue)
                    {
                        int newVal = maxValue.Value + 1;
                        string formattedValue = "U" + newVal.ToString().PadLeft(8, '0');

                        return formattedValue;
                    }
                    else
                        return null;
                }
            }
            else
            {
                return null;
            }
        }

        private void RefreshData()
        {
            _view.tbClientCode.Text = "";
            _view.tbBusinessNum.Text = "";
            _view.tbClientNm.Text = "";
            _view.tbRepresentNm.Text = "";
            _view.tbClientAddress.Text = "";
            _view.tbClientTel.Text = "";
            _view.tbClientFax.Text = "";
            _view.tbRemarks.Text = "";
            _view.luAssociationType.EditValue = null;

            CustomerGridDataSet("Refresh");
            CustomerGridDesignSet();
        }
    }
}
