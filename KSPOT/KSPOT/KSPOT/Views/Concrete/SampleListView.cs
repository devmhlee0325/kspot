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

using KSPOT.Views.Abstract;
using KSPOT.Presenters;
using DevExpress.XtraBars.Docking;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraBars;
using DevExpress.XtraGrid.Views.Tile;
using DevExpress.XtraGrid.Views.Tile.ViewInfo;
using DevExpress.XtraGrid.Views.Base;
using KSPOT.Helpers;

namespace KSPOT.Views.Concrete
{
    public partial class SampleListView : DevExpress.XtraEditors.XtraUserControl, ISampleListView
    {
        internal SampleListPresenter sampleListPresenter;
        public int themeSeq { get; set; }

        public DockPanel dockPanelDataList
        {
            get { return dockPanel1; }
            set { dockPanel1 = value; }
        }

        public GridControl sampleListGridControl
        {
            get { return gridControl1; }
            set { gridControl1 = value; }
        }

        public GridView sampleListGridView
        {
            get { return gridView1; }
            set { gridView1 = value; }
        }

        public GridControl dataInfoGridControl
        {
            get { return gridControl2; }
            set { gridControl2 = value; }
        }

        public TileView dataListTileView
        {
            get { return tileView1; }
            set { tileView1 = value; }
        }

        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit buttonEdit;
        public DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit gridButtonEdit
        {
            get { return buttonEdit; }
            set { buttonEdit = value; }
        }
        public PanelControl gridPanel
        {
            get { return panelControl1; }
            set { panelControl1 = value; }
        }
        public SampleListView(int projSeq)
        {
            InitializeComponent();

            themeSeq = projSeq;
            sampleListPresenter = new SampleListPresenter(this);

            gridView1.RowClick += sampleListPresenter.gridClickEvent;
            gridButtonEdit = new DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit();
            gridButtonEdit.ButtonClick += sampleListPresenter.gridButtonEvent;
            gridButtonEdit.ButtonClick += gridButtonEdit_Click;

            // Dock Panel 초기화
            new Helpers.UI.DockPanelManager().initDockManager(dockManager1);

            // Bar Manager Design 설정
            Helpers.UI.BarHelper.initBarManager(barManager1);

            // 버전별 버튼 설정: Trial version 허용(2025.01.03)
            //if (Helpers.License.LicenseAuthManager.isFullVersion() == false)
            //{
            //    btnAllHsitogram.Visibility = BarItemVisibility.Never;
            //}

            // 폰트 적용
            btnAdd.ItemAppearance.SetFont(Helpers.FontManager.customBarFont());
            btnUpdate.ItemAppearance.SetFont(Helpers.FontManager.customBarFont());
            btnDelete.ItemAppearance.SetFont(Helpers.FontManager.customBarFont());
            btnAllHsitogram.ItemAppearance.SetFont(Helpers.FontManager.customBarFont());
        }
        internal void SampleListViewLoad()
        {
            sampleListPresenter.initializeLoadView();
        }

        public event EventHandler LoadView;
        public event ItemClickEventHandler btnAddClickEvent;
        public event ItemClickEventHandler btnUpdateClickEvent;
        public event ItemClickEventHandler btnDeleteClickEvent;
        public event ItemClickEventHandler btnHistogramClickEvent;
        public event RowClickEventHandler gridRowClickEvent;
        public event DevExpress.XtraEditors.Controls.ButtonPressedEventHandler gridEnviMenuButtonEvent;
        public event EventHandler gridEnviMenuDoubleEvent;
        public event TileViewItemClickEventHandler dataTileClickEvent;
        public event EventHandler UpdateLoadDateTime;
        public event RowIndicatorCustomDrawEventHandler gridCustomDrawRowIndicator;
        public event RowCellCustomDrawEventHandler gridCustomDrawCellEvent;


        private void SampleListView_Load(object sender, EventArgs e)
        {
            if (LoadView != null)
                LoadView(sender, e);
        }

        private void btnAdd_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            LogSingleton.Instance.Log(LogLevel.Info, LogNumber.SampleView.ToInteger(), $"Clicked new sample");
            if (btnAddClickEvent != null)
                btnAddClickEvent(sender, e);
        }
        private void btnUpdate_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            LogSingleton.Instance.Log(LogLevel.Info, LogNumber.SampleView.ToInteger(), $"Clicked modify sample");
            if (btnUpdateClickEvent != null)
                btnUpdateClickEvent(sender, e);
        }
        private void btnDelete_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            LogSingleton.Instance.Log(LogLevel.Info, LogNumber.SampleView.ToInteger(), $"Clicked delete sample");
            if (btnDeleteClickEvent != null)
                btnDeleteClickEvent(sender, e);
        }
        private void btnAllHsitogram_ItemClick(object sender, ItemClickEventArgs e)
        {
            LogSingleton.Instance.Log(LogLevel.Info, LogNumber.SampleView.ToInteger(), $"Clicked histogram of all samples");
            if (btnHistogramClickEvent != null)
                btnHistogramClickEvent(sender, e);
        }

        private void gridView1_RowClick(object sender, RowClickEventArgs e)
        {

        }
        private void gridView1_RowCellClick(object sender, RowCellClickEventArgs e)
        {
            LogSingleton.Instance.Log(LogLevel.Info, LogNumber.SampleView.ToInteger(), $"Clicked sample");
            if (gridRowClickEvent != null)
                gridRowClickEvent(sender, e);
        }
        private void gridView1_DoubleClick(object sender, EventArgs e)
        {
            LogSingleton.Instance.Log(LogLevel.Info, LogNumber.SampleView.ToInteger(), $"Double clicked sample");
            if (UpdateLoadDateTime != null)
                UpdateLoadDateTime(sender, null);

            if (gridEnviMenuDoubleEvent != null)
                gridEnviMenuDoubleEvent(sender, e);
        }

        private void gridButtonEdit_Click(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            LogSingleton.Instance.Log(LogLevel.Info, LogNumber.SampleView.ToInteger(), $"Selected sample");
            if (UpdateLoadDateTime != null)
                UpdateLoadDateTime(sender, null);

            if (gridEnviMenuButtonEvent != null)
                gridEnviMenuButtonEvent(sender, e);
        }

        private void tileView1_ItemClick(object sender, TileViewItemClickEventArgs e)
        {
            LogSingleton.Instance.Log(LogLevel.Info, LogNumber.SampleView.ToInteger(), $"Clicked analysis preview tile");
            if (dataTileClickEvent != null)
                dataTileClickEvent(sender, e);
        }

        private void gridView1_CustomDrawRowIndicator(object sender, RowIndicatorCustomDrawEventArgs e)
        {
            if (gridCustomDrawRowIndicator != null)
                gridCustomDrawRowIndicator(sender, e);
        }

        private void gridView1_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
        {
            if (gridCustomDrawCellEvent != null)
                gridCustomDrawCellEvent(sender, e);
        }

        private void tileView1_CustomColumnDisplayText(object sender, DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventArgs e)
        {
            if (e.ListSourceRowIndex == 0)
            {
                if (e.Column.FieldName == "THRESHOLD")
                    e.Column.OptionsColumn.ShowCaption = false;
            }
        }

        private void toolTipController1_GetActiveObjectInfo(object sender, DevExpress.Utils.ToolTipControllerGetActiveObjectInfoEventArgs e)
        {
            if (e.SelectedControl == gridControl2)
            {
                TileViewHitInfo hi = tileView1.CalcHitInfo(e.ControlMousePosition);
                if (hi.HitTest == DevExpress.XtraEditors.TileControlHitTest.Item)
                {
                    foreach (TileViewElementInfo elemInfo in hi.ItemInfo.Elements)
                    {
                        if (elemInfo.TextBounds.Contains(e.ControlMousePosition))
                        {
                            if (elemInfo.Element.ColumnIndex == 0 && elemInfo.Element.RowIndex == 1)
                                e.Info = new DevExpress.Utils.ToolTipControlInfo(elemInfo, "Analysis date");
                            else if (elemInfo.Element.ColumnIndex == 1 && elemInfo.Element.RowIndex == 2)
                                e.Info = new DevExpress.Utils.ToolTipControlInfo(elemInfo, "Algorithm mode"); // Analysis method
                            else if (elemInfo.Element.ColumnIndex == 2 && elemInfo.Element.RowIndex == 3)
                                e.Info = new DevExpress.Utils.ToolTipControlInfo(elemInfo, "No. of particles");
                            else if (elemInfo.Element.ColumnIndex == 2 && elemInfo.Element.RowIndex == 2)
                                e.Info = new DevExpress.Utils.ToolTipControlInfo(elemInfo, "Threshold");
                            break;
                        }
                    }
                }
            }
        }

        private void tileView1_ItemCustomize(object sender, TileViewItemCustomizeEventArgs e)
        {
            var row = e.RowHandle;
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

            if (e.PrevFocusedRowHandle >= 0)
                tile.RefreshRow(e.PrevFocusedRowHandle);
            if (e.FocusedRowHandle >= 0)
                tile.RefreshRow(e.FocusedRowHandle);
        }
    }
}
