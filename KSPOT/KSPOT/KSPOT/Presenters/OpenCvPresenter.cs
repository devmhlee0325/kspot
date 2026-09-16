using DevExpress.XtraGrid.Views.Grid;
using KSPOT.Helpers;
using KSPOT.Helpers.Database;
using KSPOT.Helpers.OpenCv;
using KSPOT.Views.Abstract;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace KSPOT.Presenters
{
    internal class OpenCvPresenter
    {
        private readonly IOpenCvPanel _view;
        private MatPanelWrapper<IOpenCvPanel> _matWrapper;       

        public OpenCvPresenter(IOpenCvPanel view)
        {
            _view = view;            

            Setup();
            WireViewEvents();
        }

        private void Setup()
        {
            _matWrapper = new MatPanelWrapper<IOpenCvPanel>(_view);
        }

        private void WireViewEvents()
        {
            _view.ViewLoad += _view_LoadView;
            _view.ViewMouseClick += Panel_MouseClick;
            _view.ViewMouseDown += Panel_MouseDown;
            _view.ViewMouseMove += Panel_MouseMove;
            _view.ViewMouseUp += Panel_MouseUp;
            
            _view.getParent.MouseWheel += Panel_MouseWheel;
            _view.ViewPaint += Panel_Paint;
            _view.ViewResize += OpenCvPanel_Resize;
            _view.InitImageEvent += _view_InitImageEvent;

            _view.SelectionChangedEvent += _view_SelectionChangedEvent;
            _view.ZoomBackEvent += _view_ZoomBackEvent;
            _view.ZoomForwardEvent += _view_ZoomForwardEvent;
            _view.ZoomHomeEvent += _view_ZoomHomeEvent;
            _view.SavePlotEvent += _view_SavePlotEvent;
            _view.DrawPointEvent += _view_DrawPointEvent;
            _view.RedrawParticle += _view_RedrawParticle;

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

                if (_view.isPoint)
                { 
                    if(((Control.ModifierKeys & Keys.Shift) != Keys.Shift)
                        && ((Control.ModifierKeys & Keys.Control) != Keys.Control))
                    {
                        _matWrapper.PointClickEvent(sender, e);
                        //Add Token
                        _view.addPointToken();
                        _view.getParent.Invalidate();
                    }                    
                }
            }
            else if (e.Button == MouseButtons.Right)
            {
                if (_view.isMeasure)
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
                    if(_view.isZoomMove)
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
                //else if(_view.isPoint && ((Control.ModifierKeys & Keys.Control) == Keys.Control))
                //{
                //    //_matWrapper.AngleMovingStart(sender, e);
                //}

                if (_view.isPlotSelect)
                {
                    _matWrapper.PlotSelectAngleStart(sender, e);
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
                    _matWrapper.ZoomAngleMoving(sender, e);
                //else if (_view.isPoint && ((Control.ModifierKeys & Keys.Control) == Keys.Control))
                //{
                //   // _matWrapper.AngleMoving(sender, e);
                //}

                if (_view.isPlotSelect)
                {
                    _matWrapper.PlotSelectAngleMoving(sender, e);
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
            else if(!_view.isZoomMove && isAngleEscape)
            {
                isAngleEscape = false;
                if(!_view.isZoomMove)
                    _view.isZoomMove = true;
            }

            if (_view.isMeasure)
                _matWrapper.RulerMeasuringEnd(sender, e);

            if (_view.isPoint && ((Control.ModifierKeys & Keys.Shift) == Keys.Shift))
            {
                _matWrapper.ZoomAngleEnd(sender, e);
            }
            //else if (_view.isPoint && ((Control.ModifierKeys & Keys.Control) == Keys.Control))
            //{
            //    //_matWrapper.AngleMovingEnd(sender, e);
            //}
            if (_view.isPlotSelect)
            {   
                _view.isPlotSelect = false;
                _view.MouseChangeEvents(_view.curMouseState);
                _matWrapper.PlotSelectAngleEnd(sender, e);
            }
        }
        private void Panel_MouseWheel(object sender, MouseEventArgs e)
        {
            //_matWrapper.MouseWheelZoom(sender, e);
        }
        private void OpenCvPanel_Resize(object sender, EventArgs e)
        {
            _view.getParent.Refresh();
        }

        private void _view_InitImageEvent(object sender, EventArgs e)
        {
            initImage(); // 초기화

            if (_view.viewStep == ProgramStep.AnalysisData)
                new DrawParticle().drawParticle(_view, _view.srcImage, _view.particleList, _view.TransparencyVal * 25.5);
        }

        private void _view_RedrawParticle(object sender, EventArgs e)
        {
            if (_view.viewStep == ProgramStep.AnalysisData)
                 new DrawParticle().drawParticle(_view, _view.srcImage, _view.particleList, _view.TransparencyVal * 25.5);
        }

        private void _view_SelectionChangedEvent(object sender, EventArgs e)
        {
            GridView grid = sender as GridView;

            // 체크된 경우만 실행
            if (grid.GetFocusedRowCellValue("PTC_SEQ") == null)
                return;

            string particleSeq = grid.GetFocusedRowCellValue("PTC_SEQ").ToString();
            if (particleSeq != null)
            {
                Models.AnalysisDataModel model = new Models.AnalysisDataModel();
                DataTable dt = model.loadParticleRepLocation(_view.fileSeq, _view.anlySeq, _view.analyzeType, particleSeq);

                if (dt != null && dt.Rows.Count > 0)
                {
                    string input = dt.Rows[0]["POINT_LOC_REP"].ToString();
                    string cleanedInput = input.Replace("(", "").Replace(")", "");
                    string[] parsedArray = cleanedInput.Split(',');

                    var structInfo = new DataFileManager().loadEnviInfo(GlobalVariable.dataSeq, _view.fileSeq);

                    double xRatio = structInfo.image_width / structInfo.samples;
                    double yRatio = structInfo.image_height / structInfo.lines;

                    //X,Y 좌표 설정
                    double centX = double.Parse(parsedArray[0]) * xRatio;
                    double centY = _view.srcImage.Height - (double.Parse(parsedArray[1]) * yRatio);                    

                    _view.curPoint = new OpenCvSharp.Point(centX, centY);

                    if (_view.isPointFocus)
                    {
                        //Zoom Angle 설정
                        _matWrapper.SelectedChangeZoomAngleUpdate(centX, centY, structInfo);
                    }
                }
                _matWrapper.DrawPoint();
                _view.getParent.Invalidate();
            }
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

        private void _view_DrawPointEvent(object sender, EventArgs e)
        {
            _matWrapper.DrawPoint();
            _view.getParent.Invalidate();
        }

        private void _view_ParentPanelResizeEvent(object sender, EventArgs e)
        {
            _matWrapper.ResizePlot(_view.getParentPanel, _view);
        }

        public void initImage()
        {
            _matWrapper.Init();
        }
    }
}
