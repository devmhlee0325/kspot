using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

using DevExpress.XtraCharts;
using DevExpress.LookAndFeel;
using MathNet.Numerics;
using MathNet.Numerics.LinearRegression;
using DevExpress.XtraReports.UI;
using DevExpress.XtraEditors;
using System.Data;
using MathNet.Numerics.Distributions;
using MathNet.Numerics.Statistics;
using System.Diagnostics.Metrics;
using DevExpress.Charts.Native;
using DevExpress.ClipboardSource.SpreadsheetML;

namespace KSPOT.Helpers
{
    class ChartHelper
    {
        public void setEmptyChartText(ChartControl chart, string emptyText = "No data")
        {
            chart.EmptyChartText.EnableAntialiasing = DevExpress.Utils.DefaultBoolean.True;
            chart.EmptyChartText.Text = emptyText;
            chart.EmptyChartText.Font = new Font("Arial", 12);
        }

        public void drawAxisOpenCvLabel(Panel parentPanel)
        {
            // RotateLabel 인스턴스 생성
            RotateLabel rotatedLabelY = new RotateLabel();

            // heatmapPanel에 회전된 라벨 추가
            parentPanel.Controls.Add(rotatedLabelY);

            // 회전된 라벨 설정
            rotatedLabelY.AutoSize = false;
            rotatedLabelY.Size = new Size(95, 95); // 회전된 크기 지정
            rotatedLabelY.Text = "Position (㎛)";
            rotatedLabelY.TextAlign = ContentAlignment.MiddleCenter;
            rotatedLabelY.Font = new Font("Arial", 11, FontStyle.Bold);
            rotatedLabelY.ForeColor = GlobalVariable.defaultChartForeColor;
            rotatedLabelY.BackColor = Color.Transparent;
            rotatedLabelY.Location = new Point(3, (parentPanel.Height - rotatedLabelY.Height) / 2); // heatmapPanel 내에서 위치 지정
            rotatedLabelY.RotationAngle = 270; // 라벨을 270도 회전
            rotatedLabelY.Anchor = AnchorStyles.Left;

            // RotateLabel 인스턴스 생성
            RotateLabel rotatedLabelX = new RotateLabel();

            // heatmapPanel에 회전된 라벨 추가
            parentPanel.Controls.Add(rotatedLabelX);

            // 회전된 라벨 설정
            rotatedLabelX.AutoSize = false;
            rotatedLabelX.Size = new Size(95, 20); // 회전된 크기 지정
            rotatedLabelX.Text = "Position (㎛)";
            rotatedLabelX.TextAlign = ContentAlignment.MiddleCenter;
            rotatedLabelX.Font = new Font("Arial", 11, FontStyle.Bold);
            rotatedLabelX.ForeColor = GlobalVariable.defaultChartForeColor;
            rotatedLabelX.BackColor = Color.Transparent;
            rotatedLabelX.Location = new Point((parentPanel.Width - rotatedLabelX.Width) / 2, parentPanel.Height - 20); // heatmapPanel 내에서 위치 지정
            rotatedLabelX.RotationAngle = 0; // 라벨을 0도 회전
            rotatedLabelX.Anchor = AnchorStyles.Bottom;
        }

        #region chart helper
        public void BarChartDiagramDesignHelper(XYDiagram diagram)
        {
            // 배경 디자인 설정
            diagram.AxisX.GridLines.Visible = false;
            diagram.AxisY.GridLines.Visible = false;

            // X,Y 축 디자인 설정
            diagram.AxisX.Tickmarks.Visible = true;
            diagram.AxisY.Tickmarks.Visible = true;
            diagram.AxisX.Tickmarks.MinorVisible = false;
            diagram.AxisY.Tickmarks.MinorVisible = false;
            diagram.AxisX.Label.ResolveOverlappingOptions.AllowHide = false; // 레이블 숨김 여부
            diagram.AxisY.Label.ResolveOverlappingOptions.AllowHide = false; // 레이블 숨김 여부

            // 숫자 천단위 콤마
            if (diagram.AxisX.NumericScaleOptions.ScaleMode == ScaleMode.Continuous ||
                diagram.AxisX.NumericScaleOptions.ScaleMode == ScaleMode.Interval)
            {
                diagram.AxisX.Label.TextPattern = "{A:#,##0}";
            }
            if (diagram.AxisX.NumericScaleOptions.ScaleMode == ScaleMode.Continuous ||
                diagram.AxisX.NumericScaleOptions.ScaleMode == ScaleMode.Interval)
            {
                diagram.AxisY.Label.TextPattern = "{V:#,##0}";
            }
        }
        public void BarChartStepAxisY(XYDiagram diagram, long yMaxValue)
        {
            //double yMaxValue = (double)diagram.AxisY.WholeRange.MaxValue;
            double step = yMaxValue / 4.0; // 1/5 값 계산
            double[] possibleSteps = { 1, 5, 10, 50, 100, 500, 1000, 5000, 10000 };
            double bestStep = possibleSteps.OrderBy(x => Math.Abs(x - step)).First();

            if (diagram != null)
                diagram.AxisY.NumericScaleOptions.GridSpacing = bestStep;
            diagram.AxisY.WholeRange.AlwaysShowZeroLevel = true; // 0은 항상 포함
            diagram.AxisY.NumericScaleOptions.AutoGrid = false; // 눈금 자동 생성 해제
            diagram.AxisY.Label.TextPattern = "{V:F0}"; // 정수표시
        }
        #endregion
        #region historgram chart
        public ChartControl InitHistogramChart(ChartControl chart, DataTable dt, double sizeRange, string subTitle = null)
        {
            chart.Controls.Clear();
            chart.Series.Clear();
            chart.Titles.Clear();

            if (dt != null && dt.Rows.Count > 0)
            {
                // Histogram
                DevExpress.XtraCharts.Series histogram = new DevExpress.XtraCharts.Series("Histogram", ViewType.Bar);
                histogram.ArgumentDataMember = "SIZE";
                SideBySideBarSeriesView view = histogram.View as SideBySideBarSeriesView;
                view.Border.Visibility = DevExpress.Utils.DefaultBoolean.True;
                view.BarWidth = 1;
                histogram.DataSource = dt;
                chart.Series.Add(histogram);

                // Distribution
                DevExpress.XtraCharts.Series line = new DevExpress.XtraCharts.Series("Distribution", ViewType.Spline);
                var dfColumn = dt.Rows
                    .Cast<DataRow>()
                    .Skip(1)
                    .Select(row => row.Field<double?>("SIZE"))
                    .Where(value => value.HasValue)
                    .Select(value => value.Value)
                    .ToList();
                if (dfColumn.Count() > 0)
                {
                    double stdDev = Statistics.StandardDeviation(dfColumn);
                    double unit = sizeRange;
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
                    chart.Series.AddRange(new DevExpress.XtraCharts.Series[] { line });
                }

                // Chart design
                XYDiagram diagram = (XYDiagram)chart.Diagram;
                chartDesign(chart, subTitle);
                diagramDesign(chart, diagram, dt, sizeRange);
                distributionDesign(diagram, line, dt, sizeRange);
            }
            else
            {
                Views.Concrete.NoDataView noDataView = new Views.Concrete.NoDataView();
                noDataView.initializeView(chart);
                noDataView.visibleView();
            }

            return chart;
        }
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
            subTitle = string.IsNullOrEmpty(subTitle) == true ? string.Empty : $"[{subTitle}] - ";
            chartTitle1.Text = $"{subTitle}Histogram & distribution for particle length";
            chartTitle1.Alignment = StringAlignment.Center;
            chartTitle1.Dock = ChartTitleDockStyle.Top;
            chartTitle1.Font = new Font("Arial", 12, FontStyle.Bold);
            chart.Titles.Add(chartTitle1);
        }
        private void diagramDesign(ChartControl chart, XYDiagram diagram, DataTable data, double sizeRange)
        {
            // Diagram 디자인 설정
            BarChartDiagramDesignHelper(diagram);

            //double unit = Convert.ToDouble(_view.sizeRange.EditValue);
            double unit = sizeRange;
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

            diagram.AxisX.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
            diagram.AxisX.Title.Alignment = StringAlignment.Center;
            diagram.AxisX.Title.Text = "Length (㎛)";
            diagram.AxisX.Title.Font = new Font("Arial", 9f);
            diagram.AxisY.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
            diagram.AxisY.Title.Alignment = StringAlignment.Center;
            diagram.AxisY.Title.Text = "Frequency";
            diagram.AxisY.Title.Font = new Font("Arial", 9f);
            //diagram.AxisY.NumericScaleOptions.GridSpacing = 1;

            // 1. Y축 설정: Frequency max value 확인
            var maxFrequency = data.AsEnumerable()
                .GroupBy(row => Math.Floor(row.Field<double>("SIZE") / sizeRange) * sizeRange)
                .Select(g => new { BinStart = g.Key, FrequencySum = g.Sum(r => r.Field<Int64>("COUNT")) })
                .OrderByDescending(g => g.FrequencySum)
                .FirstOrDefault();
            BarChartStepAxisY(diagram, maxFrequency.FrequencySum);

            // 2. X축 설정 (다시 한 번 강제 적용)
            diagram.AxisX.NumericScaleOptions.IntervalOptions.GridLayoutMode = GridLayoutMode.GridAndLabelShifted;
            diagram.AxisX.WholeRange.MinValue = minVal - (minVal % unit);
            diagram.AxisX.WholeRange.MaxValue = maxVal - (maxVal % unit) + unit;
            diagram.AxisX.NumericScaleOptions.IntervalOptions.Width = unit;
        }
        private void distributionDesign(XYDiagram diagram, DevExpress.XtraCharts.Series line, DataTable data, double sizeRange)
        {
            //double unit = Convert.ToDouble(_view.sizeRange.EditValue);
            double unit = sizeRange;
            double maxVal = double.Parse(data.Select().Max(x => x.ItemArray[0]).ToString());
            double minVal = double.Parse(data.Select().Min(x => x.ItemArray[0]).ToString());
            int count = data.Rows.Count;

            LineSeriesView lineView = (LineSeriesView)line.View;
            lineView.AggregateFunction = SeriesAggregateFunction.None;
            lineView.Color = Color.Red;

            diagram.SecondaryAxesX.Clear();
            diagram.SecondaryAxesY.Clear();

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

            // X,Y 축 디자인 설정
            secondaryAxisX.Tickmarks.MinorVisible = false;
            secondaryAxisY.Tickmarks.MinorVisible = false;
            secondaryAxisX.Label.ResolveOverlappingOptions.AllowHide = false; // 레이블 숨김 여부
            secondaryAxisY.Label.ResolveOverlappingOptions.AllowHide = false; // 레이블 숨김 여부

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
        }
        #endregion
        #region spectrum series
        public DevExpress.XtraCharts.Series loadLibrarySeries(System.Data.DataTable spectrumData, string seriesName, string materialName = null, bool isColorAdjust = true)
        {
            // materialName 이 빈 값일 경우
            if (string.IsNullOrEmpty(materialName))
                materialName = seriesName;

            DevExpress.XtraCharts.Series series = new DevExpress.XtraCharts.Series(seriesName, ViewType.Line);
            for (int row = 0; row < spectrumData.Rows.Count; row++)
            {
                double pos_x = Convert.ToDouble(spectrumData.Rows[row]["POS_X"].ToString());
                double pos_y = Convert.ToDouble(spectrumData.Rows[row]["POS_Y"].ToString());
                series.Points.Add(new SeriesPoint(pos_x, pos_y));
            }

            // series 곡선
            //((LineSeriesView)series.View).LineStyle.DashStyle = DashStyle.Dot;

            // series 색상 지정
            Models.LibraryManageModel _model = new Models.LibraryManageModel();
            string hex = _model.loadMaterialHex(materialName);
            Color seriesColor = isColorAdjust == true ? darknessHexToLineChart(hex) : convertHexToRgb(hex);
            series.View.Color = seriesColor;

            return series;
        }
        public DevExpress.XtraCharts.Series loadLibraryDotSeries(System.Data.DataTable spectrumData, string seriesName, string materialName = null, bool isColorAdjust = true)
        {
            // materialName 이 빈 값일 경우
            if (string.IsNullOrEmpty(materialName))
                materialName = seriesName;

            DevExpress.XtraCharts.Series series = new DevExpress.XtraCharts.Series(seriesName, ViewType.Line);
            for (int row = 0; row < spectrumData.Rows.Count; row++)
            {
                double pos_x = Convert.ToDouble(spectrumData.Rows[row]["POS_X"].ToString());
                double pos_y = Convert.ToDouble(spectrumData.Rows[row]["POS_Y"].ToString());
                series.Points.Add(new SeriesPoint(pos_x, pos_y));
            }

            // series 곡선
            ((LineSeriesView)series.View).LineStyle.DashStyle = DashStyle.Dot;

            // series 색상 지정
            Models.LibraryManageModel _model = new Models.LibraryManageModel();
            string hex = _model.loadMaterialHex(materialName);
            Color seriesColor = isColorAdjust == true ? darknessHexToLineChart(hex) : convertHexToRgb(hex);
            series.View.Color = seriesColor;

            return series;
        }
        public DevExpress.XtraCharts.Series loadUnknownSpectrumSeries(List<double> spectrumData, EnviHeaderStruct structs, string seriesName)
        {
            // spectrum series
            DevExpress.XtraCharts.Series series = new DevExpress.XtraCharts.Series(seriesName, ViewType.Line);
            for (int row = 0; row < spectrumData.Count; row++)
            {
                double pos_x = structs.wavelength[row];
                double pos_y = Convert.ToDouble(spectrumData[row].ToString());
                series.Points.Add(new SeriesPoint(pos_x, pos_y));
            }

            // spectrum series: baseline 처리
            //List<double> baseline = CalculateLinearBaseline(spectrumData);
            //List<double> correctedSpectrum = CorrectSpectrum(spectrumData, baseline);
            //DevExpress.XtraCharts.Series series = new DevExpress.XtraCharts.Series(seriesName, DevExpress.XtraCharts.ViewType.Line);
            //for (int row = 0; row < spectrumData.Count; row++)
            //{
            //    double pos_x = structs.wavelength[row];
            //    double pos_y = Convert.ToDouble(correctedSpectrum[row].ToString());
            //    series.Points.Add(new DevExpress.XtraCharts.SeriesPoint(pos_x, pos_y));
            //}

            // series 곡선
            ((LineSeriesView)series.View).LineStyle.Thickness = 1;

            // 기본색상 지정
            //series.View.Color = Color.White;

            return series;
        }
        public DevExpress.XtraCharts.Series loadDetectedSpectrumSeries(List<double> spectrumData, EnviHeaderStruct structs, string seriesName)
        {
            // spectrum series
            //DevExpress.XtraCharts.Series series = new DevExpress.XtraCharts.Series(seriesName, DevExpress.XtraCharts.ViewType.Line);
            //for (int row = 0; row < spectrumData.Count; row++)
            //{
            //    double pos_x = structs.wavelength[row];
            //    double pos_y = Convert.ToDouble(spectrumData[row].ToString());
            //    series.Points.Add(new DevExpress.XtraCharts.SeriesPoint(pos_x, pos_y));
            //}

            // spectrum series: baseline 처리
            List<double> calculateSpectrum = CalculateSpectrum(spectrumData, structs);
            DevExpress.XtraCharts.Series series = new DevExpress.XtraCharts.Series(seriesName, ViewType.Line);
            for (int row = 0; row < spectrumData.Count; row++)
            {
                double pos_x = structs.wavelength[row];
                double pos_y = Convert.ToDouble(calculateSpectrum[row].ToString());
                series.Points.Add(new SeriesPoint(pos_x, pos_y));
            }

            return series;
        }
        #endregion
        #region spectrum design
        // spectrum design: library, visualview, analysisview
        public void setSpectrumDesign(ChartControl chart, LegendMarkerMode markerMode = LegendMarkerMode.Marker)
        {
            XYDiagram diagram = chart.Diagram as XYDiagram;
            if (diagram == null) { return; }

            setSpectrumDesign(diagram);
            setChartLegendDesign(chart.Legend, markerMode);


            // ChartControl의 스킨 설정
            chart.LookAndFeel.UseDefaultLookAndFeel = false;
            chart.LookAndFeel.SkinName = "Office 2019 Black"; // 원하는 스킨 이름으로 변경 가능
            chart.AutoLayout = false; // chart axis 자동숨김 취소
        }
        // spectrum design: report
        public void setSpectrumDesign(XRChart chart, DevExpress.XtraCharts.Series series)
        {
            XYDiagram diagram = chart.Diagram as XYDiagram;
            if (diagram == null) { return; }


            setSpectrumDesign(diagram);
            setChartLegendDesign(chart.Legend);

            // series 추가 설정
            series.LabelsVisibility = DevExpress.Utils.DefaultBoolean.False;
            ((LineSeriesView)series.View).MarkerVisibility = DevExpress.Utils.DefaultBoolean.False;
        }
        private void setSpectrumDesign(XYDiagram diagram)
        {
            diagram.AxisX.Reverse = true; // 좌우 반전

            diagram.EnableAxisXZooming = true;
            diagram.EnableAxisYZooming = true;

            diagram.ZoomingOptions.UseTouchDevice = true;
            diagram.EnableAxisXScrolling = true;
            diagram.EnableAxisYScrolling = true;

            // 축 타이틀
            diagram.AxisX.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
            diagram.AxisX.Title.Text = "Wave numbers (cm-1)";
            diagram.AxisX.Title.Font = new Font("Arial", 9);
            diagram.AxisY.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
            diagram.AxisY.Title.Text = "Absorbance (Abs)";
            diagram.AxisY.Title.Font = new Font("Arial", 9);

            // 숫자 천단위 콤마
            if (diagram.AxisX.NumericScaleOptions.ScaleMode == ScaleMode.Continuous ||
                diagram.AxisX.NumericScaleOptions.ScaleMode == ScaleMode.Interval)
            {
                diagram.AxisX.Label.TextPattern = "{A:#,##0}";
            }
            //if (diagram.AxisX.NumericScaleOptions.ScaleMode == ScaleMode.Continuous ||
            //    diagram.AxisX.NumericScaleOptions.ScaleMode == ScaleMode.Interval)
            //{
            //    diagram.AxisY.Label.TextPattern = "{V:#,##0}";
            //}
        }

        // chart common legend design
        public void setChartLegendDesign(Legend legend, LegendMarkerMode markerMode = LegendMarkerMode.Marker)
        {
            // 범례
            legend.AlignmentHorizontal = LegendAlignmentHorizontal.Right; // 수평으로 우측에 정렬합니다.
            legend.AlignmentVertical = LegendAlignmentVertical.Top; // 수직으로 상단에 정렬합니다.
            legend.Margins.All = 8; // 여백 설정
            legend.Padding.All = 8; // 내부 여백 설정
            legend.MarkerMode = markerMode; // marker 설정(marker or checkbox)
        }
        #endregion
        #region spectrum axis 설정
        public SecondaryAxisY initSpectrumSecondaryAxisY(ChartControl chart)
        {
            // 우측 Y축 생성
            SecondaryAxisY secondaryAxisY = new SecondaryAxisY();
            if (chart.Diagram != null)
            {
                ((XYDiagram)chart.Diagram).SecondaryAxesY.Clear();
                ((XYDiagram)chart.Diagram).SecondaryAxesY.Add(secondaryAxisY);
                secondaryAxisY.Title.Text = "Reference absorbance";
            }
            return secondaryAxisY;
        }
        #endregion
        #region spectrum 변환 (absorbance 변환, baseline 보정)
        private List<double> CalculateSpectrum(List<double> data, EnviHeaderStruct structs)
        {
            //List<double> doubleData = Enumerable.Range(0, data.Count).Select(x => (double)x).ToList();
            //List<float> doubleData = data.Select(x => Convert.ToDouble(x.Trim())).ToList();
            List<double> doubleData = data;

            // doubleData 를 a=log(100/T%) 공식 사용하여 변환
            //if (structs.zplot_type.Contains(ZPlotType.Transmittance.ToDescription()))
            //    doubleData = CalculateTransmittanceToAbsorbance(doubleData);
            if (structs.zplot_type.Contains(ExtractMap.MapUnitY.Transmittance.ToDescription()))
                doubleData = CalculateTransmittanceToAbsorbance(doubleData);

            // spectrum series: baseline 처리
            List<double> baseline = CalculateLinearBaseline(doubleData);
            List<double> correctedSpectrum = CorrectSpectrum(doubleData, baseline);

            return correctedSpectrum;
        }
        private List<double> CalculateTransmittanceToAbsorbance(List<double> data)
        {
            // 예외처리
            if (data.Min() < 0)
                return data;

            return data.Select(x => -Math.Log10(x / 100.0)).ToList();
        }
        private List<double> CalculateLinearBaseline(List<double> data)
        {
            List<double> baseline = new List<double>();

            // 선형 회귀를 사용하여 베이스라인 계산
            var xData = Enumerable.Range(0, data.Count).Select(x => (double)x).ToArray();
            var yData = data.ToArray();

            // 예외처리
            if (xData.Length == 0 || yData.Length == 0)
                return baseline;

            // 선형 회귀를 사용하여 베이스라인 계산
            var p = SimpleRegression.Fit(xData, yData);
            double intercept = p.Item1;
            double slope = p.Item2;
            
            for (int i = 0; i < data.Count; i++)
            {
                double baselineValue = intercept + slope * i;
                baseline.Add(baselineValue);
            }
            return baseline;
        }
        private List<double> CorrectSpectrum(List<string> spectrum, List<double> baseline)
        {
            // 스펙트럼 보정 (원시 데이터에서 베이스라인 빼기)
            List<double> corrected = new List<double>();
            for (int i = 0; i < spectrum.Count; i++)
            {
                corrected.Add(Convert.ToDouble(spectrum[i]) - baseline[i]);
            }
            return corrected;
        }
        private List<double> CorrectSpectrum(List<double> spectrum, List<double> baseline)
        {
            // 스펙트럼 보정 (원시 데이터에서 베이스라인 빼기)
            List<double> corrected = new List<double>();
            for (int i = 0; i < spectrum.Count; i++)
            {
                corrected.Add(spectrum[i] - baseline[i]);
            }
            return corrected;
        }
        private static double stringToDouble(string item)
        {
            return double.Parse(item);
        }
        #endregion
        #region 색상 보정
        public System.Drawing.Color convertHexToRgb(string hexCode)
        {
            System.Drawing.Color color = System.Drawing.Color.Transparent;
            try { color = System.Drawing.ColorTranslator.FromHtml(hexCode); }
            catch { XtraMessageBox.Show("Failed to load color", "notice"); }
            return color;
        }
        public string convertRgbToHex(System.Drawing.Color color)
        {
            return "#" + color.R.ToString("X2") + color.G.ToString("X2") + color.B.ToString("X2");
        }
        public OpenCvSharp.Scalar convertHexToScalar(string hex)
        {
            // HEX 색상을 BGR Scalar로 변환하는 메서드
            // HEX 색상을 RGB로 변환
            System.Drawing.Color color = System.Drawing.ColorTranslator.FromHtml(hex);

            // BGR 순서로 Scalar 생성
            return new OpenCvSharp.Scalar(color.B, color.G, color.R);
        }

        public System.Drawing.Color backgroundHexToForeColor(string hexCode)
        {
            // 밝기 계산
            float hexBrightness = convertHexToRgb(hexCode).GetBrightness();
            float standardBrightness = convertHexToRgb("#888888").GetBrightness();

            // color 지정
            Color foreColor = new Color();            
            if (hexBrightness >= standardBrightness) { foreColor = Color.Black; }
            if (hexBrightness < standardBrightness) { foreColor = Color.White; }

            return foreColor;
        }
        private System.Drawing.Color darknessHexToLineChart(string hexCode)
        {
            // 밝기 계산
            float hexBrightness = convertHexToRgb(hexCode).GetBrightness();
            float standardBrightness = convertHexToRgb("#888888").GetBrightness();

            // color 지정
            Color foreColor = convertHexToRgb(hexCode);
            if (hexBrightness < standardBrightness)
            {
                Color whiteColor = convertHexToRgb("#FFFFFF");
                foreColor = Color.FromArgb(
                    (whiteColor.R - foreColor.R) / 2 + foreColor.R,
                    (whiteColor.G - foreColor.G) / 2 + foreColor.G,
                    (whiteColor.B - foreColor.B) / 2 + foreColor.B);
            }

            return foreColor;
        }
        #endregion
    }
}
