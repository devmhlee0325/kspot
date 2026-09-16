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
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using System.IO;
using KSPOT.Helpers.UI;

namespace KSPOT.Views.Concrete
{
    public partial class AnalysisBatchForm : DevExpress.XtraEditors.XtraForm
    {
        private int _projSeq;
        private AnalyzeType _analyzeType;
        private double _thresholdValue;

        private static DevExpress.XtraBars.Bar BarStatus;
        private static DevExpress.XtraBars.BarHeaderItem BarStatusItem;

        public bool isBatchAnalysis { get; set; } = false;

        public AnalysisBatchForm(int p_seq, AnalyzeType type)
        {
            InitializeComponent();

            _projSeq = p_seq;
            _analyzeType = type;

            // Bar Manager Design 설정
            Helpers.UI.BarHelper.initBarManager(barManager1);

            // 변수 설정
            BarStatus = bar3;

            // BarTitle 초기화
            BarStatusItem = new DevExpress.XtraBars.BarHeaderItem();
            BarStatusItem.Border = DevExpress.XtraEditors.Controls.BorderStyles.Default;
            new BarHelper().addStatusItem(BarStatus, BarStatusItem);

            // 폰트 적용
            labelControl1.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
            labelControl4.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
        }

        private void AnalysisBatchForm_Load(object sender, EventArgs e)
        {
            initControls();

            // initSampleList 불러오기
            initSampleAnalyzeList();

            // 이벤트 처리
            gridView1.CustomDrawCell += _view_GridCustomDrawCellEvent;
        }

        private void initControls()
        {
            // preference 에서 threshold 값 불러오기
            int divideNum = PreferenceModel.Analysis.Threshold_AI_DivideNumber;
            string thresholdAI = new PreferenceModel().loadPreferenceData(PreferenceModel.Analysis.Module, PreferenceModel.Analysis.Threshold_AI, PreferenceModel.Analysis.Threshold_AI_Default.ToString());

            _thresholdValue = Convert.ToDouble(thresholdAI); // 기본값
            trackBarControl1.Properties.Maximum = (int)(PreferenceModel.Analysis.Threshold_AI_Maximum * divideNum);
            trackBarControl1.Properties.Minimum = (int)(PreferenceModel.Analysis.Threshold_AI_Minimum * divideNum);
            trackBarControl1.Value = (int)(_thresholdValue * divideNum);

            // trackBarControl 기본 설정
            trackBarControl1.Properties.TickStyle = TickStyle.Both;
            trackBarControl1.Properties.TickFrequency = (trackBarControl1.Properties.Maximum - trackBarControl1.Properties.Minimum) / 10; // 간격 설정
            labelControl3.Text = $"({(trackBarControl1.Value / (double)divideNum).ToString()})";
            textEdit1.Text = (trackBarControl1.Value / (double)divideNum).ToString();
            trackBarControl1.EditValueChanged += (senders, ex) =>
            {
                int value = trackBarControl1.Value;
                labelControl3.Text = $"({(value / (double)divideNum).ToString()})";
                textEdit1.Text = (value / (double)divideNum).ToString();
                _thresholdValue = value / (double)divideNum;
            };

            // textEdit 이벤트 설정
            textEdit1.EditValueChanged += (senders, ex) =>
            {
                if (!textEdit1.Text.Equals(labelControl3.Text.Replace("(", "").Replace(")", "")))
                {
                    trackBarControl1.EditValue = (Convert.ToDouble(textEdit1.EditValue) * (double)divideNum);
                }
            };
        }
        private void trackBarControl1_MouseCaptureChanged(object sender, EventArgs e)
        {
            initSampleAnalyzeList();
        }

        private void initSampleAnalyzeList()
        {
            GridView gridView = gridView1;

            string threholdText = _thresholdValue.ToString();
            DataTable dt = new Models.SampleListModel().loadBatchList(_projSeq, _analyzeType, threholdText);
            gridView.Columns.Clear();
            gridControl1.DataSource = dt;

            initSampleAnalyzeList_Design();

            // Python 초기화
            PythonExecute.Instance.InitializeSystemMemory();
        }
        private void initSampleAnalyzeList_Design()
        {
            GridView gridView = gridView1;

            // Grid design
            Helpers.UI.GridManager.gridSimpleDesign(gridView);

            gridView.Columns[0].Caption = "No."; // NO
            gridView.Columns[1].Caption = "Sample sequence"; // DATA_SEQ
            gridView.Columns[2].Caption = "Sample name"; // DATA_NM
            gridView.Columns[3].Caption = "Analyze sequence"; // ANLY_SEQ
            gridView.Columns[4].Caption = "Threshold"; // THRESHOLD
            gridView.Columns[5].Caption = "Status"; // IS_ANLY
            gridView.Columns[6].Caption = "First registered"; // FRST_REG_DT
            gridView.Columns[7].Caption = "Last updated"; // LAST_UPDT_DT

            // 순번 처리
            Helpers.UI.GridManager.gridRowNumber(gridView, "NO");

            // column design
            gridView.Columns[0].Width = 40;
            gridView.Columns[2].Width = 200;
            gridView.Columns[5].Width = 150;
            gridView.Columns[6].Width = 150;

            gridView.Columns[0].MaxWidth = 40;
            gridView.Columns[5].MaxWidth = 150;
            gridView.Columns[6].MaxWidth = 150;

            gridView.Columns[0].MinWidth = 40;

            // hide column
            gridView.Columns[1].Visible = false;
            gridView.Columns[3].Visible = false;
            gridView.Columns[4].Visible = false;
            gridView.Columns[7].Visible = false;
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
                    case (int)AnalyzeState.YELLOW:
                        image = Properties.Resources.circle_yellow_fill; // Replace with your actual image
                        text = AnalyzeState.YELLOW.ToDescription();
                        break;
                    case (int)AnalyzeState.Blue:
                        image = Properties.Resources.circle_blue_fill; // Replace with your actual image
                        text = AnalyzeState.Blue.ToDescription();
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

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            GridView gridView = gridView1;
            Cursor.Current = Cursors.WaitCursor;

            // 실행 정보
            int cntComplete = 0;
            int cntFailed = 0;
            int cntPass = 0;

            try
            {
                DevExpressHelper.Loading.Open();

                for (int row = 0; row < gridView.RowCount; row++)
                {
                    // focus row
                    gridView.FocusedRowHandle = row;
                    string sampleName = gridView.GetFocusedRowCellValue("DATA_NM").ToString();
                    DevExpressHelper.Loading.Text($"Analyze by AI... [{sampleName}] {row + 1}/{gridView.RowCount}");

                    // 분석 가능한 상태인지 확인
                    if (gridView.GetFocusedRowCellValue("IS_ANLY").Equals(((int)AnalyzeState.RED).ToString()))
                    {
                        // 상태 변경 (분석중)
                        gridView.SetFocusedRowCellValue("IS_ANLY", (int)AnalyzeState.YELLOW);
                        gridView.RefreshRow(row);
                        Application.DoEvents(); // UI 응답성 개선 (자주 사용 시 성능에 영향이 있을 수 있음)

                        // 선택정보 로드
                        GlobalVariable.dataSeq = gridView.GetFocusedRowCellValue("DATA_SEQ").ToString();
                        //GlobalVariable.anlySeq = new VisualPrintModel().loadNewAnalysisSeq(GlobalVariable.dataSeq, _analyzeType); // new anlySeq
                        GlobalVariable.anlySeq = string.IsNullOrEmpty(gridView.GetFocusedRowCellValue("ANLY_SEQ").ToString()) == true ?
                            new VisualPrintModel().loadNewAnalysisSeq(GlobalVariable.dataSeq, _analyzeType) :
                            gridView.GetFocusedRowCellValue("ANLY_SEQ").ToString();

                        double thresholdValue = _thresholdValue;

                        // 분석정보 저장
                        new AnalysisDataModel().saveThreshold(GlobalVariable.dataSeq, GlobalVariable.anlySeq, _analyzeType, thresholdValue);

                        // 분석 실행
                        bool isResult = runBatchAnalyze();

                        // 상태 변경 (분석완료)
                        if (isResult == true)
                        {
                            gridView.SetFocusedRowCellValue("IS_ANLY", (int)AnalyzeState.GREEN);
                            cntComplete++;
                        }
                        else
                        {
                            gridView.SetFocusedRowCellValue("IS_ANLY", (int)AnalyzeState.RED);
                            cntFailed++;
                        }
                    }
                    else if (gridView.GetFocusedRowCellValue("IS_ANLY").Equals(((int)AnalyzeState.GREEN).ToString()))
                    {
                        // 상태 변경 (통과)
                        gridView.SetFocusedRowCellValue("IS_ANLY", (int)AnalyzeState.Blue);
                        cntPass++;
                    }
                    gridView.RefreshRow(row);
                }
                Cursor.Current = Cursors.Default;
            }
            catch (Exception ex) { LogSingleton.Instance.Log(LogLevel.Warning, LogNumber.RunBatchAnalysis.ToInteger(), ex); }
            finally { DevExpressHelper.Loading.Close(); }

            // 종료 알림
            string alertMain = "The batch analysis is complete";
            string alertSub = string.Empty;
            if (cntFailed > 0 || cntPass > 0)
            {
                alertSub += cntComplete > 0 ? $"Completed: {cntComplete}/" : "";
                alertSub += cntPass > 0 ? $"Passed: {cntPass}/" : "";
                alertSub += cntFailed > 0 ? $"Failed: {cntFailed}/" : "";
                alertSub = $"({alertSub.Substring(0, alertSub.Length - "/".Length)})";
                //alertMain = $"{alertMain} {alertSub}";
            }
            BarStatusItem.Caption = $"{alertMain} {alertSub}";
            DevExpressHelper.AlertHelper.ShowAlert(alertMain, alertSub, Properties.Resources.BO_Validation);

            // 초기화
            initSampleAnalyzeList();
            isBatchAnalysis = true;
        }
        private bool runBatchAnalyze()
        {
            // envi 파일 호출
            Helpers.DataFileManager.initializeFilePath(); // path 초기화
            DataTable dt = new VisualPrintModel().loadFileList(GlobalVariable.dataSeq);
            for (int row = 0; row < dt.Rows.Count; row++)
            {
                //string hdrFilePath = System.IO.Path.Combine(dt.Rows[row]["FILE_DIR"].ToString(), dt.Rows[row]["FILE_NM"].ToString() + ".hdr");
                //string datFilePath = System.IO.Path.Combine(dt.Rows[row]["FILE_DIR"].ToString(), dt.Rows[row]["FILE_NM"].ToString() + ".dat");
                string hdrFilePath = new DataFileManager().findHdrFilePath(dt.Rows[row]["FILE_DIR"].ToString(), dt.Rows[row]["FILE_NM"].ToString());
                string datFilePath = new DataFileManager().findDatFilePath(dt.Rows[row]["FILE_DIR"].ToString(), dt.Rows[row]["FILE_NM"].ToString());
                string fileSeq = dt.Rows[row]["FILE_SEQ"].ToString();

                // 특정 경로에 파일이 있는 지 확인
                // 파일이 있으면 진행
                if (System.IO.File.Exists(hdrFilePath) == true && System.IO.File.Exists(datFilePath) == true)
                {
                    DataFileManager.headerFilePath.Add(hdrFilePath);
                    DataFileManager.dataFilePath.Add(datFilePath);
                }
            }

            // 분석 실행
            bool returnVal = true;
            DataFileManager.enviStructs = new EnviHeaderStruct[dt.Rows.Count];
            for (int row = 0; row < dt.Rows.Count; row++)
            {
                string fileSeq = dt.Rows[row]["FILE_SEQ"].ToString();

                // Load Envi Header
                DataFileManager.enviStructs[row] = new DataFileManager().loadEnviInfo(GlobalVariable.dataSeq, fileSeq);
                
                // Run Analysis
                returnVal = runAnalyzeResult(fileSeq);

                if (!returnVal)
                    return returnVal;
            }
            return returnVal;
        }
        private bool runAnalyzeResult(string fileSeq)
        {
            bool returnVal = true;

            if (new DataFileManager().isEnviRunable(GlobalVariable.dataSeq, fileSeq) == false)
            {
                XtraMessageBox.Show("Failed to analyze. The header file is missing essential information required for the analysis.", "notice");
                return false;
            }

            if (_analyzeType == AnalyzeType.AI)
                returnVal = new AnalysisDataModel().runAIResult(fileSeq, GlobalVariable.anlySeq, _analyzeType, _thresholdValue, LoadingType.None);

            return returnVal;
        }

        #region 단축키
        // ESC 키로 Form 종료
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                this.Close();
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
        #endregion
    }
}