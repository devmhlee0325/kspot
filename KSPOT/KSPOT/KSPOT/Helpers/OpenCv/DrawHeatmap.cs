using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;

using OpenCvSharp;
using OpenCvSharp.Extensions;

using KSPOT.Views.Abstract;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace KSPOT.Helpers.OpenCv
{
    class DrawHeatmap
    {
        //public Bitmap initImageHeatmap(IOpenCvPanel _view)
        //{
        //    Bitmap bitmap = null;
        //    // 데이터 호출
        //    //List<string[]> pyEnviList = _parent._enviDataList;
        //    List<float[]> pyEnviList = _view.enviDataList;

        //    // 예외처리
        //    if (pyEnviList == null)
        //        return bitmap;

        //    _view.srcImage = drawHeatmap(pyEnviList);
        //    bitmap = _view.srcImage.ToBitmap();
        //    return bitmap;
        //}

        //public Mat drawHeatmap(List<float[]> enviDataList)
        //{
        //    // pixel size 처리
        //    int rows = enviDataList.Count;  // line
        //    int cols = enviDataList[0].Length; // sample

        //    // Matrix 초기화
        //    Mat matHeatmap = new Mat(new OpenCvSharp.Size(rows, cols), OpenCvSharp.MatType.CV_8UC3, new OpenCvSharp.Scalar(0, 0, 0));

        //    // 데이터를 히트맵 이미지로 변환
        //    for (int row = 0; row < rows; row++)
        //    {
        //        for (int col = 0; col < cols; col++)
        //        {
        //            // 데이터 값을 적절한 색상으로 매핑하여 heatmap 생성
        //            double value = Convert.ToDouble(enviDataList[row][col]);
        //            matHeatmap.Set(col, row, GetValueColor(value)); // col, row 순서로 전달
        //        }
        //    }

        //    return matHeatmap.Clone();
        //}
        public Mat drawHeatmap(List<float[]> enviDataList, EnviHeaderStruct enviStruct)
        {
            // pixel size 처리
            int rows = enviDataList.Count;  // line
            int cols = enviDataList[0].Length; // sample

            // Matrix 초기화
            Mat heatmapMat = new Mat(new OpenCvSharp.Size(rows, cols), OpenCvSharp.MatType.CV_8UC3, new OpenCvSharp.Scalar(0, 0, 0));

            // 데이터를 히트맵 이미지로 변환
            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < cols; col++)
                {
                    // 데이터 값을 적절한 색상으로 매핑하여 heatmap 생성
                    double value = Convert.ToDouble(enviDataList[row][col]);
                    heatmapMat.Set(col, row, GetValueColor(value)); // col, row 순서로 전달
                }
            }

            // 한국환경수도연구원 오류확인용
            string strStructInfo = $"samples: {enviStruct.samples} / lines: {enviStruct.lines}";
            LogSingleton.Instance.Log(LogLevel.Temp, LogNumber.OpenCv.ToInteger(), strStructInfo);
            string strHeatmapInfo = $"rows: {heatmapMat.Rows} / cols: {heatmapMat.Cols} / width: {heatmapMat.Width} / height: {heatmapMat.Height}";
            LogSingleton.Instance.Log(LogLevel.Temp, LogNumber.OpenCv.ToInteger(), strHeatmapInfo);

            OpenCvSharp.Mat resizeMat = new Helpers.OpenCv.DrawHeatmap().ResizeMat(heatmapMat, enviStruct);
            return resizeMat.Clone();
        }

        public Mat ResizeMat(Mat mosaicMat, double scaleFactor = 1)
        {
            // Resize & Upscale Image
            Mat resizeMat = new Mat();
            Cv2.Resize(mosaicMat, resizeMat, new OpenCvSharp.Size(mosaicMat.Width * scaleFactor, mosaicMat.Height * scaleFactor));
            return resizeMat;
        }
        public Mat ResizeMat(Mat mosaicMat, EnviHeaderStruct structs)
        {
            // Resize & Upscale Image
            Mat resizeMat = new Mat();
            Cv2.Resize(mosaicMat, resizeMat, new OpenCvSharp.Size(structs.image_width, structs.image_height));
            return resizeMat;
        }

        public (int, int) loadPosition(EnviHeaderStruct structs, OpenCvSharp.Point point)
        {
            // 좌표 원상복구
            int rows = Convert.ToInt32(structs.lines) - 1;
            int posX = (int)(point.X * structs.samples / structs.image_width);
            int posY = rows - (int)(point.Y * structs.lines / structs.image_height);

            // 예외처리: 범위 밖 좌표 선택 시
            if (posX < 0) posX = 0;
            if (posX >= structs.samples) posX = structs.samples - 1;
            if (posY < 0) posY = 0;
            if (posY >= structs.lines) posY = structs.lines - 1;

            return (posX, posY);
        }

        public OpenCvSharp.Point drawPosition(EnviHeaderStruct structs, OpenCvSharp.Point point)
        {
            int posX = (int)(point.X * structs.image_width / structs.samples);
            int posY = (int)((point.Y - 1) * structs.image_height / structs.lines);
            return new OpenCvSharp.Point(posX, posY);
        }

        private Vec3b GetValueColor(double value)
        {
            // 값을 0에서 6 사이의 범위로 매핑하여 BGR 색상을 반환합니다.
            // 0에 가까울수록 하늘색, 중간값은 노란색, 6에 가까울수록 빨간색으로 매핑합니다.
            double hue = (value / 6.0) * 120.0; // 색상(Hue) 값 계산 (0에서 120 사이의 값)

            // HSV 색상으로 변환
            Mat hsvColor = new Mat(1, 1, MatType.CV_8UC3, new Scalar(hue, 255, 255)); // 색상(Hue)은 0-120, 채도(Saturation)와 명도(Value)는 최대값(255)으로 설정
            Mat bgrColor = new Mat();
            Cv2.CvtColor(hsvColor, bgrColor, ColorConversionCodes.HSV2BGR); // HSV에서 BGR로 변환

            // 변환된 BGR 색상 값을 가져옴
            Vec3b bgrPixel = bgrColor.Get<Vec3b>(0, 0);

            //return bgrPixel;
            // BGR 순서를 RGB 순서로 변경
            return new Vec3b(bgrPixel.Item2, bgrPixel.Item1, bgrPixel.Item0);
        }

        public void drawHeatmapLegend(Panel panel, List<float[]> enviDataList)
        {
            // 최소값과 최대값 초기화
            double minValue = double.MaxValue;
            double maxValue = double.MinValue;

            // 모든 값 순회하여 최소값과 최대값 찾기
            foreach (float[] row in enviDataList)
            {
                foreach (float values in row)
                {
                    //if (double.TryParse(valueStr, out double value))
                    //{
                    //    minValue = Math.Min(minValue, value);
                    //    maxValue = Math.Max(maxValue, value);
                    //}
                    minValue = Math.Min(minValue, values);
                    maxValue = Math.Max(maxValue, values);
                }
            }

            //panel
            panel.Paint += (sender, e) => Panel_Paint(sender, e, minValue, maxValue);
            panel.Invalidate();
        }

        private void Panel_Paint(object sender, PaintEventArgs e, double minValue, double maxValue)
        {
            Panel panel = sender as Panel;
            if (panel == null) return;

            int panelWidth = panel.Width;
            int panelHeight = panel.Height - 60;

            // 패널 높이를 4등분하여 각 섹션에 색상 적용
            int numSections = 4;
            int sectionHeight = panelHeight / numSections;

            for (int section = 0; section < numSections; section++)
            {
                int startY = section * sectionHeight + 30;
                int endY = startY + sectionHeight;

                for (int y = startY; y < endY; y++)
                {
                    double ratio = (double)(y - startY) / sectionHeight;
                    double value = minValue + ratio * (maxValue - minValue) / numSections + (section * (maxValue - minValue) / numSections);
                    Color color = GetValueColor(value, minValue, maxValue);
                    using (Pen pen = new Pen(color))
                    {
                        e.Graphics.DrawLine(pen, panelWidth / 2, y, panelWidth, y);
                    }
                }
            }

            // 범례 텍스트 그리기
            using (StringFormat drawFormat = new StringFormat() { FormatFlags = StringFormatFlags.DirectionVertical})
            {
                var heightTick = (panel.Height - 60) / 10;
                double yTick = (maxValue - minValue) / 10;

                for(int i = 0; i <= 10; i++)
                {
                    double value = minValue + i * yTick;
                    int xPoint = (panel.Width / 2);
                    int yPoint = (panel.Height - 30) - (heightTick * i);

                    System.Drawing.Point point1 = new System.Drawing.Point(xPoint - 5, yPoint);
                    System.Drawing.Point point2 = new System.Drawing.Point(xPoint, yPoint);

                    e.Graphics.DrawLine(new Pen(GlobalVariable.defaultChartForeColor, 2), point1, point2);

                    using(Matrix matrix = new Matrix())
                    {
                        matrix.RotateAt(180, new PointF(xPoint - 3, yPoint + 10));
                        e.Graphics.MultiplyTransform(matrix);
                        e.Graphics.DrawString(value.ToString("0.00"), FontManager.customFont(8), GlobalVariable.defaultChartBrushColor, xPoint - 3, yPoint + 10, drawFormat);
                        matrix.Invert();
                        e.Graphics.MultiplyTransform(matrix);
                    }
                }
            }
        }

        private Color GetValueColor(double value, double minValue, double maxValue)
        {
            // 값을 0에서 1 사이의 범위로 매핑하여 RGB 색상을 반환
            double scaledValue = (value - minValue) / (maxValue - minValue); // 값을 0에서 1 사이로 스케일링

            if (maxValue.Equals(minValue))
                scaledValue = 0;

            int r = 0, g = 0, b = 0;

            if (scaledValue <= 0.25)
            {
                // Red to Yellow
                r = 255;
                g = (int)(scaledValue / 0.25 * 255);
                b = 0;
            }
            else if (scaledValue <= 0.5)
            {
                // Yellow to Light Green
                r = 255 - (int)((scaledValue - 0.25) / 0.25 * 127);
                g = 255;
                b = 0;
            }
            else if (scaledValue <= 0.75)
            {
                // Light Green to Sky Blue
                r = 128 - (int)((scaledValue - 0.5) / 0.25 * 128);
                g = 255;
                b = (int)((scaledValue - 0.5) / 0.25 * 255);
            }
            else
            {
                // Sky Blue to Blue
                r = 0;
                g = 255 - (int)((scaledValue - 0.75) / 0.25 * 255);
                b = 255;
            }

            return Color.FromArgb(220, r, g, b);
        }
    }
}
