using DevExpress.XtraCharts;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace KSPOT.Helpers
{
    class LineDrawer
    {
        private bool isMeasureLine = false;
        private bool isMouseDown = false;
        private DiagramCoordinates firstCoordinate = null;
        private DiagramCoordinates secondCoordinate = null;
        private Series measureSeries = null;
        private ChartControl chartControl;

        public LineDrawer(ChartControl chartControl)
        {
            this.chartControl = chartControl;
            this.chartControl.MouseDown += ChartControl_MouseDown;
            this.chartControl.MouseMove += ChartControl_MouseMove;
            this.chartControl.MouseUp += ChartControl_MouseUp;
        }

        private void ChartControl_MouseDown(object sender, MouseEventArgs e)
        {
            if (isMeasureLine && e.Button == MouseButtons.Left)
            {
                isMouseDown = true;

                if (firstCoordinate == null && secondCoordinate == null)
                {
                    DiagramCoordinates coords = ((XYDiagram2D)chartControl.Diagram).PointToDiagram(e.Location);

                    firstCoordinate = coords;
                    secondCoordinate = coords;

                    if (!chartControl.Series.Any(s => s.Name == "LengthMeasurement"))
                    {
                        // 두 번째 포인트를 저장하고 두 포인트 사이에 선 추가
                        measureSeries = new Series("LengthMeasurement", ViewType.Line);
                        measureSeries.Points.Add(new SeriesPoint(firstCoordinate.NumericalArgument, firstCoordinate.NumericalValue));
                        measureSeries.Points.Add(new SeriesPoint(secondCoordinate.NumericalArgument, secondCoordinate.NumericalValue));
                        measureSeries.ShowInLegend = false;
                        chartControl.Series.Add(measureSeries);
                    }
                    else
                    {
                        UpdateMeasureLine(firstCoordinate, secondCoordinate);
                    }
                }
            }
        }

        private void ChartControl_MouseMove(object sender, MouseEventArgs e)
        {
            if (isMeasureLine && isMouseDown && firstCoordinate != null && secondCoordinate != null)
            {
                DiagramCoordinates coords = ((XYDiagram2D)chartControl.Diagram).PointToDiagram(e.Location);
                secondCoordinate = coords;
                UpdateMeasureLine(firstCoordinate, secondCoordinate);
            }
        }

        private void ChartControl_MouseUp(object sender, MouseEventArgs e)
        {
            if (isMeasureLine)
            {
                isMouseDown = false;

                firstCoordinate = null;
                secondCoordinate = null;
            }
        }

        private void UpdateMeasureLine(DiagramCoordinates _firstPoint, DiagramCoordinates _secondPoint)
        {
            if (measureSeries != null && _secondPoint != null)
            {
                measureSeries.Points.Clear();
                measureSeries.Points.Add(new SeriesPoint(_firstPoint.NumericalArgument, _firstPoint.NumericalValue));
                measureSeries.Points.Add(new SeriesPoint(_secondPoint.NumericalArgument, _secondPoint.NumericalValue));
            }
        }

        public void StartMeasurement()
        {
            isMeasureLine = true;
            chartControl.Cursor = Cursors.Cross;
        }

        public void EndMeasurement()
        {
            isMeasureLine = false;
            isMouseDown = false;

            firstCoordinate = null;
            secondCoordinate = null;
            if (chartControl.Series.Any(s => s.Name == "LengthMeasurement"))
            {
                chartControl.Series.Remove(measureSeries);
                measureSeries = null;
            }
            chartControl.Cursor = Cursors.Default;
        }
    }
}
