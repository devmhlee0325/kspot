using System;
using System.Drawing;
using System.Windows.Forms;
using OpenCvSharp;

namespace KSPOT.Views.Abstract
{
    interface IOpenCvMultiple : IMatPanel
    {
        int angleNumber { get; set; }

        event MouseEventHandler zoomAngleUpdateEvent;
        event EventHandler ShowZoomImageEvent;
        event EventHandler RulerClearEvent;
        event MouseEventHandler MouseWheelScrollEvent;

        // abstract class
        void showZoomImage(Rect selectRect);
        void showMultipleZoomImage(Rect selectRect);
        void showMultipleDrawPoint(OpenCvSharp.Point point, Rect selectRect);
        void showMultipleWheelScroll(MouseEventArgs e);
        void multipleRulerClear();        
    }
}
