using DevExpress.XtraEditors;
using KSPOT.Presenters;
using KSPOT.Views.Abstract;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using KSPOT.Models;

namespace KSPOT.Views.Concrete
{
    public partial class MainView : DevExpress.XtraBars.FluentDesignSystem.FluentDesignForm, IMainView
    {
        public DevExpress.XtraBars.FluentDesignSystem.FluentDesignForm mainForm
        {
            get { return this; }
        }
        public PanelControl mainPanel
        {
            get { return MainPanel; }
            set { MainPanel = value; }
        }

        public DevExpress.XtraBars.BarManager barManager
        {
            get { return barManager1; }
            set { barManager1 = value; }
        }

        public DevExpress.XtraBars.Bar barBottom
        {
            get { return BarBottom; }
            set { BarBottom = value; }
        }

        public DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl
        {
            get { return ribbonControl1; }
            set { ribbonControl1 = value; }
        }


        public MainView()
        {
            InitializeComponent();

            new MainPresenter(this);

            // Bar Manager Design 설정
            Helpers.UI.BarHelper.initBarManager(barManager1);
        }

        public event EventHandler LoadView;
        private void MainView_Load(object sender, EventArgs e)
        {            
            if (LoadView != null)
                LoadView(sender, e);

            // 평가판의 경우 표기
            Helpers.License.LicenseAuthManager.displayTrialLabel(mainPanel);
        }
        private void MainView_Shown(object sender, EventArgs e)
        {
            // startup alert 설정
            string valQuickguide = new PreferenceModel().loadPreferenceData(PreferenceModel.StartupAlert.Module, PreferenceModel.StartupAlert.Quickguide, PreferenceModel.StartupAlert.Quickguide_Default.ToString());
            bool isQuickguide = Convert.ToBoolean(valQuickguide);
            if (isQuickguide == true)
                new QuickGuideForm().ShowDialog();
        }

        public event FormClosingEventHandler CloseForm;
        private void MainView_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (CloseForm != null)
                CloseForm(sender, e);
        }

        #region Ribbon Button 관련
        public event EventHandler RibbonButtonHomeEvent;
        public event EventHandler RibbonButtonGoBackEvent;
        public event EventHandler RibbonButtonGoForwardEvent;
        public event EventHandler RibbonButtonProjectAddEvent;
        public event EventHandler RibbonButtonOpenFileEvent;
        public event EventHandler RibbonButtonRunAIEvent;
        public event EventHandler RibbonButtonRunLSEvent;
        public event EventHandler RibbonButtonReportEvent;
        public event EventHandler RibbonButtonPrintEvent;
        public event EventHandler RibbonButtonPreferenceEvent;
        public event EventHandler RibbonButtonRunAI20Event;
        public event EventHandler RibbonButtonBatchAIEvent;
        public event EventHandler RibbonButtonBatchLSEvent;
        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Home
            if (RibbonButtonHomeEvent != null)
                RibbonButtonHomeEvent(sender, e);
        }
        private void barButtonItem11_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Go back
            if (RibbonButtonGoBackEvent != null)
                RibbonButtonGoBackEvent(sender, e);
        }
        private void barButtonItem14_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Go forward
            if (RibbonButtonGoForwardEvent != null)
                RibbonButtonGoForwardEvent(sender, e);
        }
        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Open file
            if (RibbonButtonOpenFileEvent != null)
                RibbonButtonOpenFileEvent(sender, e);
        }
        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Library Setting
            if (RibbonButtonPreferenceEvent != null)
                RibbonButtonPreferenceEvent(sender, e);
        }
        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // AI analysis
            if (RibbonButtonRunAIEvent != null)
                RibbonButtonRunAIEvent(sender, e);
        }
        private void barButtonItem5_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Library Search
            if (RibbonButtonRunLSEvent != null)
                RibbonButtonRunLSEvent(sender, e);
        }
        private void barButtonItem6_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Preview
            if (RibbonButtonReportEvent != null)
                RibbonButtonReportEvent(sender, e);
        }
        private void barButtonItem7_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Print
            if (RibbonButtonPrintEvent != null)
                RibbonButtonPrintEvent(sender, e);
        }
        private void barButtonItem8_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // AI 16 class
            if (RibbonButtonRunAIEvent != null)
                RibbonButtonRunAIEvent(sender, e);
        }
        private void barButtonItem9_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // AI 21 class
            if (RibbonButtonRunAI20Event != null)
                RibbonButtonRunAI20Event(sender, e);
        }
        private void barButtonItem10_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Batch AI analysis
            if (RibbonButtonBatchAIEvent != null)
                RibbonButtonBatchAIEvent(sender, e);
        }
        private void barButtonItem13_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Batch LS analysis
            if (RibbonButtonBatchLSEvent != null)
                RibbonButtonBatchLSEvent(sender, e);
        }
        private void barButtonItem12_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (RibbonButtonProjectAddEvent != null)
                RibbonButtonProjectAddEvent(sender, e);
        }
#endregion

        /// <summary>
        /// DevExpress FluentForm 관련
        /// </summary>
        protected override bool ExtendNavigationControlToFormTitle
        {
            get { return false; }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // 사용자 설정 열기
            if (keyData == (Keys.Control | Keys.Home))
                developMode(true);
            if (keyData == (Keys.Control | Keys.End))
                developMode(false);

            // Maintenance Tools 실행
            if (keyData == (Keys.Control | Keys.Shift | Keys.F12))
                loadMaintenanceTools();

            return base.ProcessCmdKey(ref msg, keyData);
        }
        private void developMode(bool isActive)
        {
            if (isActive == true)
            {
                //Helpers.UI.BarManager.visibleMenu9(true); // Develop 메뉴 활성화
                //skinDropDownButtonItem1.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                //skinPaletteDropDownButtonItem1.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                //barButtonItem4.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                //barSubItem1.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            }
            if (isActive == false)
            {
                //Helpers.UI.BarManager.visibleMenu9(false); // Develop 메뉴 비활성화
                //skinDropDownButtonItem1.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                //skinPaletteDropDownButtonItem1.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                //barButtonItem4.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                //barSubItem1.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            }
        }
        private void loadMaintenanceTools()
        {
            // Maintenance Tools 실행
            new AdminUtilitiesForm().ShowDialog();
        }

    }
}
