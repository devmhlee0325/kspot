using DevExpress.Data;
using DevExpress.XtraGrid.Views.Grid;
using KSPOT.Helpers.OpenCv;
using KSPOT.Presenters;
using KSPOT.Views.Abstract;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using OpenCvSharp;

namespace KSPOT.Views.Concrete
{
    public partial class OpenCvHeatmap : UserControl, IOpenCvMultiple
    {
        public int angleNumber { get; set; }
        // 프로젝트 변수
        public string projectSeq { get; set; }
        public string fileSeq { get; set; }
        public AnalyzeType analyzeType { get; set; }
        public string materialName { get; set; }

        public UserControl getParent { get { return this; } }
        public Panel getParentPanel { get { return (Panel)this.Parent; } }
        public OpenCvSharp.Mat srcImage { get; set; }
        //public Bitmap displayImage { get; set; }
        //public Bitmap zoomedImage { get; set; }

        // 기능
        public bool isPoint { get; set; } // 위치지정
        public bool isSelect { get; set; } // 범위지정
        public bool isMeasure { get; set; } // 길이측정
        public bool isZoomMove { get; set; }
        public bool isScrollZoom { get; set; } = false;
        public bool isPlotSelect { get; set; } = false;

        public int imageState { get; set; }
        public DiagramMenuBar menuBar { get; set; }

        // 좌표 및 범위
        //public Rectangle zoomAngle { get; set; }
        public Rect zoomAngle { get; set; }
        public int originStartX { get; set; }
        public int originStartY { get; set; }
        public int originEndX { get; set; }
        public int originEndY { get; set; }
        public int xMax { get; set; }
        public int yMax { get; set; }
        public double startX { get; set; }
        public double startY { get; set; }
        public double endX { get; set; }
        public double endY { get; set; }
        //public bool isDataView { get; set; }

        private IVisualOpenCvHeatmapView _parent;  // delegate 처리 할 것
        public OpenCvSharp.Point curPoint { get; set; }

        // 데이터 관련
        public List<float[]> enviDataList { get; set; }
        public string[] particleList { get; set; }
        public ProgramStep viewStep { get; set; }

        public OpenCvHeatmap(DiagramMenuBar menu, IVisualOpenCvHeatmapView parent, OpenCvSharp.Mat matImage, string f_seq, List<float[]> data)
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            _parent = parent;
            fileSeq = f_seq;
            srcImage = matImage;
            enviDataList = data;
            menuBar = menu;
            viewStep = ProgramStep.VisualPrint;

            new OpenCvHeatmapPresenter(this);
        }

        public event EventHandler ViewLoad;
        public event MouseEventHandler ViewMouseClick;
        public event MouseEventHandler ViewMouseDown;
        public event MouseEventHandler ViewMouseMove;
        public event MouseEventHandler ViewMouseUp;
        public event PaintEventHandler ViewPaint;
        public event EventHandler ViewResize;
        public event EventHandler InitImageEvent;


        public event EventHandler ZoomBackEvent;
        public event EventHandler ZoomForwardEvent;
        public event EventHandler ZoomHomeEvent;
        public event EventHandler SavePlotEvent;
        public event EventHandler ShowZoomImageEvent;
        public event EventHandler DrawPointEvent;
        public event MouseEventHandler MouseWheelScrollEvent;
        public event EventHandler PlotResizeEvent;
        public event EventHandler RulerClearEvent;

        #region 이벤트
        private void OpenCvHeatmap_Load(object sender, EventArgs e)
        {
            if (ViewLoad != null)
                ViewLoad(sender, e);
        }
        private void Panel_Paint(object sender, PaintEventArgs e)
        {
            if (ViewPaint != null)
                ViewPaint(sender, e);
        }
        private void Panel_MouseClick(object sender, MouseEventArgs e)
        {
            if (ViewMouseClick != null)
                ViewMouseClick(sender, e);
        }
        private void Panel_MouseDown(object sender, MouseEventArgs e)
        {
            if (ViewMouseDown != null)
                ViewMouseDown(sender, e);

            sndMouseDown(angleNumber, e);
        }

        private void Panel_MouseMove(object sender, MouseEventArgs e)
        {
            if (ViewMouseMove != null)
                ViewMouseMove(sender, e);

            sndMouseMove(angleNumber, e);
        }

        private void Panel_MouseUp(object sender, MouseEventArgs e)
        {
            if (ViewMouseUp != null)
                ViewMouseUp(sender, e);

            //화면 두개 업데이트 메시지
            sndHeatmapImageUpdate(angleNumber, e);
        }

        private void OpenCvPanel_Resize(object sender, EventArgs e)
        {
            if (ViewResize != null)
                ViewResize(sender, e);
        }
        public delegate void MultiMouseDown(int angleNum, MouseEventArgs e);
        public event MultiMouseDown sndMouseDown;
        public delegate void MultiMouseMove(int angleNum, MouseEventArgs e);
        public event MultiMouseMove sndMouseMove;
        public delegate void HeatmapImageUpdate(int angleNum, MouseEventArgs e);
        public event HeatmapImageUpdate sndHeatmapImageUpdate;

        public event MouseEventHandler zoomAngleUpdateEvent;

        public void rcvMouseUp(MouseEventArgs e)
        {
            if (zoomAngleUpdateEvent != null)
                zoomAngleUpdateEvent(this, e);
        }

        public void rcvMouseMove(MouseEventArgs e)
        {
            if (ViewMouseMove != null)
                ViewMouseMove(this, e);
        }

        public void rcvMouseDown(MouseEventArgs e)
        {
            if (ViewMouseDown != null)
                ViewMouseDown(this, e);
        }

        public void rcvResizePanel(EventArgs e)
        {
            if (PlotResizeEvent != null)
                PlotResizeEvent(this, e);
        }
        private void OpenCvHeatmap_MouseHover(object sender, EventArgs e)
        {
            this.Focus();
            if (isZoomMove)
            {
                Bitmap bitmap = Properties.Resources.hand_up;
                bitmap = new Bitmap(bitmap, new System.Drawing.Size(18, 20));
                IntPtr cursorPtr = bitmap.GetHicon();
                Cursor customCursor = new Cursor(cursorPtr);
                this.Cursor = customCursor;
            }
        }

        private void OpenCvHeatmap_KeyDown(object sender, KeyEventArgs e)
        {
            if (isPoint && e.KeyData == (Keys.Shift | Keys.ShiftKey))            
                this.Cursor = Cursors.SizeNWSE;
        }

        private void OpenCvHeatmap_KeyUp(object sender, KeyEventArgs e)
        {
            if (isPoint && e.KeyData == Keys.ShiftKey)            
                this.Cursor = Cursors.Cross;
        }
        #endregion

        private void InitImage()
        {
            if (InitImageEvent != null)
                InitImageEvent(this, null);
        }

        public void MouseChangeEvents(Views.Concrete.MouseState mouseState)
        {
            switch (mouseState)
            {
                case Views.Concrete.MouseState.Scroll:
                    isPoint = false;
                    isSelect = false;
                    isMeasure = false;
                    isZoomMove = true;

                    Bitmap bitmap = Properties.Resources.hand_up;
                    bitmap = new Bitmap(bitmap, new System.Drawing.Size(18, 20));
                    IntPtr cursorPtr = bitmap.GetHicon();
                    Cursor customCursor = new Cursor(cursorPtr);

                    this.Cursor = customCursor;

                    break;
                case Views.Concrete.MouseState.Point:
                    isPoint = true;
                    isSelect = false;
                    isMeasure = false;
                    isZoomMove = false;
                    this.Cursor = Cursors.Cross;
                    break;
                case Views.Concrete.MouseState.Ruler:
                    isPoint = false;
                    isSelect = false;
                    isMeasure = true;
                    isZoomMove = false;
                    this.Cursor = Cursors.Hand;
                    break;
                case Views.Concrete.MouseState.Zoom:
                    isPoint = false;
                    isSelect = true;
                    isMeasure = false;
                    isZoomMove = false;
                    this.Cursor = Cursors.SizeNWSE;
                    break;
                case Views.Concrete.MouseState.Home:
                    _parent.diagramMenuBar.BtnBack.Enabled = false;
                    _parent.diagramMenuBar.BtnForward.Enabled = false;
                    _parent.diagramMenuBar.BtnScroll.Enabled = false;
                    isPoint = true;
                    isSelect = false;
                    isMeasure = false;
                    isZoomMove = false;
                    this.Cursor = Cursors.Cross;
                    if (ZoomHomeEvent != null)
                        ZoomHomeEvent(this, null);
                    InitImage();
                    this.Invalidate();
                    break;
                case Views.Concrete.MouseState.Back:
                    if (ZoomBackEvent != null)
                        ZoomBackEvent(this, null);
                    break;
                case Views.Concrete.MouseState.Forward:
                    if (ZoomForwardEvent != null)
                        ZoomForwardEvent(this, null);
                    break;
                case Views.Concrete.MouseState.Save:
                    if (SavePlotEvent != null)
                        SavePlotEvent(this, null);
                    break;
            }
        }

        public void initImage()
        {
            this.InitImage();

        }
        public void refreshImage()
        {
            this.Invalidate();
        }

        //public void showZoomImage(Rectangle selectRect)
        //{
        //    zoomAngle = selectRect;

        //    //_presenter.showZoomImage(selectRect);
        //    if (ShowZoomImageEvent != null)
        //        ShowZoomImageEvent(this, null);
        //}
        public void showZoomImage(Rect selectRect)
        {
            zoomAngle = selectRect;

            //_presenter.showZoomImage(selectRect);
            if (ShowZoomImageEvent != null)
                ShowZoomImageEvent(this, null);
        }
        public void showMultipleZoomImage(Rect selectRect)
        {
            _parent.showMultipleZoomImage(angleNumber, selectRect);
        }
        public void drawPoint(OpenCvSharp.Point point, Rect selectRect)
        {
            curPoint = point;
            zoomAngle = selectRect;
            if (DrawPointEvent != null)
                DrawPointEvent(this, null);
        }
        public void showMultipleDrawPoint(OpenCvSharp.Point point, Rect selectRect)
        {
            // 부모로 호출
            _parent.showMultipleDrawPoint(angleNumber, point, selectRect);
        }

        public void multipleRulerClear()
        {
            _parent.multipleRulerClear(angleNumber);
        }

        public void showMultipleWheelScroll(MouseEventArgs e)
        {
            _parent.showMultipleWheelScroll(angleNumber, e);
        }
        public void MouseWheelScroll(MouseEventArgs e)
        {
            if (MouseWheelScrollEvent != null)
                MouseWheelScrollEvent(this, e);
        }
        public void rulerClear()
        {
            if (RulerClearEvent != null)
                RulerClearEvent(this, null);
        }

        public void scrollEnableUpdate(bool state)
        {
            _parent.diagramMenuBar.BtnScroll.Enabled = state;
        }
    }
}
