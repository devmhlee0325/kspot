using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using KSPOT_LICENSE.Helpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KSPOT_LICENSE.Helpers
{
    /// <summary>
    /// Grid 관련 설정
    /// </summary>
    public class GridViewHelper
    {
        #region GridView Design
        /// <summary>
        /// Grid 보기모드 기본설정
        /// </summary>
        /// <param name="gridView">gridView</param>
        /// <param name="isEdit">편집여부</param>
        /// <param name="isNavigator">네비게이터 표시여부</param>
        public static void gridDesign(GridView gridView, bool isEdit = false, bool isNavigator = true)
        {
            // gridview design
            gridDesignCommon(gridView, isEdit);
            gridControlCommon(gridView.GridControl, isNavigator);

            //gridView.OptionsBehavior.ReadOnly = false;
            gridView.OptionsBehavior.Editable = isEdit;
        }

        /// <summary>
        /// Grid 체크박스 CELL 선택모드
        /// </summary>
        /// <param name="gridView">gridView</param>
        /// <param name="isNavigator">네비게이터 표시여부</param>
        public static void gridCheckCellDesign(GridView gridView, bool isNavigator = false)
        {
            // gridview design
            gridDesignCommon(gridView);
            gridControlCommon(gridView.GridControl, isNavigator);

            // gridview checkbox 설정
            gridDesignCheckBox(gridView);
        }

        /// <summary>
        /// Grid 체크박스 ROW 선택모드
        /// </summary>
        /// <param name="gridView">gridView</param>
        /// <param name="isMultiCheckBox">체크박스 다중선택여부</param>
        /// <param name="isNavigator">네비게이터 표시여부</param>
        public static void gridCheckRowDesign(GridView gridView, bool isMultiCheckBox, bool isNavigator = false)
        {
            // gridview design
            gridDesignCommon(gridView);
            gridControlCommon(gridView.GridControl, isNavigator);

            // gridview checkbox 설정
            gridDesignCheckBox(gridView);

            // Cell 클릭 이벤트 설정
            if (isMultiCheckBox == false)
                gridView.FocusedRowChanged += checkSingleEvent;
            else
            {
                gridView.MouseDown += dragMouseDown;
                gridView.MouseMove += dragMouseMove;
                gridView.MouseUp += dragMouseUp;
                gridView.RowCellClick += checkMultiEvent;
            }
        }

        /// <summary>
        /// 지정된 컬럼 편집 처리
        /// </summary>
        /// <param name="gridView">gridView</param>
        /// <param name="editColumn">editColumn</param>
        public static void gridEditColumn(GridView gridView, int editColumn)
        {
            gridView.Columns[editColumn].OptionsColumn.AllowEdit = true;
        }
        /// <summary>
        /// 지정된 컬럼 편집 처리
        /// </summary>
        /// <param name="gridView">gridView</param>
        /// <param name="editColumn">editColumn</param>
        public static void gridEditColumn(GridView gridView, string editColumn)
        {
            gridView.Columns[editColumn].OptionsColumn.AllowEdit = true;
        }
        #endregion
        #region GridControl Design
        /// <summary>
        /// Grid 보기모드 기본설정
        /// </summary>
        /// <param name="gridControl">gridControl</param>
        public static void gridDesign(DevExpress.XtraGrid.GridControl gridControl)
        {
            GridView gridView = gridControl.MainView as GridView;
            gridDesign(gridView);
        }

        /// <summary>
        /// 지정된 컬럼 편집 처리
        /// </summary>
        /// <param name="gridControl">gridControl</param>
        /// <param name="editColumn">editColumn</param>
        public static void gridEditColumn(DevExpress.XtraGrid.GridControl gridControl, int editColumn)
        {
            GridView gridView = gridControl.MainView as GridView;
            gridEditColumn(gridView, editColumn);
        }
        /// <summary>
        /// 지정된 컬럼 편집 처리
        /// </summary>
        /// <param name="gridControl">gridControl</param>
        /// <param name="editColumn">editColumn</param>
        public static void gridEditColumn(DevExpress.XtraGrid.GridControl gridControl, string editColumn)
        {
            GridView gridView = gridControl.MainView as GridView;
            gridEditColumn(gridView, editColumn);
        }
        #endregion
        #region GridView Function
        /// <summary>
        /// 행 번호 표기
        /// </summary>
        /// <param name="view"></param>
        /// <param name="fieldName"></param>
        public static void gridRowNumber(GridView view, string fieldName)
        {
            // 예외 처리
            if (view.RowCount == 0)
                return;

            // 순번 처리
            for (int row = 0; row < view.RowCount; row++)
                view.SetRowCellValue(row, fieldName, Convert.ToInt32(row + 1));
        }

        /// <summary>
        /// 체크된 Grid List
        /// </summary>
        /// <param name="gridView"></param>
        /// <returns></returns>
        public static int[] loadGridCheckedList(GridView gridView)
        {
            int[] checkedList = new int[] { };
            foreach (var item in gridView.GetSelectedRows())
            {
                Array.Resize(ref checkedList, checkedList.Length + 1);
                checkedList[checkedList.Length - 1] = item;
            }
            return checkedList;
        }

        /// <summary>
        /// 컬럼 데이터 최대값
        /// </summary>
        /// <param name="gridView">gridView</param>
        /// <param name="fieldName">fieldName</param>
        /// <returns>최대값</returns>
        public static double getMaxValue(GridView gridView, string fieldName)
        {
            double max = 0;
            try
            {
                max = gridView.DataController.GetAllFilteredAndSortedRows().OfType<DataRowView>()
                .Max(row => Convert.ToDouble(row[fieldName]));
            }
            catch { }
            return max;
        }
        /// <summary>
        /// 컬럼 데이터 최소값
        /// </summary>
        /// <param name="gridView">gridView</param>
        /// <param name="fieldName">fieldName</param>
        /// <returns>최소값</returns>
        public static double getMinValue(GridView gridView, string fieldName)
        {
            double min = 0;
            try
            {
                min = gridView.DataController.GetAllFilteredAndSortedRows().OfType<DataRowView>()
                .Min(row => Convert.ToDouble(row[fieldName]));
            }
            catch { }
            return min;
        }
        #endregion
        #region GridView Common(Private)
        private static void gridControlCommon(DevExpress.XtraGrid.GridControl gridControl, bool isNavigator = true, bool isToolbar = false)
        {
            // navigator
            gridControl.UseEmbeddedNavigator = isNavigator;

            DevExpress.XtraEditors.ControlNavigator navigator = gridControl.EmbeddedNavigator;
            navigator.Buttons.BeginUpdate();
            try
            {
                navigator.Buttons.Append.Visible = isToolbar;
                navigator.Buttons.Remove.Visible = isToolbar;
                navigator.Buttons.Edit.Visible = isToolbar;
                navigator.Buttons.EndEdit.Visible = isToolbar;
                navigator.Buttons.CancelEdit.Visible = isToolbar;
            }
            finally
            {
                navigator.Buttons.EndUpdate();
            }
        }
        private static void gridDesignCommon(GridView gridView, bool isEditable = false)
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

            gridView.OptionsFind.AlwaysVisible = true;

            for (int col = 0; col < gridView.Columns.Count; col++)
                gridView.Columns[col].OptionsColumn.AllowEdit = isEditable;
        }
        private static void gridDesignCheckBox(GridView gridView)
        {
            gridView.OptionsSelection.MultiSelect = true;
            gridView.OptionsSelection.MultiSelectMode = GridMultiSelectMode.CheckBoxRowSelect;
            gridView.OptionsSelection.CheckBoxSelectorColumnWidth = 30;

            gridView.Appearance.SelectedRow.BackColor = SkinHelper.getSkinColor(SkinColorType.Accent_Paint);
            gridView.Appearance.SelectedRow.ForeColor = SkinHelper.getSkinColor(SkinColorType.Accent_Brush);
            gridView.Appearance.FocusedCell.BackColor = Color.Transparent;
        }
        #endregion
        #region Focused Row Event(private)
        private static void checkSingleEvent(object sender, FocusedRowChangedEventArgs e)
        {
            GridView gridView = sender as GridView;
            int rowHandle = gridView.FocusedRowHandle;
            if (rowHandle >= 0)
            {
                // 단일 체크 처리
                var checkLists = loadGridCheckedList(gridView);
                foreach (var item in checkLists)
                {
                    gridView.UnselectRow(item);
                }

                // 체크박스 직접 선택 시 종료: DX$CheckboxSelectorColumn
                var hitInfo = gridView.CalcHitInfo(gridView.GridControl.PointToClient(System.Windows.Forms.Control.MousePosition));
                if (hitInfo.InRowCell && hitInfo.Column.FieldName.Contains("DX"))
                    return;

                // 선택한 행 체크
                gridView.SelectRow(rowHandle);
                gridView.RefreshRow(rowHandle);
            }
        }
        private static void checkMultiEvent(object sender, RowCellClickEventArgs e)
        {
            GridView gridView = sender as GridView;

            // 체크박스 직접 선택 시 종료: DX$CheckboxSelectorColumn
            //if (e.Column.FieldName.Contains("DX") == true)
            //    return;

            // 체크박스 직접 선택 시 종료: DX$CheckboxSelectorColumn
            var hitInfo = gridView.CalcHitInfo(gridView.GridControl.PointToClient(System.Windows.Forms.Control.MousePosition));
            if (hitInfo.InRowCell && hitInfo.Column.FieldName.Contains("DX"))
                return;

            int rowHandle = gridView.FocusedRowHandle;
            if (rowHandle >= 0)
            {
                // 다중 체크 처리
                var checkLists = loadGridCheckedList(gridView);
                int index = Array.IndexOf(checkLists, rowHandle);
                if (index != -1)
                    gridView.UnselectRow(rowHandle);
                else
                    gridView.SelectRow(rowHandle);
                gridView.RefreshRow(rowHandle);
            }
        }
        private static bool _isDragging = false;
        private static int _startRowHandle = GridControl.InvalidRowHandle;
        private static int _endRowHandle = GridControl.InvalidRowHandle;
        private static void dragMouseDown(object sender, MouseEventArgs e)
        {
            GridView gridView = sender as GridView;
            var hitInfo = gridView.CalcHitInfo(e.Location);
            if (hitInfo.InRow && hitInfo.RowHandle >= 0) // 유효한 행 클릭 여부 확인
            {
                _isDragging = true;
                _startRowHandle = hitInfo.RowHandle; // 드래그 시작 지점
            }
        }
        private static void dragMouseMove(object sender, MouseEventArgs e)
        {
            if (_isDragging)
            {
                GridView gridView = sender as GridView;
                var hitInfo = gridView.CalcHitInfo(e.Location);

                if (hitInfo.InRow && hitInfo.RowHandle >= 0) // 유효한 행인지 확인
                {
                    _endRowHandle = hitInfo.RowHandle;
                    SelectRowsInRange(gridView, _startRowHandle, _endRowHandle); // 시작과 끝 행 사이의 행을 모두 선택
                }
            }
        }
        private static void dragMouseUp(object sender, MouseEventArgs e)
        {
            _isDragging = false; // 드래그 상태 해제
            _startRowHandle = GridControl.InvalidRowHandle;
            _endRowHandle = GridControl.InvalidRowHandle;
        }
        // 행 범위 선택 메서드
        private static void SelectRowsInRange(GridView gridView, int startRowHandle, int endRowHandle)
        {
            int minRowHandle = Math.Min(startRowHandle, endRowHandle);
            int maxRowHandle = Math.Max(startRowHandle, endRowHandle);

            gridView.BeginSelection();
            for (int i = minRowHandle; i <= maxRowHandle; i++)
            {
                gridView.SelectRow(i); // 행 선택
            }
            gridView.EndSelection();
        }
        #endregion
    }
}
