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
using KSPOT.Models;
using KSPOT.Helpers;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraEditors.Repository;
using DevExpress.Utils.Svg;

namespace KSPOT.Views.Concrete
{
    public partial class AnalysisDataHistoryForm : DevExpress.XtraEditors.XtraForm
    {
        private AnalyzeType _analyzeType;
        private string _dataSeq;
        private string _fileSeq;
        private string _anlySeq;

        public bool isRunUndo { get; set; } = false;

        public AnalysisDataHistoryForm(AnalyzeType analyzeType, string dataSeq, string fileSeq, string anlySeq)
        {
            InitializeComponent();

            _analyzeType = analyzeType;
            _dataSeq = dataSeq;
            _fileSeq = fileSeq;
            _anlySeq = anlySeq;

            // Bar Manager Design 설정
            Helpers.UI.BarHelper.initBarManager(barManager1);
        }

        private void AnalysisDataHistoryForm_Load(object sender, EventArgs e)
        {
            loadEditParticleList();

            gridView1.FocusedRowChanged += _grid_FocusedRowChanged;
            _grid_FocusedRowChanged(gridView1, null);

            // 이벤트 처리
            gridView1.CustomDrawCell += _view_GridCustomDrawCellEvent;

            // 테두리 그리기
            tablePanel2.Paint += new TablePanelHelper().TablePanelBorder_Paint;

            // 폰트 적용
            labelControl1.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
            labelControl2.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
        }

        private void _grid_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        {
            GridView gridView = sender as GridView;
            int rowHandle = gridView.FocusedRowHandle;
            var selectedParticle = gridView.GetRowCellValue(rowHandle, "PTC_SEQ");

            if (selectedParticle == null)
                return;

            DataTable dt_info = new AnalysisResultDetectedModel().loadParticleInfo(_analyzeType, _dataSeq, _fileSeq, _anlySeq, selectedParticle.ToString());

            double.TryParse(dt_info.Rows[0]["SIZE"].ToString(), out double valueSize);
            double.TryParse(dt_info.Rows[0]["AREA"].ToString(), out double valueArea);
            double.TryParse(dt_info.Rows[0]["LENGTH"].ToString(), out double valueLength);
            double.TryParse(dt_info.Rows[0]["WIDTH"].ToString(), out double valueWidth);
            double.TryParse(dt_info.Rows[0]["MATCH_MAX"].ToString(), out double matchMax);
            double.TryParse(dt_info.Rows[0]["MATCH_MIN"].ToString(), out double matchMin);
            double.TryParse(dt_info.Rows[0]["MATCH_AVG"].ToString(), out double matchAvg);

            labelControl12.Text = $"({dt_info.Rows[0]["CENT_X"].ToString()}, {dt_info.Rows[0]["CENT_Y"].ToString()})";
            labelControl13.Text = $"{valueSize.ToString("#,#.##")}";
            labelControl14.Text = $"{valueArea.ToString("#,#.##")}";
            labelControl15.Text = $"{valueLength.ToString("#,#.##")}";
            labelControl16.Text = $"{valueWidth.ToString("#,#.##")}";
            labelControl17.Text = $"{(matchMax*100).ToString("#,#.##")} %";
            labelControl18.Text = $"{(matchMin*100).ToString("#,#.##")} %";
            labelControl19.Text = $"{(matchAvg*100).ToString("#,#.##")} %";
            labelControl20.Text = $"{dt_info.Rows[0]["SHP_TYP"].ToString()}";
        }

        private void _view_GridCustomDrawCellEvent(object sender, RowCellCustomDrawEventArgs e)
        {
            // 예외처리
            if (e.CellValue == null)
                return;

            if (e.Column.FieldName == "STATUS")
            {
                // Get the cell value
                Int32.TryParse(e.CellValue.ToString(), out int cellValue);

                // Determine image and text based on cell value
                Image Image = null;
                string text = "";
                switch (cellValue)
                {
                    case (int)ParticleEditState.Merge:
                        Image = Properties.Resources.Actions_AddCircled; // Replace with your actual image
                        text = ParticleEditState.Merge.ToDescription();
                        break;
                    case (int)ParticleEditState.Delete:
                        Image = Properties.Resources.Actions_DeleteCircled; // Replace with your actual image
                        text = ParticleEditState.Delete.ToDescription();
                        break;
                    default:
                        Image = null; // Fallback image if needed
                        text = AnalyzeState.GRAY.ToDescription();
                        break;
                }
                if (Image != null)
                {
                    // Draw the image
                    e.Graphics.DrawImage(Image, e.Bounds.X + 2, e.Bounds.Y + 2, 21, 21);

                    // Draw the text next to the image
                    e.Appearance.DrawString(e.Cache, text,
                        new Rectangle(e.Bounds.X + 25, e.Bounds.Y, e.Bounds.Width - 25, e.Bounds.Height));

                    e.Handled = true; // Indicate that you have handled the draw
                }
            }
        }

        private void initControls()
        {
            labelControl12.Text = "";
            labelControl13.Text = "";
            labelControl14.Text = "";
            labelControl15.Text = "";
            labelControl16.Text = "";
            labelControl17.Text = "";
            labelControl18.Text = "";
            labelControl19.Text = "";
            labelControl20.Text = "";
        }

        private void loadEditParticleList()
        {
            // load list
            GridView gridView = gridView1;
            DataTable dt_list = new AnalysisResultDetectedModel().loadEditParticleResult(_analyzeType, _dataSeq, _fileSeq, _anlySeq);
            if (dt_list.Rows.Count == 0)
                initControls();

            gridView.Columns.Clear();
            gridControl1.DataSource = dt_list;

            // gridView design
            loadEditParticleList_Design(gridView1);
        }

        private void loadEditParticleList_Design(GridView gridView)
        {
            // gridview design
            Helpers.UI.GridManager.gridDesign(gridView);
            //gridView.OptionsFind.AlwaysVisible = true; // 검색

            // editGridDesign Font 설정
            //foreach (DevExpress.Utils.AppearanceObject ap in gridView.Appearance)
            //    ap.Font = new System.Drawing.Font("Consolas", 9);

            // column name 설정
            gridView.Columns[0].Caption = "PID";
            gridView.Columns[1].Caption = "Material";
            gridView.Columns[2].Caption = "Status";

            // grid button 추가
            addGridButtonColumn();
            addGridCheckColumn(gridView);

            // column design
            gridView.Columns[0].Width = 40;
            gridView.Columns[1].Width = 100;
            gridView.Columns[2].Width = 100;
            gridView.Columns[0].MaxWidth = 40;
            gridView.Columns[0].MinWidth = 40;
            gridView.Columns[gridView.Columns.Count() - 1].Width = 50;
            gridView.Columns[gridView.Columns.Count() - 1].MaxWidth = 50;
            gridView.Columns[gridView.Columns.Count() - 1].MinWidth = 50;
        }
        private void addGridCheckColumn(GridView gridView)
        {
            // CheckBox 컬럼 추가
            gridView.OptionsSelection.MultiSelect = true;
            gridView.OptionsSelection.MultiSelectMode = GridMultiSelectMode.CheckBoxRowSelect;
            gridView.OptionsSelection.CheckBoxSelectorColumnWidth = 30;
            gridView.OptionsSelection.ShowCheckBoxSelectorInColumnHeader = DevExpress.Utils.DefaultBoolean.True;
        }

        private void addGridButtonColumn()
        {
            GridView gridView = gridView1;

            // add column
            DevExpress.XtraGrid.Columns.GridColumn buttonColumn = new DevExpress.XtraGrid.Columns.GridColumn();
            gridView.Columns.Add(buttonColumn);
            gridView.Columns[gridView.Columns.Count() - 1].Visible = true;

            // gridButtonEdit
            RepositoryItemButtonEdit gridButtonEdit = new RepositoryItemButtonEdit();
            gridButtonEdit.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor;
            gridButtonEdit.Buttons.Clear();
            gridButtonEdit.Buttons.Add(new DevExpress.XtraEditors.Controls.EditorButton());
            gridButtonEdit.Buttons[0].Kind = DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph;
            gridButtonEdit.Buttons[0].ImageOptions.Image = Properties.Resources.Reset_16x16;
            gridButtonEdit.ButtonClick += gridViewButtonClickEvent;

            gridView.GridControl.RepositoryItems.Add(gridButtonEdit);

            // set column
            gridView.Columns[gridView.Columns.Count() - 1].ColumnEdit = gridButtonEdit;
            gridView.Columns[gridView.Columns.Count() - 1].Caption = "Undo";
            gridView.Columns[gridView.Columns.Count() - 1].OptionsFilter.AllowFilter = false;
            gridView.Columns[gridView.Columns.Count() - 1].OptionsColumn.ReadOnly = true;
            gridView.Columns[gridView.Columns.Count() - 1].ShowButtonMode = DevExpress.XtraGrid.Views.Base.ShowButtonModeEnum.ShowAlways;
        }

        private void gridViewButtonClickEvent(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            GridView gridView = gridView1;
            int rowHandle = gridView.FocusedRowHandle;
            string particleSeq = gridView.GetRowCellValue(rowHandle, "PTC_SEQ").ToString();
            int.TryParse(gridView.GetRowCellValue(rowHandle, "STATUS").ToString(), out int cellValue);

            if (cellValue.Equals((int)ParticleEditState.Merge))
            {
                DialogResult dr = XtraMessageBox.Show("Do you want to restore the merged data?", "notice", MessageBoxButtons.YesNo);
                if (dr == DialogResult.Yes)
                {
                    if (new AnalysisDataModel().undoMergeParticleResult(_fileSeq, _anlySeq, _analyzeType, particleSeq) == true)
                    {
                        loadEditParticleList(); // 초기화
                        isRunUndo = true; // AnalysisResultDetected 초기화
                    }
                }
            }
            else if (cellValue.Equals((int)ParticleEditState.Delete))
            {
                DialogResult dr = XtraMessageBox.Show("Do you want to restore the deleted data?", "notice", MessageBoxButtons.YesNo);
                if (dr == DialogResult.Yes)
                {
                    if (new AnalysisDataModel().undoDeleteParticleResult(_fileSeq, _anlySeq, _analyzeType, particleSeq) == true)
                    {
                        loadEditParticleList(); // 초기화
                        isRunUndo = true; // AnalysisResultDetected 초기화
                    }
                }
            }

            // 값이 없으면 종료
            if (gridView.RowCount == 0)
                this.Close();
        }

        private void Btn_Undo_Click(object sender, EventArgs e)
        {
            GridView gridView = gridView1;

            // 선택한 개수 확인: 선택한 입자가 없으면 예외처리
            if (gridView.GetSelectedRows().Length == 0)
            {
                XtraMessageBox.Show("Please select at least one", "notice");
                return;
            }

            // 선택한 병합된 데이터 또는 삭제된 데이터를 복원하시겠습니까?
            DialogResult dr = XtraMessageBox.Show("Do you want to restore the selected merged or deleted data?", "notice", MessageBoxButtons.YesNo);
            if (dr == DialogResult.Yes)
            {
                foreach (int rowHandle in gridView.GetSelectedRows())
                {
                    string particleSeq = gridView.GetRowCellValue(rowHandle, "PTC_SEQ").ToString();
                    int.TryParse(gridView.GetRowCellValue(rowHandle, "STATUS").ToString(), out int cellValue);
                    if (cellValue.Equals((int)ParticleEditState.Merge))
                    {
                        if (new AnalysisDataModel().undoMergeParticleResult(_fileSeq, _anlySeq, _analyzeType, particleSeq) == true)
                            isRunUndo = true;
                    }
                    else if (cellValue.Equals((int)ParticleEditState.Delete))
                    {
                        if (new AnalysisDataModel().undoDeleteParticleResult(_fileSeq, _anlySeq, _analyzeType, particleSeq) == true)
                            isRunUndo = true;
                    }
                }

                if (isRunUndo == true)
                    loadEditParticleList(); // 초기화
            }

            // 값이 없으면 종료
            if (gridView.RowCount == 0)
                this.Close();
        }

        #region 단축키
        // ESC 키로 Form 종료
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
        #endregion
    }
}