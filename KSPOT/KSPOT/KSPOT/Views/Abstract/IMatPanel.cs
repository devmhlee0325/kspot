using KSPOT.Views.Concrete;
using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace KSPOT.Views.Abstract
{
    interface IMatPanel
    {
        UserControl getParent { get; }
        Panel getParentPanel { get; }
        Mat srcImage { get; set; }

        string projectSeq { get; set; }
        string fileSeq { get; set; }

        // 기능
        bool isPoint { get; set; } // 위치지정
        bool isSelect { get; set; } // 범위지정
        bool isMeasure { get; set; } // 길이측정
        bool isZoomMove { get; set; }
        bool isScrollZoom { get; set; }
        bool isPlotSelect { get; set; }
        int imageState { get; set; }
        // 좌표 및 범위
        Rect zoomAngle { get; set; }
        OpenCvSharp.Point curPoint { get; set; }

        DiagramMenuBar menuBar { get; set; }
        int originStartX { get; set; }
        int originStartY { get; set; }
        int originEndX { get; set; }
        int originEndY { get; set; }
        int xMax { get; set; }
        int yMax { get; set; }
        //bool isDataView { get; set; }
        
        // Envi 데이터
        List<float[]> enviDataList { get; set; }
        ProgramStep viewStep { get; set; }


        event EventHandler ViewLoad;
        event MouseEventHandler ViewMouseClick;
        event MouseEventHandler ViewMouseDown;
        event MouseEventHandler ViewMouseMove;
        event MouseEventHandler ViewMouseUp;
        event PaintEventHandler ViewPaint;
        event EventHandler ViewResize;
        event EventHandler InitImageEvent;

        event EventHandler ZoomBackEvent;
        event EventHandler ZoomForwardEvent;
        event EventHandler ZoomHomeEvent;
        event EventHandler SavePlotEvent;
        event EventHandler DrawPointEvent;
        event EventHandler PlotResizeEvent;

        void initImage();
        void refreshImage();

        void drawPoint(OpenCvSharp.Point point, Rect selectRect);
        void scrollEnableUpdate(bool state);
    }
}
