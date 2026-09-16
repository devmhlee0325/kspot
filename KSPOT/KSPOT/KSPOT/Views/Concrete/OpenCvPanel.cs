using DevExpress.Data;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using KSPOT.Helpers.OpenCv;
using KSPOT.Presenters;
using KSPOT.Views.Abstract;
using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using KSPOT.Helpers;

namespace KSPOT.Views.Concrete
{
    public partial class OpenCvPanel : UserControl, IOpenCvPanel
    {
        // 프로젝트 변수
        public string projectSeq { get; set; }
        public string fileSeq { get; set; }
        public string anlySeq { get; set; }
        public AnalyzeType analyzeType { get; set; }
        public string materialName { get; set; }

        public UserControl getParent { get { return this; } }
        public Panel getParentPanel { get { return (Panel)this.Parent; } }
        public Mat srcImage { get; set; }
        // 기능
        public bool isPoint { get; set; } // 위치지정
        public bool isSelect { get; set; } // 범위지정
        public bool isMeasure { get; set; } // 길이측정
        public bool isZoomMove { get; set; }
        public bool isStretchImage { get; set; } = false; // 화면 늘리기
        public bool isPointFocus { get; set; } = true;
        public bool isScrollZoom { get; set; } = false;
        public bool isPlotSelect { get; set; } = false;
        public int imageState { get; set; }

        // 좌표 및 범위
        //public Rectangle zoomAngle { get; set; }
        public Rect zoomAngle { get; set; }
        public OpenCvSharp.Point curPoint { get; set; }

        public int originStartX { get; set; }
        public int originStartY { get; set; }
        public int originEndX { get; set; }
        public int originEndY { get; set; }
        public int xMax { get; set; }
        public int yMax { get; set; }
        //public bool isDataView { get; set; }

        // 데이터 관련
        public List<float[]> enviDataList { get; set; }
        public string[] particleList { get; set; }

        private IAnalysisDataView _parent; // delegate 처리 할 것
        public DiagramMenuBar menuBar { get; set; }
        public ProgramStep viewStep { get; set; }
        public int TransparencyVal { get; set; }
        public MouseState curMouseState { get; set; }


        public OpenCvPanel(DiagramMenuBar menu, IAnalysisDataView parent, OpenCvSharp.Mat matImage, string p_seq, string f_seq, string a_seq, AnalyzeType type, string material_name = "")
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            _parent = parent;
            projectSeq = p_seq;
            fileSeq = f_seq;
            anlySeq = a_seq;
            analyzeType = type;
            materialName = material_name;
            srcImage = matImage;
            menuBar = menu;
            viewStep = ProgramStep.AnalysisData;
            //enviDataList = Helpers.PythonExecute.Instance.envi2DList(f_seq, 0);
            enviDataList = new DataFileManager().loadEnvi2dData(p_seq, f_seq);


            new OpenCvPresenter(this);
        }

        public event EventHandler ViewLoad;
        public event MouseEventHandler ViewMouseClick;
        public event MouseEventHandler ViewMouseDown;
        public event MouseEventHandler ViewMouseMove;
        public event MouseEventHandler ViewMouseUp;
        public event PaintEventHandler ViewPaint;
        public event EventHandler ViewResize;
        public event EventHandler InitImageEvent;
        public event EventHandler SelectionChangedEvent;

        public event EventHandler ZoomBackEvent;
        public event EventHandler ZoomForwardEvent;
        public event EventHandler ZoomHomeEvent;
        public event EventHandler SavePlotEvent;
        public event EventHandler DrawPointEvent;
        public event EventHandler PlotResizeEvent;
        public event EventHandler RedrawParticle;

        public delegate void PlotSelectAngleEvent(Rect selectAngle);
        public event PlotSelectAngleEvent sndPlotSelectAngleEvent;

        #region 이벤트
        private void XtraForm_OpenCv_Panel_Load(object sender, EventArgs e)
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
        }
        private void Panel_MouseMove(object sender, MouseEventArgs e)
        {
            if (ViewMouseMove != null)
                ViewMouseMove(sender, e);
        }
        private void Panel_MouseUp(object sender, MouseEventArgs e)
        {
            if (ViewMouseUp != null)
                ViewMouseUp(sender, e);
        }
        private void OpenCvPanel_Resize(object sender, EventArgs e)
        {
            if (ViewResize != null)
                ViewResize(sender, e);            
        }

        public void rcvSelectionChangedEvent(object sender, EventArgs e)
        {
            if (SelectionChangedEvent != null)
                SelectionChangedEvent(sender, e);
        }
        private void OpenCvPanel_MouseHover(object sender, EventArgs e)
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

        private void OpenCvPanel_KeyDown(object sender, KeyEventArgs e)
        {
            if (isPoint && e.KeyData == (Keys.Shift | Keys.ShiftKey))
                this.Cursor = Cursors.SizeNWSE;
            else if (e.KeyData ==(Keys.ControlKey | Keys.Control))
            {
                isPoint = false;
                isSelect = false;
                isMeasure = false;
                isZoomMove = false;
                isPlotSelect = true;
                this.Cursor = Cursors.SizeNWSE;
            }
        }

        private void OpenCvPanel_KeyUp(object sender, KeyEventArgs e)
        {
            if (isPoint && e.KeyData == Keys.ShiftKey)
                this.Cursor = Cursors.Cross;
            else if (e.KeyData == Keys.ControlKey && !(Control.MouseButtons == MouseButtons.Left))
            {
                isPlotSelect = false;
                MouseChangeEvents(curMouseState);
            }

        }
        #endregion

        private void InitImage()
        {
            if (InitImageEvent != null)
                InitImageEvent(this, null);
        }

        public void MouseChangeEvents(MouseState mouseState)
        {
            switch (mouseState)
            {
                case Views.Concrete.MouseState.Scroll:
                    curMouseState = MouseState.Scroll;
                    isPoint = false;
                    isSelect = false;
                    isMeasure = false;
                    isZoomMove = true;

                    Bitmap bitmap = Properties.Resources.hand_up;
                    bitmap = new Bitmap(bitmap, new System.Drawing.Size(18, 20));
                    IntPtr cursorPtr = bitmap.GetHicon();
                    Cursor customCursor = new Cursor(cursorPtr);
                    this.Cursor = customCursor;
                    //this.Cursor = Cursors.NoMove2D;
                    break;
                case Views.Concrete.MouseState.Point:
                    curMouseState = MouseState.Point;
                    isPoint = true;
                    isSelect = false;
                    isMeasure = false;
                    isZoomMove = false;
                    this.Cursor = Cursors.Cross;
                    break;
                case Views.Concrete.MouseState.Ruler:
                    curMouseState = MouseState.Ruler;
                    isPoint = false;
                    isSelect = false;
                    isMeasure = true;
                    isZoomMove = false;
                    this.Cursor = Cursors.Hand;
                    break;
                case Views.Concrete.MouseState.Zoom:
                    curMouseState = MouseState.Zoom;
                    isPoint = false;
                    isSelect = true;
                    isMeasure = false;
                    isZoomMove = false;
                    this.Cursor = Cursors.SizeNWSE;
                    break;
                case Views.Concrete.MouseState.AreaSelect:
                    isPoint = false;
                    isSelect = false;
                    isMeasure = false;
                    isZoomMove = false;
                    isPlotSelect = true;
                    this.Cursor = Cursors.SizeNWSE;
                    break;
                case Views.Concrete.MouseState.Home:
                    //curMouseState = MouseState.Home;
                    curMouseState = MouseState.Point; // 초기화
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

        public void rcvResizePanel(EventArgs e)
        {
            if (PlotResizeEvent != null)
                PlotResizeEvent(this, e);
        }

        // abstract class
        public void initImage()
        {
            //this.isDataView = isDataView;
            this.InitImage();
        }

        public void refreshImage()
        {
            this.Invalidate();
        }

        public void drawPoint(OpenCvSharp.Point point, Rect selectRect)
        {
            curPoint = point;
            zoomAngle = selectRect;

            if (DrawPointEvent != null)
                DrawPointEvent(this, null);
        }

        public void addPointToken()
        {
            _parent.addPointToken(fileSeq, this.curPoint, materialName);
        }

        public void scrollStateUpdate()
        {

        }

        public void scrollEnableUpdate(bool state)
        {
            _parent.diagramMenuBar.BtnScroll.Enabled = state;
        }

        public void particleSelectAngle(Rect selectAngle)
        {
            if (sndPlotSelectAngleEvent != null)
                sndPlotSelectAngleEvent(selectAngle);
        }

        public void particleRedraw()
        {
            if (RedrawParticle != null)
                RedrawParticle(this, null);
        }
    }
}
