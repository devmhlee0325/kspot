using KSPOT.Views.Abstract;
using OpenCvSharp.Extensions;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using OpenCvSharp;

namespace KSPOT.Helpers.OpenCv
{
    internal class MatPanelPoint
    {
        private IMatPanel _view;

        public MatPanelPoint(IMatPanel view)
        {
            _view = view;
        }
        public Mat drawPoint(Mat mat, OpenCvSharp.Point point, Rect zoomAngle, ZoomAngle curAngleInfo = null)
        {
            if (curAngleInfo == null)
                return mat;

            EnviHeaderStruct structs = DataFileManager.getEnviStruct(_view.fileSeq);

            // 비디오 비율
            float pixelValue = (structs.samples + structs.lines) / 2.0f;
            float videoValue = (float)(structs.image_width + structs.image_height) / 2.0f;
            float videoRange = videoValue / pixelValue;

            // 줌 비율
            float zoomRange = (curAngleInfo.Width / structs.image_width) < (curAngleInfo.Height / structs.image_height) ? (float)(curAngleInfo.Width / structs.image_width) : (float)(curAngleInfo.Height / structs.image_height);

            // 최종 계산
            float basePixelValue = 300f;
            float scaledPixelValue = Math.Max(pixelValue / basePixelValue, 0.15f);
            float thickness = scaledPixelValue * (float)Math.Pow(videoRange, 1.2);
            float crossSize = (pixelValue / 50.0f) * videoRange * (float)Math.Sqrt(zoomRange);

            // 포인트를 십자표시로 그립니다.
            Scalar color = new Scalar(0, 0, 255, 165); // 빨간색
            Cv2.Line(
                mat,
                new OpenCvSharp.Point(point.X - Math.Ceiling(crossSize + (thickness / 2) * zoomRange), point.Y),
                new OpenCvSharp.Point(point.X + Math.Ceiling(crossSize + (thickness / 2) * zoomRange), point.Y),
                color,
                (int)Math.Ceiling(thickness * zoomRange)
            );
            Cv2.Line(
                mat,
                new OpenCvSharp.Point(point.X, point.Y - Math.Ceiling(crossSize + (thickness / 2) * zoomRange)),
                new OpenCvSharp.Point(point.X, point.Y + Math.Ceiling(crossSize + (thickness / 2) * zoomRange)),
                color,
                (int)Math.Ceiling(thickness * zoomRange)
            );

            // 확대된 영역을 사용할 경우 처리
            if (zoomAngle.Width > 0 && zoomAngle.Height > 0) // 빈 영역 확인
            {
                mat = new Mat(mat, zoomAngle); // zoomAngle 영역을 Mat으로 자르기
            }

            return mat;
        }


        //절대좌표 생성
        public OpenCvSharp.Point InitPoint(System.Drawing.Point pPoint, Stack<ZoomAngle> zoomDS)
        {
            // 마우스 좌표를 A화면 기준으로 추출
            int mouseX = pPoint.X;
            int mouseY = pPoint.Y;

            // A화면에서의 좌표를 B화면 좌표로 변환
            int newMouseX = mouseX - GlobalVariable.MATPANEL_MARGIN; // A화면의 좌상단 기준을 빼줌
            int newMouseY = mouseY - GlobalVariable.MATPANEL_MARGIN; // A화면의 좌상단 기준을 빼줌
            OpenCvSharp.Point point = new OpenCvSharp.Point();

            var angle = zoomDS.Peek();

            // B화면 좌표를 사용하여 처리
            if (zoomDS.Count > 1 || (angle.xRange < 1 || angle.yRange < 1))
            {
                var lastZoomAngle = zoomDS.Peek();

                var baseRange = (float)_view.srcImage.Width / (_view.getParent.Size.Width - GlobalVariable.MATPANEL_MARGIN * 2);
                var baseHeight = (float)_view.srcImage.Height / (_view.getParent.Size.Height - GlobalVariable.MATPANEL_MARGIN * 2);

                double xPoint = newMouseX * baseRange * lastZoomAngle.xRange;
                double yPoint = newMouseY * baseHeight * lastZoomAngle.yRange;

                point = new OpenCvSharp.Point(lastZoomAngle.xPoint + xPoint, lastZoomAngle.yPoint + yPoint);
            }
            else
            {
                // 포인트 비율 계산
                var widthRate = (float)_view.srcImage.Width / ((float)_view.getParent.Size.Width - GlobalVariable.MATPANEL_MARGIN * 2);
                var heightRate = (float)_view.srcImage.Height / ((float)_view.getParent.Size.Height - GlobalVariable.MATPANEL_MARGIN * 2);

                double xPoint = newMouseX * widthRate;
                double yPoint = newMouseY * heightRate;

                point = new OpenCvSharp.Point(xPoint, yPoint);
            }

            return point;
        }

    }

    public class PointPosition
    {
        public float xPoint { get; set; }
        public float yPoint { get; set; }
    }
}
