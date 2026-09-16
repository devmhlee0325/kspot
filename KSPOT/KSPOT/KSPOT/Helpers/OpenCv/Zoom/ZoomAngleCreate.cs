using KSPOT.Views.Abstract;
using KSPOT.Views.Concrete;
using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KSPOT.Helpers.OpenCv.Zoom
{
    class ZoomAngleCreate
    {
        private readonly IMatPanel _view;
        private readonly IZoomAngleHelper _helper;

        private bool isSelecting = false;
        private Rect _selectionRect;
        private System.Drawing.Point startPoint;
        private const int _angleInterval = 30;

        public ZoomAngleCreate(IMatPanel view, IZoomAngleHelper helper)
        {
            _view = view;
            _helper = helper;
        }

        public void Panel_Paint(object sender, PaintEventArgs e)
        {
            // 패널의 그래픽 객체 생성
            Graphics panelGraphics = e.Graphics;

            // 범위 그리기
            using (Pen pen = new Pen(Color.Blue))
            {
                if (_selectionRect.Width < 0)
                {
                    _selectionRect.X = _selectionRect.X + _selectionRect.Width;
                    _selectionRect.Width = Math.Abs(_selectionRect.Width);
                }

                if (_selectionRect.Height < 0)
                {
                    _selectionRect.Y = _selectionRect.Y + _selectionRect.Height;
                    _selectionRect.Height = Math.Abs(_selectionRect.Height);
                }

                //return rect;
                Rectangle newAngle = new Rectangle(_selectionRect.X, _selectionRect.Y, _selectionRect.Width, _selectionRect.Height);
                panelGraphics.DrawRectangle(pen, newAngle);
            }
        }

        public void Start(System.Drawing.Point pPoint)
        {
            startPoint = pPoint;
            isSelecting = true;
            _view.refreshImage();
        }

        public void Moving(System.Drawing.Point pPoint)
        {
            if (!isSelecting) return;

            //최대최소값
            int startPointX = startPoint.X < pPoint.X ? startPoint.X : pPoint.X;
            int startPointY = startPoint.Y < pPoint.Y ? startPoint.Y : pPoint.Y;

            if (startPointX < _angleInterval)
                startPointX = _angleInterval;
            else if (startPointX > _view.getParent.Width - _angleInterval)
                startPointX = _view.getParent.Width - _angleInterval;

            if (startPointY < _angleInterval)
                startPointY = _angleInterval;
            else if (startPointY > _view.getParent.Height - _angleInterval)
                startPointY = _view.getParent.Height - _angleInterval;

            int endPointX = pPoint.X;
            int endPointY = pPoint.Y;

            if (endPointX < _angleInterval)
                endPointX = _angleInterval;
            else if (endPointX > _view.getParent.Width - _angleInterval)
                endPointX = _view.getParent.Width - _angleInterval;

            if (endPointY < _angleInterval)
                endPointY = _angleInterval;
            else if (endPointY > _view.getParent.Height - _angleInterval)
                endPointY = _view.getParent.Height - _angleInterval;

            int width = Math.Abs(endPointX - startPoint.X);
            int height = Math.Abs(endPointY - startPoint.Y);

            _selectionRect = new Rect(startPointX, startPointY, width, height);

            _view.refreshImage(); // 화면 갱신
        }

        public void End(Mat image, Stack<ZoomAngle> zoomBackDS, Stack<ZoomAngle> zoomForwardDS)
        {
            if (!isSelecting || _selectionRect.Width <= 5 || _selectionRect.Height <= 5) return;

            bool success = ZoomAngleSet(_selectionRect, zoomBackDS, zoomForwardDS);
            if (success)
            {
                ZoomAngleUpdate(out image, zoomBackDS);
                if (_view.GetType() == typeof(OpenCvHeatmap))
                {
                    ((IOpenCvMultiple)_view).showMultipleZoomImage(_selectionRect);
                }
            }
            SelectionRectEmpty();
        }

        internal void SelectionRectEmpty()
        {
            isSelecting = false;
            _selectionRect = new Rect(0, 0, 0, 0);
        }

        internal void ZoomAngleInit(Stack<ZoomAngle> zoomDS)
        {
            zoomDS.Push(new ZoomAngle
            {
                xRange = 1,
                yRange = 1,
                xPoint = 0,
                yPoint = 0,
                Width = _view.srcImage.Width,
                Height = _view.srcImage.Height,
                TransStartX = _view.originStartX,
                TransStartY = _view.originStartY,
                TransEndX = _view.originEndX,
                TransEndY = _view.originEndY
            });
        }

        internal bool ZoomAngleSet(Rect selectionRect, Stack<ZoomAngle> zoomBackDS, Stack<ZoomAngle> zoomForwardDS)
        {
            if (zoomBackDS.Count == 0) ZoomAngleInit(zoomBackDS);

            var lastZoomAngle = zoomBackDS.Peek();
            float newXRange = _helper.CalculateNewRange(lastZoomAngle.xRange, selectionRect.Width, _view.getParent.Width);
            float newYRange = _helper.CalculateNewRange(lastZoomAngle.yRange, selectionRect.Height, _view.getParent.Height);

            float minSize = 0.05f;
            if (_helper.IsZoomMaxReached(newXRange, newYRange, minSize))
            {
                DevExpressHelper.AlertHelper.ShowAlert("Zoom limit reached", "The selected zoom level exceeds the allowed range.", Properties.Resources.Security_Warning);
                return false;
            }

            float baseXRange = _helper.CalculateNewRange(1, _view.srcImage.Width, _view.getParent.Width);
            float baseYRange = _helper.CalculateNewRange(1, _view.srcImage.Height, _view.getParent.Height);
            float newXPoint = _helper.CalculateNewPoint(lastZoomAngle.xPoint, selectionRect.X, lastZoomAngle.xRange, baseXRange);
            float newYPoint = _helper.CalculateNewPoint(lastZoomAngle.yPoint, selectionRect.Y, lastZoomAngle.yRange, baseYRange);

            float newWidth = _view.srcImage.Width * newXRange;
            float newHeight = _view.srcImage.Height * newYRange;

            newXPoint = _helper.LimitAngleRange(newXPoint, newWidth, _view.srcImage.Width);
            newYPoint = _helper.LimitAngleRange(newYPoint, newHeight, _view.srcImage.Height);

            double zoomXUnit = _helper.CalculateZoomUnit(lastZoomAngle.TransEndX, lastZoomAngle.TransStartX, _view.srcImage.Width);
            double zoomYUnit = _helper.CalculateZoomUnit(lastZoomAngle.TransEndY, lastZoomAngle.TransStartY, _view.srcImage.Height);

            var initPlotSize = _helper.CalcInitPlotSize(_view.getParentPanel.Size, _view.srcImage.Size());
            var (defaultX, defaultY) = _helper.CalculateDefaultScaling(initPlotSize);

            double newXStart = _helper.CalculateNewTransformStart(lastZoomAngle.TransStartX, zoomXUnit, selectionRect.X, defaultX);
            double newYStart = _helper.CalculateNewTransformStart(lastZoomAngle.TransStartY, zoomYUnit, selectionRect.Y, defaultY, selectionRect.Height);
            double newXEnd = newXStart + _helper.CalculateTransformEnd(zoomXUnit, selectionRect.Width, defaultX);
            double newYEnd = newYStart + _helper.CalculateTransformEnd(zoomYUnit, selectionRect.Height, defaultY);
            
            // 새 ZoomAngle 객체 추가
            var newAngle = new ZoomAngle
            {
                xRange = newXRange,
                yRange = newYRange,
                xPoint = (int)Math.Round(newXPoint),
                yPoint = (int)Math.Round(newYPoint),
                Width = (int)Math.Round(newWidth),
                Height = (int)Math.Round(newHeight),
                TransStartX = (float)newXStart,
                TransStartY = (float)newYStart,
                TransEndX = (float)newXEnd,
                TransEndY = (float)newYEnd
            };

            zoomBackDS.Push(newAngle);

            _view.zoomAngle = new Rect((int)newXPoint, (int)newYPoint, (int)newWidth, (int)newHeight);
            zoomForwardDS?.Clear();
            return true;
        }

        internal void ZoomAnglePush(Rectangle angle, EnviHeaderStruct structInfo, Stack<ZoomAngle> zoomBackDS)
        {
            var lastZoomAngle = zoomBackDS.Peek();

            // 새로운 크기 계산
            float newWidth = angle.Width;
            float newHeight = angle.Height;
            float newXRange = newWidth / (float)structInfo.image_width;
            float newYRange = newHeight / (float)structInfo.image_height;

            // 새로운 좌표 계산
            float newXPoint = angle.X;
            float newYPoint = angle.Y;
            //Angle 범위 제한
            newXPoint = _helper.LimitAngleRange(newXPoint, newWidth, (float)structInfo.image_width);
            newYPoint = _helper.LimitAngleRange(newYPoint, newHeight, (float)structInfo.image_height);

            // 확대 영역의 변환 값 계산
            double zoomXUnit = (structInfo.end_x - structInfo.start_x) / structInfo.image_width;
            double zoomYUnit = (structInfo.end_y - structInfo.start_y) / structInfo.image_height;

            // 새로운 변환 시작/끝 값 계산
            double newXStart = structInfo.start_x + (angle.X * zoomXUnit);
            double newYStart = structInfo.end_y - (angle.Y * zoomYUnit);
            double newXEnd = newXStart + (angle.Width * zoomXUnit);
            double newYEnd = newYStart - (angle.Height * zoomYUnit);

            // 새 ZoomAngle 객체 추가
            var newAngle = new ZoomAngle
            {
                xRange = newXRange,
                yRange = newYRange,
                xPoint = (int)Math.Round(newXPoint),
                yPoint = (int)Math.Round(newYPoint),
                Width = (int)Math.Round(newWidth),
                Height = (int)Math.Round(newHeight),
                TransStartX = (float)newXStart,
                TransStartY = (float)newYStart,
                TransEndX = (float)newXEnd,
                TransEndY = (float)newYEnd
            };

            zoomBackDS.Push(newAngle);
        }

        internal void ZoomAngleUpdate(out Mat updateImage, Stack<ZoomAngle> zoomDS)
        {
            if (zoomDS.Count == 0) ZoomAngleInit(zoomDS);

            var lastZoomAngle = zoomDS.Peek();
            int zoomedWidth = (int)(lastZoomAngle.Width / lastZoomAngle.xRange);
            int zoomedHeight = (int)(lastZoomAngle.Height / lastZoomAngle.yRange);

            Mat srcImage = _view.srcImage;
            if (srcImage == null || srcImage.Empty())
                throw new Exception("The source image is empty.");

            Rect zoomRect = new Rect(lastZoomAngle.xPoint, lastZoomAngle.yPoint, lastZoomAngle.Width, lastZoomAngle.Height);
            Mat croppedImage = new Mat(srcImage, zoomRect);
            Mat zoomedImage = new Mat();
            Cv2.Resize(croppedImage, zoomedImage, new OpenCvSharp.Size(zoomedWidth, zoomedHeight), interpolation: InterpolationFlags.Lanczos4);

            updateImage = zoomedImage;
            _view.zoomAngle = zoomRect;
            _view.refreshImage();
        }
    }
}
