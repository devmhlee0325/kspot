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

using KSPOT.Helpers;
using KSPOT.Helpers.Database;
using DevExpress.Charts;
using DevExpress.XtraCharts;
using KSPOT.Models;
using DevExpress.Charts.Native;
using DevExpress.ClipboardSource.SpreadsheetML;

namespace KSPOT.Views.Concrete
{
    public partial class ThemeListChart : DevExpress.XtraEditors.XtraUserControl
    {
        private SQLiteSingleton instance;
        internal ThemeListModel _model;
        private NoDataView _noDataView;

        private int _themeSeq = 0;

        public ThemeListChart(int t_seq)
        {
            InitializeComponent();
            Setup();

            _themeSeq = t_seq;

            // Bar Manager Design 설정
            Helpers.UI.BarHelper.initBarManager(barManager1);
        }
        #region Setup
        public void Setup()
        {
            InstanceSetting();

            // nodataview 설정
            _noDataView = new NoDataView();
            _noDataView.initializeView(this);
        }
        private void InstanceSetting()
        {
            instance = SQLiteSingleton.Instance;
            _model = new ThemeListModel();
        }
        #endregion
        #region Event
        private void DashboardView_Load(object sender, EventArgs e)
        {
            // Tile 색상 설정
            tablePanel3.BackColor = SkinHelper.getSkinColor(SkinColorType.Paint_High);
            tablePanel4.BackColor = SkinHelper.getSkinColor(SkinColorType.Paint_High);
            tablePanel5.BackColor = SkinHelper.getSkinColor(SkinColorType.Paint_High);
            tablePanel6.BackColor = SkinHelper.getSkinColor(SkinColorType.Paint_High);

            labelControl1.ForeColor = SkinHelper.getSkinColor(SkinColorType.Brush_High);
            labelControl4.ForeColor = SkinHelper.getSkinColor(SkinColorType.Brush_High);
            labelControl6.ForeColor = SkinHelper.getSkinColor(SkinColorType.Brush_High);
            labelControl3.ForeColor = SkinHelper.getSkinColor(SkinColorType.Brush_High);
            lbParticleCnt.ForeColor = SkinHelper.getSkinColor(SkinColorType.Brush_High);
            labelControl2.ForeColor = SkinHelper.getSkinColor(SkinColorType.Brush_High);
            lbMaxLength.ForeColor = SkinHelper.getSkinColor(SkinColorType.Brush_High);
            lbMostMaterial.ForeColor = SkinHelper.getSkinColor(SkinColorType.Brush_High);

            // 폰트 설정
            lbParticleCnt.Font = Helpers.FontManager.customFont(16, Helpers.ExtFontStyle.SemiBold);
            labelControl2.Font = Helpers.FontManager.customFont(16, Helpers.ExtFontStyle.SemiBold);
            lbMaxLength.Font = Helpers.FontManager.customFont(16, Helpers.ExtFontStyle.SemiBold);
            lbMostMaterial.Font = Helpers.FontManager.customFont(16, Helpers.ExtFontStyle.SemiBold);
        }
        private void barEditItem4_EditValueChanged(object sender, EventArgs e)
        {
            //DevExpress.XtraBars.BarEditItem box = sender as DevExpress.XtraBars.BarEditItem;
            //string value = box.EditValue.ToString();

            // 타일 출력
            showStatstics();

            // 차트 출력
            showMaterialChart();
            showParticleLengthChart();
            showParticleDatetimeChart();
            //showCategoryChart();
            //showShapeChart();
            showSampleCountChart();
        }
        #endregion
        public void initializeDashboard()
        {
            // 차트 초기화
            new ChartHelper().setEmptyChartText(chartControl1, "There are no samples added in the last 7 days");
            new ChartHelper().setEmptyChartText(chartControl2, "There are no analysis results");
            new ChartHelper().setEmptyChartText(chartControl3, "There are no analysis results");
            new ChartHelper().setEmptyChartText(chartControl4, "There are no analysis results");
            //new ChartHelper().setEmptyChartText(chartControl5, "There are no analysis results");

            // 컨트롤 초기화, 차트 출력
            initializeControls();
        }

        private void initializeControls()
        {
            // 분석방법: 데이터 바인딩
            DataTable dt = _model.loadAnalysisMethod(_themeSeq);
            repositoryItemLookUpEdit2.DataSource = dt;
            repositoryItemLookUpEdit2.ValueMember = "CD";
            repositoryItemLookUpEdit2.DisplayMember = "CD_DESC_EN";
            repositoryItemLookUpEdit2.NullText = "No data";

            // 디자인 설정
            repositoryItemLookUpEdit2.PopulateColumns();
            repositoryItemLookUpEdit2.Columns[0].Visible = false;
            repositoryItemLookUpEdit2.ShowHeader = false;

            // 초기값 설정
            if (dt.Rows.Count > 0)
                barEditItem4.EditValue = dt.Rows[0]["CD"].ToString();
            else
                _noDataView.visibleView(true);

            // 분석된 데이터가 없는경우
            if (_model.isAnalysisData(_themeSeq) == false)
                _noDataView.visibleView(true);
        }

        private void showStatstics()
        {
            //// 검출 된 입자 평균 개수
            //DataTable dt1 = _model.loadStatsticsParticleAverage(_themeSeq);
            //if (dt1.Rows.Count > 0)
            //{
            //    double count = Convert.ToDouble(dt1.Rows[0]["CNT"].ToString());
            //    lbParticleCnt.Text = count.ToString("#,###");
            //}

            //// 검출 된 입자 평균 AREA, LENGTH
            //DataTable dt2 = _model.loadStatsticsSizeAverage(_themeSeq);
            //if (dt2.Rows.Count > 0)
            //{
            //    double area = Convert.ToDouble(dt2.Rows[0]["AREA"].ToString());
            //    double length = Convert.ToDouble(dt2.Rows[0]["LENGTH"].ToString());
            //    labelControl2.Text = area.ToString("#,###");
            //    lbMaxLength.Text = length.ToString("#,###");
            //}

            DataTable dt5 = _model.loadStatsticsCount(_themeSeq);
            if (dt5.Rows.Count > 0)
            {
                lbParticleCnt.Text = Convert.ToDouble(dt5.Rows[0]["SAMP_CNT"].ToString()).ToString("#,###");
                labelControl2.Text = Convert.ToDouble(dt5.Rows[0]["FILE_CNT"].ToString()).ToString("#,###");
                lbMaxLength.Text = Convert.ToDouble(dt5.Rows[0]["PTC_CNT"].ToString()).ToString("#,###");
            }

            // 많이 검출 된 입자 재질
            DataTable dt3 = _model.loadStatsticsMostMaterial(_themeSeq);
            if (dt3.Rows.Count > 0)
                lbMostMaterial.Text = dt3.Rows[0]["CLS_NM"].ToString();

            // 많이 검출 된 입자 모양
            //DataTable dt4 = _model.loadStatsticsMostShape(_themeSeq);
            //if (dt4.Rows.Count > 0)
            //    labelControl5.Text = dt4.Rows[0]["SHP_NM"].ToString();
        }

        public void showParticleDatetimeChart()
        {
            ChartControl chartControl = chartControl1;

            // 시간 별 분석 검출 입자 수
            DataTable dt = _model.loadSampleCountAsDateChart(_themeSeq);
            if (dt.Rows.Count > 0)
            {
                // Chart Data 설정
                chartControl.Series.Clear(); // series 초기화
                chartControl.DataSource = dt;

                // Series 설정
                Series series1 = new Series("material", ViewType.Bar);
                series1.ArgumentDataMember = "ANLY_DATE";
                series1.ArgumentScaleType = ScaleType.Auto;
                series1.ValueDataMembers.AddRange(new string[] { "CNT" });
                series1.Label.Font = FontManager.customFont(9);
                chartControl.Series.Add(series1);
                chartControl.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False; // Hide the legend (if necessary).

                // Diagram 디자인 설정
                XYDiagram diagram1 = (XYDiagram)chartControl.Diagram;
                new ChartHelper().BarChartDiagramDesignHelper(diagram1);
                //diagram1.EnableAxisXZooming = true;
                //diagram1.EnableAxisYZooming = true;
                diagram1.AxisX.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
                diagram1.AxisY.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
                diagram1.AxisX.Title.Text = "Day";
                diagram1.AxisY.Title.Text = "Sample counts";
                diagram1.AxisX.Title.Font = FontManager.customFont(9);
                diagram1.AxisY.Title.Font = FontManager.customFont(9);

                // Diagram 범위 설정
                diagram1.AxisX.DateTimeScaleOptions.AutoGrid = false;
                diagram1.AxisX.DateTimeScaleOptions.ScaleMode = ScaleMode.Manual;
                diagram1.AxisX.DateTimeScaleOptions.MeasureUnit = DateTimeMeasureUnit.Day;
                diagram1.AxisX.DateTimeScaleOptions.GridAlignment = DateTimeGridAlignment.Month;
                diagram1.AxisX.DateTimeScaleOptions.GridSpacing = 1;

                var maxFrequency = dt.AsEnumerable().Max(p => p.Field<Int64>("CNT"));
                new ChartHelper().BarChartStepAxisY(diagram1, maxFrequency);

                // chart title: 분석 시간 별 검출 빈도
                setChartTitle(chartControl, "Latest daily sample counts");

                // Legend
                setChartLegend(chartControl);
            }
        }

        private void showSampleCountChart()
        {
            ChartControl chartControl = chartControl2;

            // ALL project 선택 시: 프로젝트 별 시료 건수
            if (_themeSeq == 0)
            {
                // 프로젝트 별 시료 건수
                DataTable dt = _model.loadSampleCountAsProjectChart();
                chartControl.Series.Clear(); // series 초기화
                chartControl.DataSource = dt;
                Series series1 = new Series("sample", ViewType.Bar);
                series1.ArgumentDataMember = "PROJ_NM";
                series1.ArgumentScaleType = ScaleType.Auto;
                series1.ValueDataMembers.AddRange(new string[] { "CNT" });
                series1.Label.Font = FontManager.customFont(9);
                chartControl.Series.Add(series1);
                chartControl.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False; // Hide the legend (if necessary).
                XYDiagram diagram1 = (XYDiagram)chartControl.Diagram; diagram1.EnableAxisXZooming = true;
                //diagram1.EnableAxisYZooming = true;
                diagram1.AxisX.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
                diagram1.AxisY.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
                diagram1.AxisX.Title.Text = "Project";
                diagram1.AxisY.Title.Text = "Sample counts";
                diagram1.AxisX.Title.Font = FontManager.customFont(9);
                diagram1.AxisY.Title.Font = FontManager.customFont(9);
                diagram1.AxisX.DateTimeScaleOptions.AutoGrid = false;
                diagram1.AxisX.DateTimeScaleOptions.ScaleMode = ScaleMode.Manual;
                diagram1.AxisX.DateTimeScaleOptions.MeasureUnit = DateTimeMeasureUnit.Day;
                diagram1.AxisX.DateTimeScaleOptions.GridAlignment = DateTimeGridAlignment.Month;
                diagram1.AxisX.DateTimeScaleOptions.GridSpacing = 1;

                var maxFrequency = dt.AsEnumerable().Max(p => p.Field<Int64>("CNT"));
                new ChartHelper().BarChartStepAxisY(diagram1, maxFrequency);

                // chart title: 분석 시간 별 검출 빈도
                setChartTitle(chartControl, "Sample counts by project");
            }
            // 특정 project 선택 시: 월별 분석시료 건수(연도/월별)
            else
            {
                // 월별 분석시료 건수(연도/월별)
                DataTable dt = _model.loadSampleCountAsMonthChart(_themeSeq);
                chartControl.Series.Clear(); // series 초기화
                chartControl.DataSource = dt;

                // Series 설정
                Series series1 = new Series("sample", ViewType.Bar);
                series1.ArgumentDataMember = "REG_DATE";
                series1.ArgumentScaleType = ScaleType.Auto;
                series1.ValueDataMembers.AddRange(new string[] { "CNT" });
                series1.Label.Font = FontManager.customFont(9);
                chartControl.Series.Add(series1);
                chartControl.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False; // Hide the legend (if necessary).

                // Diagram 디자인 설정
                XYDiagram diagram1 = (XYDiagram)chartControl.Diagram;
                new ChartHelper().BarChartDiagramDesignHelper(diagram1);
                //diagram1.EnableAxisYZooming = true;
                diagram1.AxisX.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
                diagram1.AxisY.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
                diagram1.AxisX.Title.Text = "Month";
                diagram1.AxisY.Title.Text = "Sample counts";
                diagram1.AxisX.Title.Font = FontManager.customFont(9);
                diagram1.AxisY.Title.Font = FontManager.customFont(9);
                diagram1.AxisX.DateTimeScaleOptions.AutoGrid = false;
                diagram1.AxisX.DateTimeScaleOptions.ScaleMode = ScaleMode.Manual;
                diagram1.AxisX.DateTimeScaleOptions.MeasureUnit = DateTimeMeasureUnit.Day;
                diagram1.AxisX.DateTimeScaleOptions.GridAlignment = DateTimeGridAlignment.Month;
                diagram1.AxisX.DateTimeScaleOptions.GridSpacing = 1;

                var maxFrequency = dt.AsEnumerable().Max(p => p.Field<Int64>("CNT"));
                new ChartHelper().BarChartStepAxisY(diagram1, maxFrequency);

                // chart title: 분석 시간 별 검출 빈도
                setChartTitle(chartControl, "Monthly sample counts");
            }

            // Legend
            setChartLegend(chartControl);
        }

        private void showMaterialChart()
        {
            ChartControl chartControl = chartControl3;

            // 입자재질 별 count
            DataTable dt = _model.loadMaterialChart(_themeSeq);
            if (dt.Rows.Count > 0)
            {
                chartControl.Series.Clear(); // series 초기화
                chartControl.DataSource = dt;
                Series series1 = new Series("material", ViewType.Pie);
                series1.ArgumentDataMember = "CLS_NM";
                series1.ValueDataMembers.AddRange(new string[] { "COUNT" });
                series1.LegendTextPattern = "{A}";
                series1.Label.TextPattern = "{A}: {VP:P1}";
                series1.Label.Font = FontManager.customFont(9);
                chartControl.Series.Add(series1);
                //chartControl.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False; // Hide the legend (if necessary).

                // chart title: 물질 별 검출 비율
                setChartTitle(chartControl, "Detection by material");

                // Legend
                setChartLegend(chartControl);

                // pie series design 설정
                setPieSeriesDesign(series1);
            }
        }

        private void showParticleLengthChart()
        {
            ChartControl chartControl = chartControl4;

            // 입자크기 별 count
            DataTable dt = _model.loadParticleLengthChart(_themeSeq);
            if (dt.Rows.Count > 0)
            {
                // Chart Control(Series) 설정
                chartControl.Series.Clear();
                chartControl.DataSource = dt;
                chartControl.SeriesTemplate.SeriesDataMember = "CLS_NM";
                chartControl.SeriesTemplate.ArgumentDataMember = "LENGTH";
                chartControl.SeriesTemplate.ValueDataMembers.AddRange(new string[] { "COUNT" });

                SideBySideStackedBarSeriesView view = new SideBySideStackedBarSeriesView();
                chartControl.SeriesTemplate.View = view;
                view.BarWidth = 1;

                // Diagram 디자인 설정
                XYDiagram diagram1 = (XYDiagram)chartControl.Diagram;
                new ChartHelper().BarChartDiagramDesignHelper(diagram1);
                //diagram1.EnableAxisXZooming = true;
                diagram1.AxisX.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
                diagram1.AxisY.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
                diagram1.AxisX.Title.Text = "Length(㎛)";
                diagram1.AxisY.Title.Text = "Frequency";
                diagram1.AxisX.Title.Font = FontManager.customFont(9);
                diagram1.AxisY.Title.Font = FontManager.customFont(9);

                // Diagram 범위 설정
                double unit = 50;
                double maxVal = double.Parse(dt.Select().Max(x => x.ItemArray[1]).ToString());
                double minVal = double.Parse(dt.Select().Min(x => x.ItemArray[1]).ToString());
                diagram1.AxisX.WholeRange.MinValue = minVal - (minVal % unit);
                diagram1.AxisX.WholeRange.MaxValue = maxVal - (maxVal % unit) + unit;
                diagram1.AxisX.WholeRange.SideMarginsValue = 1;
                diagram1.AxisX.NumericScaleOptions.AggregateFunction = AggregateFunction.Sum;
                diagram1.AxisX.NumericScaleOptions.ScaleMode = ScaleMode.Interval;
                diagram1.AxisX.NumericScaleOptions.IntervalOptions.DivisionMode = IntervalDivisionMode.Width;
                diagram1.AxisX.NumericScaleOptions.IntervalOptions.Width = unit;
                diagram1.AxisX.NumericScaleOptions.IntervalOptions.GridLayoutMode = GridLayoutMode.GridAndLabelShifted;
                diagram1.AxisX.NumericScaleOptions.IntervalOptions.Pattern = "{A1:F0}-{A2:F0}";

                var maxFrequency = dt.AsEnumerable()
                    .GroupBy(row => Math.Floor(row.Field<Int64>("LENGTH") / unit) * unit)
                    .Select(g => new { BinStart = g.Key, FrequencySum = g.Sum(r => r.Field<Int64>("COUNT")) })
                    .OrderByDescending(g => g.FrequencySum)
                    .FirstOrDefault();
                new ChartHelper().BarChartStepAxisY(diagram1, maxFrequency.FrequencySum);

                // CLS_NM 컬럼 값 설정
                //lbMaxLength.Text = dt.AsEnumerable()
                //                       .Max(x => Convert.ToDouble(x["LENGTH"])).ToString();

                // chart title: 입자 사이즈 별 검출 물질 빈도
                setChartTitle(chartControl, "Detection by particle length");

                // Legend
                setChartLegend(chartControl);
            }
        }

        private void setChartTitle(ChartControl chart, string title, int fontSize=12)
        {
            // 제목
            ChartTitle chartTitle = new ChartTitle()
            {
                Text = title, // 타이틀 입력
                Alignment = StringAlignment.Center,
                Dock = ChartTitleDockStyle.Top,
                Font = FontManager.customFont(fontSize, ExtFontStyle.ExtraBold)
            };
            chart.Titles.Clear();
            chart.Titles.Add(chartTitle);

            chart.PaletteName = GlobalVariable.defaultChartPalette; // default palette
        }

        private void setChartLegend(ChartControl chart)
        {
            // 범례
            Legend legend = chart.Legend;
            legend.AlignmentHorizontal = LegendAlignmentHorizontal.Right; // 수평으로 우측에 정렬합니다.
            legend.AlignmentVertical = LegendAlignmentVertical.Top; // 수직으로 상단에 정렬합니다.
            legend.Margins.All = 8; // 여백 설정
            legend.Padding.All = 8; // 내부 여백 설정
        }

        private void setPieSeriesDesign(Series series)
        {
            // Access the view-type-specific options of the series.
            PieSeriesView myView = (PieSeriesView)series.View;

            // Specify a data filter to explode points.
            myView.ExplodedPointsFilters.Add(new SeriesPointFilter(SeriesPointKey.Value_1,
                DataFilterCondition.GreaterThanOrEqual, 10));
            //myView.ExplodedPointsFilters.Add(new SeriesPointFilter(SeriesPointKey.Argument,
            //    DataFilterCondition.NotEqual, "Others"));
            myView.ExplodeMode = PieExplodeMode.UseFilters;
            myView.ExplodedDistancePercentage = 1;
            myView.RuntimeExploding = true;
        }
    }
}
