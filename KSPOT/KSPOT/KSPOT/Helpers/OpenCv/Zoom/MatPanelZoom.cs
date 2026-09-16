using KSPOT.Views.Abstract;
using KSPOT.Views.Concrete;
using OpenCvSharp.Extensions;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using KSPOT.Models;
using OpenCvSharp;
using KSPOT.Helpers.OpenCv.Zoom;

namespace KSPOT.Helpers.OpenCv.Zoom
{
    internal class MatPanelZoom
    {
        private IMatPanel _view;
        private readonly ZoomAngleHelper _helper; // 공통 헬퍼
        private readonly ZoomAngleCreate _create; // 줌 영역
        private readonly ZoomAngleMoving _moving; // 줌 이동
        private readonly ZoomAngleNavigate _navigate; //줌 네비게이트

        public MatPanelZoom(IMatPanel view)
        {
            _view = view;
            _helper = new ZoomAngleHelper(view);
            _create = new ZoomAngleCreate(view, _helper);
            _moving = new ZoomAngleMoving(view, _helper);
            _navigate = new ZoomAngleNavigate();
        }

        public void Panel_Paint(object sender, PaintEventArgs e) => _create.Panel_Paint(sender, e);

        #region ZoomAngle Create
        public void InitZoomAngleStart(System.Drawing.Point pPoint) => _create.Start(pPoint);
        public void InitZoomAngleMoving(System.Drawing.Point pPoint) => _create.Moving(pPoint);
        public void InitZoomAngleEnd(Mat image, Stack<ZoomAngle> zoomBackDS, Stack<ZoomAngle> zoomForwardDS) => _create.End(image, zoomBackDS, zoomForwardDS);
        public void SelectionRectEmpty() => _create.SelectionRectEmpty();
        #endregion

        #region ZoomAngle Moving
        public void ZoomMoveStart(System.Drawing.Point pPoint, Stack<ZoomAngle> zoomDS) => _moving.Start(pPoint, zoomDS);
        public Mat ZoomAngleMoving(Mat image, System.Drawing.Point pPoint) => _moving.Moving(image, pPoint);
        public void ZoomAngleMoveEnd(Stack<ZoomAngle> zoomDS) => _moving.End(zoomDS);
        public ZoomAngle GetZoomMoveAngle() => _moving.GetMoveAngle();
        #endregion

        #region ZoomAngle Navigate
        internal void ZoomHome(Stack<ZoomAngle> zoomBackDS, Stack<ZoomAngle> zoomForwardDS) => _navigate.Home(zoomBackDS, zoomForwardDS);
        internal ZoomAngle ZoomBack(Stack<ZoomAngle> zoomBackDS, Stack<ZoomAngle> zoomForwardDS) => _navigate.Back(zoomBackDS, zoomForwardDS);
        internal ZoomAngle ZoomForward(Stack<ZoomAngle> zoomBackDS, Stack<ZoomAngle> zoomForwardDS) => _navigate.Forward(zoomBackDS, zoomForwardDS);
        #endregion


        #region ZoomAngle
        internal void ZoomAngleInit(Stack<ZoomAngle> zoomDS) => _create.ZoomAngleInit(zoomDS);
        public bool ZoomAngleSet(Rect selectionRect, Stack<ZoomAngle> zoomBackDS, Stack<ZoomAngle> zoomForwardDS) => _create.ZoomAngleSet(selectionRect, zoomBackDS, zoomForwardDS);     
        internal void ZoomAnglePush(Rectangle angle, EnviHeaderStruct structInfo, Stack<ZoomAngle> zoomBackDS) => _create.ZoomAnglePush(angle, structInfo, zoomBackDS);
        internal void ZoomAngleUpdate(out Mat updateImage, Stack<ZoomAngle> zoomDS) => _create.ZoomAngleUpdate(out updateImage, zoomDS);    
        internal void ZoomBtnEnabledUpdate(Stack<ZoomAngle> zoomBackDS, Stack<ZoomAngle> zoomForwardDS)
        {
            if (zoomBackDS != null)
            {
                _view.menuBar.BtnBack.Enabled = zoomBackDS.Count > 1;
                _view.menuBar.BtnScroll.Enabled = zoomBackDS.Count > 1;
            }

            if (zoomForwardDS != null)
                _view.menuBar.BtnForward.Enabled = zoomForwardDS.Count > 0;
        }
        #endregion
    }
}
