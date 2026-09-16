using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;
using System.Drawing;
using DevExpress.XtraReports.UI;
using KSPOT.Views.Concrete;
using KSPOT.Models;
using DevExpress.XtraEditors;
using KSPOT.Views.Abstract;
using System.Windows.Forms;

namespace KSPOT.Helpers
{
    class ReportManager
    {
        private readonly IAnalysisDataView _view;

        public ReportManager() { }

        public ReportManager(IAnalysisDataView view)
        {
            _view = view;
        }

        public void showResultReport(AnalyzeType analyzeType)
        {
            ResultReportPreview preview = new ResultReportPreview(_view, analyzeType);
            preview.showPreviewDialog();
        }

        public void printResultReport(AnalyzeType analyzeType)
        {
            ResultReportPreview preview = new ResultReportPreview(_view, analyzeType);
            preview.showPrintDialog();
        }

        public XtraReport loadResultReport(AnalyzeType analyzeType)
        {
            // 레포트 로드
            XtraReport reportCover = new ResultReportCover(analyzeType);
            XtraReport reportView = new ResultReportView().Run(analyzeType);
            reportCover.CreateDocument(); // 레포트 표지
            reportView.CreateDocument(); // 레포트 내용

            // 레포트 병합
            reportCover.ModifyDocument(x => { x.AddPages(reportView.Pages); });

            return reportCover;
        }

        public XtraReport loadResultReport(AnalyzeType analyzeType, string[] fileSeqList, bool[] isSelectedItem, int intIntervalSize, bool[] isSelectedTyps)
        {
            // 레포트 로드
            XtraReport reportCover = new ResultReportCover(analyzeType, fileSeqList);
            XtraReport reportView = new ResultReportView() {
                isFileSeqs = fileSeqList,
                isSelectedItems = isSelectedItem,
                intIntervalSize = intIntervalSize,
                isSelectedTypes = isSelectedTyps
            }.Run(analyzeType);
            reportCover.CreateDocument(); // 레포트 표지
            reportView.CreateDocument(); // 레포트 내용

            // 레포트 병합
            reportCover.ModifyDocument(x => { x.AddPages(reportView.Pages); });

            return reportCover;
        }

        public bool[] loadSelectedItems()
        {
            PreferenceModel model = new PreferenceModel();
            string valMatch = model.loadPreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.Match, PreferenceModel.Report.Match_Default.ToString());
            string valArea = model.loadPreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.Area, PreferenceModel.Report.Area_Default.ToString());
            string valLength = model.loadPreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.Length, PreferenceModel.Report.Length_Default.ToString());
            string valWidth = model.loadPreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.Width, PreferenceModel.Report.Width_Default.ToString());
            string valShape = model.loadPreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.Shape, PreferenceModel.Report.Shape_Default.ToString());
            bool isMatch = Convert.ToBoolean(valMatch);
            bool isArea = Convert.ToBoolean(valArea);
            bool isLength = Convert.ToBoolean(valLength);
            bool isWidth = Convert.ToBoolean(valWidth);
            bool isShape = Convert.ToBoolean(valShape);

            return new bool[] { isMatch, isArea, isLength, isWidth, isShape };
        }

        public int loadIntervalSize()
        {
            PreferenceModel model = new PreferenceModel();
            string valIntervalSize = model.loadPreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.IntervalSize, PreferenceModel.Report.IntervalSize_Default.ToString());
            int intervalSize = Convert.ToInt32(valIntervalSize);
            return intervalSize;
        }

        public bool[] loadSelectedTypes()
        {
            PreferenceModel model = new PreferenceModel();
            string valVideoImage = model.loadPreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.VideoImage, PreferenceModel.Report.VideoImage_Default.ToString());
            string valChemImage = model.loadPreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.ChemImage, PreferenceModel.Report.ChemImage_Default.ToString());
            string valNoneImage = model.loadPreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.NoneImage, PreferenceModel.Report.NoneImage_Default.ToString());
            bool isVideo = Convert.ToBoolean(valVideoImage);
            bool isChemical = Convert.ToBoolean(valChemImage);
            bool isNone = Convert.ToBoolean(valNoneImage);

            return new bool[] { isVideo, isChemical, isNone };
        }

        public string[] loadFileSequenceList(CheckedListBoxControl items)
        {
            string[] fileSeqList = new string[items.CheckedItems.Count];
            //int rowCnt = 0;
            //foreach (DataRowView item in items.CheckedItems)
            //{
            //    string fileSeq = item.Row.ItemArray[1].ToString();
            //    string fileNm = item.Row.ItemArray[2].ToString();

            //    fileSeqList[rowCnt] = fileSeq;
            //    rowCnt++;
            //}

            int rows = 0;
            for (int row = 0; row < items.ItemCount; row++)
            {
                if (items.Items[row].CheckState == System.Windows.Forms.CheckState.Checked)
                {
                    fileSeqList[rows] = items.Items[row].Value.ToString();
                    rows++;
                }
            }

            return fileSeqList;
        }

    }

    class ReportHelper
    {
        public void fn_XRTTableBlank(XRTable table)
        {
            XRTableRow xrt_row = new XRTableRow();
            XRTableCell xrt_cell = new XRTableCell();
            xrt_cell.Text = "해당 없음";
            xrt_cell.Font = FontManager.customFont(9);
            xrt_cell.Multiline = true;

            xrt_row.Cells.Add(xrt_cell);
            table.Rows.Add(xrt_row);
            table.EndInit();
        }

        public void fn_XRTableDataInput(XRTable table, DataTable dt)
        {
            for (int r = 0; r < dt.Rows.Count; r++)
            {
                XRTableRow xrt_row = new XRTableRow();
                for (int c = 0; c < dt.Columns.Count; c++)
                {
                    XRTableCell xrt_cell = new XRTableCell();

                    // 맨 앞 컬럼 강조
                    if (c == 0)
                    {
                        xrt_cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
                        xrt_cell.Font = FontManager.customFont(9, ExtFontStyle.SemiBold);
                        xrt_cell.Padding = new DevExpress.XtraPrinting.PaddingInfo(10, 0, 0, 0);
                    }
                    else { xrt_cell.Font = FontManager.customFont(9); }
                    xrt_cell.Multiline = true;
                    xrt_cell.Text = dt.Rows[r][c].ToString();
                    xrt_cell.WidthF = table.Rows.FirstRow.Cells[c].WidthF;
                    xrt_row.Cells.Add(xrt_cell);
                }
                table.Rows.Add(xrt_row);
                table.EndInit();
            }
        }

        public void fn_XRTableDataBulk(XRTable xrTable, DataTable dt)
        {
            xrTable.BeginInit();
            for (int row = 0; row < dt.Rows.Count; row++)
            {
                XRTableRow xrRow = new XRTableRow();
                for (int col = 0; col < dt.Columns.Count; col++)
                {
                    XRTableCell xrCell = new XRTableCell();
                    xrCell.Text = dt.Rows[row][col].ToString();
                    xrCell.WidthF = xrTable.Rows.FirstRow.Cells[col].WidthF;
                    xrRow.Cells.Add(xrCell);
                }
                xrTable.Rows.Add(xrRow);
            }
            xrTable.EndInit();
        }
        public void fn_XRTableDataBulkNo(XRTable xrTable, DataTable dt, LoadingType loadingType = LoadingType.None)
        {
            xrTable.BeginInit();
            for (int row = 0; row < dt.Rows.Count; row++)
            {
                XRTableRow xrRow = new XRTableRow();
                for (int col = 0; col < dt.Columns.Count; col++)
                {
                    XRTableCell xrCell = new XRTableCell();
                    xrCell.Text = col == 0 ? (row + 1).ToString() : dt.Rows[row][col].ToString();
                    xrCell.TextAlignment = col == 0 ? DevExpress.XtraPrinting.TextAlignment.MiddleCenter : DevExpress.XtraPrinting.TextAlignment.MiddleJustify;
                    xrCell.WidthF = xrTable.Rows.FirstRow.Cells[col].WidthF;
                    xrCell.BackColor = Color.WhiteSmoke;
                    xrRow.Cells.Add(xrCell);
                }
                xrTable.Rows.Add(xrRow);

                if (loadingType == LoadingType.Wait)
                    DevExpressHelper.Loading.Text(null, $"Loading {((row/(double)dt.Rows.Count)*100).ToString("#,###")}%");
            }
            xrTable.EndInit();
        }

        public void fn_XRTableDataInput(XRTable table, DataTable dt, int? num)
        {
            for (int r = 0; r < dt.Rows.Count; r++)
            {
                XRTableRow xrt_row = new XRTableRow();
                for (int c = 0; c < dt.Columns.Count; c++)
                {
                    XRTableCell xrt_cell = new XRTableCell();

                    // No. 입력
                    if (c == 0 && num != null) { xrt_cell.Text = (r + num).ToString(); }
                    else { xrt_cell.Text = dt.Rows[r][c].ToString(); }

                    xrt_cell.WidthF = table.Rows.FirstRow.Cells[c].WidthF;
                    xrt_row.Cells.Add(xrt_cell);
                }
                table.Rows.Add(xrt_row);
            }
            table.EndInit();
        }

        public void fn_XRTableDataInputRowSpan(XRTable table, DataTable dt, int[] column_span, int? fixline = null)
        {
            for (int r = 0; r < dt.Rows.Count; r++)
            {
                XRTableRow xrt_row = new XRTableRow();
                for (int c = 0; c < dt.Columns.Count; c++)
                {
                    XRTableCell xrt_cell = new XRTableCell();
                    xrt_cell.Text = dt.Rows[r][c].ToString();
                    xrt_cell.WidthF = table.Rows.FirstRow.Cells[c].WidthF;
                    xrt_cell.Font = FontManager.customFont(9);
                    xrt_cell.Multiline = true;
                    xrt_row.Cells.Add(xrt_cell);

                    // 셀병합 여부 확인
                    bool flag_span = false;
                    if (r == 0) { foreach (var item in column_span) { if (item.Equals(c)) { flag_span = true; } } }
                    if (fixline > 0)
                    {
                        if (r % fixline == 0) { flag_span = true; } // fixline 적용
                        if (c == 0 && r > 0) { flag_span = false; } // 첫번째 컬럼은 fixline 미적용
                    }

                    // 셀병합 진행
                    if (flag_span)
                    {
                        string std_value = dt.Rows[r][c].ToString();
                        int cnt_span = 0;
                        for (int row = r; row < dt.Rows.Count; row++)
                        {
                            if (std_value == dt.Rows[row][c].ToString()) { cnt_span++; }
                            else { row = dt.Rows.Count; } // 반복문 종료
                        }
                        xrt_cell.RowSpan = cnt_span;
                    }
                }
                table.Rows.Add(xrt_row);
                table.EndInit();
            }
        }

        public void fn_XRTableDataInput2row(XRTable table, DataTable dt, int fix_col, int max_col, int lastrowspan = 0)
        {
            int rowspan = lastrowspan;

            for (int r = 0; r < dt.Rows.Count; r++)
            {
                XRTableRow xrt_row1 = new XRTableRow();
                for (int c = 0; c < max_col; c++)
                {
                    XRTableCell xrt_cell = new XRTableCell();
                    if (c == 0) { xrt_cell.Text = (r + 1).ToString(); }   // No. 입력
                    else { xrt_cell.Text = dt.Rows[r][c].ToString(); }
                    xrt_cell.WidthF = table.Rows.FirstRow.Cells[c].WidthF;
                    xrt_cell.Font = FontManager.customFont(9);
                    xrt_cell.Multiline = true;
                    xrt_row1.Cells.Add(xrt_cell);

                    // rowspan 설정
                    if (c < fix_col) { xrt_cell.RowSpan = 2; }

                    // 맨 마지막 출처 컬럼 병합요청 반영
                    if (rowspan > 0 && c == max_col - rowspan)
                    {
                        xrt_cell.RowSpan = 2;
                        rowspan--;
                    }
                }
                table.Rows.Add(xrt_row1);

                // 변수 초기화
                rowspan = lastrowspan;

                XRTableRow xrt_row2 = new XRTableRow();
                for (int c = 0; c < fix_col; c++)
                {
                    XRTableCell xrt_cell = new XRTableCell();
                    xrt_cell.Text = "";
                    xrt_cell.WidthF = table.Rows.FirstRow.Cells[c].WidthF;
                    xrt_cell.Multiline = true;
                    xrt_row2.Cells.Add(xrt_cell);
                }
                for (int c = max_col; c < dt.Columns.Count; c++)
                {
                    XRTableCell xrt_cell = new XRTableCell();
                    xrt_cell.Text = dt.Rows[r][c].ToString();
                    xrt_cell.WidthF = table.Rows.FirstRow.Cells[c - max_col + fix_col].WidthF;
                    xrt_cell.Font = FontManager.customFont(9);
                    xrt_cell.Multiline = true;
                    xrt_row2.Cells.Add(xrt_cell);
                }

                // 맨 마지막 출처 컬럼 병합요청 반영
                for (int add = 0; add < rowspan; add++)
                {
                    XRTableCell xrt_cell = new XRTableCell();
                    xrt_cell.Text = "";
                    xrt_cell.WidthF = table.Rows.FirstRow.Cells[max_col - (rowspan - add)].WidthF;
                    xrt_row2.Cells.Add(xrt_cell);
                }

                table.Rows.Add(xrt_row2);
            }
        }

        public XRTable fn_XRTableExponentPoint(XRTable table, DataTable dt, int column, int digit = 5)
        {
            for (int row = 0; row < dt.Rows.Count + 1; row++)
            {
                try
                {
                    double? value = Convert.ToDouble(table.Rows[row].Cells[column].Text);

                    if (value.ToString().Length > digit)
                    {
                        if (value == 0) { table.Rows[row].Cells[column].Text = ""; }
                        else { table.Rows[row].Cells[column].Text = string.Format("{0:0.000E+0}", value); }
                    }
                }
                catch { }
            }

            return table;
        }

        public XRTable fn_XRTableExponentCellPoint(XRTable table, DataSet ds, int row, int column, int digit = 5)
        {
            try
            {
                double? value = Convert.ToDouble(table.Rows[row].Cells[column].Text);

                if (value.ToString().Length > digit)
                {
                    if (value == 0) { table.Rows[row].Cells[column].Text = ""; }
                    else { table.Rows[row].Cells[column].Text = string.Format("{0:0.000E+0}", value); }
                }
            }
            catch { }

            return table;
        }

        public XRTable fn_XRTableConvertPercent(XRTable table, int column)
        {
            double? value;
            for (int row = 1; row < table.Rows.Count; row++)
            {
                try
                {
                    value = Convert.ToDouble(table.Rows[row].Cells[column].Text) * 100.0;
                    table.Rows[row].Cells[column].Text = value.ToString() + "%";
                }
                catch { }
            }
            return table;
        }

        public string fn_ConvertMonth(int month)
        {
            switch (month)
            {
                case 1: return "January";
                case 2: return "February";
                case 3: return "March";
                case 4: return "April";
                case 5: return "May";
                case 6: return "June";
                case 7: return "July";
                case 8: return "August";
                case 9: return "September";
                case 10: return "October";
                case 11: return "November";
                case 12: return "December";
            }
            return "";
        }

        /// <summary>
        /// 이미지파일 출력
        /// </summary>
        /// <param name="picture">xrPictureBox Name</param>
        /// <param name="filepathname">파일경로명</param>
        public void ViewImage(DevExpress.XtraReports.UI.XRPictureBox picture, string filepathname)
        {
            using (var fs = System.IO.File.Open(filepathname, System.IO.FileMode.Open, System.IO.FileAccess.Read, System.IO.FileShare.Read))
            {
                byte[] bytes;
                bytes = new byte[fs.Length];
                fs.Read(bytes, 0, (int)fs.Length);
                Image image = Image.FromStream(fs);
                picture.Image = image;
                picture.Sizing = DevExpress.XtraPrinting.ImageSizeMode.ZoomImage;
            }
        }
    }
}
