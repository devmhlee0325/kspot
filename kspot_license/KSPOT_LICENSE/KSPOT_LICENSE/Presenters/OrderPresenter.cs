using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Helpers;
using DevExpress.XtraGrid.Views.Grid;
using KSPOT_LICENSE.Models;
using KSPOT_LICENSE.Views.Abstract;
using KSPOT_LICENSE.Views.Concrete;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSPOT_LICENSE.Presenters
{
    class OrderPresenter
    {
        private readonly IOrderView _view;
        private OrderModel _model;
        //RepositoryItemLookUpEdit clientUidLookup = null;

        public OrderPresenter(IOrderView view)
        {
            _view = view;

            Setup();
            WireViewEvents();
        }

        #region Settings
        private void Setup()
        {
            _model = new OrderModel();

            GridDataSet();
            GridDesignSet();
            ControlSet();
        }
        private void ControlSet()
        {
            _view.luOrderType.Properties.NullText = "거래 유형 선택";
            _view.luOrderType.Properties.ShowHeader = false;

            _view.dtOrderDt.Properties.DisplayFormat.FormatString = "yyyy-MM-dd";
            _view.dtOrderDt.Properties.EditFormat.FormatString = "yyyy-MM-dd";
            _view.dtOrderDt.Properties.EditMask = "yyyy-MM-dd";
            _view.dtOrderDt.EditValue = DateTime.Now.ToString("yyyy-MM-dd");

            _view.dtDueDt.Properties.DisplayFormat.FormatString = "yyyy-MM-dd";
            _view.dtDueDt.Properties.EditFormat.FormatString = "yyyy-MM-dd";
            _view.dtDueDt.Properties.EditMask = "yyyy-MM-dd";
            _view.dtDueDt.EditValue = DateTime.Now.ToString("yyyy-MM-dd");
            //_view.dtDueDt.Properties.UseMaskAsDisplayFormat = true;
            //_view.dtDueDt.Properties.VistaCalendarViewStyle = DevExpress.XtraEditors.VistaCalendarViewStyle.YearView;
        }

        private void LookupEditDataSet()
        {
            //DataTable dt = ClientModel.loadUserMaster();
            //if (dt != null && dt.Rows.Count > 0)
            //{
            //    _view.luUserId.Properties.DataSource = dt;
            //    _view.luUserId.Properties.ValueMember = "user_id";
            //    _view.luUserId.Properties.DisplayMember = "user_nm";
            //    _view.luUserId.Properties.PopulateColumns();
            //    _view.luUserId.Properties.Columns["user_id"].Visible = false;
            //}

            DataTable dt = _model.loadOrderTypeList();
            if (dt != null && dt.Rows.Count > 0)
            {
                _view.luOrderType.Properties.DataSource = dt;
                _view.luOrderType.Properties.ValueMember = "cd";
                _view.luOrderType.Properties.DisplayMember = "cd_desc_ko";
                _view.luOrderType.Properties.PopulateColumns();
                _view.luOrderType.Properties.Columns["cd"].Visible = false;
            }
        }

        private void OrderInfoSet()
        {
            if(_view.OrderNumber != null && _view.OrderNumber != "")
            {
                DataTable dt = _model.loadOrderInfo(_view.OrderNumber);

                if (dt != null && dt.Rows.Count > 0)
                {
                    //_view.luUserId.EditValue = dt.Rows[0]["cust_uid"].ToString();
                    _view.dtOrderDt.EditValue = String.Format("{0:yyyy-MM-dd}", dt.Rows[0]["order_dt"]);
                    _view.luOrderType.EditValue = dt.Rows[0]["order_type_cm"].ToString();
                    _view.dtDueDt.EditValue = String.Format("{0:yyyy-MM-dd}", dt.Rows[0]["due_dt"]); 
                }
            }
        }
        RefreshHelper helper = null;
        private void GridDataSet()
        {
            // 데이터 로드
            //DataTable dt = _model.loadOrderClienList(_view.OrderNumber);
            DataTable dt = _model.loadOrderClienList("Init");
            //DataTable dt = _model.loadOrderClienList("p00000001");

            // Grid Data 반영
            _view.gridView.Columns.Clear();
            _view.gridControl.DataSource = dt;
            helper = new RefreshHelper(_view.gridView, "order_num");
        }

        private void GridDesignSet()
        {
            // Grid Design 반영
            //Helpers.GridManager.gridSimpleDesign(_view.gridView);
            //Helpers.GridManager.gridDesign(_view.gridView);
            _view.gridView.Columns[0].OptionsColumn.ReadOnly = true;
            _view.gridView.Columns[0].Caption = "발주번호*";
            _view.gridView.Columns[1].Caption = "거래처명*";
            _view.gridView.Columns[2].Caption = "담당자*";
            _view.gridView.Columns[3].Caption = "발주일";

            _view.gridView.Columns[0].Width = 150;
            _view.gridView.Columns[1].Width = 200;
            _view.gridView.Columns[2].Width = 200;
            _view.gridView.Columns[3].Width = 150;

            var clientUidDt = ClientModel.loadClientLookUpItem();
            if (clientUidDt != null && clientUidDt.Rows.Count > 0)
            {
                RepositoryItemLookUpEdit clientUidLookup = new RepositoryItemLookUpEdit();
                clientUidLookup.ShowHeader = false;
                clientUidLookup.NullText = "거래처 선택";
                clientUidLookup.DataSource = clientUidDt;
                clientUidLookup.ValueMember = "client_uid";
                clientUidLookup.DisplayMember = "client_nm";
                clientUidLookup.PopulateColumns();
                clientUidLookup.Columns["client_uid"].Visible = false;
                //clientUidLookup.EditValueChanged += clientUidDt_EditValueChanged;
                clientUidLookup.SearchMode = DevExpress.XtraEditors.Controls.SearchMode.AutoSearch;
                _view.gridView.Columns[1].ColumnEdit = clientUidLookup;


                //RepositoryItemLookUpEdit custUidLookup = new RepositoryItemLookUpEdit();
                //custUidLookup.ShowHeader = false;
                //custUidLookup.NullText = "담당자 선택";
                //_view.gridView.Columns[2].ColumnEdit = custUidLookup;
            }

            var custUidDt = CustomerModel.loadCustomerLookUpItem("");
            if (custUidDt != null && custUidDt.Rows.Count > 0)
            {
                RepositoryItemLookUpEdit custUidLookup = new RepositoryItemLookUpEdit();
                custUidLookup.ShowHeader = false;
                custUidLookup.NullText = "담당자 선택";
                custUidLookup.DataSource = custUidDt;
                custUidLookup.ValueMember = "cust_uid";
                custUidLookup.DisplayMember = "cust_nm";
                custUidLookup.PopulateColumns();
                custUidLookup.Columns["cust_uid"].Visible = false;
                custUidLookup.SearchMode = DevExpress.XtraEditors.Controls.SearchMode.AutoSearch;
                _view.gridView.Columns[2].ColumnEdit = custUidLookup;
            }

            RepositoryItemDateEdit dueDateCell = new RepositoryItemDateEdit();
        }
        #endregion

        #region Events
        private void WireViewEvents()
        {
            _view.LoadView += _view_LoadView;
            _view.AddClientEvent += _view_AddClientEvent;
            _view.gridView.InitNewRow += _view_InitNewRow;
            _view.SaveEvent += _view_SaveEvent;
        }

        private void _view_LoadView(object sender, EventArgs e)
        {
            LookupEditDataSet();
            //OrderInfoSet();
        }

        private void _view_AddClientEvent(object sender, EventArgs e)
        {
            //var view = new ClientAddView();
            //view.sndAddRowEvent += rcvAddRowEvent;
            //view.ShowDialog();
            helper.SaveViewInfo();
            _view.gridView.AddNewRow();
            helper.LoadViewInfo();
        }

        private string newRowClientCm = "";
        private string newProdType = "";
        private string newProdVer = "";
        private string newLicenseCnt = "";

        private void rcvAddRowEvent(string clientCm, string prodType, string prodVer, string licenseCnt)
        {
            newRowClientCm = clientCm;
            newProdType = prodType;
            newProdVer = prodVer;
            newLicenseCnt = licenseCnt;
            helper.SaveViewInfo();
            _view.gridView.AddNewRow();
            helper.LoadViewInfo();
        }

        private void _view_InitNewRow(object sender, InitNewRowEventArgs e)
        {
            GridView view = sender as GridView;

            //OrderNumber 생성
            if (view != null)
            {
                // DataTable 또는 DataSource 추출
                //var dataSource = _view.customerGridControl.DataSource as DataTable;
                var dataSource = _model.loadOrderClienList("");

                if (dataSource != null && dataSource.Rows.Count > 0)
                {
                    // client_cm 컬럼의 "C"를 제거하고 숫자 변환 후 최댓값 추출
                    var maxValue = dataSource.AsEnumerable().Select(row =>
                    {
                        var custUid = row.Field<string>("order_num");
                        if (string.IsNullOrEmpty(custUid) || !custUid.StartsWith("O"))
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

                        //view의 order_num 컬럼에 formattedvalue의 값이 있다면 +1을 더하고 그 값도 체크하는 재귀함수 구현
                        string formattedValue = GenerateUniqueOrderNumberInGridView(newVal, view);

                        view.SetRowCellValue(e.RowHandle, view.Columns[0], formattedValue);
                        view.SetRowCellValue(e.RowHandle, view.Columns[3], DateTime.Now.ToString("yyyy-MM-dd"));
                    }
                }
            }
        }
        private string GenerateUniqueOrderNumberInGridView(int value, GridView view)
        {
            // 새 값을 "O" 형식으로 변환
            string formattedValue = "O" + value.ToString().PadLeft(8, '0');

            // GridView에서 중복 여부 확인
            for (int i = 0; i < view.RowCount; i++)
            {
                var orderNum = view.GetRowCellValue(i, view.Columns["order_num"]) as string;
                if (orderNum == formattedValue)
                {
                    // 중복이 있으면 값을 +1 증가시키고 재귀 호출
                    return GenerateUniqueOrderNumberInGridView(value + 1, view);
                }
            }

            // 중복이 없으면 유효한 값 반환
            return formattedValue;
        }
        private void _view_SaveEvent(object sender, EventArgs e)
        {
            GridView view = _view.gridView;

            StringBuilder valueStr = new StringBuilder();
            for (int row = 0; row < view.RowCount; row++)
            {
                DataRow rowData = view.GetDataRow(row);

                if (rowData.Field<string>("client_uid") == null)
                {
                    XtraMessageBox.Show("거래처를 선택하세요.", "[알 림]", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                    return;
                }
                if (rowData.Field<string>("cust_uid") == null)
                {
                    XtraMessageBox.Show("담당자를 선택하세요.", "[알 림]", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Warning);
                    return;
                }

                string orderDt = rowData.Field<DateTime>("order_dt").ToString();
                string dueDt = _view.dtDueDt.EditValue.ToString();
                string regDt = _view.dtOrderDt.EditValue.ToString();


                string userId = GlobalVariable.userId == "" ? "SYSTEM" : GlobalVariable.userId;
                string subQuery = " ( "
                                + $"'{rowData.Field<string>("order_num")}',"
                                + $"'{rowData.Field<string>("client_uid")}',"
                                + $"'{rowData.Field<string>("cust_uid")}',"
                                + $"'{_view.luOrderType.EditValue}',"
                                + $"'{orderDt.Substring(0, 10)}',"
                                + $"'{dueDt.Substring(0, 10)}',"
                                + "'N',"
                                + $"'{regDt.Substring(0, 10)}',"
                                + $"'{userId}',"
                                + $"'{regDt.Substring(0, 10)}',"
                                + $"'{userId}'"
                                + ") ";
                if (row != view.RowCount - 1)
                    subQuery += ",";
                valueStr.Append(subQuery);
            }

            int flag =  _model.saveOrderInfo(valueStr.ToString());

            if (flag > 0)
            { 
                XtraMessageBox.Show("발주 완료", "[알 림]", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
                _view.CancelEvent();
            }
        }

        private void clientUidDt_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit edit = sender as LookUpEdit;
            GridView gridView = _view.gridView;

            var seletedRow = _view.gridView.GetDataRow(_view.gridView.FocusedRowHandle);

            var custUidDt = CustomerModel.loadCustomerLookUpItem(edit.EditValue.ToString());
            if (custUidDt != null && custUidDt.Rows.Count > 0)
            {
                RepositoryItemLookUpEdit custUidLookup = new RepositoryItemLookUpEdit();
                custUidLookup.ShowHeader = false;
                custUidLookup.NullText = "담당자 선택";
                custUidLookup.DataSource = custUidDt;
                custUidLookup.ValueMember = "cust_uid";
                custUidLookup.DisplayMember = "cust_nm";
                custUidLookup.PopulateColumns();
                custUidLookup.Columns["cust_uid"].Visible = false;
                seletedRow.ItemArray[2] = custUidLookup;
            }
        }
        #endregion
    }
}
