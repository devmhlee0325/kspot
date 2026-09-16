using KSPOT.Views.Abstract;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace KSPOT.Helpers.OpenCv
{
    internal class MatPanelRuler
    {
        private IMatPanel _view;
        private bool isMeasuring = false;
        private Point firstPoint;
        private Point secondPoint;
        private double nowDistance = 0;

        public MatPanelRuler(IMatPanel view)
        {
            _view = view;
        }

        public void Panel_Paint(object sender, PaintEventArgs e)
        {
            // 패널의 그래픽 객체 생성
            Graphics panelGraphics = e.Graphics;

            // 원래 이미지에서의 좌표
            //System.Drawing.Point orgFirstPoint = firstPoint;
            //System.Drawing.Point orgSecondPoint = secondPoint;
            System.Drawing.Point orgFirstPoint = ConvertToZoomedImageCoordinate(firstPoint); // 변경된 부분: 확대된 이미지의 좌표로 변환
            System.Drawing.Point orgSecondPoint = ConvertToZoomedImageCoordinate(secondPoint); // 변경된 부분: 확대된 이미지의 좌표로 변환

            // 두 점을 연결하는 선 그리기
            using (Pen pen = new Pen(Color.Black, 1.5f)) // 테두리
                panelGraphics.DrawLine(pen, orgFirstPoint, orgSecondPoint);

            using (Pen pen = new Pen(Color.White, 0.5f))
                panelGraphics.DrawLine(pen, orgFirstPoint, orgSecondPoint);

            // 측정중일때 거리 표시
            if (isMeasuring)
            {
                nowDistance = CalculateDistance(orgFirstPoint, orgSecondPoint, (Stack<ZoomAngle>)sender);

                // 텍스트 그리기 (테두리)
                panelGraphics.DrawString(nowDistance.ToString("F2") + " ㎛", _view.getParent.Font, Brushes.Black, orgSecondPoint.X + 4, orgSecondPoint.Y + 4);
                panelGraphics.DrawString(nowDistance.ToString("F2") + " ㎛", _view.getParent.Font, Brushes.Black, orgSecondPoint.X + 4, orgSecondPoint.Y + 6);
                panelGraphics.DrawString(nowDistance.ToString("F2") + " ㎛", _view.getParent.Font, Brushes.Black, orgSecondPoint.X + 6, orgSecondPoint.Y + 4);
                panelGraphics.DrawString(nowDistance.ToString("F2") + " ㎛", _view.getParent.Font, Brushes.Black, orgSecondPoint.X + 6, orgSecondPoint.Y + 6);

                panelGraphics.DrawString(nowDistance.ToString("F2") + " ㎛", _view.getParent.Font, Brushes.White, orgSecondPoint.X + 5, orgSecondPoint.Y + 5);
            }
        }
        public void Panel_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                // 첫 번째 점 선택
                firstPoint = e.Location;

                // 확대된 이미지에서의 좌표로 변환
                firstPoint = ConvertToOriginalImageCoordinate(firstPoint);
                isMeasuring = true;

            }
        }
        public void Panel_MouseMove(object sender, MouseEventArgs e)
        {
            if (isMeasuring == true)
            {
                // 측정 중이라면 두 번째 점을 현재 마우스 위치로 업데이트
                secondPoint = e.Location;

                // 확대된 이미지에서의 좌표로 변환
                secondPoint = ConvertToOriginalImageCoordinate(secondPoint);

                _view.refreshImage(); // 화면 갱신
            }
        }
        public void Panel_MouseUp(object sender, MouseEventArgs e)
        {
            if (isMeasuring == true)
            {
                // 측정 종료
                isMeasuring = false;

                if (firstPoint == System.Drawing.Point.Empty || secondPoint == System.Drawing.Point.Empty)
                    return;
            }
        }

        private double CalculateDistance(System.Drawing.Point p1, System.Drawing.Point p2, Stack<ZoomAngle> zoomBackDS)
        {
            int startX = 0;
            int startY = 0;
            int endX = 0;
            int endY = 0;

            if (zoomBackDS != null && zoomBackDS.Count > 0)
            {
                var lastZoomAngle = zoomBackDS.Peek();

                //startX = (int)(p1.X * (lastZoomAngle.TransEndX - lastZoomAngle.TransStartX) / (float)_view.srcImage.Width);
                //startY = (int)(p1.Y * (lastZoomAngle.TransEndY - lastZoomAngle.TransStartY) / (float)_view.srcImage.Height);
                //endX = (int)(p2.X * (lastZoomAngle.TransEndX - lastZoomAngle.TransStartX) / (float)_view.srcImage.Width);
                //endY = (int)(p2.Y * (lastZoomAngle.TransEndY - lastZoomAngle.TransStartY) / (float)_view.srcImage.Height);
                startX = (int)(p1.X * (lastZoomAngle.TransEndX - lastZoomAngle.TransStartX) / (float)(_view.getParent.Width - 60));
                startY = (int)(p1.Y * (lastZoomAngle.TransEndY - lastZoomAngle.TransStartY) / (float)(_view.getParent.Height - 60));
                endX = (int)(p2.X * (lastZoomAngle.TransEndX - lastZoomAngle.TransStartX) / (float)(_view.getParent.Width - 60));
                endY = (int)(p2.Y * (lastZoomAngle.TransEndY - lastZoomAngle.TransStartY) / (float)(_view.getParent.Height - 60));
            }
            else
            {
                //startX = (int)(p1.X * (_view.originEndX - _view.originStartX) / (float)_view.srcImage.Width);
                //startY = (int)(p1.Y * (_view.originEndY - _view.originStartY) / (float)_view.srcImage.Height);
                //endX = (int)(p2.X * (_view.originEndX - _view.originStartX) / (float)_view.srcImage.Width);
                //endY = (int)(p2.Y * (_view.originEndY - _view.originStartY) / (float)_view.srcImage.Height);                
                startX = (int)(p1.X * (_view.originEndX - _view.originStartX) / (float)(_view.getParent.Width - 60));
                startY = (int)(p1.Y * (_view.originEndY - _view.originStartY) / (float)(_view.getParent.Height - 60));
                endX = (int)(p2.X * (_view.originEndX - _view.originStartX) / (float)(_view.getParent.Width - 60));
                endY = (int)(p2.Y * (_view.originEndY - _view.originStartY) / (float)(_view.getParent.Height - 60));
            }

            return Math.Sqrt(Math.Pow(endX - startX, 2) + Math.Pow(endY - startY, 2));
        }
        private System.Drawing.Point ConvertToOriginalImageCoordinate(System.Drawing.Point zoomedImagePoint)
        {
            // 확대된 이미지의 좌표를 원래 이미지의 좌표로 변환
            //int originalX = (int)(zoomedImagePoint.X * ((float)_view.srcImage.Width / _view.getParent.Width));
            //int originalY = (int)(zoomedImagePoint.Y * ((float)_view.srcImage.Height / _view.getParent.Height));
            int originalX = (int)((zoomedImagePoint.X - 30) * (float)_view.srcImage.Width / (float)(_view.getParent.Width - 60));
            int originalY = (int)((zoomedImagePoint.Y - 30) * (float)_view.srcImage.Height / (float)(_view.getParent.Height - 60));

            return new System.Drawing.Point(originalX, originalY);
        }
        private System.Drawing.Point ConvertToZoomedImageCoordinate(System.Drawing.Point originalImagePoint)
        {
            // 원래 이미지의 좌표를 확대된 이미지의 좌표로 변환
            //int zoomedX = (int)(originalImagePoint.X * (_view.getParent.Width / (float)_view.srcImage.Width));
            //int zoomedY = (int)(originalImagePoint.Y * (_view.getParent.Height / (float)_view.srcImage.Height));
            int zoomedX = (int)((originalImagePoint.X) * (float)(_view.getParent.Width - 60) / (float)_view.srcImage.Width) + 30;
            int zoomedY = (int)((originalImagePoint.Y) * (float)(_view.getParent.Height - 60) / (float)_view.srcImage.Height) + 30;

            return new System.Drawing.Point(zoomedX, zoomedY);
        }

        public void RulerClear()
        {
            firstPoint = new Point(0,0);
            secondPoint = new Point(0,0);
            isMeasuring = false;
            nowDistance = 0;
        }
    }
}
