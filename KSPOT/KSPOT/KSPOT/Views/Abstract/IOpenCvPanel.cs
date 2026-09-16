using DevExpress.Data;
using DevExpress.XtraGrid.Views.Grid;
using KSPOT.Helpers.OpenCv;
using KSPOT.Views.Concrete;
using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace KSPOT.Views.Abstract
{
    interface IOpenCvPanel : IMatPanel
    {       
        // 프로젝트 변수
        MouseState curMouseState { get; set; }
        string anlySeq { get; set; }
        AnalyzeType analyzeType { get; set; }
        bool isPointFocus { get; set; }
        string materialName { get; set; }

        string[] particleList { get; set; }
        int TransparencyVal { get; set; }

        event EventHandler SelectionChangedEvent;
        event EventHandler RedrawParticle;

        void addPointToken();
        void particleSelectAngle(Rect selectRect);
        void MouseChangeEvents(MouseState mouseState);
    }
}
