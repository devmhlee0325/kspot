using System;
using System.Windows.Forms;
using System.Data;

using DevExpress.XtraBars;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Tile;
using KSPOT.Views.Abstract;
using KSPOT.Views.Concrete;
using KSPOT.Models;
using DevExpress.XtraEditors;
using KSPOT.Helpers;
using System.Drawing;
using DevExpress.Data.Browsing;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;
using DevExpress.CodeParser;
using DevExpress.XtraBars.Docking2010.Views.Widget;
using System.Collections.Generic;
using System.Linq;

namespace KSPOT.Presenters
{
    class ThemeListPresenter
    {
        private readonly IThemeListView _view;
        internal ThemeListModel _model;

        public ThemeListPresenter(IThemeListView view)
        {
            _view = view;

            try
            {
                DevExpressHelper.Loading.Open();
                Setup();
                WireViewEvents();
            }
            catch (Exception ex) { LogSingleton.Instance.Log(LogLevel.Warning, LogNumber.ProjectPresenter.ToInteger(), ex); }
            finally { DevExpressHelper.Loading.Close(); }
            
        }

        #region Settings
        private void Setup()
        {
            InstanceSetting();
        }
        private void InstanceSetting()
        {
            _model = new ThemeListModel();
        }
        
        #endregion
        #region Events
        private void WireViewEvents()
        {
            // ProjectList Event
            _view.LoadView += _view_LoadView;
            _view.ProjectAddEvent += _view_ProjectAddEvent;
            _view.ProjectUpdateEvent += _view_ProjectUpdateEvent;
            _view.ProjectDeleteEvent += _view_ProjectDeleteEvent;
            _view.ProjectInfoUpdateEvent += _view_ProjectInfoUpdateEvent;
            _view.ProjectClickEvent += _view_ProjectClickEvent;
            _view.ProjectDoubleClickEvent += _view_ProjectDoubleClickEvent;
            _view.PeriodSelectEvent += _view_PeriodSelectEvent;
            _view.SearchButtonEvent += _view_SearchButtonEvent;
            _view.StartCalendarBeforePopupEvent += _view_StartCalendarBeforePopupEvent;
            _view.EndCalendarBeforePopupEvent += _view_EndCalendarBeforePopupEvent;
            _view.StartCalendarValueChangedEvent += _view_StartCalendarValueChangedEvent;
            _view.EndCalendarValueChangedEvent += _view_EndCalendarValueChangedEvent;
        }
        private void _view_LoadView(object sender, EventArgs e)
        {
            
        }

        private void _view_ProjectAddEvent(object sender, ItemClickEventArgs e)
        {
            string subQuery = $" AND ({GetSelectedPeriod()})";
            DataTable dt_list = _model.loadThemeList(subQuery);
            int dataCount = dt_list.Rows.Count;
            if (Helpers.License.LicenseAuthManager.isEnableAddProject(dataCount) == false)
                return;

            var view = new ThemeInfoView(null);
            DialogResult dr = view.ShowDialog();
            if (dr == DialogResult.OK)
                Helpers.UI.RibbonManager.ProjectListRefresh(sender, e);
        }
        private void _view_ProjectUpdateEvent(object sender, ItemClickEventArgs e)
        {
            // 예외처리
            var tile = _view.themeListCardView;
            //if (tile.FocusedRowHandle == 0)
            //{
            //    // 변경할 프로젝트를 선택하세요
            //    XtraMessageBox.Show("Please select the project to modify.", "notice");
            //    return;
            //}

            var dataInfo = tile.GetDataRow(tile.FocusedRowHandle);
            if (dataInfo == null)
                return;

            string prodSeq = dataInfo.ItemArray[0].ToString();
            var view = new ThemeInfoView(prodSeq);
            DialogResult dr = view.ShowDialog();
            if (dr == DialogResult.OK)
                Helpers.UI.RibbonManager.ProjectListRefresh(sender, e);
        }
        private void _view_ProjectDeleteEvent(object sender, ItemClickEventArgs e)
        {
            var tile = _view.themeListCardView;
            //if (tile.FocusedRowHandle == 0)
            //{
            //    // 삭제할 프로젝트를 선택하세요
            //    XtraMessageBox.Show("Please select the project to delete.", "notice");
            //    return;
            //}

            var dataInfo = tile.GetDataRow(tile.FocusedRowHandle);
            if (dataInfo != null)
            {
                int projSeq = int.Parse(dataInfo.ItemArray[0].ToString());
                if (projSeq > 0)
                {
                    var result = XtraMessageBox.Show($"Are you sure you want to delete \nthe selected '{dataInfo.ItemArray[1]}'?", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        _model.ThemeDelete(projSeq);
                        Helpers.UI.RibbonManager.ProjectListRefresh(sender, e);
                    }
                }
            }
        }
        private void _view_ProjectInfoUpdateEvent(object sender, EditFormHiddenEventArgs e)
        {
            var getRow = _view.themeListCardView.GetDataRow(_view.themeListCardView.FocusedRowHandle);
            int projSeq = int.Parse(getRow.ItemArray[0].ToString());
            _model.ThemeInfoUpdate(projSeq, e);

            Helpers.UI.RibbonManager.ProjectListRefresh(sender, e);
        }

        private void _view_ProjectClickEvent(object sender, TileViewItemClickEventArgs e)
        {
            var getRow = _view.themeListCardView.GetDataRow(_view.themeListCardView.FocusedRowHandle);
            //if (getRow == null)
            //    getRow = _view.themeListCardView.GetDataRow(0);
            //int projSeq = int.Parse(getRow.ItemArray[0].ToString());

            // project가 없는 경우 처리
            int projSeq = 0;
            if (getRow != null)
                projSeq = int.Parse(getRow.ItemArray[0].ToString());

            // chart dockpanel title 설정
            _view.themeChartPanel.Text = getRow == null ? "Dashboard" : $"Dashboard ({getRow.ItemArray[1]})";

            ThemeListChart view = new ThemeListChart(projSeq);
            _view.dashboardView.Controls.Clear();
            _view.dashboardView.Controls.Add(view);
            view.Dock = System.Windows.Forms.DockStyle.Fill;
            view.Visible = false;
            view.initializeDashboard();
            view.Visible = true;
        }
        private void _view_ProjectDoubleClickEvent(object sender, TileViewItemClickEventArgs e)
        {
            var view = sender as TileView;
            var dataInfo = view.GetDataRow(view.FocusedRowHandle);
            if (dataInfo != null)
            {
                int prodSeq = int.Parse(dataInfo.ItemArray[0].ToString());
                if (prodSeq > 0)
                    Helpers.UI.RibbonManager.MoveProjectDataListView(dataInfo, e);
            }
        }

        private void _view_PeriodSelectEvent(object sender, EventArgs e)
        {
            ComboBoxEdit box = (ComboBoxEdit)sender;
            if (box == null)
                return;

            if (box.SelectedIndex == 0)
            {
                _view.startSearchDate.DateTime = DateTime.Now.AddYears(-1);
                _view.endSearchDate.DateTime = DateTime.Now;
                //box.Text = SearchPeriod.oneYear.ToDescription();
                box.Text = "1Y";
            }
            if (box.SelectedIndex == 1)
            {
                _view.startSearchDate.DateTime = DateTime.Now.AddMonths(-6);
                _view.endSearchDate.DateTime = DateTime.Now;
                box.Text = SearchPeriod.halfYear.ToDescription();
                box.Text = "6M";
            }
            if (box.SelectedIndex == 2)
            {
                _view.startSearchDate.DateTime = DateTime.Now.AddMonths(-1);
                _view.endSearchDate.DateTime = DateTime.Now;
                box.Text = SearchPeriod.oneMonth.ToDescription();
                box.Text = "1M";
            }
            if (box.SelectedIndex == 3)
            {
                _view.startSearchDate.DateTime = DateTime.Now.AddDays(-7);
                _view.endSearchDate.DateTime = DateTime.Now;
                box.Text = SearchPeriod.oneWeek.ToDescription();
                box.Text = "1W";
            }
        }

        private void _view_SearchButtonEvent(object sender, EventArgs e)
        {
            Helpers.UI.RibbonManager.ProjectListRefresh(sender, e);
        }

        private void _view_StartCalendarBeforePopupEvent(object sender, EventArgs e)
        {
            if (_view.endSearchDate.EditValue == null)
                _view.endSearchDate.DateTime = DateTime.Now;
        }
        private void _view_EndCalendarBeforePopupEvent(object sender, EventArgs e)
        {
            if (_view.startSearchDate.EditValue == null)
                _view.startSearchDate.DateTime = _view.endSearchDate.DateTime.AddMonths(-1);
        }
        private void _view_StartCalendarValueChangedEvent(object sender, EventArgs e)
        {
            _view.endSearchDate.Properties.MinValue = _view.startSearchDate.DateTime;
        }
        private void _view_EndCalendarValueChangedEvent(object sender, EventArgs e)
        {
            _view.startSearchDate.Properties.MaxValue = _view.endSearchDate.DateTime;
        }
        #endregion

        internal void initializeLoadView()
        {
            // load
            initializeThemeListGridControl();
            _view_ProjectClickEvent(null, null);
        }

        internal void initializeSearchControl()
        {
            // 날짜 DateEdit
            _view.startSearchDate.DateTime = DateTime.Now.AddYears(-1);
            _view.endSearchDate.DateTime = DateTime.Now;

            // 날짜 ComboBox
            ComboBoxEdit dateComboBox = _view.searchDatePeriod;
            dateComboBox.Properties.Items.Clear();
            dateComboBox.Properties.Items.Add($"Recent {SearchPeriod.oneYear.ToDescription()}");
            dateComboBox.Properties.Items.Add($"Recent {SearchPeriod.halfYear.ToDescription()}");
            dateComboBox.Properties.Items.Add($"Recent {SearchPeriod.oneMonth.ToDescription()}");
            dateComboBox.Properties.Items.Add($"Recent {SearchPeriod.oneWeek.ToDescription()}");

            // 검색기간 자동 설정
            DataTable dt_list = _model.loadThemeList(string.Empty);

            // 검색기간과 ComboBox 인덱스 매핑
            var searchPeriods = new Dictionary<SearchPeriod, int>
            {
                //{ SearchPeriod.oneWeek, 3 },
                { SearchPeriod.oneMonth, 2 },
                { SearchPeriod.halfYear, 1 },
                { SearchPeriod.oneYear, 0 }
            };

            // 조건 검사 및 SelectedIndex 설정
            dateComboBox.SelectedIndex = searchPeriods.FirstOrDefault(pair => dt_list.Select(GetSelectedPeriod(pair.Key)).Length > 0).Value; // 기본값은 default(int) == 0

            // 만약 모든 조건에 해당되지 않으면 기본값(2) 설정
            if (!searchPeriods.Any(pair => dt_list.Select(GetSelectedPeriod(pair.Key)).Length > 0))
                dateComboBox.SelectedIndex = 2;

        }

        internal void initializeThemeListGridControl()
        {
            // Theme List 초기화
            string subQuery = $" AND ({GetSelectedPeriod()})";
            DataTable dt_list = _model.loadThemeList(subQuery);
            _view.themeListGridControl.DataSource = dt_list;

            // Theme List 버튼 초기화
            initializeGridContextButton(_view.themeListCardView);
        }
        private void initializeGridContextButton(TileView tileVIew)
        {
            // context button 생성
            DevExpress.Utils.ContextButton contextBtn = new DevExpress.Utils.ContextButton();
            contextBtn.AlignmentOptions.Position = DevExpress.Utils.ContextItemPosition.Far;
            contextBtn.ImageOptionsCollection.ItemNormal.Image = Properties.Resources.forward_16x161;
            contextBtn.Visibility = DevExpress.Utils.ContextItemVisibility.Visible;
            contextBtn.Click += (sender, e) =>
            {
                LogSingleton.Instance.Log(LogLevel.Info, LogNumber.ProjectView.ToInteger(), $"Selected project");
                _view.themeListCardView.FocusedRowHandle = ((TileViewItem)e.DataItem).RowHandle;
                var getRow = _view.themeListCardView.GetDataRow(_view.themeListCardView.FocusedRowHandle);
                Helpers.UI.RibbonManager.MoveProjectDataListView(getRow, e);
            };
            tileVIew.ContextButtons.Clear();
            tileVIew.ContextButtons.Add(contextBtn);
            //tileVIew.ContextButtonCustomize += (sender, e) =>
            //{
            //    // 맨 위 tile contextbutton 삭제
            //    if (e.RowHandle == 0)
            //        e.Item.Visibility = DevExpress.Utils.ContextItemVisibility.Hidden;
            //};
        }

        private string GetSelectedPeriod()
        {
            //switch (_view.cbPeriod.SelectedIndex)
            //{
            //    case 0:
            //        return "";
            //    case 1:
            //        return "AND MP.FRST_REG_DT >= DATE('now', '-1 year')";
            //    case 2:
            //        return "AND MP.FRST_REG_DT >= DATE('now', '-1 month')";
            //    case 3:
            //        return "AND MP.FRST_REG_DT >= DATE('now', '-7 days')";
            //    default:
            //        return ""; // 선택된 값이 예상치 못한 경우
            //}

            string sql = $"MP.FRST_REG_DT >= '{_view.startSearchDate.DateTime.ToString("yyyy-MM-dd 00:00:00")}'"
                       + $" AND MP.FRST_REG_DT <= '{_view.endSearchDate.DateTime.ToString("yyyy-MM-dd 23:59:59")}'";
            return sql;
        }
        private string GetSelectedPeriod(SearchPeriod period)
        {
            string sql = string.Empty;

            DateTime today = DateTime.Now;
            DateTime oneYearAgo = DateTime.Now.AddYears(-1);
            DateTime halfMonthAgo = DateTime.Now.AddMonths(-6);
            DateTime oneMonthAgo = DateTime.Now.AddMonths(-1);
            DateTime oneWeekAgo = DateTime.Now.AddDays(-7);

            if (period.Equals(SearchPeriod.oneYear))
                sql = $"FRST_REG_DT >= #{oneYearAgo:yyyy-MM-dd}# AND FRST_REG_DT <= #{today:yyyy-MM-dd}#";
            if (period.Equals(SearchPeriod.halfYear))
                sql = $"FRST_REG_DT >= #{halfMonthAgo:yyyy-MM-dd}# AND FRST_REG_DT <= #{today:yyyy-MM-dd}#";
            if (period.Equals(SearchPeriod.oneMonth))
                sql = $"FRST_REG_DT >= #{oneMonthAgo:yyyy-MM-dd}# AND FRST_REG_DT <= #{today:yyyy-MM-dd}#";
            if (period.Equals(SearchPeriod.oneWeek))
                sql = $"FRST_REG_DT >= #{oneWeekAgo:yyyy-MM-dd}# AND FRST_REG_DT <= #{today:yyyy-MM-dd}#";
            return sql;
        }
    }
}
