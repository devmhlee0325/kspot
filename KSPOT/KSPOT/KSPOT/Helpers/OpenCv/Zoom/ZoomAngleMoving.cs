using KSPOT.Views.Abstract;
using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSPOT.Helpers.OpenCv.Zoom
{
    class ZoomAngleMoving
    {
        private readonly IMatPanel _view;
        private readonly IZoomAngleHelper _helper;
        private ZoomAngle zoomMoveAngle;
        private System.Drawing.Point startPoint;

        public ZoomAngleMoving(IMatPanel view, IZoomAngleHelper helper)
        {
            _view = view;
            _helper = helper;
        }

        public void Start(System.Drawing.Point pPoint, Stack<ZoomAngle> zoomDS)
        {
            if (zoomDS.Count == 0) return;

            zoomMoveAngle = zoomDS.Pop();
            startPoint = pPoint;
        }

        public Mat Moving(Mat image, System.Drawing.Point pPoint)
        {
            if (!_view.isZoomMove || zoomMoveAngle == null) return null;

            int newXPosition = startPoint.X - pPoint.X;
            int newYPosition = startPoint.Y - pPoint.Y;
            startPoint = pPoint;
            return CreateZoomImage(image, newXPosition, newYPosition);
        }

        public void End(Stack<ZoomAngle> zoomDS)
        {
            if (_view.isZoomMove && zoomMoveAngle != null)
            {
                zoomDS.Push(zoomMoveAngle);
                zoomMoveAngle = null;
            }
        }

        private Mat CreateZoomImage(Mat image, int newX, int newY)
        {
            EnviHeaderStruct structs = Helpers.DataFileManager.getEnviStruct(_view.fileSeq);
            float pixelXFactor = 25.0f / (float)(structs.pixel_x * 1000000);
            float pixelYFactor = 25.0f / (float)(structs.pixel_y * 1000000);
            float xScaleFactor = (float)structs.image_width / structs.samples;
            float yScaleFactor = (float)structs.image_height / structs.lines;

            float newXPoint = AdjustMoveDistance(newX * zoomMoveAngle.xRange * pixelXFactor * xScaleFactor);
            float newYPoint = AdjustMoveDistance(newY * zoomMoveAngle.yRange * pixelYFactor * yScaleFactor);

            int imageWidth = (int)structs.image_width;
            int imageHeight = (int)structs.image_height;

            int moveXPoint = ClampXMovement(structs, zoomMoveAngle.xPoint + newXPoint, imageWidth, out double newTransStartX, out double newTransEndX);
            int moveYPoint = ClampYMovement(structs, zoomMoveAngle.yPoint + newYPoint, imageHeight, out double newTransStartY, out double newTransEndY);

            UpdateZoomMoveAngle(moveXPoint, moveYPoint, newTransStartX, newTransEndX, newTransStartY, newTransEndY);
            return CreateZoomedImageMat(image, imageWidth, imageHeight);
        }

        private float AdjustMoveDistance(float moveDistance)
        {
            const int minMoveDistance = 1;
            const float baseAmplificationFactor = 1.5f;

            if (Math.Abs(moveDistance) < minMoveDistance && moveDistance != 0)
            {
                int decimalPlaces = GetFirstDecimalPlace(moveDistance);
                float amplificationFactor = baseAmplificationFactor * (float)Math.Pow(10, decimalPlaces);
                moveDistance *= amplificationFactor;
            }
            return moveDistance;
        }

        private int GetFirstDecimalPlace(float number)
        {
            float absNumber = Math.Abs(number);
            int decimalPlaces = -1;
            while (absNumber < 1)
            {
                absNumber *= 10;
                decimalPlaces++;
            }
            return decimalPlaces;
        }

        private int ClampXMovement(EnviHeaderStruct structs, float moveXPoint, int imageWidth, out double transStartX, out double transEndX)
        {
            if (moveXPoint < 0)
            {
                moveXPoint = 0;
                transStartX = _view.originStartX;
                transEndX = transStartX + (zoomMoveAngle.Width * ((_view.originEndX - _view.originStartX) / structs.image_width));
            }
            else if (moveXPoint + zoomMoveAngle.Width > imageWidth)
            {
                moveXPoint = imageWidth - zoomMoveAngle.Width;
                transStartX = _view.originEndX - (zoomMoveAngle.Width * ((_view.originEndX - _view.originStartX) / structs.image_width));
                transEndX = _view.originEndX;
            }
            else
            {
                transStartX = zoomMoveAngle.TransStartX + ((moveXPoint - zoomMoveAngle.xPoint) * ((_view.originEndX - _view.originStartX) / structs.image_width));
                transEndX = zoomMoveAngle.TransEndX + ((moveXPoint - zoomMoveAngle.xPoint) * ((_view.originEndX - _view.originStartX) / structs.image_width));
            }
            return (int)Math.Round(moveXPoint);
        }

        private int ClampYMovement(EnviHeaderStruct structs, float moveYPoint, int imageHeight, out double transStartY, out double transEndY)
        {
            if (moveYPoint < 0)
            {
                moveYPoint = 0;
                transStartY = _view.originEndY - (zoomMoveAngle.Height * ((_view.originEndY - _view.originStartY) / structs.image_height));
                transEndY = _view.originEndY;
            }
            else if (moveYPoint + zoomMoveAngle.Height > imageHeight)
            {
                moveYPoint = imageHeight - zoomMoveAngle.Height;
                transStartY = _view.originStartY;
                transEndY = transStartY + (zoomMoveAngle.Height * ((_view.originEndY - _view.originStartY) / structs.image_height));
            }
            else
            {
                transStartY = zoomMoveAngle.TransStartY - ((moveYPoint - zoomMoveAngle.yPoint) * ((_view.originEndY - _view.originStartY) / structs.image_height));
                transEndY = zoomMoveAngle.TransEndY - ((moveYPoint - zoomMoveAngle.yPoint) * ((_view.originEndY - _view.originStartY) / structs.image_height));
            }
            return (int)Math.Round(moveYPoint);
        }

        private void UpdateZoomMoveAngle(int xPoint, int yPoint, double transStartX, double transEndX, double transStartY, double transEndY)
        {
            zoomMoveAngle.xPoint = xPoint;
            zoomMoveAngle.yPoint = yPoint;
            zoomMoveAngle.TransStartX = (float)transStartX;
            zoomMoveAngle.TransEndX = (float)transEndX;
            zoomMoveAngle.TransStartY = (float)transStartY;
            zoomMoveAngle.TransEndY = (float)transEndY;
            _view.zoomAngle = new Rect(xPoint, yPoint, (int)zoomMoveAngle.Width, (int)zoomMoveAngle.Height);
        }

        private Mat CreateZoomedImageMat(Mat image, int zoomedWidth, int zoomedHeight)
        {
            Rect roi = new Rect(zoomMoveAngle.xPoint, zoomMoveAngle.yPoint, (int)zoomMoveAngle.Width, (int)zoomMoveAngle.Height);
            roi = Rect.Intersect(roi, new Rect(0, 0, image.Width, image.Height));

            if (roi.Width <= 0 || roi.Height <= 0)
                return new Mat(zoomedHeight, zoomedWidth, image.Type(), Scalar.All(0));

            Mat cropped = new Mat(image, roi);
            Mat zoomedImage = new Mat();
            Cv2.Resize(cropped, zoomedImage, new OpenCvSharp.Size(zoomedWidth, zoomedHeight), interpolation: InterpolationFlags.Linear);
            return zoomedImage;
        }

        internal ZoomAngle GetMoveAngle()
        {
            return zoomMoveAngle;
        }
    }
}
