using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using KSPOT_LICENSE.Helpers;
using KSPOT_LICENSE.Helpers.Database;
using KSPOT_LICENSE.Views.Abstract;
using KSPOT_LICENSE.Views.Concrete;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KSPOT_LICENSE.Presenters
{
    class MainPresenter
    {
        private readonly IMainView _view;

        private DashboardView _dashboardView;
        private LicenseView _licenseView;
        private CustomerView _cutomerView;
        private AdministratorView _adminView;
        private ClientView _clientView;


        public MainPresenter(IMainView view)
        {
            _view = view;

            Setup();
            WireViewEvents();
        }

        #region Settings
        private void Setup()
        {
            InstanceSet();
        }

        private void InstanceSet()
        {
            _dashboardView = new DashboardView();
            _dashboardView.Dock = System.Windows.Forms.DockStyle.Fill;
            _dashboardView.Show();
            MainPanelSet(_dashboardView);

            //_licenseView = new LicenseView();
            //_licenseView.Dock = System.Windows.Forms.DockStyle.Fill;
            //_licenseView.Show();
            //_view.tabPageLicense.Controls.Add(_licenseView);

            //_cutomerView = new CustomerView();
            //_cutomerView.Dock = System.Windows.Forms.DockStyle.Fill;
            //_cutomerView.Show();
            //_view.tabPageCustomer.Controls.Add(_cutomerView);

            _adminView = new AdministratorView();
            //_adminView.Dock = System.Windows.Forms.DockStyle.Fill;
            //_adminView.Show();
            //_view.tabPageAdmin.Controls.Add(_adminView);
        }

        private void MainPanelSet(Control view)
        {
            _view.mainPanel.Controls.Clear();
            _view.mainPanel.Controls.Add(view);
        }
        #endregion

        private void WireViewEvents()
        {
            _view.LoadView += _view_LoadView;
            _view.HomeClick += _view_HomeClick;
            _view.LicenseClick += _view_LicenseClick;
            _view.OnlineNewLicenseClick += _view_OnlineNewLicenseClick;
            _view.LicenseDownloadClick += _view_LicenseDownloadClick;
            _view.OfflineNewLicenseClick += _view_OfflineNewLicenseClick;
            _view.UserClick += _view_UserClick;
            _view.NewUserClick += _view_NewUserClick;
            _view.ClientClick += _view_ClientClick;
            _view.OrderClick += _view_OrderClick;
        }

        private void _view_LoadView(object sender, EventArgs e)
        {

        }

        private void _view_HomeClick(object sender, ItemClickEventArgs e)
        {
            _dashboardView = new DashboardView();
            _dashboardView.Dock = System.Windows.Forms.DockStyle.Fill;
            _dashboardView.Show();
            MainPanelSet(_dashboardView);
        }

        private void _view_LicenseClick(object sender, ItemClickEventArgs e)
        {
            _licenseView = new LicenseView();
            _licenseView.Dock = System.Windows.Forms.DockStyle.Fill;
            _licenseView.Show();
            MainPanelSet(_licenseView);
        }

        private void _view_LicenseDownloadClick(object sender, ItemClickEventArgs e)
        {
            if (_licenseView != null)
            {
                var rowHandles = _licenseView.gridView.GetSelectedRows();
                if (rowHandles.Length > 0)
                {
                    ReportManager report = new ReportManager();
                    string[] licenseKeys = new string[rowHandles.Length];

                    for (int row = 0; row < rowHandles.Length; row++)
                    {
                        object licenseInfo = _licenseView.gridView.GetRowCellValue(rowHandles[row], "lic_key");
                        if (licenseInfo == null)
                            return;

                        licenseKeys[row] = licenseInfo.ToString();
                    }

                    report.showResultReport(licenseKeys);
                }
                else
                    XtraMessageBox.Show("선택된 라이선스가 없습니다" , "알림");
            }
        }

        private void _view_OnlineNewLicenseClick(object sender, ItemClickEventArgs e)
        {
            NewLicenseV2 form = new NewLicenseV2();
            if (form.ShowDialog() == DialogResult.OK)
                ListUpdate();
        }

        private void _view_OfflineNewLicenseClick(object sender, ItemClickEventArgs e)
        {
            OfflineLicense form = new OfflineLicense();
            if (form.ShowDialog() == DialogResult.OK)
                ListUpdate();
        }

        private void _view_UserClick(object sender, ItemClickEventArgs e)
        {
            _cutomerView = new CustomerView();
            _cutomerView.Dock = System.Windows.Forms.DockStyle.Fill;
            _cutomerView.Show();
            MainPanelSet(_cutomerView);
        }

        private void _view_NewUserClick(object sender, ItemClickEventArgs e)
        {
            var view = new CustomerInfoView("CU");
            view.ShowDialog();

            ListUpdate();
        }

        private void _view_ClientClick(object sender, ItemClickEventArgs e)
        {
            _clientView = new ClientView();
            _clientView.Dock = System.Windows.Forms.DockStyle.Fill;
            _clientView.Show();
            MainPanelSet(_clientView);
        }

        private void _view_OrderClick(object sender, ItemClickEventArgs e)
        {
            OrderListView orderList = new OrderListView();
            orderList.sndShowOrderDetail += rcvShowOrderDetail;
            orderList.Dock = System.Windows.Forms.DockStyle.Fill;
            orderList.Show();
            MainPanelSet(orderList);
        }

        private void rcvShowOrderDetail(string orderNum)
        {
            OrderView order = new OrderView(orderNum);
            order.CancelClick += naviMoveOrderListPage;
            order.Dock = System.Windows.Forms.DockStyle.Fill;
            order.Show();
            MainPanelSet(order);
        }
        //private void naviMoveOrderPage(object sender, EventArgs e)
        //{
        //    OrderView order = new OrderView();
        //    order.CancelClick += naviMoveOrderListPage;
        //    order.Dock = System.Windows.Forms.DockStyle.Fill;
        //    order.Show();
        //    MainPanelSet(order);
        //}

        private void naviMoveOrderListPage(object sender, EventArgs e)
        {
            OrderListView orderList = new OrderListView();
            orderList.sndShowOrderDetail += rcvShowOrderDetail;
            orderList.Dock = System.Windows.Forms.DockStyle.Fill;
            orderList.Show();
            MainPanelSet(orderList);
        }

        private void ListUpdate()
        {
            if(_licenseView != null)
                _licenseView.Update();
            if(_cutomerView != null)
                _cutomerView.Update();
        }




        private void _view_Item21Click(object sender, ItemClickEventArgs e)
        {
            NewLicenseV2 form = new NewLicenseV2();
            if (form.ShowDialog() == DialogResult.OK)
            {
                _licenseView.Update();
                _cutomerView.Update();
            }
        }

        private void _view_Item22Click(object sender, ItemClickEventArgs e)
        {
            OfflineLicense form = new OfflineLicense();
            if (form.ShowDialog() == DialogResult.OK)
            {
                _licenseView.Update();
            }
        }

        private void _view_Item24Click(object sender, ItemClickEventArgs e)
        {
            //string licenseKey = "POIUYTREWQMNBVCXZLKJ";
            int rowHandle = _licenseView.gridView.FocusedRowHandle;

            if (rowHandle < 0)
                return;

            object licenseInfo = _licenseView.gridView.GetRowCellValue(rowHandle, "lic_key");
            if (licenseInfo == null)
                return;

            string licenseKey = licenseInfo.ToString();

            ReportManager report = new ReportManager();
            report.showResultReport(licenseKey);
        }

        private void _view_Item01Click(object sender, ItemClickEventArgs e)
        {
            var view = new CustomerInfoView("CU");
            view.ShowDialog();

            _cutomerView.Update();
        }

        private void _view_Item02Click(object sender, ItemClickEventArgs e)
        {
            var view = new CustomerInfoView("UR");
            view.ShowDialog();

            _adminView.Update();
        }

        private void _view_Item04Click(object sender, ItemClickEventArgs e)
        {
            var licenseGrid = _licenseView.gridControl;

            // SaveFileDialog 설정
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Excel Files (*.xlsx)|*.xlsx";
                saveFileDialog.DefaultExt = "xlsx";
                saveFileDialog.Title = "Save as Excel File";
                saveFileDialog.FileName = $"{DateTime.Now.ToString("yyyy.MM.dd")} License list.xlsx"; // 기본 파일 이름 설정

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // 사용자가 선택한 경로에 파일 저장
                        string path = saveFileDialog.FileName;
                        licenseGrid.ExportToXlsx(path);

                        // 저장된 파일 열기
                        Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
                    }
                    catch (Exception ex)
                    {
                        XtraMessageBox.Show($"An error occurred while saving the file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private bool isDatabaseConnection()
        {
            var instance = PostgreSQLSingleton.Instance;

            // DB 연결 확인
            return instance.DBConnect();
        }
    }
}
