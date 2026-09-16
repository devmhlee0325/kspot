using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.BandedGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraEditors;
using KSPOT.Helpers;
using KSPOT.Models;
using KSPOT.Views.Abstract;
using MathNet.Numerics.Distributions;
using MathNet.Numerics.Statistics;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using KSPOT.Helpers.UI;

namespace KSPOT.Presenters
{
    class AnalysisResultDetectedPresenter
    {
        private readonly IAnalysisResultDetectedView _view;
        private AnalysisResultDetectedModel _model;
        private LogSingleton _logger;
        private int _logNumber = LogNumber.AnalysisResultDetected.ToInteger();
        private DataTable _dt_cdmst;        

        public AnalysisResultDetectedPresenter(IAnalysisResultDetectedView view)
        {
            _view = view;

            Setup();
            WireViewEvents();
        }

        #region Settings
        private void Setup()
        {
            _model = new AnalysisResultDetectedModel();
            _logger = LogSingleton.Instance;
            _dt_cdmst = _model.loadCodeMaster("MTRL_CLS");

            DashboardSet();
            ComboEditSet();
            initControlToolbar();
        }

        private void DashboardSet()
        {
            // 차트 초기화
            new ChartHelper().setEmptyChartText(_view.histogramChart, "There are no analysis results");
        }

        private void ComboEditSet()
        {
            var table = _model.loadShapeCode();
            string[] comboItem = new string[table.Rows.Count];
            for (int row = 0; row < table.Rows.Count; row++)
            {
                //comboItem[row] = table.Rows[row]["CD_DESC_EN"].ToString();
                comboItem[row] = table.Rows[row]["CD"].ToString();
            }
            (_view.cbMaterialClass.Edit as RepositoryItemComboBox).Items.AddRange(comboItem);
        }
        private void initControlToolbar()
        {
            //shapeTypeMenu
            var table = _model.loadShapeCode();
            BarButtonItem[] items = new BarButtonItem[table.Rows.Count];
            for (int row = 0; row < table.Rows.Count; row++)
            {
                items[row] = new BarButtonItem(_view.barManager, table.Rows[row]["CD_DESC_EN"].ToString());
                items[row].Name = $"ShapeType{row + 1}";
            }
            _view.shapeTypeMenu.AddItems(items);
        }
        #endregion

        #region Events
        private void WireViewEvents()
        {
            _view.LoadView += _view_LoadView;
            _view.DownloadExcelEvent += _view_DownloadExcelEvent;
            _view.rangeEnterEvent += (sender, e) => { InitHistogramChart(); };
            _view.savePlotImageEvent += _view_SavePlotImageEvent;
            _view.FocusRowChangedEvent += _view_FocusRowChangedEvent;
            _view.ShapeTypeChangedEvent += _view_ShapeTypeChangedEvent;
            _view.BarManagerItemClickEvent += _view_BarManagerItemClick;

            _view.mergeParticleBarButton.ItemClick += _view_ChangeDataEvent;
            _view.deleteParticleBarButton.ItemClick += _view_ChangeDataEvent;
            _view.editDataBarButton.ItemClick += _view_ChangeDataEvent;
            _view.shapeTypeMenu.ItemClick += _view_ChangeDataEvent;
            _view.selectParticleEvent += _view_selectParticleEvent;
        }

        private void _view_LoadView(object sender, EventArgs e)
        {
            // nodataview 설정
            if (_model.isResultData(_view.analyzeType, _view.dataSeq, _view.anlySeq) == false) { _view.noDataView.visibleView(); }
            else
            {
                _view.noDataView.visibleView(false);
                _dt_cdmst = _model.loadCodeMaster("MTRL_CLS");

                showResultGrid();
                InitHistogramChart();
                _view.toolBarEditItem1.Visibility = _view.isEditable == true ? BarItemVisibility.Always : BarItemVisibility.Never;
                _view.toolBarEditItem2.Visibility = _view.isEditable == true ? BarItemVisibility.Always : BarItemVisibility.Never;
                _view.toolBarEditItem3.Visibility = _view.isEditable == true ? BarItemVisibility.Always : BarItemVisibility.Never;
                _view.toolBarEditItem4.Visibility = _view.isEditable == true ? BarItemVisibility.Always : BarItemVisibility.Never;
                _view.toolBarEditItem5.Visibility = _view.isEditable == true ? BarItemVisibility.Always : BarItemVisibility.Never;

                // 버전별 버튼 설정: Trial version 허용(2025.01.03)
                //if (Helpers.License.LicenseAuthManager.isFullVersion() == false)
                //{
                //    _view.tabPanel.TabPages[1].PageVisible = false;
                //    _view.toolBarEditItem1.Visibility = BarItemVisibility.Never;
                //    _view.toolBarEditItem2.Visibility = BarItemVisibility.Never;
                //    _view.toolBarEditItem3.Visibility = BarItemVisibility.Never;
                //    _view.toolBarEditItem4.Visibility = BarItemVisibility.Never;
                //    _view.toolBarEditItem5.Visibility = BarItemVisibility.Never;
                //}

                _view.toolBarEditItem1.Enabled = visibleEditHistory();
                _view.mergeParticleBarButton.Enabled = false;
                _view.deleteParticleBarButton.Enabled = false;
                _view.editDataBarButton.Enabled = false;
                _view.shapeTypeMenu.Enabled = false;
            }
        }

        private void _view_ChangeDataEvent(object sender, EventArgs e)
        {
            // 변경사항이 있는 경우 EditHistory 버튼 활성화 확인
            _view.toolBarEditItem1.Enabled = visibleEditHistory();
        }

        private void _view_DownloadExcelEvent(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Download Excel");
            SaveFileDialog _saveDlg = DialogManager.saveExcelDialog();
            if (_saveDlg.ShowDialog() == DialogResult.OK)
            {
                _view.resultListGridView.OptionsSelection.MultiSelectMode = GridMultiSelectMode.CellSelect;
                _view.resultListGridControl.ExportToXlsx(_saveDlg.FileName);
                _view.resultListGridView.OptionsSelection.MultiSelectMode = GridMultiSelectMode.CheckBoxRowSelect;
            }
        }

        private void _view_SavePlotImageEvent(object sender, EventArgs e)
        {
            SaveFileDialog dialog = Helpers.DialogManager.saveImageDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                Image image = null;
                using (System.IO.MemoryStream s = new System.IO.MemoryStream())
                {
                    _view.histogramChart.ExportToImage(s, System.Drawing.Imaging.ImageFormat.Png);
                    image = Image.FromStream(s);
                }
                image.Save(dialog.FileName);
            }
        }

        private void ComboBoxEdit_EditValueChanged(object sender, EventArgs e)
        {
            _view.cbEditValueChangedEvent(sender, e);
        }
        private void LookuUpEdit_EditValueChanged(object sender, EventArgs e)
        {
            GridView gridView = _view.resultListGridView;

            DevExpress.XtraEditors.BaseEdit editor = sender as DevExpress.XtraEditors.BaseEdit;
            int currentRowHandle = gridView.FocusedRowHandle;
            string particleSeq = gridView.GetRowCellValue(currentRowHandle, "PTC_SEQ").ToString();
            string oldTypeName = gridView.GetRowCellValue(currentRowHandle, "SHP_TYP").ToString();
            string newTypeName = editor.EditValue.ToString();

            // save
            AnalysisDataModel model = new AnalysisDataModel();
            model.updateParticleResult(_view.fileSeq.ToString(), _view.anlySeq, _view.analyzeType, particleSeq, "SHP_TYP_CM", newTypeName);

            // grid 초기화
            _view.DataUpdate(_view.analyzeType, _view.dataSeq, _view.fileSeq, _view.materialName);
        }

        private int prevFocusRow = GridControl.InvalidRowHandle;
        private int newFocusRow = GridControl.InvalidRowHandle;
        //internal void _view_FocusRowChangedEvent(object sender, FocusedRowChangedEventArgs e)
        //{
        //    var gridView = _view.resultListGridView;

        //    if (!gridView.IsDataRow(e.FocusedRowHandle))
        //        return;

        //    prevFocusRow = e.PrevFocusedRowHandle;
        //    newFocusRow = e.FocusedRowHandle;

        //    if(prevFocusRow == newFocusRow)
        //        return;

        //    gridView.FocusedRowHandle = e.FocusedRowHandle;
        //    gridView.RefreshRow(prevFocusRow);
        //    gridView.RefreshRow(newFocusRow);
        //}
        internal void FocuseRowRefresh(GridView gridView)
        {
            //gridView.FocusedRowHandle = 0;
            gridView.RefreshRow(prevFocusRow);
            gridView.RefreshRow(newFocusRow);
            prevFocusRow = -1;
            newFocusRow = -1;
        }
        internal void _view_FocusRowChangedEvent(object sender, FocusedRowChangedEventArgs e)
        {
            var gridView = _view.resultListGridView;

            if(e.FocusedRowHandle == -1 && e.PrevFocusedRowHandle == -1)
            {
                FocuseRowRefresh(gridView);
            }
            else
            {
                prevFocusRow = e.PrevFocusedRowHandle;

                // Iterate through all rows to find a match
                for (int rowHandle = 0; rowHandle < gridView.DataRowCount; rowHandle++)
                {
                    // Get the value of PTC_SEQ for the current row as an int
                    int currentRowPTCSeq = Convert.ToInt32(gridView.GetRowCellValue(rowHandle, "PTC_SEQ"));

                    // Check if the current row's PTC_SEQ matches the new focused row's PTC_SEQ
                    if (currentRowPTCSeq == e.FocusedRowHandle)
                    {
                        if (newFocusRow == rowHandle)
                            return;
                        // Change the focused row handle to the matching row
                        newFocusRow = rowHandle;
                        gridView.FocusedRowHandle = rowHandle;
                        gridView.RefreshRow(prevFocusRow);
                        gridView.RefreshRow(newFocusRow);
                        break; // Exit the loop once a match is found
                    }
                }
            }
        }

        private void _view_ShapeTypeChangedEvent(object sender, EventArgs e)
        {
            var gridView = _view.resultListGridView;

            //GridView CheckBox 선택 여부 확인
            if (gridView.GetSelectedRows().Length > 0)
            {
                // Msg
                var result = XtraMessageBox.Show("Do you want to change the shape of the selected particle?", "notice", MessageBoxButtons.YesNo);

                if (result == DialogResult.Yes)
                {
                    // 선택된 BarEditItem의 값 가져오기
                    BarEditItem edit = _view.cbMaterialClass;
                    string selectedShapeDescription = edit.EditValue?.ToString();

                    if (string.IsNullOrEmpty(selectedShapeDescription))
                    {
                        XtraMessageBox.Show("No shape type has been selected.", "notice");
                        return;
                    }

                    // LookupEdit에서 DataSource를 가져와 selectedShapeDescription에 해당하는 CD 값을 찾기
                    RepositoryItemLookUpEdit lookupEdit = gridView.Columns["SHP_TYP"].ColumnEdit as RepositoryItemLookUpEdit;
                    var shapeCode = lookupEdit.DataSource as DataTable;

                    // shapeCode DataTable에서 CD_DESC_EN이 selectedShapeDescription인 행을 찾음
                    DataRow[] matchingRows = shapeCode.Select($"CD_DESC_EN = '{selectedShapeDescription}'");
                    if (matchingRows.Length > 0)
                    {
                        string selectedShapeCode = matchingRows[0]["CD"].ToString();

                        // 선택된 행의 SHP_TYP 값을 변경
                        foreach (int rowHandle in gridView.GetSelectedRows())
                        {
                            gridView.SetRowCellValue(rowHandle, "SHP_TYP", selectedShapeCode);
                        }

                        XtraMessageBox.Show("The shape type has been successfully changed.", "notice");
                    }
                    else
                    {
                        XtraMessageBox.Show("No matching shape type found.", "notice");
                    }
                }
            }
            else
            {
                XtraMessageBox.Show("No particle has been selected for the shape change.", "notice");
            }

        }
        private void _view_BarManagerItemClick(object sender, ItemClickEventArgs e)
        {
            // BarButtonItem Type 인 경우 실행
            if (e.Item.GetType() == typeof(BarButtonItem))
            {
                // Name: ShapeType 실행
                if (e.Item.Name.Contains("ShapeType"))
                {
                    BarButtonItem buttonItem = e.Item as BarButtonItem;
                    selectShapeType(buttonItem);
                }
            }
        }
        private void selectShapeType(BarButtonItem buttonItem)
        {
            //GridView CheckBox 선택 여부 확인
            var gridView = _view.resultListGridView;
            if (gridView.GetSelectedRows().Length > 0)
            {
                // Msg
                var result = XtraMessageBox.Show("Do you want to change the shape of the selected particle?", "notice", MessageBoxButtons.YesNo);

                if (result == DialogResult.Yes)
                {
                    // 선택된 BarEditItem의 값 가져오기
                    string selectedShapeDescription = buttonItem.Caption;
                    if (string.IsNullOrEmpty(selectedShapeDescription))
                    {
                        XtraMessageBox.Show("No shape type has been selected.", "notice");
                        return;
                    }

                    // LookupEdit에서 DataSource를 가져와 selectedShapeDescription에 해당하는 CD 값을 찾기
                    RepositoryItemLookUpEdit lookupEdit = gridView.Columns["SHP_TYP"].ColumnEdit as RepositoryItemLookUpEdit;
                    var shapeCode = lookupEdit.DataSource as DataTable;

                    // shapeCode DataTable에서 CD_DESC_EN이 selectedShapeDescription인 행을 찾음
                    DataRow[] matchingRows = shapeCode.Select($"CD_DESC_EN = '{selectedShapeDescription}'");

                    if (matchingRows.Length > 0)
                    {
                        string selectedShapeCode = matchingRows[0]["CD"].ToString();

                        // 선택된 행의 SHP_TYP 값을 변경
                        foreach (int rowHandle in gridView.GetSelectedRows())
                        {
                            gridView.SetRowCellValue(rowHandle, "SHP_TYP", selectedShapeCode);

                            // save
                            AnalysisDataModel model = new AnalysisDataModel();

                            string particleSeq = gridView.GetRowCellValue(rowHandle, "PTC_SEQ").ToString();
                            model.updateParticleResult(_view.fileSeq.ToString(), _view.anlySeq, _view.analyzeType, particleSeq, "SHP_TYP_CM", selectedShapeCode);
                        }
                    }
                    else
                    {
                        XtraMessageBox.Show("No matching shape type found.", "notice");
                    }
                }
            }
            else
            {
                XtraMessageBox.Show("No particle has been selected to change shape.", "notice");
            }
        }

        private void _view_selectParticleEvent(object sender, EventArgs e)
        {
            var gridView = _view.resultListGridView;
            var selectAngle = (OpenCvSharp.Rect)sender;

            if (selectAngle.Width > 0 && selectAngle.Height > 0)//if(!selectAngle.IsEmpty)
            {
                var dt_seq = _model.loadSelectParticleSeq(selectAngle, _view.analyzeType, _view.dataSeq.ToString(), _view.fileSeq.ToString(), _view.anlySeq);

                // Iterate through all rows to find a match
                for (int rowHandle = 0; rowHandle < gridView.DataRowCount; rowHandle++)
                {
                    // Get the value of PTC_SEQ for the current row as an int
                    int currentRowPTCSeq = Convert.ToInt32(gridView.GetRowCellValue(rowHandle, "PTC_SEQ"));

                    // dt_seq의 PTC_SEQ 컬럼 중 currentRowPTCSeq 값이 있는지 확인
                    bool isMatch = dt_seq.AsEnumerable().Any(row => Convert.ToInt32(row["PTC_SEQ"]) == currentRowPTCSeq);

                    if (isMatch)
                    {
                        // 일치하는 행을 선택하거나 필요한 작업 수행
                        gridView.SelectRow(rowHandle);
                    }
                }
            }
        }

        #endregion
        #region Grid Events
        private void _grid_RowCellClickEvent(object sender, RowCellClickEventArgs e)
        {
            if (e.Column.FieldName.Equals("COL_BTN"))
            {
                _grid_DoubleClickEvent(sender, e);
            }

            if (e.Column.FieldName.Equals("WIDTH") || e.Column.FieldName.Equals("LENGTH"))
                _view.editDataBarButton.Enabled = true;
            else
                _view.editDataBarButton.Enabled = false;
        }
        private void _grid_DoubleClickEvent(object sender, EventArgs e)
        {
            GridView gridView = sender as GridView;
            Point pt = _view.resultListGridControl.PointToClient(Control.MousePosition);
            GridHitInfo info = gridView.CalcHitInfo(pt);

            if (info.InRow || info.InRowCell)
            {
                _view.selectionChangedEvent(sender, e);
                FocuseRowRefresh(gridView);

                // 토큰 추가
                var rowData = gridView.GetDataRow(info.RowHandle);
                string pid = rowData.ItemArray[0].ToString();
                string tokenNm = $"PID {pid}";
                var point = _model.loadSeqLocation(_view.fileSeq.ToString(), GlobalVariable.anlySeq, _view.analyzeType, pid);
                var tokenEditProperties = _view.ParticleTokenEdit.Properties;
                TokenManager.AddToken(_view.ParticleTokenEdit, point, tokenNm);
            }
        }
        private void _grid_SelectionChangedEvent(object sender, SelectionChangedEventArgs e)
        {
            GridView gridView = sender as GridView;
            int selectedCount = gridView.GetSelectedRows().Count();
            if (selectedCount > 0)
            {
                _view.mergeParticleBarButton.Enabled = true;
                _view.deleteParticleBarButton.Enabled = true;
                _view.shapeTypeMenu.Enabled = true;
            }
            else
            {
                _view.mergeParticleBarButton.Enabled = false;
                _view.deleteParticleBarButton.Enabled = false;
                _view.shapeTypeMenu.Enabled = false;
            }
        }
        private void _grid_ColumnFilterChangedEvent(object sender, EventArgs e)
        {
            _view.columnFilterChangedEvent(sender, e);
        }

        private void _grid_CellValueChanged(object sender, CellValueChangedEventArgs e)
        {            
            if(e.Column.FieldName == "ANNOTATION")
            {
                //데이터 저장                
                var grid = sender as GridView;
                var dataRow = grid.GetFocusedDataRow();
                if(dataRow != null)
                {
                    _model.updateParticleAnnotation(_view.fileSeq.ToString(), _view.analyzeType, dataRow);
                }

            }
        }

        private void _grid_RowCellDrawEvent(object sender, RowCellCustomDrawEventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Row Cell Draw");
            BandedGridView view = sender as BandedGridView;

            // 입자 색상 처리
            if (e.Column.FieldName == "CLS_NM")
            {
                string hex;
                try { hex = ((DataRow)_dt_cdmst.Select($"CD='{e.DisplayText}'")[0])["ATTR1"].ToString(); } catch { return; }
                e.Appearance.BackColor = new ChartHelper().convertHexToRgb(hex);
                e.Appearance.ForeColor = new ChartHelper().backgroundHexToForeColor(hex);
            }

            // Row 강조 처리
            if (e.RowHandle == prevFocusRow)
            {
                if (e.Column.FieldName != "CLS_NM")
                    e.Appearance.BackColor = SkinHelper.getSkinColor(SkinColorType.Paint_High); //e.Appearance.BackColor = Color.White;
            }
            else if (e.RowHandle == newFocusRow)
            {
                if (e.Column.FieldName != "CLS_NM")
                    e.Appearance.BackColor = SkinHelper.getSkinColor(SkinColorType.Accent_Brush_Light); //e.Appearance.BackColor = Color.Yellow;
            }
        }
        private void _grid_ColumnHeaderSizeableEvent(object sender, BandHeaderCustomDrawEventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Column Header Sizeable");
            // band size 조절
            BandedGridView grid = sender as BandedGridView;
            int totalWidth = grid.GridControl.ClientSize.Width;
            double[] widthColumns = new double[] { 25, 40, 55, 55, 35, 50, 50, 45, 40, 40, 40, 30, 75, 25 };
            for (int col = 0; col < grid.Columns.Count; col++)
            {
                grid.Columns[col].Width = (int)(totalWidth * (widthColumns[col] / widthColumns.Sum()));
            }

            // checkbox band caption 삭제
            if (e != null)
            {
                if (e.Band != null && e.Band.Caption == "Selection")
                    e.Info.Caption = "";
            }
        }
        #endregion
        #region Business Logic
        private void showResultGrid()
        {
            // BandedGridView 생성 및 설정
            _view.bandedGridView = new BandedGridView(_view.resultListGridControl);
            _view.resultListGridControl.MainView = _view.bandedGridView;
            _view.resultListGridControl.ViewCollection.Add(_view.bandedGridView);

            // 분석 데이터 load
            DataTable dt_result = _model.loadParticleResult(_view.analyzeType, _view.dataSeq, _view.fileSeq, _view.anlySeq, _view.materialName, _view.isEditable);
            _view.bandedGridView.Columns.Clear();
            _view.resultListGridControl.DataSource = dt_result;

            // 다시 GridView에 입력
            _view.resultListGridView = _view.bandedGridView;
            _view.resultListGridControl.MainView = _view.resultListGridView;

            // GridView 디자인 설정
            setGridDesign();

            // BandedGridView 설정
            setGridBandColumn(_view.bandedGridView);

            // 편집권한 설정
            if (_view.isEditable == true)
            {
                addGridCheckColumn(); // CheckBox 컬럼 추가
                addGridComboColumn(); // ComboBox 아이템 추가
                addGridButonColumn(_view.bandedGridView, gridBandShape); // Button 컬럼 추가

                // Grid 이벤트
                _view.bandedGridView.RowCellClick += _grid_RowCellClickEvent;
                //_view.bandedGridView.DoubleClick += _grid_DoubleClickEvent;
                _view.bandedGridView.SelectionChanged += _grid_SelectionChangedEvent;
                _view.bandedGridView.ColumnFilterChanged += _grid_ColumnFilterChangedEvent;
                _view.bandedGridView.CellValueChanged += _grid_CellValueChanged;
            }

            // Grid Draw 이벤트
            _view.bandedGridView.CustomDrawCell += _grid_RowCellDrawEvent;
            _view.bandedGridView.CustomDrawBandHeader += _grid_ColumnHeaderSizeableEvent;
            //_view.bandedGridView.CustomRowCellEdit += _view_RowCellEditEvent;

            _grid_ColumnHeaderSizeableEvent(_view.bandedGridView, null);
        }
        private void setGridDesign()
        {
            GridView gridView = _view.resultListGridView;

            // gridview design
            Helpers.UI.GridManager.gridDesign(gridView);

            // 단계에 따른 셀 변경여부 처리
            if (_view.isEditable == true)
            {
                Helpers.UI.GridManager.editGridColumn(gridView, "CLS_NM");
                Helpers.UI.GridManager.editGridColumn(gridView, "SHP_TYP");
                Helpers.UI.GridManager.editGridColumn(gridView, "ANNOTATION");
            }

            // editGridDesign Font 설정
            foreach (DevExpress.Utils.AppearanceObject ap in gridView.Appearance)
                ap.Font = new System.Drawing.Font("Consolas", 9);

            gridView.Appearance.HeaderPanel.Font = new System.Drawing.Font("Consolas", 8);
        }
        GridBand gridBandDefault = new GridBand();
        GridBand gridBandShape = new GridBand();
        private void setGridBandColumn(BandedGridView bandedGridView)
        {
            GridView gridView = _view.resultListGridView;

            // GridControlBand 선언
            BandedGridColumn columnMatchSeq = (BandedGridColumn)bandedGridView.Columns["PTC_SEQ"];
            BandedGridColumn columnMatchCls = (BandedGridColumn)bandedGridView.Columns["CLS_NM"];
            BandedGridColumn columnMatchCentX = (BandedGridColumn)bandedGridView.Columns["CENT_X"];
            BandedGridColumn columnMatchCentY = (BandedGridColumn)bandedGridView.Columns["CENT_Y"];
            BandedGridColumn columnMatchSize = (BandedGridColumn)bandedGridView.Columns["SIZE"];
            BandedGridColumn columnMatchArea = (BandedGridColumn)bandedGridView.Columns["AREA"];
            BandedGridColumn columnMatchLength = (BandedGridColumn)bandedGridView.Columns["LENGTH"];
            BandedGridColumn columnMatchWidth = (BandedGridColumn)bandedGridView.Columns["WIDTH"];
            BandedGridColumn columnMatchMax = (BandedGridColumn)bandedGridView.Columns["MATCH_MAX"];
            BandedGridColumn columnMatchMin = (BandedGridColumn)bandedGridView.Columns["MATCH_MIN"];
            BandedGridColumn columnMatchAvg = (BandedGridColumn)bandedGridView.Columns["MATCH_AVG"];
            BandedGridColumn columnShapeType = (BandedGridColumn)bandedGridView.Columns["SHP_TYP"];
            BandedGridColumn columnRemark = (BandedGridColumn)bandedGridView.Columns["ANNOTATION"];

            gridBandDefault = new GridBand();
            gridBandDefault.Caption = "";
            gridBandDefault.Columns.Add(columnMatchSeq);
            gridBandDefault.Columns.Add(columnMatchCls);
            bandedGridView.Bands.Add(gridBandDefault);

            GridBand gridBandLocation = new GridBand();
            gridBandLocation.Caption = "Coordinates";
            gridBandLocation.Columns.Add(columnMatchCentX);
            gridBandLocation.Columns.Add(columnMatchCentY);
            bandedGridView.Bands.Add(gridBandLocation);

            GridBand gridBandSize = new GridBand();
            gridBandSize.Caption = "Measurement";
            gridBandSize.Columns.Add(columnMatchSize);
            gridBandSize.Columns.Add(columnMatchArea);
            gridBandSize.Columns.Add(columnMatchLength);
            gridBandSize.Columns.Add(columnMatchWidth);
            bandedGridView.Bands.Add(gridBandSize);

            GridBand gridBandMatch = new GridBand();
            gridBandMatch.Caption = "Matching ratio";
            gridBandMatch.Columns.Add(columnMatchMax);
            gridBandMatch.Columns.Add(columnMatchMin);
            gridBandMatch.Columns.Add(columnMatchAvg);
            bandedGridView.Bands.Add(gridBandMatch);

            gridBandShape = new GridBand();
            gridBandShape.Caption = "";
            gridBandShape.Columns.Add(columnShapeType);
            gridBandShape.Columns.Add(columnRemark);
            bandedGridView.Bands.Add(gridBandShape);

            // GridBand Design
            gridBandDefault.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gridBandLocation.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gridBandSize.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gridBandMatch.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            gridBandShape.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

            gridBandDefault.AppearanceHeader.Font = new System.Drawing.Font("Consolas", 8);
            gridBandLocation.AppearanceHeader.Font = new System.Drawing.Font("Consolas", 8);
            gridBandSize.AppearanceHeader.Font = new System.Drawing.Font("Consolas", 8);
            gridBandMatch.AppearanceHeader.Font = new System.Drawing.Font("Consolas", 8);
            gridBandShape.AppearanceHeader.Font = new System.Drawing.Font("Consolas", 8);

            // grid type
            gridView.Columns[0].Caption = "PID";
            gridView.Columns[1].Caption = "Material";
            gridView.Columns[2].Caption = "Cent.X (㎛)";
            gridView.Columns[3].Caption = "Cent.Y (㎛)";
            gridView.Columns[4].Caption = "Size (px)";
            gridView.Columns[5].Caption = "Area (㎛²)";
            gridView.Columns[6].Caption = "Length (㎛)";
            gridView.Columns[7].Caption = "Width (㎛)";
            gridView.Columns[8].Caption = "Max";
            gridView.Columns[9].Caption = "Min";
            gridView.Columns[10].Caption = "Avg";
            gridView.Columns[11].Caption = "Shape";
            gridView.Columns[12].Caption = "Annotation";


            columnMatchSeq.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center;
            columnMatchCls.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center;
            columnMatchCentX.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center;
            columnMatchCentY.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center;
            columnMatchSize.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center;
            columnMatchArea.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center;
            columnMatchLength.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center;
            columnMatchWidth.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center;
            columnMatchMax.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center;
            columnMatchMin.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center;
            columnMatchAvg.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center;
            columnShapeType.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center;
            columnRemark.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center;

            columnMatchSeq.Visible = true;
            columnMatchCls.Visible = true;
            columnMatchCentX.Visible = true;
            columnMatchCentY.Visible = true;
            columnMatchSize.Visible = true;
            columnMatchArea.Visible = true;
            columnMatchLength.Visible = true;
            columnMatchWidth.Visible = true;
            columnMatchMax.Visible = true;
            columnMatchMin.Visible = true;
            columnMatchAvg.Visible = true;
            columnShapeType.Visible = true;
            columnRemark.Visible = true;

            gridView.Columns[2].DisplayFormat.FormatType = FormatType.Numeric;
            gridView.Columns[3].DisplayFormat.FormatType = FormatType.Numeric;
            gridView.Columns[4].DisplayFormat.FormatType = FormatType.Numeric;
            gridView.Columns[5].DisplayFormat.FormatType = FormatType.Numeric;
            gridView.Columns[6].DisplayFormat.FormatType = FormatType.Numeric;
            gridView.Columns[7].DisplayFormat.FormatType = FormatType.Numeric;
            gridView.Columns[8].DisplayFormat.FormatType = FormatType.Numeric;
            gridView.Columns[9].DisplayFormat.FormatType = FormatType.Numeric;
            gridView.Columns[10].DisplayFormat.FormatType = FormatType.Numeric;
            gridView.Columns[2].DisplayFormat.FormatString = "#,##0.0";
            gridView.Columns[3].DisplayFormat.FormatString = "#,##0.0";
            gridView.Columns[4].DisplayFormat.FormatString = "#,##0";
            gridView.Columns[5].DisplayFormat.FormatString = "#,##0.0";
            gridView.Columns[6].DisplayFormat.FormatString = "#,##0.0";
            gridView.Columns[7].DisplayFormat.FormatString = "#,##0.0";
            gridView.Columns[8].DisplayFormat.FormatString = "#,##0.000";
            gridView.Columns[9].DisplayFormat.FormatString = "#,##0.000";
            gridView.Columns[10].DisplayFormat.FormatString = "#,##0.000";

            // Filter 소수점 설정
            GridManager.setFormatColumnFilter(gridView, gridView.Columns[2], "F1");
            GridManager.setFormatColumnFilter(gridView, gridView.Columns[3], "F1");
            GridManager.setFormatColumnFilter(gridView, gridView.Columns[4], "F0");
            GridManager.setFormatColumnFilter(gridView, gridView.Columns[5], "F1");
            GridManager.setFormatColumnFilter(gridView, gridView.Columns[6], "F1");
            GridManager.setFormatColumnFilter(gridView, gridView.Columns[7], "F1");
            GridManager.setFormatColumnFilter(gridView, gridView.Columns[8], "F3");
            GridManager.setFormatColumnFilter(gridView, gridView.Columns[9], "F3");
            GridManager.setFormatColumnFilter(gridView, gridView.Columns[10], "F3");
        }

        private void addGridCheckColumn()
        {
            GridView gridView = _view.resultListGridView;

            // CheckBox 컬럼 추가
            gridView.OptionsSelection.MultiSelect = true;
            //gridView.OptionsSelection.MultiSelectMode = GridMultiSelectMode.CheckBoxRowSelect;
            gridView.OptionsSelection.MultiSelectMode = _view.isEditable ? GridMultiSelectMode.CheckBoxRowSelect : GridMultiSelectMode.CellSelect;
            gridView.OptionsSelection.CheckBoxSelectorColumnWidth = 30;
            gridView.OptionsSelection.ShowCheckBoxSelectorInColumnHeader = DevExpress.Utils.DefaultBoolean.True;
        }
        private void addGridComboColumn()
        {
            GridView gridView = _view.resultListGridView;

            // Meterial 컬럼을 ComboBox로 변경
            GridColumn materialColumn = gridView.Columns["CLS_NM"];
            materialColumn.ColumnEdit = new RepositoryItemComboBox();

            _view.materialComboEdit = gridView.Columns["CLS_NM"].ColumnEdit as RepositoryItemComboBox;
            var metrialCode = _model.loadMaterialCode();
            string[] comboItem = new string[metrialCode.Rows.Count];
            for (int row = 0; row < metrialCode.Rows.Count; row++)
            {
                comboItem[row] = metrialCode.Rows[row]["CD"].ToString();
            }
            _view.materialComboEdit.Items.AddRange(comboItem);

            // 이벤트 설정
            _view.materialComboEdit.EditValueChanged += ComboBoxEdit_EditValueChanged;

            // Shape 컬럼을 ComboBox로 변경
            GridColumn shapeColumn = gridView.Columns["SHP_TYP"];
            shapeColumn.ColumnEdit = new RepositoryItemLookUpEdit();

            // 데이터 바인딩
            _view.shapeLookupEdit = gridView.Columns["SHP_TYP"].ColumnEdit as RepositoryItemLookUpEdit;
            var shapeCode = _model.loadShapeCode();
            _view.shapeLookupEdit.DataSource = shapeCode;
            _view.shapeLookupEdit.ValueMember = "CD";
            //_view.shapeLookupEdit.DisplayMember = "CD_DESC_EN";
            _view.shapeLookupEdit.DisplayMember = "CD";

            // 디자인 설정
            _view.shapeLookupEdit.PopulateColumns();
            _view.shapeLookupEdit.ShowHeader = false;
            _view.shapeLookupEdit.Columns[0].Visible = false;

            // 이벤트 설정
            _view.shapeLookupEdit.EditValueChanged += LookuUpEdit_EditValueChanged;
        }
        private void addGridButonColumn(BandedGridView bandedGridView, GridBand gridBand = null)
        {
            GridView gridView = _view.resultListGridView;

            // Button 컬럼 추가
            BandedGridColumn bandedGridButtonColumn = new BandedGridColumn();
            bandedGridButtonColumn.ColumnEdit = _view.gridButtonEdit;

            bandedGridButtonColumn.FieldName = "COL_BTN";
            bandedGridButtonColumn.Caption = " ";
            bandedGridButtonColumn.Visible = true;

            // GridButtonEdit
            _view.gridButtonEdit = new DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit();
            _view.gridButtonEdit.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor;
            _view.gridButtonEdit.Buttons.Clear();
            _view.gridButtonEdit.Buttons.Add(new DevExpress.XtraEditors.Controls.EditorButton());
            _view.gridButtonEdit.Buttons[0].Kind = DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph;
            _view.gridButtonEdit.Buttons[0].ImageOptions.SvgImage = Properties.Resources.ChartType_SwiftPlot;
            _view.gridButtonEdit.Buttons[0].ImageOptions.SvgImageSize = new Size(16, 16);
            _view.gridButtonEdit.Buttons[0].Tag = "Spectrum";
            _view.gridButtonEdit.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor;

            if (gridBand != null)
            {
                gridBand.Columns.Add(bandedGridButtonColumn);
            }
            else
            {
                bandedGridView.Columns.AddField("BTN");
                GridBand gridBandButon = new GridBand();
                gridBandButon.Caption = " ";
                gridBandButon.Columns.Add(bandedGridButtonColumn);
                bandedGridView.Bands.Add(gridBandButon);
            }

            bandedGridView.OptionsBehavior.EditorShowMode = EditorShowMode.Default;
            bandedGridView.OptionsBehavior.EditingMode = GridEditingMode.Default;
        }

        private bool visibleEditHistory()
        {
            return new AnalysisResultDetectedModel().isEditParticleResult(_view.analyzeType, GlobalVariable.dataSeq, _view.fileSeq.ToString(), GlobalVariable.anlySeq);
        }

        private void InitHistogramChart()
        {
            _view.histogramChart.Controls.Clear();
            _view.histogramChart.Series.Clear();
            _view.histogramChart.Titles.Clear();
            
            System.Data.DataTable table = _model.loadHistogramData(_view.analyzeType, _view.dataSeq, _view.fileSeq, _view.anlySeq, _view.materialName);
            new ChartHelper().InitHistogramChart(_view.histogramChart, table, Convert.ToDouble(_view.sizeRange.EditValue), _view.subTitle);
            /*
            if (table != null && table.Rows.Count > 0)
            {
                // Histogram
                DevExpress.XtraCharts.Series histogram = new DevExpress.XtraCharts.Series("Histogram", ViewType.Bar);
                histogram.ArgumentDataMember = "SIZE";
                SideBySideBarSeriesView view = histogram.View as SideBySideBarSeriesView;
                view.Border.Visibility = DevExpress.Utils.DefaultBoolean.True;
                view.BarWidth = 1;
                _view.histogramChart.Series.Add(histogram);
                histogram.DataSource = table;

                // Distribution
                DevExpress.XtraCharts.Series line = new DevExpress.XtraCharts.Series("Distribution", ViewType.Spline);
                var dfColumn = table.Rows
                    .Cast<DataRow>()
                    .Skip(1)
                    .Select(row => row.Field<double?>("SIZE"))
                    .Where(value => value.HasValue)
                    .Select(value => value.Value)
                    .ToList();
                if (dfColumn.Count() == 0)
                    return;

                double stdDev = Statistics.StandardDeviation(dfColumn);
                //double dataMin = dfColumn.Min();
                //double dataMax = dfColumn.Max();
                double unit = Convert.ToDouble(_view.sizeRange.EditValue);
                double dataMin = dfColumn.Min() - (dfColumn.Min() % unit);
                double dataMax = dfColumn.Max() - (dfColumn.Max() % unit) + unit;
                double center = dfColumn.Average();
                Normal normDist;
                if (!double.IsNaN(stdDev))
                    normDist = new Normal(center, stdDev);
                else
                    normDist = new Normal(center, 0);
                var xData = GenerateLinearSpace(dataMin, dataMax, 100);
                var yData = xData.Select(val => normDist.Density(val)).ToList();
                for (int row = 0; row < yData.Count(); row++)
                {
                    string x = xData[row].ToString();
                    string y = yData[row].ToString();
                    line.Points.Add(new SeriesPoint(x, y));
                }
                _view.histogramChart.Series.AddRange(new DevExpress.XtraCharts.Series[] { line });

                // Chart design
                XYDiagram diagram = (XYDiagram)_view.histogramChart.Diagram;
                chartDesign(_view.histogramChart, _view.subTitle);
                diagramDesign(diagram, table);
                distributionDesign(diagram, line, table);
            }*/
        }
        /*
        private void chartDesign(ChartControl chart, string subTitle)
        {
            // chart design
            chart.CrosshairEnabled = DevExpress.Utils.DefaultBoolean.False;
            chart.PaletteName = GlobalVariable.defaultChartPalette;

            // legend design
            chart.Legend.Visibility = DevExpress.Utils.DefaultBoolean.True;
            new ChartHelper().setChartLegendDesign(chart.Legend);

            // chart title
            ChartTitle chartTitle1 = new ChartTitle();
            //chartTitle1.Text = "Histograms showing the number of substances by size";
            chartTitle1.Text = $"[{subTitle}] - Histogram & distribution for particle length";
            chartTitle1.Alignment = StringAlignment.Center;
            chartTitle1.Dock = ChartTitleDockStyle.Top;
            chartTitle1.Font = new Font("Arial", 12, FontStyle.Bold);
            chart.Titles.Add(chartTitle1);
        }
        private void diagramDesign(XYDiagram diagram, DataTable data)
        {
            double unit = Convert.ToDouble(_view.sizeRange.EditValue);
            double maxVal = double.Parse(data.Select().Max(x => x.ItemArray[0]).ToString());
            double minVal = double.Parse(data.Select().Min(x => x.ItemArray[0]).ToString());

            //XYDiagram diagram = (XYDiagram)_view.histogramChart.Diagram;
            diagram.AxisX.Visibility = DevExpress.Utils.DefaultBoolean.True;
            diagram.AxisX.WholeRange.MinValue = minVal - (minVal % unit);
            diagram.AxisX.WholeRange.MaxValue = maxVal - (maxVal % unit) + unit;
            diagram.AxisX.WholeRange.SideMarginsValue = 1;
            diagram.AxisX.NumericScaleOptions.AggregateFunction = AggregateFunction.Histogram;
            diagram.AxisX.NumericScaleOptions.ScaleMode = ScaleMode.Interval;
            diagram.AxisX.NumericScaleOptions.IntervalOptions.DivisionMode = IntervalDivisionMode.Width;
            diagram.AxisX.NumericScaleOptions.IntervalOptions.Width = unit;
            diagram.AxisX.NumericScaleOptions.IntervalOptions.GridLayoutMode = GridLayoutMode.GridAndLabelShifted;
            //diagram.AxisX.NumericScaleOptions.IntervalOptions.Pattern = "{OB}{A1:F1}, {A2:F1}{CB}";
            diagram.AxisX.NumericScaleOptions.IntervalOptions.Pattern = "{A1:F0}-{A2:F0}";
        }
        private void distributionDesign(XYDiagram diagram, DevExpress.XtraCharts.Series line, DataTable data)
        {
            double unit = Convert.ToDouble(_view.sizeRange.EditValue);
            double maxVal = double.Parse(data.Select().Max(x => x.ItemArray[0]).ToString());
            double minVal = double.Parse(data.Select().Min(x => x.ItemArray[0]).ToString());
            int count = data.Rows.Count;

            LineSeriesView lineView = (LineSeriesView)line.View;
            lineView.AggregateFunction = SeriesAggregateFunction.None;
            diagram.SecondaryAxesX.Clear();
            diagram.SecondaryAxesY.Clear();
            diagram.AxisX.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
            diagram.AxisX.Title.Alignment = StringAlignment.Center;
            diagram.AxisX.Title.Text = "Length (㎛)";
            diagram.AxisX.Title.Font = new Font("Arial", 9f);
            diagram.AxisY.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
            diagram.AxisY.Title.Alignment = StringAlignment.Center;
            diagram.AxisY.Title.Text = "Frequency";
            diagram.AxisY.Title.Font = new Font("Arial", 9f);
            diagram.AxisY.GridLines.Visible = false;
            diagram.AxisY.Label.TextPattern = "{V:F0}"; // 정수표시

            lineView.Color = Color.Red;

            NumericScaleOptions yAxisOptions = diagram.AxisY.NumericScaleOptions;
            yAxisOptions.GridSpacing = 0.5;
            SecondaryAxisY secondaryAxisY = new SecondaryAxisY();
            diagram.SecondaryAxesY.Add(secondaryAxisY);
            lineView.AxisY = secondaryAxisY;

            SecondaryAxisX secondaryAxisX = new SecondaryAxisX();
            diagram.SecondaryAxesX.Add(secondaryAxisX);
            secondaryAxisX.WholeRange.MinValue = minVal - (minVal % unit);
            secondaryAxisX.WholeRange.MaxValue = maxVal - (maxVal % unit) + unit;
            secondaryAxisX.WholeRange.SideMarginsValue = unit / 2;
            secondaryAxisX.NumericScaleOptions.IntervalOptions.Count = count; // table.Rows.Count
            secondaryAxisX.NumericScaleOptions.IntervalOptions.DivisionMode = IntervalDivisionMode.Width;
            secondaryAxisX.NumericScaleOptions.IntervalOptions.Width = 1;
            secondaryAxisX.NumericScaleOptions.IntervalOptions.GridLayoutMode = GridLayoutMode.GridAndLabelCentered;
            //secondaryAxisX.NumericScaleOptions.IntervalOptions.Pattern = "{A1:F0}-{A2:F0}";
            secondaryAxisX.Visibility = DevExpress.Utils.DefaultBoolean.False;
            lineView.AxisX = secondaryAxisX;
        }
        private double[] GenerateLinearSpace(double min, double max, int num)
        {
            double[] linspace = new double[num];
            double step = (max - min) / (num - 1);
            for (int i = 0; i < num; i++)
            {
                linspace[i] = min + step * i;
            }
            return linspace;
        }*/
        #endregion
    }
}
