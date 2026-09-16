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
using DevExpress.XtraCharts;
using System.IO;
using KSPOT.Helpers;

namespace KSPOT.Views.Concrete
{
    public partial class SpectrumView : DevExpress.XtraEditors.XtraUserControl
    {
        public ChartControl spectrumChart
        {
            get { return chartControl; }
            set { chartControl = value; }
        }
        public DevExpress.XtraBars.BarEditItem refBarEditComboBox
        {
            get { return refBarEditItem; }
            set { refBarEditItem = value; }
        }
        public DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit refComboBox
        {
            get { return repositoryItemLookUpEdit1; }
            set { repositoryItemLookUpEdit1 = value; }
        }
        public DevExpress.XtraBars.BarEditItem zplotBarEditComboBox
        {
            get { return zplotBarEditItem; }
            set { zplotBarEditItem = value; }
        }
        public DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit zplotComboBox
        {
            get { return repositoryItemLookUpEdit2; }
            set { repositoryItemLookUpEdit2 = value; }
        }
        public DevExpress.XtraBars.Bar zplotBar
        {
            get { return bar2; }
            set { bar2 = value; }
        }

        private SecondaryAxisY _secondaryAxisY;

        public SpectrumView()
        {
            InitializeComponent();

            // 폰트 적용
            createExportBaseItem1.ItemAppearance.SetFont(Helpers.FontManager.customBarFont());
            barButtonItem1.ItemAppearance.SetFont(Helpers.FontManager.customBarFont());
            zplotBarEditItem.ItemAppearance.SetFont(Helpers.FontManager.customBarFont(9));
            refBarEditItem.ItemAppearance.SetFont(Helpers.FontManager.customBarFont(9));
            barCheckItem1.ItemAppearance.SetFont(Helpers.FontManager.customBarFont());
        }

        private void SpectrumView_Load(object sender, EventArgs e)
        {
            initToolbarComboBox();

            // spectrum design
            new Helpers.ChartHelper().setSpectrumDesign(chartControl, LegendMarkerMode.CheckBox);

            // Bar Manager Design 설정
            Helpers.UI.BarHelper.initBarManager(barManager1);
        }

        private void initToolbarComboBox()
        {
            // Reference 설정
            DataTable dt_ref = new Models.LibraryManageModel().loadLibraryMaterial();

            // 데이터 바인딩
            repositoryItemLookUpEdit1.DataSource = dt_ref;
            repositoryItemLookUpEdit1.ValueMember = "CODE";
            repositoryItemLookUpEdit1.DisplayMember = "NAME";
            repositoryItemLookUpEdit1.NullText = "None";

            // 디자인 설정
            repositoryItemLookUpEdit1.PopulateColumns();
            repositoryItemLookUpEdit1.Columns[0].Visible = false;
            repositoryItemLookUpEdit1.Columns[2].Visible = false;
            repositoryItemLookUpEdit1.ShowHeader = false;

            // zplot 설정
            DataTable dt_zplot = new Helpers.DataFileManager().loadZPlotTypeList();

            // 데이터 바인딩
            repositoryItemLookUpEdit2.DataSource = dt_zplot;
            repositoryItemLookUpEdit2.ValueMember = "CODE";
            repositoryItemLookUpEdit2.DisplayMember = "NAME";

            // 디자인 설정
            repositoryItemLookUpEdit2.PopulateColumns();
            repositoryItemLookUpEdit2.Columns[0].Visible = false;
            repositoryItemLookUpEdit2.ShowHeader = false;
        }

        public delegate void ZPlotChangedEvent(object sender, EventArgs e);
        public event ZPlotChangedEvent sndZPlotChangedEvent;
        private void zplotBarEditItem_EditValueChanged(object sender, EventArgs e)
        {
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.SpectrumView.ToInteger(), $"Selected zplot type");
            if (sndZPlotChangedEvent != null)
                sndZPlotChangedEvent(sender, e);
        }

        private void refBarEditItem_EditValueChanged(object sender, EventArgs e)
        {
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.SpectrumView.ToInteger(), $"Selected referencs");
            showSpectrumLibrary();
        }

        public void showSpectrumLibrary()
        {
            if (refBarEditItem.EditValue != null)
            {
                barCheckItem1.Enabled = true;
                string materialName = refBarEditItem.EditValue.ToString();
                showSpectrumLibrarySeries(materialName);
            }
            else
            {
                isPeakFullScale = false;
                barCheckItem1.Checked = false;
                barCheckItem1.Enabled = false;
            }
        }

        private void showSpectrumLibrarySeries(string materialName)
        {
            try
            {
                DevExpressHelper.Loading.Open();
                DevExpressHelper.Loading.Text("Show library spectrum");

                // 기존 libaray series 확인: 중복의 경우 종료
                for (int row = chartControl.Series.Count() - 1; row >= 0; row--)
                {
                    if (chartControl.Series[row].Name.Contains(materialName))
                    {
                        DevExpressHelper.Loading.Close();
                        return;
                    }
                }

                // 기존 library series 삭제
                for (int row = chartControl.Series.Count() - 1; row >= 0; row--)
                {
                    if (chartControl.Series[row].Name.Contains("Ref"))
                        chartControl.Series.RemoveAt(row);
                }

                // 우측 Y축 생성
                _secondaryAxisY = new Helpers.ChartHelper().initSpectrumSecondaryAxisY(chartControl);

                Models.LibraryManageModel _model = new Models.LibraryManageModel();
                DataTable dt_file = _model.loadSpectrumFile(materialName);
                for (int row = 0; row < dt_file.Rows.Count; row++)
                {
                    string spectrumSeq = dt_file.Rows[row]["CODE"].ToString();
                    DataTable spectrumData = _model.loadSpectrumCoordinate(spectrumSeq);
                    string seriesName = $"{materialName} Ref {(row + 1).ToString()}";
                    Series referenceSeries = new Helpers.ChartHelper().loadLibraryDotSeries(spectrumData, seriesName, materialName);

                    chartControl.Series.Add(referenceSeries);

                    // 우측 Y축 반영
                    LineSeriesView libarayLine = referenceSeries.View as LineSeriesView;

                    XYDiagram diagram = chartControl.Diagram as XYDiagram;
                    if (diagram != null)
                    {
                        if (!diagram.SecondaryAxesY.Contains(_secondaryAxisY))
                        {
                            diagram.SecondaryAxesY.Add(_secondaryAxisY);
                        }
                    }
                    libarayLine.AxisY = _secondaryAxisY;

                }

                // 우측 Y축 생성
                foreach (Series item in chartControl.Series)
                {
                    //chartControl.Series.Add(item); // Legend 중복 출력으로 삭제
                    ((LineSeriesView)item.View).AxisY = ((XYDiagram)chartControl.Diagram).AxisY;
                    ((LineSeriesView)item.View).AxisY.WholeRange.Auto = true;

                    if (!isPeakFullScale)
                    {
                        if (item.Name.Contains("Ref"))
                            ((LineSeriesView)item.View).AxisY = _secondaryAxisY;
                    }
                }

                // Series 범위 맞춤
                Series librarySeries = chartControl.Series[chartControl.Series.Count - 1];
                //((XYDiagram)chartControl.Diagram).AxisX.VisualRange.SetMinMaxValues(librarySeries.axis)
                if (librarySeries.Points.Count > 0)
                {
                    // X축 범위 설정
                    double minX = librarySeries.Points.Min(p => Convert.ToDouble(p.Argument));
                    double maxX = librarySeries.Points.Max(p => Convert.ToDouble(p.Argument));
                    ((XYDiagram)chartControl.Diagram).AxisX.WholeRange.SetMinMaxValues(minX, maxX);
                    ((XYDiagram)chartControl.Diagram).AxisX.WholeRange.AutoSideMargins = false;
                    ((XYDiagram)chartControl.Diagram).AxisX.WholeRange.SideMarginsValue = (maxX - minX) / 1000.0;
                }
            }
            catch (Exception ex)
            {
                LogSingleton.Instance.Log(LogLevel.Warning, LogNumber.SpectrumView.ToInteger(), ex);
            }
            finally { DevExpressHelper.Loading.Close(); }

            // spectrum design
            new Helpers.ChartHelper().setSpectrumDesign(chartControl, LegendMarkerMode.CheckBox);
        }
        bool isPeakFullScale = false;

        private void barCheckItem1_CheckedChanged(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.SpectrumView.ToInteger(), $"Checked peak full scale");
            isPeakFullScale = barCheckItem1.Checked ? true : false;

            // Peak full scale on/off
            try
            {
                Series[] allSeries = chartControl.Series.ToArray();
                chartControl.Series.Clear();

                // 우측 Y축 생성
                foreach (Series item in allSeries)
                {
                    chartControl.Series.Add(item);
                    ((LineSeriesView)item.View).AxisY = ((XYDiagram)chartControl.Diagram).AxisY;
                    ((LineSeriesView)item.View).AxisY.WholeRange.Auto = true;

                    if (!isPeakFullScale)
                    {
                        if (item.Name.Contains("Ref"))
                            ((LineSeriesView)item.View).AxisY = _secondaryAxisY;
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine($"SpectrumView CheckedChanged Error: {ex.Message}"); }

            // spectrum design
            new Helpers.ChartHelper().setSpectrumDesign(chartControl, LegendMarkerMode.CheckBox);
        }


        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.SpectrumView.ToInteger(), $"Clicked download");
            // 예외처리: checked series 확인
            int checkedCount = 0;
            Series checkedSeries = null;

            foreach (Series series in chartControl.Series)
            {
                if (series.CheckedInLegend)
                {
                    checkedCount++;
                    checkedSeries = series;
                }

                if (checkedCount > 1)
                {
                    XtraMessageBox.Show("Please select one series", "notice");
                    return;
                }
            }

            // csv 다운로드
            if (checkedSeries != null)
            {
                SaveFileDialog dialog = Helpers.DialogManager.saveCSVDialog();
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    // csv 출력
                    using (StreamWriter wr = new StreamWriter(dialog.FileName))
                    {
                        //// column header
                        //wr.WriteLine("wavenumbers,Absorbance");

                        //// spectrum data
                        //foreach (SeriesPoint item in checkedSeries.Points)
                        //    wr.WriteLine($"{item.NumericalArgument}, {item.Values[0]}");

                        for(int num = checkedSeries.Points.Count - 1; num >= 0; num--)
                        {
                            SeriesPoint item = checkedSeries.Points[num];
                            wr.WriteLine($"{item.NumericalArgument}, {item.Values[0]}");
                        }
                    }
                }
            }
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // zoom in
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.SpectrumView.ToInteger(), $"Clicked zoom in");
            try { ((XYDiagram)chartControl.Diagram).ZoomIn(); } catch { }
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // zoom out
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.SpectrumView.ToInteger(), $"Clicked zoom out");
            try { ((XYDiagram)chartControl.Diagram).ZoomOut(); } catch { }
        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // zoom reset
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.SpectrumView.ToInteger(), $"Clicked zoom reset");
            try { ((XYDiagram)chartControl.Diagram).ResetZoom(); } catch { }
        }
    }
}
