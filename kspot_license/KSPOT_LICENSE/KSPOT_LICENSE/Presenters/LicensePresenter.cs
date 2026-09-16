using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraTab;
using KSPOT_LICENSE.Helpers;
using KSPOT_LICENSE.Models;
using KSPOT_LICENSE.Views.Abstract;
using KSPOT_LICENSE.Views.Concrete;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KSPOT_LICENSE.Presenters
{
    class LicensePresenter
    {
        private readonly ILicenseView _view;

        public LicensePresenter(ILicenseView view)
        {
            _view = view;

            Setup();
            WireViewEvents();
        }

        #region Settings
        private void Setup()
        {
            if (GlobalVariable.isOffline == true)
                return;

            //TabStateChange((int)TabPageState.All);

            GridDataSet();
            GridDesignSet(_view.gridView);
            GridDesignSet(_view.completeGridView);
            GridDesignSet(_view.trialGridView);
            GridDesignSet(_view.noneGridView);
        }

        private void GridDataSet()
        {
            // 데이터 로드
            string subQuery = "";
            DataTable dt = LicenseModel.loadLicenseList(subQuery);
            // Grid Data 반영
            _view.gridView.Columns.Clear();
            _view.gridControl.DataSource = dt;

            //판매
            subQuery = "(P.PROD_TYPE_CM = 'KS-S2' OR P.PROD_TYPE_CM = 'KS-LIR' OR P.PROD_TYPE_CM = 'KS-LS3' OR P.PROD_TYPE_CM = 'KS-S3' OR P.PROD_TYPE_CM = 'KS-IR' OR P.PROD_TYPE_CM = 'KS-LS2' OR P.PROD_TYPE_CM = 'KS-IR-P')";
            dt = LicenseModel.loadLicenseList(subQuery);
            // Grid Data 반영
            _view.completeGridView.Columns.Clear();
            _view.completeGridControl.DataSource = dt;

            //체험판
            dt = LicenseModel.loadLicenseList("(P.PROD_TYPE_CM = 'KS-TR')");
            // Grid Data 반영
            _view.trialGridView.Columns.Clear();
            _view.trialGridControl.DataSource = dt;

            //비매품
            dt = LicenseModel.loadLicenseList("(P.PROD_TYPE_CM = 'KS-NSP' OR P.PROD_TYPE_CM = 'KS-NSD' OR P.PROD_TYPE_CM = 'KS-NST')");
            // Grid Data 반영
            _view.noneGridView.Columns.Clear();
            _view.noneGridControl.DataSource = dt;
        }
        private void GridDesignSet(GridView grid)
        {
            // Grid Design 반영
            //Helpers.GridManager.gridDesign(_view.gridView);
            GridViewHelper.gridCheckRowDesign(grid, true);
            grid.Columns[0].Caption = "NO";
            grid.Columns[1].Caption = "고객";
            grid.Columns[2].Caption = "제품번호";
            grid.Columns[3].Caption = "라이선스 키";
            grid.Columns[4].Caption = "라이선스 타입";
            grid.Columns[5].Caption = "제품 형태";
            grid.Columns[6].Caption = "시작일";
            grid.Columns[7].Caption = "만료일";
            grid.Columns[8].Caption = "활성화 여부";
            //grid.Columns[9].Caption = "최근 인증일";
            //grid.Columns[10].Caption = "최초 발급일";
            grid.Columns[9].Caption = "담당자 이메일";
            grid.Columns[10].Caption = "비고";

            grid.Columns[0].Width = 60;
            grid.Columns[1].Width = 200; // 고객명
            grid.Columns[2].Width = 100; // 고객명
            grid.Columns[3].Width = 210; // 라이선스 키
            grid.Columns[4].Width = 150; // 라이선스 타입
            grid.Columns[5].Width = 120; // 제품 형태
            grid.Columns[6].Width = 100; // 시작일
            grid.Columns[7].Width = 100; // 만료일
            grid.Columns[8].Width = 100; // 활성화 여부
            grid.Columns[9].Width = 200; // 담당자 이메일
            grid.Columns[10].Width = 200; // 비고
            

            //_view.gridView.ActiveFilterString = "[IS_ACTIVE] = '활성화'";
        }
        #endregion

        #region Events
        private void WireViewEvents()
        {
            _view.LoadView += _view_LoadView;
            _view.UpdateView += _view_UpdateView;
            _view.RowClickEvent += _view_RowClickEvent;
            _view.RowInfoShowEvent += _view_RowInfoShowEvent;
            _view.ExcelDownloadEvent += _view_ExcelDownloadEvent;
            _view.SendEmailEvent += _view_SendEmailEvent;
            _view.TabPageChangedEvent += _view_TabPageChangedEvent;
            _view.ClipboardEvent += _view_ClipboardEvent;
        }

        private void _view_LoadView(object sender, EventArgs e)
        {
            
        }

        private void _view_UpdateView(object sender, EventArgs e)
        {
            GridDataSet();
            GridDesignSet(_view.gridView);
            GridDesignSet(_view.completeGridView);
            GridDesignSet(_view.trialGridView);
            GridDesignSet(_view.noneGridView);
        }

        private void _view_RowClickEvent(object sender, EventArgs e)
        {
            // 선택한 row 체크
            //int rowHandle = _view.gridView.FocusedRowHandle;
            //if (rowHandle >= 0)
            //{
            //    // 체크 및 체크 해제
            //    var checkLists = GridManager.loadGridCheckedList(_view.gridView);
            //    int index = Array.IndexOf(checkLists, rowHandle);
            //    if (index != -1)
            //        _view.gridView.UnselectRow(rowHandle);
            //    else
            //        _view.gridView.SelectRow(rowHandle);
            //}
        }

        private void _view_RowInfoShowEvent(object sender, EventArgs e)
        {
            //DXMouseEventArgs ea = e as DXMouseEventArgs;
            //GridView gridView = sender as GridView;
            //GridHitInfo info = gridView.CalcHitInfo(ea.Location);

            //Point pt = _view.gridControl.PointToClient(Control.MousePosition);
            //GridHitInfo info = _view.gridView.CalcHitInfo(pt);
            //if (info.InRow || info.InRowCell)
            //{
            //    var rowData = _view.gridView.GetDataRow(info.RowHandle);
            //    string licenseKey = rowData.ItemArray[6].ToString().Replace("-", "");

            //    var licenseView = new NewLicense(licenseKey);
            //    licenseView.ShowDialog();

            //    GridDataSet();
            //    GridDesignSet();
            //}

            GridView gridView = sender as GridView;
            int rowHandle = gridView.FocusedRowHandle;

            if(rowHandle >= 0)
            {
                var rowData = gridView.GetDataRow(rowHandle);
                string licenseKey = rowData.ItemArray[3].ToString().Replace("-", "");

                var licenseView = new NewLicenseV2(licenseKey);
                if (licenseView.ShowDialog() == DialogResult.OK)
                {
                    GridDataSet();
                    GridDesignSet(_view.gridView);
                    GridDesignSet(_view.completeGridView);
                    GridDesignSet(_view.trialGridView);
                    GridDesignSet(_view.noneGridView);
                }
            }

        }

        private void _view_ExcelDownloadEvent(object sender, EventArgs e)
        {
            var licenseGrid = _view.gridControl;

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

        private void _view_SendEmailEvent(object sender, EventArgs e)
        {
            var gridView = _view.gridView;
            var completeGrid = _view.completeGridView;
            var trialGrid = _view.trialGridView;
            var nonGrid = _view.noneGridView;

            if (gridView.SelectedRowsCount > 0 || trialGrid.SelectedRowsCount > 0
                || completeGrid.SelectedRowsCount > 0 || nonGrid.SelectedRowsCount > 0)
            {
                int totalCnt = gridView.SelectedRowsCount + trialGrid.SelectedRowsCount + completeGrid.SelectedRowsCount + nonGrid.SelectedRowsCount;
                string[] prodNum = new string[totalCnt];
                int currentIndex = 0;

                // Extract unique selected rows from each grid
                currentIndex = ProdNumberSet(completeGrid, prodNum, currentIndex);
                currentIndex = ProdNumberSet(trialGrid, prodNum, currentIndex);
                currentIndex = ProdNumberSet(nonGrid, prodNum, currentIndex);
                currentIndex = ProdNumberSet(gridView, prodNum, currentIndex);

                // Resize array to fit unique elements
                prodNum = prodNum.Where(x => x != null).ToArray();

                EmailView view = new EmailView(prodNum);
                view.ShowDialog();
            }
        }

        private int ProdNumberSet(GridView gridView, string[] prodNum, int startIndex)
        {
            // Get selected rows
            var rowHandles = gridView.GetSelectedRows();
            for (int i = 0; i < rowHandles.Length; i++)
            {
                var rowData = gridView.GetDataRow(rowHandles[i]);
                string currentValue = rowData.ItemArray[2].ToString(); // Assuming column 2 contains prodNum

                // Check for duplicates
                if (!prodNum.Contains(currentValue))
                {
                    prodNum[startIndex] = currentValue; // Add to array if not duplicate
                    startIndex++; // Increment index only when adding a new value
                }
            }
            return startIndex; // Return updated index
        }

        private void _view_TabPageChangedEvent(object sender, TabPageChangedEventArgs e)
        {
            var tabPage = sender as XtraTabControl;
            //TabStateChange(tabPage.SelectedTabPageIndex);
        }

        private void _view_ClipboardEvent(object sender, KeyEventArgs e)
        {
            GridView view = sender as GridView;
            var dataRow = view.GetDataRow(view.FocusedRowHandle);
            var focusedCellValue = dataRow.ItemArray[view.FocusedColumn.AbsoluteIndex];
            Clipboard.SetText(focusedCellValue.ToString());
        }
        #endregion

        private void TabStateChange(int state)
        {
            if(state == (int)TabPageState.All || state == (int)TabPageState.None)
            {
                _view.btnSendEmail.Visible = false;
            }
            else if (state == (int)TabPageState.Complete || state == (int)TabPageState.Trial)
            {
                _view.btnSendEmail.Visible = true;
            }
        }

        private enum TabPageState
        {
            All = 0,
            Complete = 1,
            Trial = 2,
            None = 3
        }
    }
}
