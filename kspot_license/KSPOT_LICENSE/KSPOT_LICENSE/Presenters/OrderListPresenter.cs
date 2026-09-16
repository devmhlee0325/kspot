using DevExpress.Data;
using DevExpress.XtraCharts.Design;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using KSPOT_LICENSE.Helpers;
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
    class OrderListPresenter
    {
        private readonly IOrderListView _view;

        public OrderListPresenter(IOrderListView view)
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
            ComboBoxSetup();
        }
        private void ComboBoxSetup()
        {
            //_view.cbDateUnit.Properties.Items.AddRange(new object[]
            //{
            //    "2년",
            //    "3년",
            //    "2주",
            //    "1개월",
            //});
            //_view.cbDateUnit.SelectedIndex = -1;
            //_view.cbDateUnit.Properties.NullText = "기간";

            // 라이선스 기간 combobox 설정
            Helpers.LicenseDateManager.SetDateComboBox(_view.cbDateUnit, _view.luProdType, _view.dtStartLicense, _view.dtEndLicense);
        }

        private void GridDataSet()
        {
            string clientNm = _view.tbClientName.Text;
            string licenseType = _view.tbLicenseType.Text;
            // 데이터 로드
            DataTable dt = OrderListModel.loadOrderList(clientNm, licenseType);

            // Grid Data 반영
            _view.gridView.Columns.Clear();
            _view.gridControl.DataSource = dt;
        }

        private void GridDesignSet()
        {
            // Grid Design 반영
            Helpers.GridViewHelper.gridCheckRowDesign(_view.gridView, false);
            _view.gridView.Columns[0].Caption = "거래처번호";
            _view.gridView.Columns[1].Caption = "거래처명";
            _view.gridView.Columns[2].Caption = "담당자명";            
            //_view.gridView.Columns[3].Caption = "제품수량";
            //_view.gridView.Columns[4].Caption = "발주일";

            _view.gridView.Columns[0].Width = 150;
            _view.gridView.Columns[1].Width = 300;
            _view.gridView.Columns[2].Width = 100;
            //_view.gridView.Columns[3].Width = 80;
            //_view.gridView.Columns[4].Width = 150;            
        }

        private void ProductgridDataSet(string orderNum)
        {
            var prodDt = OrderListModel.loadProductInfo(orderNum);
            _view.prodGridView.Columns.Clear();
            _view.prodGridControl.DataSource = prodDt;
        }

        private void ProductGridDesignSet()
        {
            // Grid Design 반영
            Helpers.GridViewHelper.gridCheckRowDesign(_view.prodGridView, false);
            _view.prodGridView.Columns[0].Caption = "제품번호";
            _view.prodGridView.Columns[1].Caption = "제품타입";
            _view.prodGridView.Columns[2].Caption = "버전";
            _view.prodGridView.Columns[3].Caption = "세부버전";

            _view.prodGridView.Columns[0].Width = 150;
            _view.prodGridView.Columns[1].Width = 200;
            _view.prodGridView.Columns[2].Width = 150;
            _view.prodGridView.Columns[3].Width = 150;
        }

        private void LoadControlData()
        { 
            // 배포 형태 ComboBox
            DataTable dt_prodType = LicenseModel.loadProdTypeList();
            new LookUpEditHelper(_view.luProdType, dt_prodType, "cd", "cd_desc_ko", "제품형태 선택", new string[] { "코드", "제품형태", null });

            // 라이선스 형태 ComboBox

            // 버전 정보 기본값
            DataTable dt_maxVersion = LicenseModel.loadMaxVersion();
            if (dt_maxVersion.Rows.Count > 0)
            {
                _view.tbVerMajor.Text = dt_maxVersion.Rows[0]["PROD_VER_MAJOR"].ToString();
                _view.tbVerMinor.Text = dt_maxVersion.Rows[0]["PROD_VER_MINOR"].ToString();
            }
        }
        #endregion

        #region Events
        private void WireViewEvents()
        {
            _view.LoadView += _view_LoadView;
            _view.SearchEvent += _view_SearchEvent;
            //_view.LoadOrderDetailEvent += _view_LoadOrderDetailEvent;
            _view.GridSelectionChanged += _view_GridSelectionChanged;
            _view.NewLicenseEvent += _view_NewLicenseEvent;
            _view.ProdGridSelectionChanged += _view_ProdGridSelectionChanged;
            //_view.ProdTypeValueChangedEvent += _view_ProdTypeValueChangedEvent;
            _view.DateUnitSelectedIndexChangedEvent += _view_DateUnitSelectedIndexChangedEvent;
            _view.InitNewLicenseKeyEvent += _view_InitNewLicenseKeyEvent;
            _view.SaveEvent += _view_SaveEvent;
            _view.DeleteEvent += _view_DeleteEvent;
            _view.StartDateSelectEvent += _view_DateUnitSelectedIndexChangedEvent;
            _view.OrderListSelectEvent += _view_OrderListSelectEvent;
        }

        private void _view_LoadView(object sender, EventArgs e)
        {
            LoadControlData();
        }

        private void _view_SearchEvent(object sender, EventArgs e)
        {
            GridDataSet();
            GridDesignSet();
        }

        //private void _view_LoadOrderDetailEvent(object sender, RowCellClickEventArgs e)
        //{
        //    var view = sender as GridView;
        //    var rowData = view.GetDataRow(e.RowHandle);

        //    if (rowData != null)
        //        LoadProductInfo(rowData);
        //}
        string selectedclientUid = null;
        private void _view_GridSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var view = sender as GridView;
            var rowData = view.GetDataRow(view.FocusedRowHandle);

            if (rowData != null)
            {
                var clientUid = rowData.Field<string>("client_uid");
                selectedclientUid = clientUid;
                //ListBox 추가
                LoadOrderInfo();
                LoadProductInfo();
                RefreshData();
            }
        }

        private void _view_NewLicenseEvent(object sender, EventArgs e)
        {
            var view = _view.gridView;
            var rowData = view.GetDataRow(view.FocusedRowHandle);

            if(rowData != null && view.SelectedRowsCount > 0)
            {
                //기존 정보 Clear
                RefreshData();

                //신규 제품번호 생성
                InitNewProdNum();
            }
            else
            {
                XtraMessageBox.Show("발주 목록을 선택하세요.", "[알 림]");
            }
        }

        private void _view_ProdGridSelectionChanged(object sender, RowCellClickEventArgs e)
        {
            var view = sender as GridView;
            var rowData = view.GetDataRow(view.FocusedRowHandle);

            if (rowData != null)
            {                           
                string prodNum = rowData.Field<string>("prod_num");
                var prodRowData = OrderListModel.loadLicenseInfo(prodNum);

                if(prodRowData != null)
                {
                    _view.tbProdNum.Text = prodRowData.Rows[0]["prod_num"].ToString();
                    //_view.luClient.EditValue = prodRowData.Rows[0]["client_uid"].ToString();
                    _view.luProdType.EditValue = prodRowData.Rows[0]["prod_type_cm"].ToString();
                    _view.dtStartLicense.EditValue = prodRowData.Rows[0]["active_dt"].ToString().Substring(0, 10);
                    _view.dtEndLicense.EditValue = prodRowData.Rows[0]["expire_dt"].ToString().Substring(0, 10);
                    //_view.cbDateUnit.EditValue = prodRowData.Rows[0][""].ToString();
                    _view.tbVerMajor.Text = prodRowData.Rows[0]["prod_ver_major"].ToString();
                    _view.tbVerMinor.Text = prodRowData.Rows[0]["prod_ver_minor"].ToString();
                    _view.tbLicenseKey.Text = prodRowData.Rows[0]["lic_key"].ToString();
                    _view.tbRemark.Text = prodRowData.Rows[0]["remark"].ToString();
                }
            }
        }

        private void _view_DateUnitSelectedIndexChangedEvent(object sender, EventArgs e)
        {
            // 기간 선택시
            if (_view.dtStartLicense.EditValue != null)
            {
                int index = _view.cbDateUnit.SelectedIndex;

                switch (index)
                {
                    case 0:
                        _view.dtEndLicense.DateTime = _view.dtStartLicense.DateTime.AddYears(1).AddDays(-1);
                        break;
                    case 1:
                        _view.dtEndLicense.DateTime = _view.dtStartLicense.DateTime.AddYears(2).AddDays(-1);
                        break;
                    case 2:
                        _view.dtEndLicense.DateTime = _view.dtStartLicense.DateTime.AddYears(3).AddDays(-1);
                        break;
                    case 3:
                        _view.dtEndLicense.DateTime = _view.dtStartLicense.DateTime.AddDays(14);
                        break;
                    case 4:
                        _view.dtEndLicense.DateTime = _view.dtStartLicense.DateTime.AddMonths(1);
                        break;
                }
            }
        }

        private void _view_InitNewLicenseKeyEvent(object sender, EventArgs e)
        {
            _view.tbLicenseKey.Text = GenerateRandomString();
        }

        private void _view_SaveEvent(object sender, EventArgs e)
        {
            var gridView = _view.gridView;
            if (gridView.SelectedRowsCount == 0) { XtraMessageBox.Show("발주 목록을 선택하세요.", "[알 림]"); return; }
            var rowData = gridView.GetDataRow(gridView.FocusedRowHandle);
            var listBox = _view.lbOrderList;
            var orderNum = listBox.SelectedValue;
            string clientUid = string.Empty;
            if (rowData != null)
                clientUid = rowData.Field<string>("client_uid");

            string key = _view.tbLicenseKey.Text.Trim().Replace("-", "");
            string activeDate = _view.dtStartLicense.DateTime.ToString("yyyy-MM-dd");
            string expireDate = _view.dtEndLicense.DateTime.ToString("yyyy-MM-dd");

            if (string.IsNullOrEmpty(_view.tbProdNum.Text) == true) { XtraMessageBox.Show("제품 번호가 없어 진행할 수 없습니다", "알림"); return; }
            //if (_view.luClient.EditValue == null) { XtraMessageBox.Show("거래처를 선택하세요", "알림"); return; }
            if (_view.luProdType.EditValue == null) { XtraMessageBox.Show("제품 형태를 선택하세요", "알림"); return; }
            if (string.IsNullOrEmpty(activeDate) == true) { XtraMessageBox.Show("발급일을 선택하세요", "알림"); return; }
            if (string.IsNullOrEmpty(expireDate) == true) { XtraMessageBox.Show("만료일을 선택하세요", "알림"); return; }
            if (string.IsNullOrEmpty(key) == true) { XtraMessageBox.Show("라이선스 키가 없어 진행할 수 없습니다", "알림"); return; }
            if (key.Length != 20) { XtraMessageBox.Show("라이선스 키 길이가 맞지 않습니다", "알림"); return; }
            string userId = GlobalVariable.userId;
#if DEBUG
            userId = "DevAdmin";
#endif
            // 구조체 선언
            SaveLicenseStruct structs;

            // lc_product 테이블
            structs.prod_num = _view.tbProdNum.Text.Trim();
            structs.client_uid = clientUid;
            structs.order_num = orderNum.ToString();           
            structs.prod_type_cm = _view.luProdType.EditValue.ToString();
            structs.prod_ver_major = _view.tbVerMajor.Text.Trim();
            structs.prod_ver_minor = _view.tbVerMinor.Text.Trim();
            structs.prod_cnt = "1";
            structs.prod_remark = _view.tbRemark.Text;

            // license 테이블
            structs.lic_key = key;
            structs.lic_type_cm = LicenseModel.loadLicType(structs.prod_type_cm);
            structs.active_dt = activeDate;
            structs.expire_dt = expireDate;

            // 공통변수
            structs.user_id = userId;

            if (LicenseModel.saveNewLicense(structs) > 0)
            {
                var selectedRow = _view.gridView.GetDataRow(_view.gridView.FocusedRowHandle);
                string selectedOrderNum = selectedRow.Field<string>("client_uid");



                GridDataSet();
                GridDesignSet();
                ProductgridDataSet(selectedOrderNum);
                ProductGridDesignSet();
                RefreshData();

                //Client Focuse 유지
                for (int i = 0; i < _view.gridView.DataRowCount; i++)
                {
                    DataRow row = _view.gridView.GetDataRow(i);
                    if (row != null && row.Field<string>("client_uid") == selectedOrderNum)
                    {
                        _view.gridView.SelectRow(i);
                        _view.gridView.FocusedRowHandle = i;
                    }
                }

                XtraMessageBox.Show("저장되었습니다", "알림");
            }
        }

        private void _view_DeleteEvent(object sender, EventArgs e)
        {
            //string licenseKey = textEdit_ProdNum.Text.ToString().Replace("-", "");
            string prodNum = _view.tbProdNum.Text.Trim();
            if(prodNum == "")
            {
                XtraMessageBox.Show("제품을 선택하세요.", "[알 림]", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                return;
            }
            string msg = "라이선스를 삭제하시겠습니까?";
            var rsult = XtraMessageBox.Show(msg, "[알 림]", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (rsult == DialogResult.Yes)
            {
                var selectedRow = _view.gridView.GetDataRow(_view.gridView.FocusedRowHandle);
                string selectedOrderNum = selectedRow.Field<string>("client_uid");

                LicenseModel.deleteLicense(prodNum);
                XtraMessageBox.Show("삭제되었습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Information);

                var listBox = _view.lbOrderList;
                var selectedItem = listBox.SelectedValue;

                ProductgridDataSet(selectedItem.ToString());
                ProductGridDesignSet();
                GridDataSet();
                GridDesignSet();
                RefreshData();

                //Client Focuse 유지
                for (int i = 0; i < _view.gridView.DataRowCount; i++)
                {
                    DataRow row = _view.gridView.GetDataRow(i);
                    if (row != null && row.Field<string>("client_uid") == selectedOrderNum)
                    {
                        _view.gridView.SelectRow(i);
                        _view.gridView.FocusedRowHandle = i;
                    }
                }
            }
        }

        private void _view_StartDateSelectEvent(object sender, EventArgs e)
        {

        }

        private void _view_OrderListSelectEvent(object sender, EventArgs e)
        {
            var listBox = sender as ListBoxControl;
            var selectedItem = listBox.SelectedValue;

            if(selectedItem != null)
            {
                ProductgridDataSet(selectedItem.ToString());
                ProductGridDesignSet();
                RefreshData();
            }
        }
        #endregion
        private static Random random = new Random(); // Random 객체는 클래스 수준에서 한번만 생성
        private string GenerateRandomString(int length = 20)
        {
            // 랜덤 문자열 생성
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            StringBuilder result = new StringBuilder(length);

            for (int i = 0; i < length; i++)
            {
                int index = random.Next(chars.Length);
                result.Append(chars[index]);
            }

            // newKey 생성
            string newKey = result.ToString().Insert(15, "-").Insert(10, "-").Insert(5, "-");

            // 중복체크
            DataTable dt = Models.LicenseModel.loadLicense();
            if (dt != null)
            {
                // 중복 체크
                string formattedKey = newKey.Replace("-", "");
                bool isDuplicate = dt.AsEnumerable().Any(row => row.Field<string>("lic_key").ToString() == formattedKey);

                if (isDuplicate)
                {
                    // 중복된 경우 새로운 키를 재귀 호출로 생성
                    return GenerateRandomString(length);
                }
            }

            return newKey;
        }

        private void LoadOrderInfo()
        {
            var orderDt = OrderListModel.loadOrderInfo(selectedclientUid);
            _view.lbOrderList.DisplayMember = "order_num";
            _view.lbOrderList.ValueMember = "order_num";
            _view.lbOrderList.DataSource = orderDt;
        }

        private void LoadProductInfo()
        {
            var listBox = _view.lbOrderList;
            var selectedItem = listBox.SelectedValue;
            ProductgridDataSet(selectedItem.ToString());
            ProductGridDesignSet();
        }

        private void InitNewProdNum()
        {
            var prodDt = OrderListModel.loadProductInfo("");

            if (prodDt != null && prodDt.Rows.Count > 0)
            {
                var maxValue = prodDt.AsEnumerable().Select(row =>
                {
                    var clientCm = row.Field<string>("prod_num");
                    if (string.IsNullOrEmpty(clientCm) || !clientCm.StartsWith("P"))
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
                    string formattedValue = "P" + newVal.ToString().PadLeft(8, '0');

                    _view.tbProdNum.Text = formattedValue;
                }
            }
        }

        private void RefreshData()
        {
            _view.tbProdNum.Text = "";
            //_view.luClient.EditValue = null;
            _view.luProdType.EditValue = null;
            _view.dtStartLicense.EditValue = DateTime.Now.ToString("yyyy-MM-dd");
            _view.dtEndLicense.EditValue = DateTime.Now.ToString("yyyy-MM-dd");
            _view.cbDateUnit.EditValue = null;
            _view.tbVerMajor.Text = "";
            _view.tbVerMinor.Text = "";
            _view.tbLicenseKey.Text = "";
            _view.tbRemark.Text = "";
        }
    }
}
