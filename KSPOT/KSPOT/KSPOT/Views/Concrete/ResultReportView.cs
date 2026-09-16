using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;

using KSPOT.Models;
using KSPOT.Helpers;
using DevExpress.XtraCharts;
using DevExpress.XtraReports.UI;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrinting.Native;
using System.Collections.Generic;
using System.IO;

namespace KSPOT.Views.Concrete
{
    public partial class ResultReportView : DevExpress.XtraReports.UI.XtraReport
    {
        private ResultReportModel _model;
        private string[] _fileSeqList = null;
        private bool[] _isSelectedItems = null;
        private int _intIntervalSize = 0;
        private bool[] _isSelectedTypes = null;

        public string[] isFileSeqs
        {
            get { return _fileSeqList; }
            set { _fileSeqList = value; }
        }
        public bool[] isSelectedItems
        {
            get { return _isSelectedItems; }
            set { _isSelectedItems = value; }
        }
        public int intIntervalSize
        {
            get { return _intIntervalSize; }
            set { _intIntervalSize = value; }
        }
        public bool[] isSelectedTypes
        {
            get { return _isSelectedTypes; }
            set { _isSelectedTypes = value; }
        }

        public ResultReportView()
        {
            InitializeComponent();
        }
        public ResultReportView Run(AnalyzeType analyzeType)
        {
            try
            {
                DevExpressHelper.Loading.Open();
                DevExpressHelper.Loading.Text("Load report");
                Setup();
                initReportDesign();
                loadTableData(analyzeType);
                showSpectrum(analyzeType);
                showPlotImage(analyzeType);
            }
            catch (Exception ex) { LogSingleton.Instance.Log(LogLevel.Warning, LogNumber.Report.ToInteger(), ex); }
            finally { DevExpressHelper.Loading.Close(); }
            return this;
        }

        #region Settings
        private void Setup()
        {
            InstanceSetting();
            TitleSetting();
        }

        private void InstanceSetting()
        {
            _model = new ResultReportModel();
        }

        private void TitleSetting()
        {
            //xrLabel1.Text = Properties.Settings.Default.REPORT_MAIN_TITLE01;
            //xrLabel2.Text = Properties.Settings.Default.REPORT_MAIN_TITLE02;
            //xrLabel5.Text = Properties.Settings.Default.REPORT_MAIN_TITLE03;
            //xrLabel3.Text = Properties.Settings.Default.REPORT_MAIN_TITLE04;
            //xrLabel4.Text = Properties.Settings.Default.REPORT_MAIN_TITLE05;
            //xrLabel6.Text = Properties.Settings.Default.REPORT_MAIN_TITLE06;
            xrLabel1.Text = new PreferenceModel().loadPreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.MainTitle01, PreferenceModel.Report.MainTitle01_Default.ToString());
            xrLabel2.Text = new PreferenceModel().loadPreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.MainTitle02, PreferenceModel.Report.MainTitle02_Default.ToString());
            xrLabel5.Text = new PreferenceModel().loadPreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.MainTitle03, PreferenceModel.Report.MainTitle03_Default.ToString());
            xrLabel3.Text = new PreferenceModel().loadPreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.MainTitle04, PreferenceModel.Report.MainTitle04_Default.ToString());
            xrLabel4.Text = new PreferenceModel().loadPreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.MainTitle05, PreferenceModel.Report.MainTitle05_Default.ToString());
            xrLabel6.Text = new PreferenceModel().loadPreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.MainTitle06, PreferenceModel.Report.MainTitle06_Default.ToString());
        }
        #endregion

        private void initReportDesign()
        {
            // 컬럼선택 변수 설정
            //_isSelectedItems = isSelectedItems;

            // 기본 font 설정
            xrTableCollectedSpectra.Font = FontManager.customFont(8);
            xrTableIdentifiedLibraryComponents.Font = FontManager.customFont(8);
            xrTableDistributionListBySize.Font = FontManager.customFont(8);

            // 로고 설정
            string imagePath = GlobalVariable.LOGO_PATH;
            if (System.IO.File.Exists(imagePath) == true)
                new ReportHelper().ViewImage(xrPictureBox_TopMargin, imagePath);
        }

        private void loadTableData(AnalyzeType analyzeType)
        {
            if (_fileSeqList != null)
                _model.initializeFileSeq(_fileSeqList);

            // xrTableIdentifiedLibraryComponents
            System.Data.DataTable dt_IdentifiedLibrary = _model.loadIdentifiedLibrary(GlobalVariable.anlySeq, analyzeType);
            new ReportHelper().fn_XRTableDataBulkNo(xrTableIdentifiedLibraryComponents, dt_IdentifiedLibrary);
            xrTableIdentifiedLibraryComponents.DeleteColumn(xrTableCell18); // 약어 삭제

            for (int row = 1; row < xrTableIdentifiedLibraryComponents.Rows.Count; row++)
            {
                string hex = xrTableIdentifiedLibraryComponents.Rows[row].Cells[5].Text;
                xrTableIdentifiedLibraryComponents.Rows[row].Cells[5].Text = "";
                xrTableIdentifiedLibraryComponents.Rows[row].Cells[5].BackColor = new ChartHelper().convertHexToRgb(hex);
            }

            // xrTableCollectedSpectra
            System.Data.DataTable dt_collectedSpectra = _model.loadCollectedSpectra(GlobalVariable.anlySeq, analyzeType);
            new ReportHelper().fn_XRTableDataBulkNo(xrTableCollectedSpectra, dt_collectedSpectra);

            // load selected items
            if (_isSelectedItems == null)
                _isSelectedItems = new ReportManager().loadSelectedItems();
            bool isMatch = _isSelectedItems[0];
            bool isArea = _isSelectedItems[1];
            bool isLength = _isSelectedItems[2];
            bool isWidth = _isSelectedItems[3];
            bool isShape = _isSelectedItems[4];

            // selected items 처리
            if (isMatch == false)
                xrTableCollectedSpectra.DeleteColumn(xrTableCell13); // match
            if (isArea == false)
                xrTableCollectedSpectra.DeleteColumn(xrTableCell14); // area
            if (isLength == false)
                xrTableCollectedSpectra.DeleteColumn(xrTableCell15); // length
            if (isWidth == false)
                xrTableCollectedSpectra.DeleteColumn(xrTableCell16); // width
            if (isShape == false)
                xrTableCollectedSpectra.DeleteColumn(xrTableCell20); // shape

            // load interval size
            if (_intIntervalSize == 0)
                _intIntervalSize = new ReportManager().loadIntervalSize();

            if (_isSelectedTypes == null)
                _isSelectedTypes = new ReportManager().loadSelectedTypes();

            // xrTableDistributionListBySize
            System.Data.DataTable dt_distributionList = _model.loadDistributionList(GlobalVariable.anlySeq, analyzeType, _intIntervalSize);
            new ReportHelper().fn_XRTableDataBulkNo(xrTableDistributionListBySize, dt_distributionList);
        }

        private void showSpectrum(AnalyzeType analyzeType)
        {
            float height = xrLabel3.HeightF;

            // 물질 목록 loop
            System.Data.DataTable dt_materialList = _model.loadMaterialList(GlobalVariable.anlySeq, analyzeType);
            for (int row = 0; row < dt_materialList.Rows.Count; row++)
            {
                string materialName = dt_materialList.Rows[row][0].ToString();
                System.Data.DataTable dt_spectrum = _model.loadStandardSpectrum(materialName);

                XRChart chart = new XRChart();
                DevExpress.XtraCharts.Series series = new ChartHelper().loadLibrarySeries(dt_spectrum, materialName, materialName, false);
                chart.Series.Clear();
                chart.Series.Add(series);

                // spectrum design
                new ChartHelper().setSpectrumDesign(chart, series);

                // chart 추가 설정
                chart.WidthF = 650;
                chart.HeightF = 200;

                // Panel 지정 위치에 chart 추가
                xrPanel3.Controls.Add(chart);
                chart.LocationF = new PointF(0, height);
                height += chart.HeightF;
            }

        }

        private void showPlotImage(AnalyzeType analyzeType)
        {
            float height = xrLabel4.HeightF;

            // 예외처리: 선택한 이미지 타입이 없으면 숨김 후 종료
            bool isVisible = false;
            foreach (var item in isSelectedTypes)
            {
                isVisible = item == true ? item : isVisible;
            }
            if (isVisible == false)
            {
                xrPanel4.Visible = false;
                xrPanel6.Visible = false;
                return;
            }

            // 이미지 출력
            var dt = _model.loadFileList();
            for (int fileIdx = 0; fileIdx < dt.Rows.Count; fileIdx++)
            {
                int.TryParse(dt.Rows[fileIdx]["FILE_SEQ"].ToString(), out int fileSeq);

                // video/chemical image
                for (int typeIdx = 0; typeIdx < isSelectedTypes.Length; typeIdx++)
                {
                    // 예외처리
                    if (isSelectedTypes[typeIdx] == false)
                        continue;

                    //string imagePath = GlobalVariable.REPORT_VIDEO_PATH(GlobalVariable.dataSeq, analyzeType, fileSeq-1);
                    string imagePath = GlobalVariable.REPORT_IMAGE_PATH(GlobalVariable.dataSeq, fileSeq - 1, (ImageTypeSuffix)typeIdx);

                    // 이미지 데이터 로드
                    byte[] imageBytes = File.ReadAllBytes(imagePath);
                    using (MemoryStream ms = new MemoryStream(imageBytes))
                    {
                        using (Image tempImage = Image.FromStream(ms, true, true))
                        {
                            Image independentImage = new Bitmap(tempImage);

                            // 이미지 비율 측정
                            float imageRatio = (float)independentImage.Height / (float)independentImage.Width;

                            // 새로운 XRPictureBox 생성
                            XRPictureBox pictureBox = new XRPictureBox
                            {
                                WidthF = 650,
                                HeightF = 650 * imageRatio,
                                Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage,
                                ImageSource = new DevExpress.XtraPrinting.Drawing.ImageSource(independentImage),
                            };

                            xrPanel4.Controls.Add(pictureBox);
                            pictureBox.LocationF = new PointF(0, height);
                            height += pictureBox.HeightF;
                        }
                    }

                }
            }

            // 모든 이미지 출력
            showPlotAllImage(analyzeType, dt);
        }

        private int maxWidth = 600;
        private int maxHeight = 600;
        private void showPlotAllImage(AnalyzeType analyzeType, System.Data.DataTable dt)
        {
            int numberOfFiles = dt.Rows.Count;
            if (dt.Rows.Count != 4 && dt.Rows.Count != 9)
                xrPanel6.Visible = false;
            else
            {
                float panelHeight = 0;

                for (int typeIdx = 0; typeIdx < isSelectedTypes.Length; typeIdx++)
                {
                    // 예외처리
                    if (isSelectedTypes[typeIdx] == false)
                        continue;

                    // 패널 생성
                    XRPanel panel = new XRPanel();
                    xrPanel6.Controls.Add(panel);
                    panel.LocationF = new PointF(0, xrLabel6.HeightF + panelHeight);
                    panel.WidthF = maxWidth;
                    panel.HeightF = maxHeight;
                    panelHeight += panel.HeightF;

                    // 테이블 생성
                    XRTable table = new XRTable();
                    panel.Controls.Add(table);
                    table.LocationF = new PointF(0, 0);
                    table.WidthF = maxWidth;
                    table.HeightF = maxHeight;


                    // 이미지 입력
                    List<Image> images = new List<Image>();
                    //for (int row = 0; row < numberOfFiles; row++)
                    //{
                    //    images.Add(Image.FromFile(GlobalVariable.REPORT_VIDEO_PATH(GlobalVariable.dataSeq, analyzeType, row)));
                    //}
                    for (int row = 0; row < dt.Rows.Count; row++)
                    {
                        int.TryParse(dt.Rows[row]["FILE_SEQ"].ToString(), out int fileSeq);
                        //images.Add(Image.FromFile(GlobalVariable.REPORT_VIDEO_PATH(GlobalVariable.dataSeq, analyzeType, fileSeq-1)));
                        images.Add(Image.FromFile(GlobalVariable.REPORT_IMAGE_PATH(GlobalVariable.dataSeq, fileSeq - 1, (ImageTypeSuffix)typeIdx)));
                    }

                    // 셀 갯수에 따른 변수 설정
                    int numberOfDivision = 0;
                    if (numberOfFiles == 4) { numberOfDivision = 2; }
                    if (numberOfFiles == 9) { numberOfDivision = 3; }

                    // 행과 열 수 계산
                    int columns = numberOfDivision;
                    int rows = numberOfDivision;

                    // 테이블의 행과 열을 설정
                    table.BeginInit();
                    for (int rowIndex = 0; rowIndex < rows; rowIndex++)
                    {
                        XRTableRow row = new XRTableRow();
                        row.HeightF = maxHeight / numberOfDivision;
                        table.Rows.Add(row);
                        for (int colIndex = 0; colIndex < columns; colIndex++)
                        {
                            XRTableCell cell = new XRTableCell();
                            cell.WidthF = maxWidth / numberOfDivision;

                            int index = rowIndex * columns + colIndex;
                            if (index < numberOfFiles)
                            {
                                // 이미지 삽입
                                if (index < images.Count)
                                {
                                    cell.Controls.Add(CreateImageControl(images[index], cell.WidthF, row.HeightF));
                                }
                            }
                            row.Cells.Add(cell);
                        }
                    }
                    table.EndInit();

                    // Page Break 적용
                    //XRPageBreak pageBreak = new XRPageBreak() { LocationF = new PointF(0, table.BottomF) };
                    //xrPanel6.Controls.Add(pageBreak);
                }

            }
        }
        // 이미지 컨트롤을 생성하는 메서드
        private XRPictureBox CreateImageControl(Image image, float width, float height)
        {
            XRPictureBox pictureBox = new XRPictureBox
            {
                Image = image,
                Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage, // 또는 Fitting, AutoSize 등 필요에 따라 설정
                WidthF = width, // 셀의 너비에 맞게 설정
                HeightF = height // 셀의 높이에 맞게 설정
            };
            return pictureBox;
        }
    }
}
