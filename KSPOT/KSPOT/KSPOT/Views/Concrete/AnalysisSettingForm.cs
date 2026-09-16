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
using DevExpress.XtraGrid.Views.Grid;

namespace KSPOT.Views.Concrete
{
    public partial class AnalysisSettingForm : DevExpress.XtraEditors.XtraForm
    {
        private AnalyzeType _analyzeType;
        public string anlySeq = null;
        public double thresholdValue = 0;

        public bool isRunAnalysis { get; set; } = true;
        private bool _isBatch { get; set; } = false;

        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit gridButtonEdit;

        public AnalysisSettingForm(AnalyzeType analyzeType, bool isBatch = false)
        {
            InitializeComponent();

            _analyzeType = analyzeType;
            _isBatch = isBatch;
            Setup();
            WireViewEvents();
        }

        private void Setup()
        {
            InstanceSetting();
        }

        private void InstanceSetting()
        {
            gridButtonEdit = new DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit();

            initRunAnalysisControl();
            initLoadDataControl();
        }

        private void WireViewEvents()
        {
            gridButtonEdit.ButtonClick += gridButtonEditClick;
            gridView1.DoubleClick += gridButtonEditClick;
        }

        private void AnalysisSettingForm_Load(object sender, EventArgs e)
        {
            // 폰트 적용
            labelControl1.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
            labelControl5.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
        }

        private void initRunAnalysisControl()
        {
            PreferenceModel model = new PreferenceModel();
            int divideNum = 1;
            if (_analyzeType == AnalyzeType.AI)
            {
                divideNum = PreferenceModel.Analysis.Threshold_AI_DivideNumber;
                this.Text = "Set AI threshold value";
                string thresholdAI = model.loadPreferenceData(PreferenceModel.Analysis.Module, PreferenceModel.Analysis.Threshold_AI, PreferenceModel.Analysis.Threshold_AI_Default.ToString());
                thresholdValue = Convert.ToDouble(thresholdAI); // 기본값
                trackBarControl1.Properties.Maximum = (int)(PreferenceModel.Analysis.Threshold_AI_Maximum * divideNum);
                trackBarControl1.Properties.Minimum = (int)(PreferenceModel.Analysis.Threshold_AI_Minimum * divideNum);
                trackBarControl1.Value = (int)(thresholdValue * divideNum);
            }
            if (_analyzeType == AnalyzeType.PS)
            {
                divideNum = PreferenceModel.Analysis.Threshold_PS_DivideNumber;
                this.Text = "Set LS threshold value";
                string thresholdPS = model.loadPreferenceData(PreferenceModel.Analysis.Module, PreferenceModel.Analysis.Threshold_PS, PreferenceModel.Analysis.Threshold_PS_Default.ToString());
                thresholdValue = Convert.ToDouble(thresholdPS); // 기본값
                trackBarControl1.Properties.Maximum = (int)(PreferenceModel.Analysis.Threshold_PS_Maximum * divideNum);
                trackBarControl1.Properties.Minimum = (int)(PreferenceModel.Analysis.Threshold_PS_Minimum * divideNum);
                trackBarControl1.Value = (int)(thresholdValue * divideNum);
            }

            if (_analyzeType == AnalyzeType.AB)
            {
                divideNum = PreferenceModel.Analysis.Threshold_AB_DivideNumber;
                this.Text = "Set AI threshold value";
                string thresholdAI = model.loadPreferenceData(PreferenceModel.Analysis.Module, PreferenceModel.Analysis.Threshold_AI16, PreferenceModel.Analysis.Threshold_AB_Default.ToString());
                thresholdValue = Convert.ToDouble(thresholdAI); // 기본값
                trackBarControl1.Properties.Maximum = (int)(PreferenceModel.Analysis.Threshold_AB_Maximum * divideNum);
                trackBarControl1.Properties.Minimum = (int)(PreferenceModel.Analysis.Threshold_AB_Minimum * divideNum);
                trackBarControl1.Value = (int)(thresholdValue * divideNum);
            }

            // trackBarControl 기본 설정
            trackBarControl1.Properties.TickStyle = TickStyle.Both;
            trackBarControl1.Properties.TickFrequency = (trackBarControl1.Properties.Maximum - trackBarControl1.Properties.Minimum) / 10; // 간격 설정
            labelControl3.Text = $"({(trackBarControl1.Value / (double)divideNum).ToString()})";
            //labelControl3.Visible = false;
            textEdit1.Text = (trackBarControl1.Value / (double)divideNum).ToString();
            trackBarControl1.EditValueChanged += (senders, ex) =>
            {
                int value = trackBarControl1.Value;
                labelControl3.Text = $"({(value / (double)divideNum).ToString()})";
                textEdit1.Text = (value / (double)divideNum).ToString();
                thresholdValue = value / (double)divideNum;
            };

            textEdit1.EditValueChanged += (senders, ex) =>
            {
                if (!textEdit1.Text.Equals(labelControl3.Text.Replace("(","").Replace(")","")))
                {
                    trackBarControl1.EditValue = (Convert.ToDouble(textEdit1.EditValue) * (double)divideNum);
                }
            };

            labelControl4.Text = $"The default setting value is {thresholdValue}.";
        }

        private void simpleButton_RunAnalysis_Click(object sender, EventArgs e)
        {
            Models.VisualPrintModel model = new VisualPrintModel();

            // 예외처리: 같은 분석정보가 이미 있는 경우 물어보기
            anlySeq = model.findSameThreshold(GlobalVariable.dataSeq, _analyzeType, thresholdValue);
            if (string.IsNullOrEmpty(anlySeq) == false)
            {
                Int32.TryParse(GlobalVariable.dataSeq, out int dataSequence);
                if (new AnalysisResultDetectedModel().isResultData(_analyzeType, dataSequence, anlySeq) == true)
                {
                    // 이미 해당 Threshold로 분석된 정보가 있습니다. 이전 정보를 초기화 후에 다시 분석을 하시겠습니까? yes: 다시분석 no: 취소
                    DialogResult dr = XtraMessageBox.Show("There is already analysis data with the current threshold.\nWould you like to reset the previous data and reanalyze?", "notice", MessageBoxButtons.YesNo);
                    if (dr == DialogResult.No)
                        return; // 종료
                }

                model.clearResultData(anlySeq, _analyzeType);
                isRunAnalysis = true;
                DialogResult = DialogResult.OK;
            }
            else
            {
                anlySeq = model.loadNewAnalysisSeq(GlobalVariable.dataSeq, _analyzeType); // new anlySeq
                isRunAnalysis = true;
                DialogResult = DialogResult.OK;
            }
        }

        private void simpleButton_closeForm_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }



        private void initLoadDataControl()
        {
            Models.VisualPrintModel model = new VisualPrintModel();
            DataTable dt = model.loadDataAnalysisList(GlobalVariable.dataSeq, _analyzeType);
            gridControl1.DataSource = dt;

            if (_isBatch == true)
                tabNavigationPage2.PageVisible = false;
            else if (dt.Rows.Count == 0)
                tabNavigationPage2.PageVisible = false;
            else
                tabPane1.SelectedPage = tabNavigationPage2;

            // gridview design
            Helpers.UI.GridManager.gridSimpleDesign(gridView1);
            gridView1.Columns[0].Caption = "No";
            gridView1.Columns[1].Caption = "ANLY_SEQ";
            gridView1.Columns[2].Caption = "Threshold";
            gridView1.Columns[3].Caption = "Last retrieval date";

            // 순번 처리
            //Helpers.UI.GridManager.gridRowNumber(_view.projectListGridView, "NO");
            Helpers.UI.GridManager.gridRowNumber(gridView1, "NO");

            // 버튼컬럼 추가
            addControlColumn(gridView1);

            // column design
            gridView1.Columns[0].Width = 40;
            gridView1.Columns[1].Width = 40;
            gridView1.Columns[2].Width = 200;
            gridView1.Columns[3].Width = 200;
            gridView1.Columns[4].Width = 40;
            gridView1.Columns[0].MaxWidth = 40;
            gridView1.Columns[1].MaxWidth = 40;
            gridView1.Columns[2].MaxWidth = 200;
            gridView1.Columns[3].MaxWidth = 200;
            gridView1.Columns[4].MaxWidth = 40;
            gridView1.Columns[0].MinWidth = 40;
            gridView1.Columns[1].MinWidth = 40;
            gridView1.Columns[4].MinWidth = 40;

            // hide column
            gridView1.Columns[1].Visible = false;
        }

        private void addControlColumn(GridView view)
        {
            // add column
            DevExpress.XtraGrid.Columns.GridColumn buttonColumn = new DevExpress.XtraGrid.Columns.GridColumn();
            view.Columns.Add(buttonColumn);
            view.Columns[view.Columns.Count() - 1].Visible = true;

            // add button
            gridButtonEdit.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor;
            gridButtonEdit.Buttons.Clear();
            gridButtonEdit.Buttons.Add(new DevExpress.XtraEditors.Controls.EditorButton());
            gridButtonEdit.Buttons[0].Kind = DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph;
            gridButtonEdit.Buttons[0].ImageOptions.Image = Properties.Resources.forward_16x161;
            view.GridControl.RepositoryItems.Add(gridButtonEdit);

            // set column
            view.Columns[view.Columns.Count() - 1].ColumnEdit = gridButtonEdit;
            view.Columns[view.Columns.Count() - 1].Caption = "Next";
            view.Columns[view.Columns.Count() - 1].OptionsFilter.AllowFilter = false;
            view.Columns[view.Columns.Count() - 1].OptionsColumn.ReadOnly = true;
            view.Columns[view.Columns.Count() - 1].ShowButtonMode = DevExpress.XtraGrid.Views.Base.ShowButtonModeEnum.ShowAlways;
        }

        private void gridButtonEditClick(object sender, EventArgs e)
        {
            Models.VisualPrintModel model = new VisualPrintModel();

            anlySeq = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, "ANLY_SEQ").ToString();
            model.updateAnalysisLoadDate(GlobalVariable.dataSeq, anlySeq, _analyzeType); // last load data
            isRunAnalysis = false;
            DialogResult = DialogResult.OK;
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