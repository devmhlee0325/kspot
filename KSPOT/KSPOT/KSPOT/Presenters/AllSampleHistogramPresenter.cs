using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using KSPOT.Helpers;
using KSPOT.Models;
using KSPOT.Views.Abstract;
using KSPOT.Views.Concrete;
using MathNet.Numerics.Distributions;
using MathNet.Numerics.Statistics;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace KSPOT.Presenters
{
    class AllSampleHistogramPresenter
    {
        private readonly IAllSampleHistogramView _view;
        private AllSampleHistogramModel _model;        

        public AllSampleHistogramPresenter(IAllSampleHistogramView view)
        {
            _view = view;

            Setup();
            WireViewEvents();
        }

        private void Setup()
        {
            _model = new AllSampleHistogramModel();
            
            new Helpers.UI.DockPanelManager().initDockManager(_view.dockManager);
            loadClassList();
            loadMaterialList();
        }

        private void WireViewEvents()
        {
            _view.LoadView += _view_LoadView;
            _view.MaterialBoxSelectedValueChanged += _view_MaterialBoxSelectedValueChanged;
            _view.ClassSelectedValueChanged += _view_ClassSelectedValueChanged;
            _view.SizeRangeEditValueChanged += _view_SizeRangeEditValueChanged;
        }

        private void _view_LoadView(object sender, EventArgs e)
        {
            InitHistogramChart();
        }

        private void _view_ClassSelectedValueChanged(object sender, EventArgs e)
        {
            var box = sender as ListBoxControl;
            if (box != null)
            {
                _view.classSeq = box.SelectedIndex > 0 ? box.SelectedIndex.ToString() : null;
                loadMaterialList();
                InitHistogramChart();
            }
        }
        private void _view_MaterialBoxSelectedValueChanged(object sender, EventArgs e)
        {
            var listBox = sender as ImageListBoxControl;
            if (listBox != null)
            {
                _view.materialName = listBox.SelectedIndex > 0 ? listBox.SelectedValue.ToString() : "";
                InitHistogramChart();
            }
        }

        private void _view_SizeRangeEditValueChanged(object sender, EventArgs e)
        {
            InitHistogramChart();
        }

        private void loadClassList()
        {
            _view.classBox.Items.Clear();

            DataTable dt = _model.loadCategory(_view.projSeq);
            _view.classBox.DisplayMember = "CATE_NM";
            _view.classBox.ValueMember = "CATE_SEQ";
            _view.classBox.DataSource = dt;

            //if (dt.Rows.Count > 0)
            //{
            //    for (int cnt = 1; cnt < dt.Rows.Count+1; cnt++)
            //        _view.classSeq += $"'{cnt}',";
            //    _view.classSeq = _view.classSeq.Substring(0, _view.classSeq.Length - 1);
            //}
            _view.classSeq = null;
        }

        private void loadMaterialList()
        {
            // image list 초기화
            _view.materialBox.Items.Clear();
            ImageList imageList = new ImageList();
            _view.materialBox.ImageList = imageList;

            // 초기값(ALL) 입력
            System.Drawing.Bitmap initImage = new System.Drawing.Bitmap(16, 16);
            using (System.Drawing.Graphics gr = System.Drawing.Graphics.FromImage(initImage))
                gr.FillRectangle(new System.Drawing.SolidBrush(System.Drawing.Color.Transparent), new System.Drawing.Rectangle(0, 0, initImage.Width, initImage.Height));
            imageList.Images.Add(initImage);
            _view.materialBox.Items.Add("ALL", 0);

            // 데이터 입력
            //System.Data.DataTable dt_material = _model.loadLibraryMaterial();

            // 물질 load
            System.Data.DataTable dt_material = _model.loadMaterial(_view.projSeq, _view.classSeq);
            System.Data.DataRow dr_init = dt_material.NewRow();

            for (int row = 0; row < dt_material.Rows.Count; row++)
            {
                string hex = dt_material.Rows[row]["ATTR1"].ToString();
                System.Drawing.Color color = new ChartHelper().convertHexToRgb(hex);

                System.Drawing.Bitmap image = new System.Drawing.Bitmap(16, 16);
                using (System.Drawing.Graphics gr = System.Drawing.Graphics.FromImage(image))
                    gr.FillRectangle(new System.Drawing.SolidBrush(color), new System.Drawing.Rectangle(0, 0, image.Width, image.Height));
                imageList.Images.Add(image);
                _view.materialBox.Items.Add(dt_material.Rows[row]["NAME"].ToString(), row + 1);
            }
        }

        private void InitHistogramChart()
        {
            _view.histogramChart.Controls.Clear();
            _view.histogramChart.Series.Clear();
            _view.histogramChart.Titles.Clear();

            if (_view.materialBox.SelectedValue == null)
                return;

            System.Data.DataTable table = _model.loadHistogramData(_view.projSeq, _view.classSeq, _view.materialName);

            // 선택된 항목명 출력
            //string subTitle = _view.materialBox.SelectedValue.ToString();
            string subTitle = string.Empty;
            subTitle += _view.classBox.SelectedIndex == 0 ? string.Empty : $"{_view.classBox.GetItemText(_view.classBox.SelectedIndex)},";
            subTitle += _view.materialBox.SelectedIndex == 0 ? string.Empty : $"{_view.materialBox.SelectedValue.ToString()},";
            if (subTitle.Length > 0)
                subTitle = subTitle.Substring(0, subTitle.Length - ",".Length);

            new ChartHelper().InitHistogramChart(_view.histogramChart, table, Convert.ToDouble(_view.sizeRange.EditValue), subTitle);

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
                chartDesign(_view.histogramChart);
                diagramDesign(diagram, table);
                distributionDesign(diagram, line, table);
            }
            else
            {
                NoDataView noDataView = new NoDataView();
                noDataView.initializeView(_view.histogramChart);
                noDataView.visibleView();
            }*/
        }
        /*
        private void chartDesign(ChartControl chart)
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
            chartTitle1.Text = $"[{_view.materialBox.SelectedValue}] - Histogram & Distribution for particle length";
            chartTitle1.Alignment = StringAlignment.Center;
            chartTitle1.Dock = ChartTitleDockStyle.Top;
            chartTitle1.Font = FontManager.customFont(12, ExtFontStyle.ExtraBold);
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
            diagram.AxisX.Title.Text = "Length(㎛)";
            diagram.AxisX.Title.Font = FontManager.customFont(9);
            diagram.AxisY.Title.Visibility = DevExpress.Utils.DefaultBoolean.True;
            diagram.AxisY.Title.Alignment = StringAlignment.Center;
            diagram.AxisY.Title.Text = "Frequency";
            diagram.AxisY.Title.Font = FontManager.customFont(9);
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
    }
}
