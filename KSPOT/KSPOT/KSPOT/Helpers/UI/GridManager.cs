using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using System.Data;
using DevExpress.XtraGrid.Localization;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraEditors.Repository;
using DevExpress.DashboardCommon.Viewer;

namespace KSPOT.Helpers.UI
{
    class GridManager
    {
        private static void gridDesignCommon(DevExpress.XtraGrid.Views.Grid.GridView gridView)
        {
            // options customization: AllowQuickHideColumns = False, AllowColumnResizing = False, AllowColumnMoving = False
            gridView.OptionsCustomization.AllowQuickHideColumns = false;
            gridView.OptionsCustomization.AllowColumnResizing = true;
            gridView.OptionsCustomization.AllowColumnMoving = false;
            // options selection: EnableAppearanceFocusedCell = False
            gridView.OptionsSelection.EnableAppearanceFocusedCell = false;
            // options view: ShowGroupPanel = False, ShowIndicator = False
            gridView.OptionsView.ShowGroupPanel = false;
            gridView.OptionsView.ShowIndicator = false;
            gridView.RowHeight = 25;
        }
        private static void controlDesignCommon(DevExpress.XtraGrid.GridControl gridControl, bool isNavigator = true)
        {
            // navigator
            gridControl.UseEmbeddedNavigator = isNavigator;

            DevExpress.XtraEditors.ControlNavigator navigator = gridControl.EmbeddedNavigator;
            navigator.Buttons.BeginUpdate();
            try
            {
                navigator.Buttons.Append.Visible = false;
                navigator.Buttons.Remove.Visible = false;
                navigator.Buttons.Edit.Visible = false;
                navigator.Buttons.EndEdit.Visible = false;
                navigator.Buttons.CancelEdit.Visible = false;
            }
            finally
            {
                navigator.Buttons.EndUpdate();
            }
        }

        internal static void gridDesign(DevExpress.XtraGrid.GridControl gridControl)
        {
            DevExpress.XtraGrid.Views.Grid.GridView gridView = gridControl.MainView as DevExpress.XtraGrid.Views.Grid.GridView;
            gridDesign(gridView);
        }
        internal static void gridSimpleDesign(DevExpress.XtraGrid.Views.Grid.GridView gridView)
        {
            // gridview design
            gridDesignCommon(gridView);
            controlDesignCommon(gridView.GridControl, false);

            for (int col = 0; col < gridView.Columns.Count; col++)
                gridView.Columns[col].OptionsColumn.AllowEdit = false;
        }
        internal static void gridDesign(DevExpress.XtraGrid.Views.Grid.GridView gridView)
        {
            // gridview design
            gridDesignCommon(gridView);
            controlDesignCommon(gridView.GridControl);

            // options behavior: ReadOnly = True, Editable = False
            //gridView.OptionsBehavior.ReadOnly = true;
            //gridView.OptionsBehavior.Editable = false;

            for (int col = 0; col < gridView.Columns.Count; col++)
                gridView.Columns[col].OptionsColumn.AllowEdit = false;
        }

        internal static void editGridDesign(DevExpress.XtraGrid.GridControl gridControl)
        {
            DevExpress.XtraGrid.Views.Grid.GridView gridView = gridControl.MainView as DevExpress.XtraGrid.Views.Grid.GridView;
            editGridDesign(gridView);
        }
        internal static void editGridDesign(DevExpress.XtraGrid.Views.Grid.GridView gridView)
        {
            // gridview design
            gridDesignCommon(gridView);
            controlDesignCommon(gridView.GridControl);

            // options behavior: ReadOnly = False, Editable = True
            gridView.OptionsBehavior.ReadOnly = false;
            gridView.OptionsBehavior.Editable = true;
        }

        internal static void editGridColumn(DevExpress.XtraGrid.GridControl gridControl, int editColumn)
        {
            DevExpress.XtraGrid.Views.Grid.GridView gridView = gridControl.MainView as DevExpress.XtraGrid.Views.Grid.GridView;
            editGridColumn(gridView, editColumn);
        }
        internal static void editGridColumn(DevExpress.XtraGrid.Views.Grid.GridView gridView, int editColumn)
        {
            gridView.Columns[editColumn].OptionsColumn.AllowEdit = true;
        }
        internal static void editGridColumn(DevExpress.XtraGrid.GridControl gridControl, string editColumn)
        {
            DevExpress.XtraGrid.Views.Grid.GridView gridView = gridControl.MainView as DevExpress.XtraGrid.Views.Grid.GridView;
            editGridColumn(gridView, editColumn);
        }
        internal static void editGridColumn(DevExpress.XtraGrid.Views.Grid.GridView gridView, string editColumn)
        {
            gridView.Columns[editColumn].OptionsColumn.AllowEdit = true;
        }

        internal static void editGridBandColumn(DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn column)
        {
            column.OptionsColumn.AllowEdit = true;
        }

        internal static void gridRowNumber(GridView view, string fieldName)
        {
            // 예외 처리
            if (view.RowCount == 0)
                return;

            // 순번 처리
            for (int row = 0; row < view.RowCount; row++)
                view.SetRowCellValue(row, fieldName, Convert.ToInt32(row + 1));
        }

        internal static int[] loadGridCheckedList(DevExpress.XtraGrid.Views.Grid.GridView gridView)
        {
            int[] checkedList = new int[] { };
            foreach (var item in gridView.GetSelectedRows())
            {
                Array.Resize(ref checkedList, checkedList.Length + 1);
                checkedList[checkedList.Length - 1] = item;
            }
            return checkedList;
        }

        public static double getMaxValue(DevExpress.XtraGrid.Views.Grid.GridView gridView, string fieldName)
        {
            //var max = gridView.DataController.GetAllFilteredAndSortedRows().OfType<object>()
            //.Max(row => Convert.ToDouble(gridView.GetRowCellValue(Convert.ToInt32(row), fieldName)));
            //return max;
            double max = 0;
            try
            {
                max = gridView.DataController.GetAllFilteredAndSortedRows().OfType<DataRowView>()
                .Max(row => Convert.ToDouble(row[fieldName]));
            } catch { }
            return max;
        }
        public static double getMinValue(DevExpress.XtraGrid.Views.Grid.GridView gridView, string fieldName)
        {
            //var min = gridView.DataController.GetAllFilteredAndSortedRows().OfType<object>()
            //.Min(row => Convert.ToDouble(gridView.GetRowCellValue(Convert.ToInt32(row), fieldName)));
            //return min;

            double min = 0;
            try
            {
                min = gridView.DataController.GetAllFilteredAndSortedRows().OfType<DataRowView>()
                .Min(row => Convert.ToDouble(row[fieldName]));
            } catch { }
            return min;
        }

        public static void setFormatColumnFilter(GridView gridView, string formatString)
        {
            RepositoryItemSpinEdit matchEdit = new RepositoryItemSpinEdit();
            matchEdit.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            matchEdit.DisplayFormat.FormatString = formatString;
            matchEdit.MaskSettings.MaskExpression = formatString;
            gridView.GridControl.RepositoryItems.Add(matchEdit);

            for (int col = 0; col < gridView.Columns.Count; col++)
            {
                if (gridView.Columns[col].FilterMode == ColumnFilterMode.Value)
                {
                    gridView.Columns[col].FilterMode = ColumnFilterMode.Value;
                    gridView.Columns[col].ColumnEdit = matchEdit;
                }
            }
        }

        public static void setFormatColumnFilter(GridView gridView, GridColumn gridColumn, string formatString)
        {
            RepositoryItemSpinEdit matchEdit = new RepositoryItemSpinEdit();
            matchEdit.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            matchEdit.DisplayFormat.FormatString = formatString;
            matchEdit.MaskSettings.MaskExpression = formatString;
            gridView.GridControl.RepositoryItems.Add(matchEdit);
            gridColumn.FilterMode = ColumnFilterMode.Value;
            gridColumn.ColumnEdit = matchEdit;
        }
    }
}

namespace CustomLocalization
{
    public class CustomGridLocalizer : GridLocalizer
    {
        public override string GetLocalizedString(GridStringId id)
        {
            switch (id)
            {
                case GridStringId.FindControlFindButton:
                    return "Search"; // "Find" 버튼 텍스트 변경
                case GridStringId.FindControlClearButton:
                    return "Clear"; // "Clear" 버튼 텍스트 변경
                default:
                    return base.GetLocalizedString(id);
            }
        }
    }
}