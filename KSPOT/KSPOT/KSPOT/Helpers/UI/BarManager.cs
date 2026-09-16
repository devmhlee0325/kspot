using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using System.Drawing;
using System.Drawing.Text;
using DevExpress.XtraEditors;
using System.IO;

namespace KSPOT.Helpers.UI
{
    /*
    class BarManager
    {
        
        // Bar 기존메뉴 관리
        private static DevExpress.XtraBars.BarManager BarMenuManager;
        //private static DevExpress.XtraBars.Bar BarTitle;

        // BarTop 생성메뉴 관리
        private static DevExpress.XtraBars.BarSubItem BarTop_Item1, BarTop_Item2, BarTop_Item3, BarTop_Item4, BarTop_Item5, BarTop_Item6;
        private static DevExpress.XtraBars.BarSubItem BarTop_Item21;
        private static DevExpress.XtraBars.BarButtonItem 
            BarTop_Item11, BarTop_Item12, BarTop_Item13,
            BarTop_Item22, BarTop_Item211, BarTop_Item212,
            BarTop_Item31, BarTop_Item32,
            BarTop_Item41, BarTop_Item42, BarTop_Item43,
            BarTop_Item51, BarTop_Item52,
            BarTop_Item61, BarTop_Item62, BarTop_Item63;
        //private static DevExpress.XtraBars.BarHeaderItem BarTitle_Item1;

        // 개발자테스트
        private static DevExpress.XtraBars.BarSubItem BarTop_Item9;
        private static DevExpress.XtraBars.BarButtonItem BarTop_Item91, BarTop_Item92, BarTop_Item93, BarTop_Item94, BarTop_Item95;

        private static DevExpress.XtraBars.BarButtonItem[] barButtonItems;

        internal static void initializeMenuBar(DevExpress.XtraBars.BarManager barManager)
        {
            // 변수 초기화
            BarMenuManager = barManager;

            // Bar Manager Design 설정
            BarHelper.initBarManager(BarMenuManager);

            // 메뉴 초기화
            BarTop_Item1 = new BarHelper().initBarMainItem(BarTop_Item1, 1, "File");
            BarTop_Item11 = new BarHelper().initBarSubItem(BarTop_Item11, 11, "Open");
            BarTop_Item12 = new BarHelper().initBarSubItem(BarTop_Item12, 12, "Save As");
            BarTop_Item13 = new BarHelper().initBarSubItem(BarTop_Item13, 13, "Exit");

            BarTop_Item2 = new BarHelper().initBarMainItem(BarTop_Item2, 2, "Run");
            BarTop_Item21 = new BarHelper().initBarSubItem(BarTop_Item21, 21, "Analysis");
            BarTop_Item211 = new BarHelper().initBarSubItem(BarTop_Item211, 211, "Analyze by AI"); // Analysis Artificial Intelligence
            BarTop_Item212 = new BarHelper().initBarSubItem(BarTop_Item212, 212, "Analysis Library Search");
            BarTop_Item22 = new BarHelper().initBarSubItem(BarTop_Item22, 22, "Analyze Multiple Spec.");

            BarTop_Item3 = new BarHelper().initBarMainItem(BarTop_Item3, 3, "Library");
            BarTop_Item31 = new BarHelper().initBarSubItem(BarTop_Item31, 31, "Standard Spec.");
            BarTop_Item32 = new BarHelper().initBarSubItem(BarTop_Item32, 32, "Chemical");

            BarTop_Item4 = new BarHelper().initBarMainItem(BarTop_Item4, 4, "Preference");
            //BarTop_Item41 = new BarHelper().initBarSubItem(BarTop_Item41, 41, "K-SPOT colors");
            //BarTop_Item42 = new BarHelper().initBarSubItem(BarTop_Item42, 42, "Language");
            //BarTop_Item43 = new BarHelper().initBarSubItem(BarTop_Item43, 43, "User Information");
            BarTop_Item41 = new BarHelper().initBarSubItem(BarTop_Item41, 41, "Preferences");
            BarTop_Item42 = new BarHelper().initBarSubItem(BarTop_Item42, 42, "Standard spec.");
            BarTop_Item43 = new BarHelper().initBarSubItem(BarTop_Item43, 43, "User Information"); // 삭제

            BarTop_Item5 = new BarHelper().initBarMainItem(BarTop_Item5, 5, "Report");
            BarTop_Item51 = new BarHelper().initBarSubItem(BarTop_Item51, 51, "Report");
            BarTop_Item52 = new BarHelper().initBarSubItem(BarTop_Item52, 52, "Print");

            BarTop_Item6 = new BarHelper().initBarMainItem(BarTop_Item6, 6, "Help");
            BarTop_Item61 = new BarHelper().initBarSubItem(BarTop_Item61, 61, "Help Contents");
            BarTop_Item62 = new BarHelper().initBarSubItem(BarTop_Item62, 62, "Feedback");
            BarTop_Item63 = new BarHelper().initBarSubItem(BarTop_Item63, 63, "About K-SPOT");

            // 개발자테스트
            BarTop_Item9 = new BarHelper().initBarMainItem(BarTop_Item9, 9, "Develop");
            BarTop_Item91 = new BarHelper().initBarSubItem(BarTop_Item91, 91, "Report");
            BarTop_Item92 = new BarHelper().initBarSubItem(BarTop_Item92, 92, "-");
            BarTop_Item93 = new BarHelper().initBarSubItem(BarTop_Item93, 93, "-");
            BarTop_Item94 = new BarHelper().initBarSubItem(BarTop_Item94, 94, "-");
            BarTop_Item95 = new BarHelper().initBarSubItem(BarTop_Item95, 95, "-");
            BarTop_Item9.Visibility = DevExpress.XtraBars.BarItemVisibility.Never; // 숨김

            // 메뉴 추가
            DevExpress.XtraBars.BarItem[] items = new DevExpress.XtraBars.BarItem[] {
                BarTop_Item1, BarTop_Item11, BarTop_Item12, BarTop_Item13,
                BarTop_Item2, BarTop_Item21, BarTop_Item22, BarTop_Item211, BarTop_Item212,
                BarTop_Item3, BarTop_Item31, BarTop_Item32,
                BarTop_Item4, BarTop_Item41, BarTop_Item42, BarTop_Item43,
                BarTop_Item5, BarTop_Item51, BarTop_Item52,
                BarTop_Item6, BarTop_Item61, BarTop_Item62, BarTop_Item63,
                BarTop_Item9, BarTop_Item91, BarTop_Item92, BarTop_Item93, BarTop_Item94, BarTop_Item95
            };            
            new BarHelper().addBarManager(BarMenuManager, items);
            new BarHelper().addBarMainItem(BarMenuManager.MainMenu, BarTop_Item1, new DevExpress.XtraBars.BarItem[] { BarTop_Item11, BarTop_Item12, BarTop_Item13 });
            new BarHelper().addBarSubItem(BarTop_Item2, BarTop_Item21, new DevExpress.XtraBars.BarItem[] { BarTop_Item211, BarTop_Item212 });
            new BarHelper().addBarMainItem(BarMenuManager.MainMenu, BarTop_Item2, new DevExpress.XtraBars.BarItem[] { BarTop_Item22, BarTop_Item211, BarTop_Item212 });
            new BarHelper().addBarMainItem(BarMenuManager.MainMenu, BarTop_Item3, new DevExpress.XtraBars.BarItem[] { BarTop_Item31, BarTop_Item32 });
            new BarHelper().addBarMainItem(BarMenuManager.MainMenu, BarTop_Item5, new DevExpress.XtraBars.BarItem[] { BarTop_Item51, BarTop_Item52 });
            new BarHelper().addBarMainItem(BarMenuManager.MainMenu, BarTop_Item4, new DevExpress.XtraBars.BarItem[] { BarTop_Item41, BarTop_Item42 });
            new BarHelper().addBarMainItem(BarMenuManager.MainMenu, BarTop_Item6, new DevExpress.XtraBars.BarItem[] { BarTop_Item61, BarTop_Item62, BarTop_Item63 });

            // 개발자테스트
            new BarHelper().addBarMainItem(BarMenuManager.MainMenu, BarTop_Item9, new DevExpress.XtraBars.BarItem[] { BarTop_Item91, BarTop_Item92, BarTop_Item93, BarTop_Item94, BarTop_Item95 });

            // barButtonItems 변수 초기화
            barButtonItems = new DevExpress.XtraBars.BarButtonItem[]
            {
                BarTop_Item11, BarTop_Item12, BarTop_Item13,
                BarTop_Item22, BarTop_Item211, BarTop_Item212,
                BarTop_Item31, BarTop_Item32,
                BarTop_Item41, BarTop_Item42, BarTop_Item43,
                BarTop_Item51, BarTop_Item52,
                BarTop_Item61, BarTop_Item62, BarTop_Item63,
                BarTop_Item91, BarTop_Item92, BarTop_Item93, BarTop_Item94, BarTop_Item95
            };

            // 모든 buttonItem 이벤트 설정
            foreach (var buttonItem in barButtonItems)
                buttonItem.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(Btn_BarButtonItem_ItemClick);
        }

        private static void enableAllMenu(bool flag = true)
        {
            // 모든 buttonItem 초기화
            foreach (var buttonItem in barButtonItems)
                buttonItem.Enabled = flag;

            // 미 사용 숨김 처리
            BarTop_Item12.Visibility = DevExpress.XtraBars.BarItemVisibility.Never; // File > Save As
            BarTop_Item21.Visibility = DevExpress.XtraBars.BarItemVisibility.Never; // Run > Analysis
            BarTop_Item22.Visibility = DevExpress.XtraBars.BarItemVisibility.Never; // Run > Analyze Multiple Spec.
            BarTop_Item3.Visibility = DevExpress.XtraBars.BarItemVisibility.Never; // Library
            BarTop_Item62.Visibility = DevExpress.XtraBars.BarItemVisibility.Never; // Help > Feedback
            BarTop_Item212.Visibility = DevExpress.XtraBars.BarItemVisibility.Never; // Run > Analysis > Analysis Library Search
            BarTop_Item42.Visibility = DevExpress.XtraBars.BarItemVisibility.Never; // Preference > Standard spec.

            // Exit buttonItem 예외
            BarTop_Item13.Enabled = true; // File > Exit
            BarTop_Item63.Enabled = true; // Help > About K-SPOT

            // Exit buttonItem 예외 개발자테스트
            BarTop_Item91.Enabled = true;
            BarTop_Item92.Enabled = true;
            BarTop_Item93.Enabled = true;
            BarTop_Item94.Enabled = true;
            BarTop_Item95.Enabled = true;
        }

        //internal static void enableButtonMenus(DevExpress.XtraBars.BarButtonItem[] barButtonItem, bool isEnable = true)
        //{
        //    foreach (var item in barButtonItem)
        //        item.Enabled = isEnable;
        //}

        internal static void enableButtonMenu(ProgramStep step)
        {
            enableAllMenu(false);
            if (step == ProgramStep.Initialize) { }
            else if (step == ProgramStep.themeList)
            {
                BarTop_Item41.Enabled = true; // Preference > Preference
                BarTop_Item42.Enabled = true; // Preference > Standard spec.
            }
            else if (step == ProgramStep.ProjectList)
            {
                BarTop_Item41.Enabled = true; // Preference > Preference
                BarTop_Item42.Enabled = true; // Preference > Standard spec.
            }
            else if (step == ProgramStep.VisualPrint)
            {
                BarTop_Item11.Enabled = true; // File > Open
                BarTop_Item211.Enabled = true; // Run > Analyze Single Spec. > Analyze By AI
                BarTop_Item212.Enabled = true; // Run > Analyze Single Spec. > Analyze By Corelation
                BarTop_Item41.Enabled = true; // Preference > Preference
                BarTop_Item42.Enabled = true; // Preference > Standard spec.
            }
            else if (step == ProgramStep.AnalysisData)
            {
                BarTop_Item211.Enabled = true; // Run > Analyze Single Spec. > Analyze By AI
                BarTop_Item212.Enabled = true; // Run > Analyze Single Spec. > Analyze By Corelation
                BarTop_Item41.Enabled = true; // Preference > Preference
                BarTop_Item42.Enabled = true; // Preference > Standard spec.
                BarTop_Item51.Enabled = true; // Report > Report
                BarTop_Item52.Enabled = true; // Report > Print
            }
        }

        public static event EventHandler BarItemEvent11;
        //public static event EventHandler BarItemEvent13;
        public static event EventHandler BarItemEvent211;
        public static event EventHandler BarItemEvent212;
        public static event EventHandler BarItemEvent31;
        public static event EventHandler BarItemEvent41;
        public static event EventHandler BarItemEvent42;
        public static event EventHandler BarItemEvent51;
        public static event EventHandler BarItemEvent52;
        public static event EventHandler BarItemEvent91; // 개발자테스트
        public static event EventHandler BarItemEvent92; // 개발자테스트
        public static event EventHandler BarItemEvent93; // 개발자테스트
        public static event EventHandler BarItemEvent94; // 개발자테스트
        public static event EventHandler BarItemEvent95; // 개발자테스트
        private static void Btn_BarButtonItem_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (e.Item.Name == BarTop_Item11.Name) { BarItemEvent11(sender, e); } // File > Open
            if (e.Item.Name == BarTop_Item12.Name) { } // File > Save As
            if (e.Item.Name == BarTop_Item13.Name) { if (XtraMessageBox.Show("Do you want to exit the program?", "notice", MessageBoxButtons.YesNo) == DialogResult.Yes) { Application.Exit(); } } // File > Exit 
            if (e.Item.Name == BarTop_Item211.Name) { BarItemEvent211(sender, e); } // Run > Analyze Single Spec. > Analyze By AI
            if (e.Item.Name == BarTop_Item212.Name) { BarItemEvent212(sender, e); } // Run > Analyze Single Spec. > Analyze By Corelation
            if (e.Item.Name == BarTop_Item22.Name) { } // Run > Analyze Multiple Spec.
            if (e.Item.Name == BarTop_Item31.Name) { BarItemEvent31(sender, e); } // Library > Standard Spec.
            if (e.Item.Name == BarTop_Item32.Name) { } // Library > Chemical
            if (e.Item.Name == BarTop_Item41.Name) { BarItemEvent41(sender, e); } // Preference > Preference
            if (e.Item.Name == BarTop_Item42.Name) { BarItemEvent42(sender, e); } // Preference > Standard Spec.
            if (e.Item.Name == BarTop_Item43.Name) { } // Preference > User Information
            if (e.Item.Name == BarTop_Item51.Name) { BarItemEvent51(sender, e); } // Report > Report
            if (e.Item.Name == BarTop_Item52.Name) { BarItemEvent52(sender, e); } // Report > Print
            if (e.Item.Name == BarTop_Item61.Name) { } // Help > Help Contents
            if (e.Item.Name == BarTop_Item62.Name) { } // Help > Feedback
            if (e.Item.Name == BarTop_Item63.Name) { new Views.Concrete.AboutForm().ShowDialog(); } // Help > About K-SPOT

            if (e.Item.Name == BarTop_Item91.Name) { BarItemEvent91(sender, e); } // 개발자테스트
            if (e.Item.Name == BarTop_Item92.Name) { BarItemEvent92(sender, e); } // 개발자테스트
            if (e.Item.Name == BarTop_Item93.Name) { BarItemEvent93(sender, e); } // 개발자테스트
            if (e.Item.Name == BarTop_Item94.Name) { BarItemEvent94(sender, e); } // 개발자테스트
            if (e.Item.Name == BarTop_Item95.Name) { BarItemEvent95(sender, e); } // 개발자테스트
        }

        internal static void clearEvent(ProgramStep step)
        {
            if (step == ProgramStep.Initialize)
            {
                BarItemEvent11 = null;
                BarItemEvent211 = null;
                BarItemEvent212 = null;
                BarItemEvent41 = null;
                BarItemEvent42 = null;

                BarItemEvent91 = null;
                BarItemEvent92 = null;
                BarItemEvent93 = null;
                BarItemEvent94 = null;
                BarItemEvent95 = null;
            }
            if (step == ProgramStep.AnalysisData)
            {
                BarItemEvent41 = null;
                BarItemEvent51 = null;
                BarItemEvent52 = null;
            }
        }

        //internal static void initTitleBar(DevExpress.XtraBars.Bar bar)
        //{
        //    BarTitle = bar;

        //    // BarTitle 초기화
        //    BarTitle_Item1 = new DevExpress.XtraBars.BarHeaderItem();
        //    BarTitle_Item1.Border = DevExpress.XtraEditors.Controls.BorderStyles.Default;
        //    new BarHelper().addBarBottomItem(bar, BarTitle_Item1);
        //}

        internal static void visibleTopMenu(bool isVisible = true)
        {
            BarMenuManager.MainMenu.Visible = isVisible;
        }

        // 개발자테스트
        internal static void visibleMenu9(bool isVisible = true)
        {
            if (isVisible == true)
                BarTop_Item9.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            else
                BarTop_Item9.Visibility = DevExpress.XtraBars.BarItemVisibility.Never; // 숨김
        }
    }
    */

    class TopMenuManager
    {
        private static DevExpress.XtraBars.BarButtonItem MenuFileOpenButton;
        private static DevExpress.XtraBars.BarButtonItem MenuFileExitButton;
        private static DevExpress.XtraBars.BarButtonItem MenuRunAIButton;
        private static DevExpress.XtraBars.BarButtonItem MenuReportPreviewButton;
        private static DevExpress.XtraBars.BarButtonItem MenuReportPrintButton;
        private static DevExpress.XtraBars.BarButtonItem MenuPreferenceButton;
        private static DevExpress.XtraBars.BarButtonItem MenuHelpContentButton;
        private static DevExpress.XtraBars.BarButtonItem MenuHelpAboutButton;
        private static DevExpress.XtraBars.BarButtonItem MenuHelpReleaseButton;
        private static DevExpress.XtraBars.BarButtonItem MenuHelpSupportErrorLogButton;
        private static DevExpress.XtraBars.BarButtonItem MenuHelpSupportTestLogButton; // 임시

        // Bar 기존메뉴 관리
        private static DevExpress.XtraBars.BarManager BarMenuManager;

        internal static void initializeTopMenu(DevExpress.XtraBars.BarManager barManager)
        {
            // 변수 초기화
            BarMenuManager = barManager;

            // Bar Manager Design 설정
            BarHelper.initBarManager(BarMenuManager);

            MenuFileOpenButton = barManager.Items["barButtonItem15"] as DevExpress.XtraBars.BarButtonItem;
            MenuFileExitButton = barManager.Items["barButtonItem16"] as DevExpress.XtraBars.BarButtonItem;
            MenuRunAIButton = barManager.Items["barButtonItem17"] as DevExpress.XtraBars.BarButtonItem;
            MenuReportPreviewButton = barManager.Items["barButtonItem18"] as DevExpress.XtraBars.BarButtonItem;
            MenuReportPrintButton = barManager.Items["barButtonItem19"] as DevExpress.XtraBars.BarButtonItem;
            MenuPreferenceButton = barManager.Items["barButtonItem20"] as DevExpress.XtraBars.BarButtonItem;
            MenuHelpContentButton = barManager.Items["barButtonItem21"] as DevExpress.XtraBars.BarButtonItem;
            MenuHelpAboutButton = barManager.Items["barButtonItem22"] as DevExpress.XtraBars.BarButtonItem;
            MenuHelpReleaseButton = barManager.Items["barButtonItem23"] as DevExpress.XtraBars.BarButtonItem;
            MenuHelpSupportErrorLogButton = barManager.Items["barButtonItem24"] as DevExpress.XtraBars.BarButtonItem;
            MenuHelpSupportTestLogButton = barManager.Items["barButtonItem25"] as DevExpress.XtraBars.BarButtonItem;

            // 모든 buttonItem 이벤트 설정
            MenuFileOpenButton.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(Btn_BarButtonItem_ItemClick);
            MenuFileExitButton.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(Btn_BarButtonItem_ItemClick);
            MenuRunAIButton.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(Btn_BarButtonItem_ItemClick);
            MenuReportPreviewButton.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(Btn_BarButtonItem_ItemClick);
            MenuReportPrintButton.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(Btn_BarButtonItem_ItemClick);
            MenuPreferenceButton.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(Btn_BarButtonItem_ItemClick);
            MenuHelpContentButton.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(Btn_BarButtonItem_ItemClick);
            MenuHelpAboutButton.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(Btn_BarButtonItem_ItemClick);
            MenuHelpReleaseButton.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(Btn_BarButtonItem_ItemClick);
            MenuHelpSupportErrorLogButton.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(Btn_BarButtonItem_ItemClick);
            MenuHelpSupportTestLogButton.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(Btn_BarButtonItem_ItemClick);
        }
                

        internal static void enableButtonMenu(ProgramStep step)
        {
            enableAllMenu(false);
            if (step == ProgramStep.Initialize) { }
            else if (step == ProgramStep.themeList)
            {

            }
            else if (step == ProgramStep.ProjectList)
            {
                
            }
            else if (step == ProgramStep.VisualPrint)
            {
                MenuFileOpenButton.Enabled = true; // File > Open
                MenuRunAIButton.Enabled = true; // Run > Analyze Single Spec. > Analyze By AI
            }
            else if (step == ProgramStep.AnalysisData)
            {
                MenuRunAIButton.Enabled = true; // Run > Analyze Single Spec. > Analyze By AI
                MenuReportPreviewButton.Enabled = true; // Report > Report
                MenuReportPrintButton.Enabled = true; // Report > Print
            }
        }
        private static void enableAllMenu(bool isEnable = true)
        {
            // 모든 buttonItem 초기화
            MenuFileOpenButton.Enabled = isEnable;
            //MenuFileExitButton.Enabled = isEnable;
            MenuRunAIButton.Enabled = isEnable;
            MenuReportPreviewButton.Enabled = isEnable;
            MenuReportPrintButton.Enabled = isEnable;
            //MenuPreferenceButton.Enabled = isEnable;
            //MenuHelpContentButton.Enabled = isEnable;
            //MenuHelpAboutButton.Enabled = isEnable;

            // 예외: 항상 보여주기
            MenuFileExitButton.Enabled = true; // File > Exit
            MenuPreferenceButton.Enabled = true; // Preference > Preference
            MenuHelpContentButton.Enabled = true; // Help > Help contents
            MenuHelpAboutButton.Enabled = true; // Help > About K-SPOT
            MenuHelpReleaseButton.Enabled = true; // Help > Release Note
            enableMenuFileWatcher(MenuHelpSupportErrorLogButton, GlobalVariable.LOG_ERROR_PATH);
            enableMenuFileWatcher(MenuHelpSupportTestLogButton, GlobalVariable.LOG_TEST_PATH);
        }

        private static void enableMenuFileWatcher(DevExpress.XtraBars.BarButtonItem item, string filePath)
        {
            // 파일이 존재하면 메뉴 활성화
            string folderPath = Path.GetDirectoryName(filePath);
            FileSystemWatcher watcher = new FileSystemWatcher(folderPath);
            item.Enabled = File.Exists(filePath);
            watcher.EnableRaisingEvents = true;
            watcher.Changed += (s, e) => { item.Enabled = File.Exists(filePath); };
        }

        public static event EventHandler MenuFileOpenEvent; // BarItemEvent11
        //public static event EventHandler MenuFileExitEvent; // BarItemEvent13
        public static event EventHandler MenuRunAIEvent; // BarItemEvent211
        public static event EventHandler MenuReportPreviewEvent; // BarItemEvent51
        public static event EventHandler MenuReportPrintEvent; // BarItemEvent52
        public static event EventHandler MenuPreferenceEvent; // BarItemEvent41
        //public static event EventHandler MenuHelpContentEvent; // BarItemEvent61
        //public static event EventHandler MenuHelpAboutEvent; // BarItemEvent63

        private static void Btn_BarButtonItem_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (e.Item.Name == MenuFileOpenButton.Name) { MenuFileOpenEvent(sender, e); } // File > Open
            if (e.Item.Name == MenuFileExitButton.Name) { if (XtraMessageBox.Show("Do you want to exit the program?", "notice", MessageBoxButtons.YesNo) == DialogResult.Yes) { Application.Exit(); } } // File > Exit 
            if (e.Item.Name == MenuRunAIButton.Name) { MenuRunAIEvent(sender, e); } // Run > Analyze Single Spec. > Analyze By AI
            if (e.Item.Name == MenuPreferenceButton.Name) { MenuPreferenceEvent(sender, e); } // Preference > Preference
            if (e.Item.Name == MenuReportPreviewButton.Name) { MenuReportPreviewEvent(sender, e); } // Report > Report
            if (e.Item.Name == MenuReportPrintButton.Name) { MenuReportPrintEvent(sender, e); } // Report > Print
            if (e.Item.Name == MenuHelpContentButton.Name) { new Views.Concrete.QuickGuideForm().ShowDialog(); } // Help > Help Contents
            if (e.Item.Name == MenuHelpAboutButton.Name) { new Views.Concrete.AboutForm().ShowDialog(); } // Help > About K-SPOT
            if (e.Item.Name == MenuHelpReleaseButton.Name) { new Views.Concrete.ReleaseNoteForm().ShowDialog(); } // Help > Release Note
            if (e.Item.Name == MenuHelpSupportErrorLogButton.Name) { System.Diagnostics.Process.Start("Notepad.exe", GlobalVariable.LOG_ERROR_PATH); } // Help > Support > Error Logs
            if (e.Item.Name == MenuHelpSupportTestLogButton.Name) { System.Diagnostics.Process.Start("Notepad.exe", GlobalVariable.LOG_TEST_PATH); } // Help > Support > Test Logs
        }

        internal static void clearEvent(ProgramStep step)
        {
            if (step == ProgramStep.Initialize)
            {
                MenuFileOpenEvent = null;
                MenuRunAIEvent = null;
                MenuPreferenceEvent = null;
            }
            if (step == ProgramStep.VisualPrint)
            {
                MenuPreferenceEvent = null;
            }
            if (step == ProgramStep.AnalysisData)
            {
                MenuReportPreviewEvent = null;
                MenuReportPrintEvent = null;
                //MenuPreferenceEvent = null;
            }
        }

        internal static void visibleTopMenu(bool isVisible = true)
        {
            BarMenuManager.MainMenu.Visible = isVisible;
        }

    }

    class RibbonManager
    {
        private static DevExpress.XtraBars.BarButtonItem RibbonHomeButton;
        private static DevExpress.XtraBars.BarButtonItem RibbonGoBackButton;
        private static DevExpress.XtraBars.BarButtonItem RibbonGoForwardButton;
        private static DevExpress.XtraBars.BarButtonItem RibbonOpenFileButton;
        private static DevExpress.XtraBars.BarButtonItem RibbonRunAIButton;
        private static DevExpress.XtraBars.BarButtonItem RibbonRunLSButton;
        private static DevExpress.XtraBars.BarButtonItem RibbonReportButton;
        private static DevExpress.XtraBars.BarButtonItem RibbonPrintButton;
        private static DevExpress.XtraBars.BarButtonItem RibbonPreferenceButton;

        private static DevExpress.XtraBars.BarSubItem RibbonRunAISButton;
        private static DevExpress.XtraBars.BarButtonItem RibbonBatchAIButton;
        private static DevExpress.XtraBars.BarButtonItem RibbonBatchLSButton;

        internal static void initializeRibbon(DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl)
        {
            RibbonHomeButton = ribbonControl.Items["barButtonItem1"] as DevExpress.XtraBars.BarButtonItem;
            RibbonGoBackButton = ribbonControl.Items["barButtonItem11"] as DevExpress.XtraBars.BarButtonItem;
            RibbonGoForwardButton = ribbonControl.Items["barButtonItem14"] as DevExpress.XtraBars.BarButtonItem;
            RibbonOpenFileButton = ribbonControl.Items["barButtonItem2"] as DevExpress.XtraBars.BarButtonItem;
            RibbonRunAIButton = ribbonControl.Items["barButtonItem4"] as DevExpress.XtraBars.BarButtonItem;
            RibbonRunLSButton = ribbonControl.Items["barButtonItem5"] as DevExpress.XtraBars.BarButtonItem;
            RibbonReportButton = ribbonControl.Items["barButtonItem6"] as DevExpress.XtraBars.BarButtonItem;
            RibbonPrintButton = ribbonControl.Items["barButtonItem7"] as DevExpress.XtraBars.BarButtonItem;
            RibbonPreferenceButton = ribbonControl.Items["barButtonItem3"] as DevExpress.XtraBars.BarButtonItem;

            RibbonRunAISButton = ribbonControl.Items["barSubItem1"] as DevExpress.XtraBars.BarSubItem;
            RibbonBatchAIButton = ribbonControl.Items["barButtonItem10"] as DevExpress.XtraBars.BarButtonItem;
            RibbonBatchLSButton = ribbonControl.Items["barButtonItem13"] as DevExpress.XtraBars.BarButtonItem;

            // 폰트 적용
            RibbonHomeButton.ItemAppearance.SetFont(Helpers.FontManager.customRibbonFont());
            RibbonGoBackButton.ItemAppearance.SetFont(Helpers.FontManager.customRibbonFont());
            RibbonGoForwardButton.ItemAppearance.SetFont(Helpers.FontManager.customRibbonFont());
            RibbonOpenFileButton.ItemAppearance.SetFont(Helpers.FontManager.customRibbonFont());
            RibbonRunAIButton.ItemAppearance.SetFont(Helpers.FontManager.customRibbonFont());
            RibbonRunLSButton.ItemAppearance.SetFont(Helpers.FontManager.customRibbonFont());
            RibbonReportButton.ItemAppearance.SetFont(Helpers.FontManager.customRibbonFont());
            RibbonPrintButton.ItemAppearance.SetFont(Helpers.FontManager.customRibbonFont());
            RibbonPreferenceButton.ItemAppearance.SetFont(Helpers.FontManager.customRibbonFont());
            RibbonRunAISButton.ItemAppearance.SetFont(Helpers.FontManager.customRibbonFont());
            RibbonBatchAIButton.ItemAppearance.SetFont(Helpers.FontManager.customRibbonFont());
            RibbonBatchLSButton.ItemAppearance.SetFont(Helpers.FontManager.customRibbonFont());
        }

        internal static void enableGoForwardMenu(bool isEnable)
        {
            RibbonGoForwardButton.Visibility = isEnable == true ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never;
        }
        internal static void enableButtonMenu(ProgramStep step)
        {
            enableAllMenu(false);
            RibbonHomeButton.Enabled = true; // Home 버튼 예외

            if (step == ProgramStep.Initialize) { }
            else if (step == ProgramStep.themeList)
            {
                RibbonPreferenceButton.Enabled = true; // Library > Standard spec.
            }
            else if (step == ProgramStep.ProjectList)
            {
                RibbonPreferenceButton.Enabled = true; // Library > Standard spec.
                //RibbonBatchAIButton.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                //RibbonBatchLSButton.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;

                // 표시 여부
                bool isFullVersion = Helpers.License.LicenseAuthManager.isFullVersion();
                RibbonBatchAIButton.Visibility = (isFullVersion == true ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never);
                RibbonBatchLSButton.Visibility = (isFullVersion == true ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never);

                // 활성화 여부
                //if (isFullVersion == false)
                //{
                //    RibbonBatchAIButton.Enabled = isFullVersion;
                //    RibbonBatchLSButton.Enabled = isFullVersion;
                //    RibbonBatchAIButton.Hint = Helpers.License.LicenseAuthManager.STR_FULL_VERSION;
                //    RibbonBatchLSButton.Hint = Helpers.License.LicenseAuthManager.STR_FULL_VERSION;
                //}
            }
            else if (step == ProgramStep.VisualPrint)
            {
                RibbonGoBackButton.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                RibbonOpenFileButton.Enabled = true; // File > Open
                RibbonPreferenceButton.Enabled = true; // Prefernce > Prefernce
                RibbonRunAIButton.Enabled = true; // Run > Analyze Single Spec. > Analyze By AI
                RibbonRunLSButton.Enabled = true; // Run > Analyze Single Spec. > Analyze By Corelation
                RibbonRunAISButton.Enabled = true; // analyze 검증용
            }
            else if (step == ProgramStep.AnalysisData)
            {
                RibbonGoBackButton.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                RibbonPreferenceButton.Enabled = true; // Prefernce > Prefernce
                RibbonRunAIButton.Enabled = true; // Run > Analyze Single Spec. > Analyze By AI
                RibbonRunLSButton.Enabled = true; // Run > Analyze Single Spec. > Analyze By Corelation
                RibbonReportButton.Enabled = true;
                RibbonPrintButton.Enabled = true;
                RibbonRunAISButton.Enabled = true; // analyze 검증용
            }
        }
        private static void enableAllMenu(bool isEnable = true)
        {
            // 모든 buttonItem 초기화
            RibbonHomeButton.Enabled = isEnable;
            RibbonGoBackButton.Visibility = isEnable ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never;
            RibbonGoForwardButton.Visibility = isEnable ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never;
            RibbonOpenFileButton.Enabled = isEnable;
            RibbonRunAIButton.Enabled = isEnable;
            RibbonRunLSButton.Enabled = isEnable;
            RibbonReportButton.Enabled = isEnable;
            RibbonPrintButton.Enabled = isEnable;
            RibbonPreferenceButton.Enabled = isEnable;
            RibbonRunAISButton.Enabled = isEnable;

            RibbonBatchAIButton.Visibility = isEnable ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never;
            RibbonBatchLSButton.Visibility = isEnable ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never;
        }

        public static event EventHandler RibbonHomeEvent;
        public static event EventHandler RibbonGoBackEvent;
        public static event EventHandler RibbonGoForwardEvent;
        public static event EventHandler MoveProjectDataListEvent;
        public static event EventHandler ProjectListRefreshEvent;
        public static event EventHandler RibbonOpenFileEvent;
        public static event EventHandler RibbonRunAIEvent;
        public static event EventHandler RibbonRunLSEvent;
        public static event EventHandler RibbonReportEvent;
        public static event EventHandler RibbonPrintEvent;
        public static event EventHandler RibbonPreferenceEvent;

        public static event EventHandler RibbonRunAI20Event;
        //public static event EventHandler RibbonRunAIOODEvent;
        public static event EventHandler RibbonBatchAIButtonEvent;
        public static event EventHandler RibbonBatchLSButtonEvent;

        internal static void clearEvent(ProgramStep step)
        {
            if (step == ProgramStep.Initialize)
            {
                RibbonHomeEvent = null;
                RibbonGoBackEvent = null;
                RibbonGoForwardEvent = null;
                MoveProjectDataListEvent = null;
                ProjectListRefreshEvent = null;
                RibbonOpenFileEvent = null;
                RibbonRunAIEvent = null;
                RibbonRunLSEvent = null;
                RibbonPreferenceEvent = null;
                RibbonRunAI20Event = null;
                //RibbonRunAIOODEvent = null;
            }
            if (step == ProgramStep.VisualPrint)
            {
                RibbonPreferenceEvent = null;
            }
            if (step == ProgramStep.AnalysisData)
            {
                RibbonReportEvent = null;
                RibbonPrintEvent = null;
                //RibbonPreferenceEvent = null;
            }
        }

        public static void RibbonHomeButtonClick(object sender, EventArgs e)
        {
            RibbonHomeEvent(sender, e);
        }

        public static void MoveProjectDataListView(object sender, EventArgs e)
        {
            MoveProjectDataListEvent(sender, e);
        }
        public static void RibbonGoBackButtonClick(object sender, EventArgs e)
        {
            RibbonGoBackEvent(sender, e);
        }
        public static void RibbonGoForwardButtonClick(object sender, EventArgs e)
        {
            RibbonGoForwardEvent(sender, e);
        }

        public static void ProjectListRefresh(object sender, EventArgs e)
        {
            if(ProjectListRefreshEvent != null)
                ProjectListRefreshEvent(sender, e);
        }
        public static void RibbonOpenFileButtonClick(object sender, EventArgs e)
        {
            RibbonOpenFileEvent(sender, e);
        }
        public static void RibbonRunAIButtonClick(object sender, EventArgs e)
        {
            RibbonRunAIEvent(sender, e);
        }
        public static void RibbonRunLSButtonClick(object sender, EventArgs e)
        {
            RibbonRunLSEvent(sender, e);
        }
        public static void RibbonReportButtonClick(object sender, EventArgs e)
        {
            RibbonReportEvent(sender, e);
        }
        public static void RibbonPrintButtonClick(object sender, EventArgs e)
        {
            RibbonPrintEvent(sender, e);
        }
        public static void RibbonPreferenceButtonClick(object sender, EventArgs e)
        {
            RibbonPreferenceEvent(sender, e);
        }

        public static void RibbonRunAI20ButtonClick(object sender, EventArgs e)
        {
            RibbonRunAI20Event(sender, e);
        }
        public static void RibbonRunAIOODButtonClick(object sender, EventArgs e)
        {
            //RibbonRunAIOODEvent(sender, e);
        }
        public static void RibbonBatchAIButtonClick(object sender, EventArgs e)
        {
            RibbonBatchAIButtonEvent(sender, e);
        }
        public static void RibbonBatchLSButtonClick(object sender, EventArgs e)
        {
            RibbonBatchLSButtonEvent(sender, e);
        }
    }

    class BarStatusManager
    {
        private static DevExpress.XtraBars.Bar BarStatus;
        private static DevExpress.XtraBars.BarHeaderItem BarStatusItem;
        private static CancellationTokenSource cts; // 작업을 취소하기 위한 토큰 소스

        internal static void initStatusLabel(DevExpress.XtraBars.Bar bar)
        {
            // 변수 설정
            BarStatus = bar;

            // BarTitle 초기화
            BarStatusItem = new DevExpress.XtraBars.BarHeaderItem();
            BarStatusItem.Border = DevExpress.XtraEditors.Controls.BorderStyles.Default;
            new BarHelper().addStatusItem(bar, BarStatusItem);
        }

        internal static void visibleStatusLabel(bool isVisible = true)
        {
            BarStatus.Visible = isVisible;
        }

        // 하단 알림창의 텍스트를 초기화하는 메서드
        internal static void clearStatusLabel()
        {
            BarStatusItem.Caption = null; // 알림창의 캡션을 초기화하여 비움
        }

        /// <summary>
        /// 하단 알림창에 메시지를 표시하는 메서드
        /// </summary>
        /// <param name="str">표시할 메시지</param>
        internal static void showStatusLabel(string str)
        {
            BarStatusItem.Caption = str; // 알림창의 캡션을 주어진 문자열로 설정
        }

        /// <summary>
        /// 하단 알림창에 메시지를 표시하는 메서드
        /// </summary>
        /// <param name="str">표시할 메시지</param>
        internal static void showStatusLabel(string str, int ms)
        {
            // 이미 진행 중인 작업이 있다면 취소
            cts?.Cancel();
            cts = new CancellationTokenSource();

            BarStatusItem.Caption = str; // 알림창의 캡션을 주어진 문자열로 설정

            // 알림을 지정된 시간 동안 표시하는 비동기 작업 시작
            _ = alertStatusLabelAsync(str, ms, cts.Token); // 기본 5초 표시
        }

        /// <summary>
        /// 하단 알림창에 일정 시간 동안 메시지를 표시하는 비동기 메서드
        /// </summary>
        /// <param name="str">표시할 메시지</param>
        /// <param name="ms">메시지를 표시할 시간(밀리초 단위)</param>
        /// <param name="token">작업 취소를 위한 토큰</param>
        private static async Task alertStatusLabelAsync(string str, int ms, CancellationToken token)
        {
            try
            {
                await Task.Delay(ms, token); // 지정된 시간(ms) 동안 대기
                if (!token.IsCancellationRequested && BarStatusItem.Caption.Equals(str))
                {
                    clearStatusLabel(); // 캡션이 여전히 동일한 경우에만 초기화
                }
            }
            catch (TaskCanceledException)
            {
                // 취소된 작업은 예외로 처리하지만 특별한 조치는 필요하지 않음
            }
        }
    }

    class BarHelper
    {
        public static void initBarManager(DevExpress.XtraBars.BarManager barManager)
        {
            // Bar Manager 관련
            barManager.AllowCustomization = false;
            barManager.AllowQuickCustomization = false;
            barManager.AllowMoveBarOnToolbar = false;
            barManager.AllowShowToolbarsPopup = false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <param name="id"></param>
        /// <param name="catpion"></param>
        public DevExpress.XtraBars.BarSubItem initBarMainItem(DevExpress.XtraBars.BarSubItem item, int id, string catpion)
        {
            item = new DevExpress.XtraBars.BarSubItem();
            item.Id = id;
            item.Name = "BarMainItem" + id.ToString();
            item.Caption = catpion;
            return item;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <param name="id"></param>
        /// <param name="catpion"></param>
        public DevExpress.XtraBars.BarButtonItem initBarSubItem(DevExpress.XtraBars.BarButtonItem item, int id, string catpion)
        {
            item = new DevExpress.XtraBars.BarButtonItem();
            item.Id = id;
            item.Name = "BarSubItem" + id.ToString();
            item.Caption = catpion;
            return item;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <param name="id"></param>
        /// <param name="catpion"></param>
        public DevExpress.XtraBars.BarSubItem initBarSubItem(DevExpress.XtraBars.BarSubItem item, int id, string catpion)
        {
            item = new DevExpress.XtraBars.BarSubItem();
            item.Id = id;
            item.Name = "BarSubItem" + id.ToString();
            item.Caption = catpion;
            return item;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <param name="id"></param>
        /// <param name="catpion"></param>
        /// <returns></returns>
        public DevExpress.XtraBars.BarCheckItem initBarCheckItem(DevExpress.XtraBars.BarCheckItem item, int id, string catpion)
        {
            item = new DevExpress.XtraBars.BarCheckItem();
            item.Id = id;
            item.Name = "BarCheckItem" + id.ToString();
            item.Caption = catpion;
            return item;
        }

        /// <summary>
        /// BarMenu Depth1
        /// </summary>
        /// <param name="items"></param>
        public void addBarManager(DevExpress.XtraBars.BarManager barManager, DevExpress.XtraBars.BarItem[] items)
        {
            barManager.Items.AddRange(items);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <param name="items"></param>
        public void addBarMainItem(DevExpress.XtraBars.Bar bar, DevExpress.XtraBars.BarSubItem item, DevExpress.XtraBars.BarItem[] items = null)
        {
            bar.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
                new DevExpress.XtraBars.LinkPersistInfo(item)
            });

            if (items != null)
            {
                foreach (var i in items)
                {
                    item.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] { new DevExpress.XtraBars.LinkPersistInfo(i) });
                }
            }
        }

        public void addBarSubItem(DevExpress.XtraBars.BarSubItem item, DevExpress.XtraBars.BarSubItem item2, DevExpress.XtraBars.BarItem[] items = null)
        {
            item.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
                new DevExpress.XtraBars.LinkPersistInfo(item2)
            });

            if (items != null)
            {
                foreach (var i in items)
                {
                    item2.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] { new DevExpress.XtraBars.LinkPersistInfo(i) });
                }
            }
        }

        public void addStatusItem(DevExpress.XtraBars.Bar bar, DevExpress.XtraBars.BarStaticItem item)
        {
            bar.ClearLinks();
            bar.AddItem(item);
        }

        public void addStatusItem(DevExpress.XtraBars.Bar bar, DevExpress.XtraBars.BarHeaderItem item)
        {
            bar.ClearLinks();
            bar.AddItem(item);
        }

        internal static async void showStatusLabel(DevExpress.XtraBars.BarStaticItem barItem, string str, int ms = 5000)
        {
            barItem.Caption = str;
            await Task.Delay(ms);
            if (barItem.Caption.Equals(str)) { barItem.Caption = string.Empty; }
        }
    }
}
