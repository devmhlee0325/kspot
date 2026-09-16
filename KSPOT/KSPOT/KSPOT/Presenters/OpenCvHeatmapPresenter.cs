using KSPOT.Helpers.Database;
using KSPOT.Helpers.OpenCv;
using KSPOT.Views.Abstract;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KSPOT.Presenters
{
    class OpenCvHeatmapPresenter
    {
        private readonly IOpenCvMultiple _view;
        private MatPanelWrapper<IOpenCvMultiple> _matWrapper;

        public OpenCvHeatmapPresenter(IOpenCvMultiple view)
        {
            _view = view;

            Setup();
            WireViewEvents();
        }

        private void Setup()
        {
            _matWrapper = new MatPanelWrapper<IOpenCvMultiple>(_view);
        }
        private void WireViewEvents()
        {
            _view.ViewLoad += _view_LoadView;
            _view.ViewPaint += Panel_Paint;
            _view.ViewMouseClick += Panel_MouseClick;
            _view.ViewMouseDown += Panel_MouseDown;
            _view.ViewMouseMove += Panel_MouseMove;
            _view.ViewMouseUp += Panel_MouseUp;            
            _view.getParent.MouseWheel += Panel_MouseWheel;
            _view.MouseWheelScrollEvent += _multiView_MouseWheel;
            _view.ViewResize += OpenCvPanel_Resize;
            _view.InitImageEvent += _view_InitImageEvent;

            _view.ZoomBackEvent += _view_ZoomBackEvent;
            _view.ZoomForwardEvent += _view_ZoomForwardEvent;
            _view.ZoomHomeEvent += _view_ZoomHomeEvent;
            _view.SavePlotEvent += _view_SavePlotEvent;

            _view.zoomAngleUpdateEvent += _multiView_zoomAngleUpdateEvent;
            _view.ShowZoomImageEvent += _multiView_ShowZoomImageEvent;
            _view.DrawPointEvent += _view_DrawPointEvent;
            _view.RulerClearEvent += _view_RulerClearEvent;

            //_view.getParentPanel.Resize += _view_ParentPanelResizeEvent;
            _view.PlotResizeEvent += _view_ParentPanelResizeEvent;
        }

        private void _view_LoadView(object sender, EventArgs e)
        {

        }

        private void Panel_Paint(object sender, PaintEventArgs e)
        {
            _matWrapper.PaintEvent(sender, e);
        }

        private void Panel_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (e.Location.X < 30 || e.Location.X > _view.getParent.Width - 30 || e.Location.Y < 30 || e.Location.Y > _view.getParent.Height - 30)
                    return;

                if (_view.isPoint && ((Control.ModifierKeys & Keys.Shift) != Keys.Shift))
                { 
                    _matWrapper.PointClickEvent(sender, e);
                    _view.getParent.Invalidate();
                }
            }
            else if(e.Button == MouseButtons.Right)
            {
                if(_view.isMeasure)
                {
                    //Ruler 초기화
                    _matWrapper.RulerClear();
                    _view.getParent.Invalidate();
                }
            }
        }
        bool isAngleEscape = false;
        private void Panel_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (e.Location.X < 30 || e.Location.X > _view.getParent.Width - 30 || e.Location.Y < 30 || e.Location.Y > _view.getParent.Height - 30)
                {
                    if (_view.isZoomMove)
                    {
                        _view.isZoomMove = false;
                        isAngleEscape = true;
                        return;
                    }
                }

                if (_view.isSelect)
                    _matWrapper.ZoomAngleStart(sender, e);

                if (_view.isZoomMove)
                {
                    Bitmap bitmap = Properties.Resources.hand_down;
                    bitmap = new Bitmap(bitmap, new Size(18, 20));
                    IntPtr cursorPtr = bitmap.GetHicon();
                    Cursor customCursor = new Cursor(cursorPtr);
                    _view.getParent.Cursor = customCursor;
                    _matWrapper.AngleMovingStart(sender, e); 
                }

                if (_view.isMeasure)
                    _matWrapper.RulerMeasuringStart(sender, e);

                if (_view.isPoint && ((Control.ModifierKeys & Keys.Shift) == Keys.Shift))
                {
                    _matWrapper.ZoomAngleStart(sender, e);
                }
            }
        }

        private void Panel_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (_view.isSelect)
                    _matWrapper.ZoomAngleMoving(sender, e);

                if (_view.isZoomMove)
                    _matWrapper.AngleMoving(sender, e);

                if (_view.isMeasure)
                    _matWrapper.RulerMeasuringMoving(sender, e);

                if (_view.isPoint && ((Control.ModifierKeys & Keys.Shift) == Keys.Shift))
                {
                    _matWrapper.ZoomAngleMoving(sender, e);
                }
                _view.getParent.Invalidate();
            }
        }

        private void Panel_MouseUp(object sender, MouseEventArgs e)
        {
            if (_view.isSelect)
                _matWrapper.ZoomAngleEnd(sender, e);

            if (_view.isZoomMove && !isAngleEscape)
            {
                Bitmap bitmap = Properties.Resources.hand_up;
                bitmap = new Bitmap(bitmap, new Size(18, 20));
                IntPtr cursorPtr = bitmap.GetHicon();
                Cursor customCursor = new Cursor(cursorPtr);
                _view.getParent.Cursor = customCursor;
                _matWrapper.AngleMovingEnd(sender, e); 
            }
            else if (!_view.isZoomMove && isAngleEscape)
            {
                isAngleEscape = false;
                if (!_view.isZoomMove)
                    _view.isZoomMove = true;
            }

            if (_view.isMeasure)
                _matWrapper.RulerMeasuringEnd(sender, e);

            if (_view.isPoint && ((Control.ModifierKeys & Keys.Shift) == Keys.Shift))            
                _matWrapper.ZoomAngleEnd(sender, e);            
        }

        private void Panel_MouseWheel(object sender, MouseEventArgs e)
        {
            //_matWrapper.MouseWheelZoom(sender, e);
            //_view.showMultipleWheelScroll(e);
        }

        private void _multiView_MouseWheel(object sender, MouseEventArgs e)
        {
            //_matWrapper.MouseWheelZoom(sender, e);
        }

        private void _multiView_zoomAngleUpdateEvent(object sender, MouseEventArgs e)
        {
            if (_view.isSelect)            
                _matWrapper.MultiAnglePointUpdate();         

            if (_view.isZoomMove)
                _matWrapper.AngleMovingEnd(sender, e);
        }

        private void _multiView_ShowZoomImageEvent(object sender, EventArgs e)
        {
            _matWrapper.MultiViewShowZoomImage();
        }

        private void _view_DrawPointEvent(object sender, EventArgs e)
        {
            _matWrapper.DrawPoint();
            _view.getParent.Invalidate();
        }

        private void _view_RulerClearEvent(object sender, EventArgs e)
        {
            _matWrapper.multiRulerClear();
            _view.getParent.Invalidate();
        }

        private void _view_ParentPanelResizeEvent(object sender, EventArgs e)
        {
            _matWrapper.ResizePlot(_view.getParentPanel, _view);
        }

        private void OpenCvPanel_Resize(object sender, EventArgs e)
        {
            _view.getParent.Refresh();
        }

        private void _view_InitImageEvent(object sender, EventArgs e)
        {
            initImage(); // 초기화
        }

        public void initImage()
        {
            _matWrapper.Init();
        }

        private void _view_ZoomBackEvent(object sender, EventArgs e)
        {
            _matWrapper.ZoomBack();
            _view.getParent.Invalidate();
        }
        private void _view_ZoomForwardEvent(object sender, EventArgs e)
        {
            _matWrapper.ZoomForward();
        }

        private void _view_ZoomHomeEvent(object sender, EventArgs e)
        {
            _matWrapper.ZoomHome();
        }

        private void _view_SavePlotEvent(object sender, EventArgs e)
        {
            _matWrapper.SavePlot();
        }
    }
}
