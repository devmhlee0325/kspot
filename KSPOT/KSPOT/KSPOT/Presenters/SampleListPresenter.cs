using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using KSPOT.Views.Abstract;
using KSPOT.Views.Concrete;
using KSPOT.Models;
using System.Windows.Forms;
using System.Data;
using KSPOT.Helpers;
using MathNet.Numerics.Statistics;
using MathNet.Numerics.Distributions;
using MathNet.Numerics;
using DevExpress.XtraCharts;
using System.Drawing;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Tile;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Localization;
using DevExpress.XtraEditors.Controls;
using CustomLocalization;
using DevExpress.XtraBars;
using DevExpress.XtraEditors;

namespace KSPOT.Presenters
{
    class SampleListPresenter
    {
        private readonly ISampleListView _view;
        internal SampleListModel _model;

        private AnalysisResultDetectedView _resultDetectedView;
        public SampleListPresenter(ISampleListView view)
        {
            _view = view;

            try
            {
                DevExpressHelper.Loading.Open();
                Setup();
                WireViewEvents();
            }
            catch (Exception ex) { LogSingleton.Instance.Log(LogLevel.Warning, LogNumber.SamplePresenter.ToInteger(), ex); }
            finally { DevExpressHelper.Loading.Close(); }

            // Use custom localizer
            GridLocalizer.Active = new CustomGridLocalizer();
        }

        #region Settings
        private void Setup()
        {
            InstanceSetting();
        }

        private void InstanceSetting()
        {
            _model = new SampleListModel();
        }
        #endregion

        #region Events
        private void WireViewEvents()
        {
            // ProjectList Event
            _view.LoadView += _view_LoadView;
            _view.btnAddClickEvent += _view_btnAddClickEvent;
            _view.btnUpdateClickEvent += _view_btnUpdateClickEvent;
            _view.btnDeleteClickEvent += _view_btnDeleteClickEvent;
            _view.btnHistogramClickEvent += _view_btnHistogramClickEvent;
            _view.gridRowClickEvent += _view_gridRowClickEvent;
            _view.dataTileClickEvent += _view_dataTileClickEvent;
            _view.UpdateLoadDateTime += _view_UpdateLoadDateTime;
            _view.gridCustomDrawRowIndicator += _view_CustomDrawRowIndicatorEvent;
            _view.gridCustomDrawCellEvent += _view_GridCustomDrawCellEvent;
        }
        private void _view_LoadView(object sender, EventArgs e)
        {
            // GridView Design
            _view.sampleListGridView.IndicatorWidth = 30;
            _view.sampleListGridView.OptionsFind.FindNullPrompt = "Enter the sample name to search";
        }
        private void _view_btnAddClickEvent(object sender, EventArgs e)
        {
            int dataCount = _model.loadSampleListCount();
            if (Helpers.License.LicenseAuthManager.isEnableAddSample(dataCount) == false)
                return;

            showProjectSetting(_view.themeSeq);
        }
        private void _view_btnUpdateClickEvent(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (_view.sampleListGridView.RowCount > 0)
            {
                string sampleSeq = _view.sampleListGridView.GetFocusedRowCellValue("DATA_SEQ").ToString();
                showProjectSetting(_view.themeSeq, sampleSeq);
            }
        }
        private void _view_btnDeleteClickEvent(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (_view.sampleListGridView.RowCount > 0)
            {
                string sampleSeq = _view.sampleListGridView.GetFocusedRowCellValue("DATA_SEQ").ToString();
                DialogResult dr = XtraMessageBox.Show("All data related to this data will be deleted.\nDo you want to continue?", "notice", MessageBoxButtons.YesNo);
                if (dr == DialogResult.No)
                    return;
                else
                {
                    // delete project, particle
                    _model.deleteData(sampleSeq);

                    // delete folder
                    Helpers.DialogManager.deleteDirectory(GlobalVariable.ENVI_DIR, sampleSeq);
                    Helpers.DialogManager.deleteDirectory(GlobalVariable.REPORT_DIR, sampleSeq);

                    initializeProjectListGridControl();
                    initializeDataInfoGridControl();
                    initializeAnalysisResultDetectedView();
                }
            }
        }
        private void _view_btnHistogramClickEvent(object sender, ItemClickEventArgs e)
        {
            if (_view.sampleListGridView.RowCount > 0)
            {
                var histoView = new AllSampleHistogramView(_view.themeSeq);
                histoView.ShowDialog();
            }
            else
                XtraMessageBox.Show("There are no samples to histogram.", "notice");
        }
        private void _view_gridRowClickEvent(object sender, RowClickEventArgs e)
        {
            var gridView = sender as GridView;
            if (gridView.RowCount > 0)
            {
                initializeDataInfoGridControl();
                AnalysisResultDataUpdate();
            }
        }

        private void _view_dataTileClickEvent(object sender, TileViewItemClickEventArgs e)
        {
            var getRow = _view.dataListTileView.GetDataRow(_view.dataListTileView.FocusedRowHandle);
            if (getRow == null)
                getRow = _view.dataListTileView.GetDataRow(0);

            AnalyzeType analType = AnalyzeType.Total;
            string anlySeq = getRow.ItemArray[1].ToString();
            string type = getRow.ItemArray[4].ToString();
            if (type == AnalyzeType.AI.ToString())
                analType = AnalyzeType.AI;
            if (type == AnalyzeType.PS.ToString())
                analType = AnalyzeType.PS;

            AnalysisResultDataUpdate(anlySeq, analType);
        }

        private void _view_UpdateLoadDateTime(object sender, EventArgs e)
        {
            updateDataLoadDate();
        }

        private void _view_CustomDrawRowIndicatorEvent(object sender, RowIndicatorCustomDrawEventArgs e)
        {
            if (e.RowHandle >= 0)
            {
                e.Info.DisplayText = e.RowHandle.ToString();
            }
        }

        private void _view_GridCustomDrawCellEvent(object sender, RowCellCustomDrawEventArgs e)
        {
            // 예외처리
            if (e.CellValue == null)
                return;

            if (e.Column.FieldName == "IS_ANLY")
            {
                // Get the cell value
                Int32.TryParse(e.CellValue.ToString(), out int cellValue);

                // Determine image and text based on cell value
                Image image = null;
                string text = "";
                switch (cellValue)
                {
                    case (int)AnalyzeState.GREEN:
                        image = Properties.Resources.circle_green_fill; // Replace with your actual image
                        text = AnalyzeState.GREEN.ToDescription();
                        break;
                    case (int)AnalyzeState.RED:
                        image = Properties.Resources.circle_red; // Replace with your actual image
                        text = AnalyzeState.RED.ToDescription();
                        break;
                    default:
                        image = Properties.Resources.circle_gray_fill; // Fallback image if needed
                        text = AnalyzeState.GRAY.ToDescription();
                        break;
                }
                if (image != null)
                {
                    // Draw the image
                    e.Graphics.DrawImage(image, e.Bounds.X + 4, e.Bounds.Y + 4, 16, 16);

                    // Draw the text next to the image
                    e.Appearance.DrawString(e.Cache, text,
                        new Rectangle(e.Bounds.X + 25, e.Bounds.Y, e.Bounds.Width - 25, e.Bounds.Height));

                    e.Handled = true; // Indicate that you have handled the draw
                }
            }
        }
        //private void _view_GridCustomDrawCellEvent(object sender, RowCellCustomDrawEventArgs e)
        //{
        //    // 예외처리
        //    if (e.CellValue == null)
        //        return;

        //    if (e.Column.FieldName == "IS_ANLY")
        //    {
        //        // Get the cell value
        //        //int cellValue = (int)e.CellValue;
        //        Int32.TryParse(e.CellValue.ToString(), out int cellValue);

        //        // Determine image and text based on cell value
        //        Color borderColor = Color.Transparent;
        //        string text = "";
        //        switch (cellValue)
        //        {
        //            case 1:
        //                borderColor = Color.Lime; // Color for value 1
        //                text = "Completed";
        //                break;
        //            case 2:
        //                borderColor = Color.OrangeRed; // Color for value 2
        //                text = "No analyzed";
        //                break;
        //            default:
        //                borderColor = Color.Gray; // Default color
        //                text = "Unknown";
        //                break;
        //        }

        //        // Calculate the position and size of the circle
        //        int circleDiameter = 15; // Diameter of the circle
        //        int padding = 5; // Padding between circle and text
        //        int x = e.Bounds.X + padding; // X position of the circle
        //        int y = e.Bounds.Y + (e.Bounds.Height - circleDiameter) / 2; // Y position of the circle
        //        Rectangle circleRect = new Rectangle(x, y, circleDiameter, circleDiameter);

        //        if (cellValue == 2)
        //        {
        //            // Draw the circle with only border
        //            using (Pen borderPen = new Pen(borderColor, 2)) // Pen with border color and width
        //                e.Graphics.DrawEllipse(borderPen, circleRect);
        //        }
        //        else
        //        {
        //            // Draw the circle
        //            e.Graphics.FillEllipse(new SolidBrush(borderColor), circleRect);
        //        }

        //        // Draw the text next to the circle
        //        Rectangle textRect = new Rectangle(e.Bounds.X + circleDiameter + padding * 2, e.Bounds.Y, e.Bounds.Width - circleDiameter - padding * 3, e.Bounds.Height);
        //        e.Appearance.DrawString(e.Cache, text, textRect);
        //        e.Handled = true; // Indicate that you have handled the draw
        //    }
        //}
        #endregion

        internal void initializeLoadView()
        {
            // load
            initializeProjectListGridControl();
            initializeDataInfoGridControl();
            initializeAnalysisResultDetectedView();
            updateProjectLoadDate();
        }
        private void updateProjectLoadDate()
        {
            _model.updateProjectLoadDate(_view.themeSeq);
        }

        private void updateDataLoadDate()
        {
            _model.updateDataLoadDate(_view.themeSeq, GlobalVariable.dataSeq);
        }
        internal void initializeAnalysisResultDetectedView(AnalyzeType type = AnalyzeType.Total)
        {
            // 초기화
            _view.gridPanel.Controls.Clear();

            // data sequence
            int sampleSeq = findSampleSequence();

            // anlayze type
            type = findAanalyzeType(type);

            // anlayze sequence
            string anlySeq = findAnalyzeSequence();

            _resultDetectedView = new AnalysisResultDetectedView(type, sampleSeq, anlySeq) { isEditable = false };
            if(_view.sampleListGridView.RowCount > 0)
                _resultDetectedView.subTitle = _view.sampleListGridView.GetFocusedRowCellValue("DATA_NM").ToString();
            //_resultDetectedView.ParticleTokenEdit.Visible = false;
            //_resultDetectedView.resultListGridControl.Height += 45;// _resultDetectedView.ParticleTokenEdit.Height;
            _resultDetectedView.mainTablePanel.Rows[1].Height = 0;
            _resultDetectedView.Dock = DockStyle.Fill;
            _view.gridPanel.Controls.Add(_resultDetectedView);
            _resultDetectedView.Show();
        }
        private void initializeControlAfterLoad()
        {
            // 데이터가 load 된 뒤에 여러가지 설정
        }
        internal void AnalysisResultDataUpdate(string anlySeq = null, AnalyzeType type = AnalyzeType.Total)
        {
            //int dataSeq = int.Parse(_view.projectListGridView.GetFocusedRowCellValue("DATA_SEQ").ToString());
            //type = findAanalyzeType(type); // total 일 때 anlayzetype 처리

            int sampleSeq = findSampleSequence(); // data sequence
            anlySeq = findAnalyzeSequence(anlySeq); // anlayze sequence
            type = findAanalyzeType(type); // anlayze type
            if (_view.sampleListGridView.RowCount > 0)
                _resultDetectedView.subTitle = _view.sampleListGridView.GetFocusedRowCellValue("DATA_NM").ToString();
            _resultDetectedView.DataUpdate(type, sampleSeq, anlySeq);
        }

        private int findSampleSequence()
        {
            int sampleSeq = 0;
            if (_view.sampleListGridView.RowCount > 0)
                sampleSeq = int.Parse(_view.sampleListGridView.GetFocusedRowCellValue("DATA_SEQ").ToString());
            return sampleSeq;
        }
        private string findAnalyzeSequence(string anlySeq = null)
        {
            if (anlySeq != null)
                return anlySeq;

            if (_view.dataListTileView.GetFocusedRowCellValue("ANLY_SEQ") != null)
                anlySeq = _view.dataListTileView.GetFocusedRowCellValue("ANLY_SEQ").ToString();
            return anlySeq;
        }
        private AnalyzeType findAanalyzeType(AnalyzeType type)
        {
            // total 일 때 anlayzetype 처리
            if (type == AnalyzeType.Total)
            {
                if (_view.dataListTileView.DataRowCount == 0)
                    return type;

                var getRow = _view.dataListTileView.GetDataRow(_view.dataListTileView.FocusedRowHandle);
                if (getRow == null)
                    getRow = _view.dataListTileView.GetDataRow(0);
                string types = getRow.ItemArray[4].ToString();
                if (types == AnalyzeType.AI.ToString())
                    type = AnalyzeType.AI;
                if (types == AnalyzeType.PS.ToString())
                    type = AnalyzeType.PS;
            }

            return type;
        }

        internal void initializeDataInfoGridControl()
        {
            if(_view.sampleListGridView.RowCount > 0)
            {
                //int sampleSeq = int.Parse(_view.projectListGridView.GetFocusedRowCellValue("DATA_SEQ").ToString());
                int sampleSeq = findSampleSequence(); // data sequence
                DataTable dt_list = _model.loadTileInfo(_view.themeSeq, sampleSeq);
                _view.dataInfoGridControl.DataSource = dt_list;
            }
        }

        internal void initializeProjectListGridControl()
        {
            GridView gridView = _view.sampleListGridView;

            // load Sample list
            DataTable dt_list = _model.loadDataList(_view.themeSeq);
            gridView.Columns.Clear();
            _view.sampleListGridControl.DataSource = dt_list;

            if (gridView.RowCount > 0)
                gridView.SelectRow(0);

            // gridview design
            Helpers.UI.GridManager.gridDesign(gridView);
            gridView.OptionsFind.AlwaysVisible = true; // 검색
            //gridView.OptionsCustomization.AllowColumnResizing = true;
            //gridView.OptionsView.ShowIndicator = true;
            gridView.Columns[0].Caption = "No."; // DATA_SEQ
            gridView.Columns[1].Caption = "SampleSeq"; // DATA_SEQ
            gridView.Columns[2].Caption = "Sample name"; // DATA_NM
            gridView.Columns[3].Caption = "Class"; // CATE_NM Classification
            gridView.Columns[4].Caption = "First registered"; // FRST_REG_DT Registration date
            gridView.Columns[5].Caption = "Last updated"; // LAST_UPDT_DT Modification date
            gridView.Columns[6].Caption = "Last retrieved date"; // LAST_LOAD_DT
            gridView.Columns[7].Caption = "Status"; // LAST_LOAD_DT

            // 순번 처리
            //gridRowNumber(gridView, "NO");
            Helpers.UI.GridManager.gridRowNumber(gridView, "NO");

            // 체크박스 추가
            //addCheckBoxColumn();

            // 버튼컬럼 추가
            addButtonColumn();

            // column design
            gridView.Columns[0].Width = 40;
            gridView.Columns[1].Width = 40;
            gridView.Columns[2].Width = 300;
            gridView.Columns[3].Width = 100;
            gridView.Columns[4].Width = 100;
            gridView.Columns[5].Width = 100;
            gridView.Columns[6].Width = 100;
            gridView.Columns[7].Width = 100;

            //gridView.Columns[1].MaxWidth = 40;
            //gridView.Columns[3].MaxWidth = 100;
            //gridView.Columns[4].MaxWidth = 100;
            //gridView.Columns[5].MaxWidth = 100;
            //gridView.Columns[6].MaxWidth = 100;
            //gridView.Columns[7].MaxWidth = 100;
            //gridView.Columns[1].MinWidth = 40;

            gridView.Columns[0].MaxWidth = 40;
            gridView.Columns[0].MinWidth = 40;
            gridView.Columns[gridView.Columns.Count() - 1].Width = 40;
            gridView.Columns[gridView.Columns.Count() - 1].MaxWidth = 40;
            gridView.Columns[gridView.Columns.Count() - 1].MinWidth = 40;

            // hide column
            gridView.Columns[1].Visible = false;
            gridView.Columns[5].Visible = false; // LAST_UPDT_DT 마지막 수정일시 숨김
            gridView.Columns[6].Visible = false; // LAST_LOAD_DT 마지막 조회일시 숨김

            // 컬럼 자동조절
            //gridView.BestFitColumns();
        }

        //private void gridRowNumber(GridView view, string fieldName)
        //{
        //    // 예외 처리
        //    if (view.RowCount == 0)
        //        return;

        //    // 순번 처리
        //    for (int row = 0; row < view.RowCount; row++)
        //        view.SetRowCellValue(row, fieldName, Convert.ToInt32(row + 1));
        //}

        private void addCheckBoxColumn()
        {
            GridView gridView = _view.sampleListGridView;

            // CheckBox 컬럼 추가
            gridView.OptionsSelection.MultiSelect = true;
            gridView.OptionsSelection.MultiSelectMode = GridMultiSelectMode.CheckBoxRowSelect;
            gridView.OptionsSelection.CheckBoxSelectorColumnWidth = 30;
            gridView.OptionsSelection.ShowCheckBoxSelectorInColumnHeader = DevExpress.Utils.DefaultBoolean.True;
        }

        private void addButtonColumn()
        {
            GridView gridView = _view.sampleListGridView;

            // add column
            DevExpress.XtraGrid.Columns.GridColumn buttonColumn = new DevExpress.XtraGrid.Columns.GridColumn();
            gridView.Columns.Add(buttonColumn);
            gridView.Columns[gridView.Columns.Count() - 1].Visible = true;

            // gridButtonEdit
            _view.gridButtonEdit.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor;
            _view.gridButtonEdit.Buttons.Clear();
            _view.gridButtonEdit.Buttons.Add(new DevExpress.XtraEditors.Controls.EditorButton());
            _view.gridButtonEdit.Buttons[0].Kind = DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph;
            _view.gridButtonEdit.Buttons[0].Caption = "setting";
            _view.gridButtonEdit.Buttons[0].Visible = false;
            _view.gridButtonEdit.Buttons.Add(new DevExpress.XtraEditors.Controls.EditorButton());
            _view.gridButtonEdit.Buttons[1].Kind = DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph;
            _view.gridButtonEdit.Buttons[1].ImageOptions.Image = Properties.Resources.forward_16x161;

            gridView.GridControl.RepositoryItems.Add(_view.gridButtonEdit);

            // set column
            gridView.Columns[gridView.Columns.Count() - 1].ColumnEdit = _view.gridButtonEdit;
            gridView.Columns[gridView.Columns.Count() - 1].Caption = "Next";
            gridView.Columns[gridView.Columns.Count() - 1].OptionsFilter.AllowFilter = false;
            gridView.Columns[gridView.Columns.Count() - 1].OptionsColumn.ReadOnly = true;
            gridView.Columns[gridView.Columns.Count() - 1].ShowButtonMode = DevExpress.XtraGrid.Views.Base.ShowButtonModeEnum.ShowAlways;
        }

        internal void gridClickEvent(object sender, EventArgs e)
        {
            string p_seq = _view.sampleListGridView.GetFocusedRowCellValue("DATA_SEQ").ToString();
            GlobalVariable.dataSeq = p_seq;
        }

        internal void gridButtonEvent(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            //string sampleSeq = _view.projectListGridView.GetFocusedRowCellValue("DATA_SEQ").ToString();
            string sampleSeq = findSampleSequence().ToString(); // data sequence
            string sampleName = _view.sampleListGridView.GetFocusedRowCellValue("DATA_NM").ToString();
            GlobalVariable.dataSeq = null;

            // 편집
            if (e.Button.Index == 0)
                showProjectSetting(_view.themeSeq, sampleSeq);
            // 이동 설정
            if (e.Button.Index == 1)
                moveVisualPrint(sampleSeq, sampleName);
        }

        private void showProjectSetting(int t_seq, string p_seq = null)
        {
            //ProjectSettingForm form = new ProjectSettingForm(t_seq, p_seq);
            SampleInfoView form = new SampleInfoView(t_seq, p_seq);
            if (form.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                initializeProjectListGridControl();
                initializeDataInfoGridControl();
                initializeAnalysisResultDetectedView();
            }
        }

        private void moveVisualPrint(string projectSeq, string projectName)
        {
            GlobalVariable.dataSeq = projectSeq; // projectSeq 값이 null 이 아니면 진행
            //Helpers.UI.BarManager.editTitle(projectName); // barTitle 작성

            // 특정 경로에 폴더가 있는 지 확인: 폴더가 없으면 생성
            Helpers.DialogManager.createDirectory(GlobalVariable.ENVI_DIR, GlobalVariable.dataSeq.ToString());
        }

        

        
    }
}
