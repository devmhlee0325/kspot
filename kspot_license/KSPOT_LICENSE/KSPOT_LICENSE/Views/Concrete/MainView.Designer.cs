
namespace KSPOT_LICENSE.Views.Concrete
{
    partial class MainView
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainView));
            this.ribbon = new DevExpress.XtraBars.Ribbon.RibbonControl();
            this.BtnHome = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonGroup1 = new DevExpress.XtraBars.BarButtonGroup();
            this.barSubItem1 = new DevExpress.XtraBars.BarSubItem();
            this.barButtonItem7 = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonItem8 = new DevExpress.XtraBars.BarButtonItem();
            this.BtnLicense = new DevExpress.XtraBars.BarSubItem();
            this.BtnLicenseList = new DevExpress.XtraBars.BarButtonItem();
            this.BtnOnlineNewLicense = new DevExpress.XtraBars.BarButtonItem();
            this.BtnNewOfflineLicense = new DevExpress.XtraBars.BarButtonItem();
            this.BtnLicenseDownload = new DevExpress.XtraBars.BarButtonItem();
            this.BtnUser = new DevExpress.XtraBars.BarSubItem();
            this.BtnUserList = new DevExpress.XtraBars.BarButtonItem();
            this.BtnNewUser = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonItem5 = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonItem9 = new DevExpress.XtraBars.BarButtonItem();
            this.barSubItem4 = new DevExpress.XtraBars.BarSubItem();
            this.ribbonPage1 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            this.ribbonPageGroup1 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonPageGroup2 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonPageGroup3 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonPageGroup4 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonStatusBar = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            this.MainPanel = new DevExpress.XtraEditors.PanelControl();
            ((System.ComponentModel.ISupportInitialize)(this.ribbon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.MainPanel)).BeginInit();
            this.SuspendLayout();
            // 
            // ribbon
            // 
            this.ribbon.AllowMdiChildButtons = false;
            this.ribbon.AllowMinimizeRibbon = false;
            this.ribbon.AllowTrimPageText = false;
            this.ribbon.ExpandCollapseItem.Id = 0;
            this.ribbon.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.ribbon.ExpandCollapseItem,
            this.ribbon.SearchEditItem,
            this.BtnHome,
            this.barButtonGroup1,
            this.barSubItem1,
            this.BtnLicense,
            this.BtnUser,
            this.BtnOnlineNewLicense,
            this.BtnNewOfflineLicense,
            this.BtnNewUser,
            this.barButtonItem5,
            this.BtnLicenseDownload,
            this.barButtonItem7,
            this.barButtonItem8,
            this.barButtonItem9,
            this.barSubItem4,
            this.BtnLicenseList,
            this.BtnUserList});
            this.ribbon.Location = new System.Drawing.Point(0, 0);
            this.ribbon.MaxItemId = 32;
            this.ribbon.Name = "ribbon";
            this.ribbon.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] {
            this.ribbonPage1});
            this.ribbon.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
            this.ribbon.ShowDisplayOptionsMenuButton = DevExpress.Utils.DefaultBoolean.False;
            this.ribbon.ShowToolbarCustomizeItem = false;
            this.ribbon.Size = new System.Drawing.Size(1600, 170);
            this.ribbon.StatusBar = this.ribbonStatusBar;
            this.ribbon.Toolbar.ShowCustomizeItem = false;
            // 
            // BtnHome
            // 
            this.BtnHome.Caption = "홈";
            this.BtnHome.Id = 1;
            this.BtnHome.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("BtnHome.ImageOptions.SvgImage")));
            this.BtnHome.Name = "BtnHome";
            this.BtnHome.RibbonStyle = ((DevExpress.XtraBars.Ribbon.RibbonItemStyles)(((DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large | DevExpress.XtraBars.Ribbon.RibbonItemStyles.SmallWithText) 
            | DevExpress.XtraBars.Ribbon.RibbonItemStyles.SmallWithoutText)));
            this.BtnHome.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnHome_ItemClick);
            // 
            // barButtonGroup1
            // 
            this.barButtonGroup1.Caption = "기초정보";
            this.barButtonGroup1.Id = 6;
            this.barButtonGroup1.Name = "barButtonGroup1";
            // 
            // barSubItem1
            // 
            this.barSubItem1.Caption = "발주";
            this.barSubItem1.Id = 15;
            this.barSubItem1.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("barSubItem1.ImageOptions.SvgImage")));
            this.barSubItem1.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.barButtonItem7),
            new DevExpress.XtraBars.LinkPersistInfo(this.barButtonItem8)});
            this.barSubItem1.Name = "barSubItem1";
            this.barSubItem1.RibbonStyle = ((DevExpress.XtraBars.Ribbon.RibbonItemStyles)(((DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large | DevExpress.XtraBars.Ribbon.RibbonItemStyles.SmallWithText) 
            | DevExpress.XtraBars.Ribbon.RibbonItemStyles.SmallWithoutText)));
            // 
            // barButtonItem7
            // 
            this.barButtonItem7.Caption = "거래처 등록";
            this.barButtonItem7.Id = 24;
            this.barButtonItem7.Name = "barButtonItem7";
            this.barButtonItem7.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnNewClient_ItemClick);
            // 
            // barButtonItem8
            // 
            this.barButtonItem8.Caption = "발주 등록";
            this.barButtonItem8.Id = 25;
            this.barButtonItem8.Name = "barButtonItem8";
            this.barButtonItem8.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnNewOrder_ItemClick);
            // 
            // BtnLicense
            // 
            this.BtnLicense.Caption = "라이선스";
            this.BtnLicense.Id = 16;
            this.BtnLicense.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("BtnLicense.ImageOptions.SvgImage")));
            this.BtnLicense.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.BtnLicenseList),
            new DevExpress.XtraBars.LinkPersistInfo(this.BtnOnlineNewLicense),
            new DevExpress.XtraBars.LinkPersistInfo(this.BtnNewOfflineLicense),
            new DevExpress.XtraBars.LinkPersistInfo(this.BtnLicenseDownload)});
            this.BtnLicense.Name = "BtnLicense";
            this.BtnLicense.RibbonStyle = ((DevExpress.XtraBars.Ribbon.RibbonItemStyles)(((DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large | DevExpress.XtraBars.Ribbon.RibbonItemStyles.SmallWithText) 
            | DevExpress.XtraBars.Ribbon.RibbonItemStyles.SmallWithoutText)));
            // 
            // BtnLicenseList
            // 
            this.BtnLicenseList.Caption = "라이선스 보기";
            this.BtnLicenseList.Id = 28;
            this.BtnLicenseList.Name = "BtnLicenseList";
            this.BtnLicenseList.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnLicenseList_ItemClick);
            // 
            // BtnOnlineNewLicense
            // 
            this.BtnOnlineNewLicense.Caption = "라이선스 생성";
            this.BtnOnlineNewLicense.Id = 18;
            this.BtnOnlineNewLicense.Name = "BtnOnlineNewLicense";
            this.BtnOnlineNewLicense.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnOnlineNewLicense_ItemClick);
            // 
            // BtnNewOfflineLicense
            // 
            this.BtnNewOfflineLicense.Caption = "라이선스 발급(오프라인)";
            this.BtnNewOfflineLicense.Id = 19;
            this.BtnNewOfflineLicense.Name = "BtnNewOfflineLicense";
            this.BtnNewOfflineLicense.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnNewOfflineLicense_ItemClick);
            // 
            // BtnLicenseDownload
            // 
            this.BtnLicenseDownload.Caption = "사용권 증서 출력";
            this.BtnLicenseDownload.Id = 23;
            this.BtnLicenseDownload.Name = "BtnLicenseDownload";
            this.BtnLicenseDownload.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnLicenseDownload_ItemClick);
            // 
            // BtnUser
            // 
            this.BtnUser.Caption = "기초 정보";
            this.BtnUser.Id = 17;
            this.BtnUser.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("BtnUser.ImageOptions.SvgImage")));
            this.BtnUser.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.BtnUserList),
            new DevExpress.XtraBars.LinkPersistInfo(this.BtnNewUser),
            new DevExpress.XtraBars.LinkPersistInfo(this.barButtonItem5)});
            this.BtnUser.Name = "BtnUser";
            this.BtnUser.RibbonStyle = ((DevExpress.XtraBars.Ribbon.RibbonItemStyles)(((DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large | DevExpress.XtraBars.Ribbon.RibbonItemStyles.SmallWithText) 
            | DevExpress.XtraBars.Ribbon.RibbonItemStyles.SmallWithoutText)));
            // 
            // BtnUserList
            // 
            this.BtnUserList.Caption = "사용자 목록";
            this.BtnUserList.Id = 29;
            this.BtnUserList.Name = "BtnUserList";
            this.BtnUserList.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnUserList_ItemClick);
            // 
            // BtnNewUser
            // 
            this.BtnNewUser.Caption = "담당자 등록";
            this.BtnNewUser.Id = 20;
            this.BtnNewUser.Name = "BtnNewUser";
            this.BtnNewUser.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.BtnNewUser_ItemClick);
            // 
            // barButtonItem5
            // 
            this.barButtonItem5.Caption = "품목 등록";
            this.barButtonItem5.Id = 21;
            this.barButtonItem5.Name = "barButtonItem5";
            // 
            // barButtonItem9
            // 
            this.barButtonItem9.Caption = "결제 관리";
            this.barButtonItem9.Id = 26;
            this.barButtonItem9.Name = "barButtonItem9";
            // 
            // barSubItem4
            // 
            this.barSubItem4.Caption = "결제";
            this.barSubItem4.Id = 27;
            this.barSubItem4.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("barSubItem4.ImageOptions.SvgImage")));
            this.barSubItem4.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.barButtonItem9)});
            this.barSubItem4.Name = "barSubItem4";
            this.barSubItem4.RibbonStyle = ((DevExpress.XtraBars.Ribbon.RibbonItemStyles)(((DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large | DevExpress.XtraBars.Ribbon.RibbonItemStyles.SmallWithText) 
            | DevExpress.XtraBars.Ribbon.RibbonItemStyles.SmallWithoutText)));
            // 
            // ribbonPage1
            // 
            this.ribbonPage1.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] {
            this.ribbonPageGroup1,
            this.ribbonPageGroup2,
            this.ribbonPageGroup3,
            this.ribbonPageGroup4});
            this.ribbonPage1.Name = "ribbonPage1";
            this.ribbonPage1.Text = "페이지1";
            // 
            // ribbonPageGroup1
            // 
            this.ribbonPageGroup1.ItemLinks.Add(this.BtnHome);
            this.ribbonPageGroup1.Name = "ribbonPageGroup1";
            // 
            // ribbonPageGroup2
            // 
            this.ribbonPageGroup2.ItemLinks.Add(this.barSubItem1);
            this.ribbonPageGroup2.ItemLinks.Add(this.barSubItem4);
            this.ribbonPageGroup2.Name = "ribbonPageGroup2";
            this.ribbonPageGroup2.Text = "발주/결제 관리";
            // 
            // ribbonPageGroup3
            // 
            this.ribbonPageGroup3.ItemLinks.Add(this.BtnLicense);
            this.ribbonPageGroup3.Name = "ribbonPageGroup3";
            this.ribbonPageGroup3.Text = "라이선스 관리";
            // 
            // ribbonPageGroup4
            // 
            this.ribbonPageGroup4.ItemLinks.Add(this.BtnUser);
            this.ribbonPageGroup4.Name = "ribbonPageGroup4";
            this.ribbonPageGroup4.Text = "기초정보 관리";
            this.ribbonPageGroup4.Visible = false;
            // 
            // ribbonStatusBar
            // 
            this.ribbonStatusBar.Location = new System.Drawing.Point(0, 974);
            this.ribbonStatusBar.Name = "ribbonStatusBar";
            this.ribbonStatusBar.Ribbon = this.ribbon;
            this.ribbonStatusBar.Size = new System.Drawing.Size(1600, 26);
            // 
            // MainPanel
            // 
            this.MainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MainPanel.Location = new System.Drawing.Point(0, 170);
            this.MainPanel.Name = "MainPanel";
            this.MainPanel.Size = new System.Drawing.Size(1600, 804);
            this.MainPanel.TabIndex = 2;
            // 
            // MainView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1600, 1000);
            this.Controls.Add(this.MainPanel);
            this.Controls.Add(this.ribbonStatusBar);
            this.Controls.Add(this.ribbon);
            this.IconOptions.Icon = ((System.Drawing.Icon)(resources.GetObject("MainView.IconOptions.Icon")));
            this.Name = "MainView";
            this.Ribbon = this.ribbon;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.StatusBar = this.ribbonStatusBar;
            this.Text = "KSPOT-LICENSE";
            this.Load += new System.EventHandler(this.MainView_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ribbon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.MainPanel)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbon;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage1;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup1;
        private DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar;
        private DevExpress.XtraBars.BarButtonItem BtnHome;

        private DevExpress.XtraEditors.PanelControl MainPanel;
        private DevExpress.XtraBars.BarButtonGroup barButtonGroup1;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup2;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup3;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup4;
        private DevExpress.XtraBars.BarSubItem barSubItem1;
        private DevExpress.XtraBars.BarSubItem BtnLicense;
        private DevExpress.XtraBars.BarButtonItem BtnOnlineNewLicense;
        private DevExpress.XtraBars.BarButtonItem BtnNewOfflineLicense;
        private DevExpress.XtraBars.BarSubItem BtnUser;
        private DevExpress.XtraBars.BarButtonItem BtnNewUser;
        private DevExpress.XtraBars.BarButtonItem barButtonItem5;
        private DevExpress.XtraBars.BarButtonItem BtnLicenseDownload;
        private DevExpress.XtraBars.BarButtonItem barButtonItem7;
        private DevExpress.XtraBars.BarButtonItem barButtonItem8;
        private DevExpress.XtraBars.BarButtonItem barButtonItem9;
        private DevExpress.XtraBars.BarSubItem barSubItem4;
        private DevExpress.XtraBars.BarButtonItem BtnLicenseList;
        private DevExpress.XtraBars.BarButtonItem BtnUserList;
    }
}