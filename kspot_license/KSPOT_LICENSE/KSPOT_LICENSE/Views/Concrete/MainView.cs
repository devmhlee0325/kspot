using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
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
    public partial class MainView : RibbonForm, IMainView
    {
        public PanelControl mainPanel
        {
            get { return MainPanel; }
            set { MainPanel = value; }
        }

        public MainView()
        {
            InitializeComponent();

            new MainPresenter(this);
        }

        public event EventHandler LoadView;
        public event ItemClickEventHandler HomeClick;
        public event ItemClickEventHandler LicenseClick;
        public event ItemClickEventHandler LicenseDownloadClick;
        public event ItemClickEventHandler OnlineNewLicenseClick;
        public event ItemClickEventHandler OfflineNewLicenseClick;
        public event ItemClickEventHandler UserClick;
        public event ItemClickEventHandler NewUserClick;
        public event ItemClickEventHandler ClientClick;
        public event ItemClickEventHandler OrderClick;

        private void MainView_Load(object sender, EventArgs e)
        {
            if (LoadView != null)
                LoadView(sender, e);

            ShowRibbonItem(SystemViewType.Home);
        }

        private void BtnHome_ItemClick(object sender, ItemClickEventArgs e)
        {
            // 홈 버튼
            if (HomeClick != null)
                HomeClick(sender, e);

            // 리본버튼 설정
            ShowRibbonItem(SystemViewType.Home);
        }

        private void BtnNewClient_ItemClick(object sender, ItemClickEventArgs e)
        {
            // 거래처 등록
            if (ClientClick != null)
                ClientClick(sender, e);

            // 리본버튼 설정
            ShowRibbonItem(SystemViewType.Client);
        }
        private void BtnNewOrder_ItemClick(object sender, ItemClickEventArgs e)
        {
            // 발주 등록
            if (OrderClick != null)
                OrderClick(sender, e);

            // 리본버튼 설정
            ShowRibbonItem(SystemViewType.Order);
        }

        private void BtnLicenseList_ItemClick(object sender, ItemClickEventArgs e)
        {
            // 라이선스 보기
            if (LicenseClick != null)
                LicenseClick(sender, e);

            // 리본버튼 설정
            ShowRibbonItem(SystemViewType.License);
        }
        private void BtnOnlineNewLicense_ItemClick(object sender, ItemClickEventArgs e)
        {
            // 라이선스 생성
            if (OnlineNewLicenseClick != null)
                OnlineNewLicenseClick(sender, e);
        }
        private void BtnLicenseDownload_ItemClick(object sender, ItemClickEventArgs e)
        {
            // 사용권 증서 발급
            if (LicenseDownloadClick != null)
                LicenseDownloadClick(sender, e);
        }
        private void BtnNewOfflineLicense_ItemClick(object sender, ItemClickEventArgs e)
        {
            // 오프라인 라이선스 발급
            if (OfflineNewLicenseClick != null)
                OfflineNewLicenseClick(sender, e);
        }

        private void BtnUserList_ItemClick(object sender, ItemClickEventArgs e)
        {
            // 사용자 목록
            if (UserClick != null)
                UserClick(sender, e);
        }
        private void BtnNewUser_ItemClick(object sender, ItemClickEventArgs e)
        {
            // 담당자 목록
            if (NewUserClick != null)
                NewUserClick(sender, e);
        }

        private void ShowRibbonItem(SystemViewType type)
        {
            // 초기화
            BtnLicenseDownload.Visibility = BarItemVisibility.Never;

            if (type.Equals(SystemViewType.License))
            {
                BtnLicenseDownload.Visibility = BarItemVisibility.Always;
            }
        }
    }
}