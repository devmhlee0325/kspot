using KSPOT.Views.Abstract;
using OpenCvSharp;
using System;

namespace KSPOT.Helpers.OpenCv.Zoom
{    
    interface IZoomAngleHelper
    {
        float CalculateNewRange(float lastRange, int selectionSize, int parentSize);
        float CalculateNewPoint(float lastPoint, int selectionCoord, float lastRange, float baseRange);
        double CalculateZoomUnit(double transEnd, double transStart, int imageSize);
        (float defaultX, float defaultY) CalculateDefaultScaling(System.Drawing.Size initPlotSize);
        double CalculateNewTransformStart(double transStart, double zoomUnit, int selectionCoord, float defaultScale, int selectionSize = 0);
        double CalculateTransformEnd(double zoomUnit, int selectionSize, float defaultScale);
        Rect GetNormalizedRectangle(Rect rect);
        float LimitAngleRange(float point, float angleSize, float limitSize);
        bool IsZoomMaxReached(float newXRange, float newYRange, float minSize);
        System.Drawing.Size CalcInitPlotSize(System.Drawing.Size plotSize, OpenCvSharp.Size srcSize);
    }

    class ZoomAngleHelper : IZoomAngleHelper
    {
        private const int AngleInterval = 30;
        private readonly IMatPanel _view;
        public ZoomAngleHelper(IMatPanel view)
        {
            _view = view;
        }

        public float CalculateNewRange(float lastRange, int selectionSize, int parentSize)
        {
            return lastRange * ((float)selectionSize / (parentSize - AngleInterval * 2));
        }

        public float CalculateNewPoint(float lastPoint, int selectionCoord, float lastRange, float baseRange)
        {
            return lastPoint + ((selectionCoord - AngleInterval) * lastRange) * baseRange;
        }

        public double CalculateZoomUnit(double transEnd, double transStart, int imageSize)
        {
            return (transEnd - transStart) / imageSize;
        }

        public (float defaultX, float defaultY) CalculateDefaultScaling(System.Drawing.Size initPlotSize)
        {
            return (
                _view.srcImage.Width / (float)(initPlotSize.Width - AngleInterval * 2),
                _view.srcImage.Height / (float)(initPlotSize.Height - AngleInterval * 2)
            );
        }

        public double CalculateNewTransformStart(double transStart, double zoomUnit, int selectionCoord, float defaultScale, int selectionSize = 0)
        {
            if (selectionSize > 0)
            {
                return transStart + zoomUnit * (_view.srcImage.Height - (((selectionCoord - AngleInterval) * defaultScale) + selectionSize * defaultScale));
            }
            return transStart + zoomUnit * (selectionCoord - AngleInterval) * defaultScale;
        }

        public double CalculateTransformEnd(double zoomUnit, int selectionSize, float defaultScale)
        {
            return zoomUnit * selectionSize * defaultScale;
        }

        public Rect GetNormalizedRectangle(Rect rect)
        {
            if (rect.Width < 0)
            {
                rect.X += rect.Width;
                rect.Width = Math.Abs(rect.Width);
            }
            if (rect.Height < 0)
            {
                rect.Y += rect.Height;
                rect.Height = Math.Abs(rect.Height);
            }
            return rect;
        }

        public float LimitAngleRange(float point, float angleSize, float limitSize)
        {
            if (point < 0)
            {
                point = 0;
            }
            else if (point + angleSize > limitSize)
            {
                point = limitSize - angleSize;
            }
            return point;
        }

        public bool IsZoomMaxReached(float newXRange, float newYRange, float minSize)
        {
            return newXRange < minSize || newYRange < minSize;
        }


        public System.Drawing.Size CalcInitPlotSize(System.Drawing.Size plotSize, OpenCvSharp.Size srcSize)
        {
            float plotRatio = (float)plotSize.Width / plotSize.Height;
            float srcRatio = (float)srcSize.Width / srcSize.Height;
            float resultWidth, resultHeight;

            if (plotRatio > srcRatio)
            {
                resultWidth = plotSize.Height * srcRatio;
                resultHeight = plotSize.Height;
            }
            else
            {
                resultWidth = plotSize.Width;
                resultHeight = plotSize.Width / srcRatio;
            }
            return new System.Drawing.Size((int)resultWidth, (int)resultHeight);
        }
    }
}
