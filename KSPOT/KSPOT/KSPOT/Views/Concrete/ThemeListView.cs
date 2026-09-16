using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Text;

using KSPOT.Views.Abstract;
using KSPOT.Presenters;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Card;
using DevExpress.XtraGrid.Views.Tile;
using DevExpress.XtraBars;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Tile.ViewInfo;
using DevExpress.XtraBars.Docking;
using DevExpress.Utils.Drawing;
using KSPOT.Helpers;

namespace KSPOT.Views.Concrete
{
    public partial class ThemeListView : DevExpress.XtraEditors.XtraUserControl, IThemeListView
    {
        internal ThemeListPresenter themeListPresenter;

        public System.Windows.Forms.UserControl themeListView
        {
            get { return this; }
        }

        public DockPanel themeChartPanel
        {
            get { return dockPanel2; }
            set { dockPanel2 = value; }
        }

        public GridControl themeListGridControl
        {
            get { return gridControl1; }
            set { gridControl1 = value; }
        }
        public TileView themeListCardView
        {
            get { return tileView1; }
            set { tileView1 = value; }
        }
        public PanelControl dashboardView
        {
            get { return panelControl1; }
            set { panelControl1 = value; }
        }
        //public ComboBoxEdit cbPeriod
        //{
        //    get { return comboPeriod; }
        //    set { comboPeriod = value; }
        //}

        public ComboBoxEdit searchDatePeriod
        {
            get { return comboBoxEdit1; }
            set { comboBoxEdit1 = value; }
        }

        public DateEdit startSearchDate
        {
            get { return dateEdit1; }
            set { dateEdit1 = value; }
        }
        public DateEdit endSearchDate
        {
            get { return dateEdit2; }
            set { dateEdit2 = value; }
        }
        public SimpleButton searchButton
        {
            get { return simpleButton1; }
            set { simpleButton1 = value; }
        }

        public ThemeListView()
        {
            InitializeComponent();

            themeListPresenter = new ThemeListPresenter(this);

            // Dock Panel 초기화
            new Helpers.UI.DockPanelManager().initDockManager(dockManager1);

            // Bar Manager Design 설정
            Helpers.UI.BarHelper.initBarManager(barManager1);

            // 폰트 적용
            btnAdd.ItemAppearance.SetFont(Helpers.FontManager.customBarFont());
            btnUpdate.ItemAppearance.SetFont(Helpers.FontManager.customBarFont());
            btnDelete.ItemAppearance.SetFont(Helpers.FontManager.customBarFont());
            dateEdit1.Font = Helpers.FontManager.customFont(9.75f, Helpers.ExtFontStyle.Default);
            dateEdit2.Font = Helpers.FontManager.customFont(9.75f, Helpers.ExtFontStyle.Default);
            simpleButton1.Font = Helpers.FontManager.customFont(9.75f, Helpers.ExtFontStyle.Default);
        }
        internal void ThemeListViewLoad()
        {
            themeListPresenter.initializeSearchControl();
            themeListPresenter.initializeLoadView();
        }
        internal void ProjectListRefresh()
        {
            //themeListPresenter.initializeThemeListGridControl();
            themeListPresenter.initializeLoadView();
        }

        public event EventHandler LoadView;
        public event ItemClickEventHandler ProjectAddEvent;
        public event ItemClickEventHandler ProjectUpdateEvent;
        public event ItemClickEventHandler ProjectDeleteEvent;
        public event EditFormHiddenEventHandler ProjectInfoUpdateEvent;
        public event TileViewItemClickEventHandler ProjectClickEvent;
        public event TileViewItemClickEventHandler ProjectDoubleClickEvent;
        public event EventHandler PeriodSelectEvent;
        public event EventHandler SearchButtonEvent;
        public event EventHandler StartCalendarBeforePopupEvent;
        public event EventHandler EndCalendarBeforePopupEvent;
        public event EventHandler StartCalendarValueChangedEvent;
        public event EventHandler EndCalendarValueChangedEvent;

        private void ThemeListView_Load(object sender, EventArgs e)
        {
            if (LoadView != null)
                LoadView(sender, e);
        }

        private void btnAdd_ItemClick(object sender, ItemClickEventArgs e)
        {
            LogSingleton.Instance.Log(LogLevel.Info, LogNumber.ProjectView.ToInteger(), $"Clicked new project");
            if (ProjectAddEvent != null)
                ProjectAddEvent(sender, e);
        }

        private void btnUpdate_ItemClick(object sender, ItemClickEventArgs e)
        {
            LogSingleton.Instance.Log(LogLevel.Info, LogNumber.ProjectView.ToInteger(), $"Clicked modify project");
            if (ProjectUpdateEvent != null)
                ProjectUpdateEvent(sender, e);
        }
        private void btnDelete_ItemClick(object sender, ItemClickEventArgs e)
        {
            LogSingleton.Instance.Log(LogLevel.Info, LogNumber.ProjectView.ToInteger(), $"Clicked delete project");
            if (ProjectDeleteEvent != null)
                ProjectDeleteEvent(sender, e);
        }
        private void tileView1_EditFormHidden(object sender, EditFormHiddenEventArgs e)
        {
            //Update;
            if (ProjectInfoUpdateEvent != null)
                ProjectInfoUpdateEvent(sender, e);
        }

        private void tileView1_ItemClick(object sender, TileViewItemClickEventArgs e)
        {
            //Dashboard Load
            LogSingleton.Instance.Log(LogLevel.Info, LogNumber.ProjectView.ToInteger(), $"Clicked project");
            if (ProjectClickEvent != null)
                ProjectClickEvent(sender, e);
        }
        private void tileView1_ItemDoubleClick(object sender, TileViewItemClickEventArgs e)
        {
            LogSingleton.Instance.Log(LogLevel.Info, LogNumber.ProjectView.ToInteger(), $"Double clicked project");
            if (ProjectDoubleClickEvent != null)
                ProjectDoubleClickEvent(sender, e);
        }

        private void toolTipController1_GetActiveObjectInfo(object sender, DevExpress.Utils.ToolTipControllerGetActiveObjectInfoEventArgs e)
        {
            if (e.SelectedControl == gridControl1)
            {
                TileViewHitInfo hi = tileView1.CalcHitInfo(e.ControlMousePosition);
                if (hi.HitTest == DevExpress.XtraEditors.TileControlHitTest.Item)
                {
                    foreach (TileViewElementInfo elemInfo in hi.ItemInfo.Elements)
                    {
                        if (elemInfo.TextBounds.Contains(e.ControlMousePosition))
                        {
                            if(elemInfo.Element.ColumnIndex == 0 && elemInfo.Element.RowIndex == 1)
                                e.Info = new DevExpress.Utils.ToolTipControlInfo(elemInfo, "Project name");
                            else if (elemInfo.Element.ColumnIndex == 0 && elemInfo.Element.RowIndex == 2)
                                e.Info = new DevExpress.Utils.ToolTipControlInfo(elemInfo, "Registration date");
                                //e.Info = new DevExpress.Utils.ToolTipControlInfo(elemInfo, "run/logged samples");
                            else if (elemInfo.Element.ColumnIndex == 1 && elemInfo.Element.RowIndex == 2)
                                e.Info = new DevExpress.Utils.ToolTipControlInfo(elemInfo, "Objective");
                            break;
                        }
                    }
                }
            }
        }
        private void tileView1_ItemCustomize(object sender, TileViewItemCustomizeEventArgs e)
        {
            var row = e.RowHandle;

            //if (row == 0)
            //{
            //    //e.Item["tileViewColumn5"].Appearance.Normal.BackColor = Color.OrangeRed;
            //    var x = e.Item.GetElementByName("Label");
            //    x.Appearance.Normal.BackColor = Color.OrangeRed;
            //}
            //else
            //{
            //    if (row == prevFocused)
            //    {
            //        var x = e.Item.GetElementByName("Label");
            //        x.Appearance.Normal.BackColor = Color.MediumBlue;
            //    }

            //    if (row == curFocused)
            //    {
            //        var x = e.Item.GetElementByName("Label");
            //        x.Appearance.Normal.BackColor = Color.DarkGreen;
            //    }
            //}
            if (row == prevFocused)
            {
                var x = e.Item.GetElementByName("Label");
                x.Appearance.Normal.BackColor = Color.MediumBlue;
            }

            if (row == curFocused)
            {
                var x = e.Item.GetElementByName("Label");
                x.Appearance.Normal.BackColor = Color.DarkGreen;
            }
        }

        int prevFocused = -1;
        int curFocused = -1;

        private void tileView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            var tile = sender as TileView;
            prevFocused = e.PrevFocusedRowHandle;
            curFocused = e.FocusedRowHandle;

            if(e.PrevFocusedRowHandle >= 0)
                tile.RefreshRow(e.PrevFocusedRowHandle);
            if (e.FocusedRowHandle >= 0)
                tile.RefreshRow(e.FocusedRowHandle);
        }

        private void comboPeriod_SelectedIndexChanged(object sender, EventArgs e)
        {
            //LogSingleton.Instance.Log(LogLevel.Info, LogNumber.ProjectView.ToInteger(), $"Selected Period Date");
            if (PeriodSelectEvent != null)
                PeriodSelectEvent(sender, e);
        }

        private void searchButton_Click(object sender, EventArgs e)
        {
            LogSingleton.Instance.Log(LogLevel.Info, LogNumber.ProjectView.ToInteger(), $"Clicked search");
            if (SearchButtonEvent != null)
                SearchButtonEvent(sender, e);
        }

        private void dateEdit1_BeforePopup(object sender, EventArgs e)
        {
            //if (dateEdit2.EditValue == null)
            //    dateEdit2.DateTime = DateTime.Now;
            //LogSingleton.Instance.Log(LogLevel.Info, LogNumber.ProjectView.ToInteger(), $"Before Popup Start Calendar");
            if (StartCalendarBeforePopupEvent != null)
                StartCalendarBeforePopupEvent(sender, e);
        }

        private void dateEdit2_BeforePopup(object sender, EventArgs e)
        {
            //if (dateEdit1.EditValue == null)
            //    dateEdit1.DateTime = dateEdit2.DateTime.AddMonths(-1);
            //LogSingleton.Instance.Log(LogLevel.Info, LogNumber.ProjectView.ToInteger(), $"Before Popup End Calendar");
            if (EndCalendarBeforePopupEvent != null)
                EndCalendarBeforePopupEvent(sender, e);
        }

        private void dateEdit1_EditValueChanged(object sender, EventArgs e)
        {
            //dateEdit2.Properties.MinValue = dateEdit1.DateTime;
            //LogSingleton.Instance.Log(LogLevel.Info, LogNumber.ProjectView.ToInteger(), $"Changed Start Date");
            if (StartCalendarValueChangedEvent != null)
                StartCalendarValueChangedEvent(sender, e);
        }

        private void dateEdit2_EditValueChanged(object sender, EventArgs e)
        {
            //dateEdit1.Properties.MaxValue = dateEdit2.DateTime;
            //LogSingleton.Instance.Log(LogLevel.Info, LogNumber.ProjectView.ToInteger(), $"Changed End Date");
            if (EndCalendarValueChangedEvent != null)
                EndCalendarValueChangedEvent(sender, e);
        }
    }
}
