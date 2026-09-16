using DevExpress.XtraEditors;
using KSPOT.Views.Abstract;
using KSPOT.Views.Concrete;
using OpenCvSharp.Extensions;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using OpenCvSharp;
using DevExpress.CodeParser;

namespace KSPOT.Helpers.OpenCv
{
    //public class ZoomAngle
    //{
    //    public float xRange { get; set; }
    //    public float yRange { get; set; }
    //    public int xPoint { get; set; }
    //    public int yPoint { get; set; }
    //    public int Width { get; set; }
    //    public int Height { get; set; }
    //    public float TransStartX { get; set; }
    //    public float TransStartY { get; set; }
    //    public float TransEndX { get; set; }
    //    public float TransEndY { get; set; }
    //}

    class MatPanelWrapper2<T> where T : IMatPanel
    {
        private T _view;
        private MatPanelPoint _matPoint;
        private MatPanelZoom _matZoom;
        private MatPanelRuler _matRuler;
        private MatPanelParticleSelect _matSelect;

        Stack<ZoomAngle> _zoomBackDS { get; set; }
        Stack<ZoomAngle> _zoomForwardDS { get; set; }
        //private Bitmap _zoomedImage;
        private Mat _zoomedImage;

        LogSingleton logger;
        private int _logNumber = LogNumber.OpenCv.ToInteger();

        public MatPanelWrapper2(T view)
        {
            _view = view;
            Setup();
        }

        private void Setup()
        {
            _matPoint = new MatPanelPoint(_view);
            _matZoom = new MatPanelZoom(_view);
            _matRuler = new MatPanelRuler(_view);
            _matSelect = new MatPanelParticleSelect(_view);

            _zoomBackDS = new Stack<ZoomAngle>();
            _zoomForwardDS = new Stack<ZoomAngle>();

            logger = LogSingleton.Instance;
        }

        public void Init()
        {
            try
            {
                EnviHeaderStruct structs = new DataFileManager().loadEnviInfo(GlobalVariable.dataSeq, _view.fileSeq);

                // 배경전환 설정 isDataView (True: heatmap / False: mosaic)
                if (_view.imageState == 1)
                    _view.srcImage = new DrawHeatmap().drawHeatmap(_view.enviDataList, structs);
                else if (_view.imageState == 0)
                    _view.srcImage = new DrawParticle().drawMosaic(_view.fileSeq);
                else if (_view.imageState == 2)
                    _view.srcImage = new DrawParticle().drawBlank(_view.fileSeq);
            }
            catch(Exception ex)
            {
                logger.Log(LogLevel.Error, _logNumber, $"Initialize image error", ex);
            }

            // 범위 초기화
            //_view.zoomAngle = new Rectangle(0, 0, 0, 0);
            _view.zoomAngle = new Rect(0, 0, 0, 0);

            // 이미지 초기화
            _zoomedImage = null;

            if (_zoomBackDS.Count == 0)
            { 
                _matZoom.ZoomAngleInit(_zoomBackDS);
                //_matZoom.OriginAngleInit(_zoomBackDS.Peek());
            }
        }

        public Stack<ZoomAngle> GetBackDS() => _zoomBackDS;
        public Stack<ZoomAngle> GetForwardDS() => _zoomForwardDS;


        public void PaintEvent(object sender, PaintEventArgs e)
        {
            try
            {
                // 이미지 초기화
                Graphics g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                var image = _zoomedImage != null ? _zoomedImage : _view.srcImage;

                // Mat 이미지를 Bitmap으로 변환 후 그리기
                using (Bitmap bitmap = BitmapConverter.ToBitmap(image))
                {
                    g.DrawImage(bitmap, new Rectangle(30, 30, _view.getParent.Width - 60, _view.getParent.Height - 60));
                }

                DrawTicks(g);

                // 영역 선택
                if (_view.isSelect || (_view.isPoint && ((Control.ModifierKeys & Keys.Shift) == Keys.Shift)))
                    _matZoom.Panel_Paint(sender, e);

                if (_view.isScrollZoom)
                {
                    _view.isScrollZoom = false;
                    _matZoom.Panel_Paint(sender, e);
                }

                // 길이 측정
                if (_view.isMeasure)
                    _matRuler.Panel_Paint(_zoomBackDS, e);

                if (_view.isPlotSelect)
                    _matSelect.Panel_Paint(sender, e);
            }
            catch (Exception ex)
            {
                //logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Painting Error: " + ex.Message, LogLevel.Warning);
                logger.Log(LogLevel.Error, _logNumber, $"Painting error", ex);
            }
        }

        #region X/Y 축 눈금 그리기
        /*
        private void DrawTicks(Graphics graphics)
        {
            // Create pen.
            Pen blackPen = new Pen(GlobalVariable.defaultChartForeColor, 2);
            Font drawFont = FontManager.customFont(8);
            int cnt = 0;

            int startX = 0;
            int endX = 0;
            int startY = 0;
            int endY = 0;

            var zoomBackDS = GetBackDS();

            if (zoomBackDS != null && zoomBackDS.Count > 0)
            {
                ZoomAngle lastZoomAngle = null;
                if (_matZoom.zoomMoveAngle != null)
                    lastZoomAngle = _matZoom.zoomMoveAngle;
                else
                    lastZoomAngle = zoomBackDS.Peek();

                if (lastZoomAngle == null)
                    return;

                // X 축 눈금과 숫자 그리기
                startX = (int)lastZoomAngle.TransStartX;
                endX = (int)lastZoomAngle.TransEndX;
                startY = (int)lastZoomAngle.TransStartY;
                endY = (int)lastZoomAngle.TransEndY;
            }
            else
            {
                startX = (int)_view.originStartX;
                endX = (int)_view.originEndX;
                startY = (int)_view.originStartY;
                endY = (int)_view.originEndY;
            }

            var widthTick = (_view.getParent.Width - 60) / 10;
            int xTick = (endX - startX) / 10;

            for (int x = 30; x <= _view.getParent.Width - 30; x += widthTick)
            {
                System.Drawing.Point point1 = new System.Drawing.Point(x, _view.getParent.Height - 30);
                System.Drawing.Point point2 = new System.Drawing.Point(x, _view.getParent.Height - 25);

                graphics.DrawLine(blackPen, point1, point2);
                graphics.DrawString((startX + (xTick * cnt)).ToString("#,0"), drawFont, GlobalVariable.defaultChartBrushColor, new System.Drawing.Point(x - 15, _view.getParent.Height - 20));

                cnt++;
            }

            // Y 축 눈금과 숫자 그리기
            StringFormat drawFormat = new StringFormat();
            drawFormat.FormatFlags = StringFormatFlags.DirectionVertical;
            cnt = 0;

            var heightTick = (_view.getParent.Height - 60) / 10;
            int yTick = (endY - startY) / 10;

            for (int y = _view.getParent.Height - 30; y >= 30; y -= heightTick)
            {
                System.Drawing.Point point1 = new System.Drawing.Point(25, y);
                System.Drawing.Point point2 = new System.Drawing.Point(30, y);

                graphics.DrawLine(blackPen, point1, point2);
                //graphics.DrawString((start + (yTick * cnt)).ToString("#,0"), drawFont, Brushes.Black, 5, y - 15, drawFormat);

                // Y축 글자 DirectionVertical 에서 180도 회전 추가
                using (System.Drawing.Drawing2D.Matrix matrix = new System.Drawing.Drawing2D.Matrix())
                {
                    matrix.RotateAt(180, new PointF(15, y));
                    graphics.MultiplyTransform(matrix);
                    graphics.DrawString((startY + (yTick * cnt)).ToString("#,0"), drawFont, GlobalVariable.defaultChartBrushColor, 5, y - 15, drawFormat);
                    matrix.Invert();
                    graphics.MultiplyTransform(matrix);
                }

                cnt++;
            }

            drawFont.Dispose();
            blackPen.Dispose();
            drawFormat.Dispose();
        }*/
        #endregion

        #region X/Y 축 눈금 그리기(개선)
        private void DrawTicks(Graphics graphics)
        {
            float startX, startY, endX, endY;

            var zoomBackDS = GetBackDS();

            if (zoomBackDS != null && zoomBackDS.Count > 0)
            {
                ZoomAngle lastZoomAngle = null;
                if (_matZoom.zoomMoveAngle != null)
                    lastZoomAngle = _matZoom.zoomMoveAngle;
                else
                    lastZoomAngle = zoomBackDS.Peek();

                if (lastZoomAngle == null)
                    return;

                // X 축 눈금과 숫자 그리기
                startX = (float)lastZoomAngle.TransStartX;
                endX = (float)lastZoomAngle.TransEndX;
                startY = (float)lastZoomAngle.TransStartY;
                endY = (float)lastZoomAngle.TransEndY;
            }
            else
            {
                startX = (float)_view.originStartX;
                endX = (float)_view.originEndX;
                startY = (float)_view.originStartY;
                endY = (float)_view.originEndY;
            }

            // X축 눈금 그리기
            float rangeX = endX - startX;
            float tickIntervalX = CalculateTickInterval(rangeX, _view.getParent.Width);
            float xDataToPixelRatio = (_view.getParent.Width - 60f) / rangeX;
            DrawAxisTicks(graphics, startX, endX, tickIntervalX, xDataToPixelRatio, true);

            // Y축 눈금 그리기
            float rangeY = endY - startY;
            float tickIntervalY = CalculateTickInterval(rangeY, _view.getParent.Height);
            float yDataToPixelRatio = (_view.getParent.Height - 60f) / rangeY;
            DrawAxisTicks(graphics, startY, endY, tickIntervalY, yDataToPixelRatio, false);
        }
        //private void DrawAxisTicks(Graphics graphics, float start, float end, float tickInterval, float dataToPixelRatio, bool isXAxis)
        //{
        //    Pen blackPen = new Pen(GlobalVariable.defaultChartForeColor, 2);
        //    Font drawFont = new Font("Arial", 8);

        //    for (float value = (float)Math.Floor(start / tickInterval) * tickInterval; value <= end; value += tickInterval)
        //    {
        //        int pixel = isXAxis
        //            ? (int)((value - start) * dataToPixelRatio + 30) // X축
        //            : _view.getParent.Height - (int)((value - start) * dataToPixelRatio + 30); // Y축

        //        // 축 범위를 초과하지 않도록 제한
        //        start = Math.Max(start, isXAxis ? _view.originStartX : _view.originStartY);
        //        end = Math.Min(end, isXAxis ? _view.originEndX : _view.originEndY);

        //        // 여백 내 눈금 표시 방지
        //        if ((isXAxis && (pixel < 30 || pixel > _view.getParent.Width - 30)) ||
        //            (!isXAxis && (pixel < 30 || pixel > _view.getParent.Height - 30)))
        //            continue;

        //        if (isXAxis)
        //        {
        //            // X축 눈금
        //            graphics.DrawLine(blackPen, new System.Drawing.Point(pixel, _view.getParent.Height - 30), new System.Drawing.Point(pixel, _view.getParent.Height - 25));

        //            // X축 숫자 중앙 정렬
        //            SizeF stringSize = graphics.MeasureString(value.ToString("N0"), drawFont);
        //            graphics.DrawString(value.ToString("N0"), drawFont, GlobalVariable.defaultChartBrushColor, pixel - stringSize.Width / 2, _view.getParent.Height - 20);
        //        }
        //        else
        //        {
        //            // Y축 눈금
        //            graphics.DrawLine(blackPen, new System.Drawing.Point(25, pixel), new System.Drawing.Point(30, pixel));

        //            // Y축 숫자 회전 및 중앙 정렬
        //            using (System.Drawing.Drawing2D.Matrix matrix = new System.Drawing.Drawing2D.Matrix())
        //            {
        //                matrix.RotateAt(270, new PointF(15, pixel));
        //                graphics.MultiplyTransform(matrix);

        //                SizeF stringSize = graphics.MeasureString(value.ToString("N0"), drawFont);
        //                graphics.DrawString(value.ToString("N0"), drawFont, GlobalVariable.defaultChartBrushColor, 15 - stringSize.Width / 2, pixel - stringSize.Height / 2);

        //                matrix.Invert();
        //                graphics.MultiplyTransform(matrix);
        //            }
        //        }
        //    }

        //    drawFont.Dispose();
        //    blackPen.Dispose();
        //}
        private void DrawAxisTicks(Graphics graphics, float start, float end, float tickInterval, float dataToPixelRatio, bool isXAxis)
        {
            using (Pen blackPen = new Pen(GlobalVariable.defaultChartForeColor, 2))
            using (Font drawFont = new Font("Arial", 8))
            {
                for (float value = (float)Math.Floor(start / tickInterval) * tickInterval; value <= end; value += tickInterval)
                {
                    int pixel = isXAxis
                        ? (int)((value - start) * dataToPixelRatio + 30) // X축
                        : _view.getParent.Height - (int)((value - start) * dataToPixelRatio + 30); // Y축

                    // 축 범위를 초과하지 않도록 제한
                    if ((isXAxis && (pixel < 30 || pixel > _view.getParent.Width - 30)) ||
                        (!isXAxis && (pixel < 30 || pixel > _view.getParent.Height - 30)))
                        continue;

                    if (isXAxis)
                    {
                        // X축 눈금
                        graphics.DrawLine(blackPen, new System.Drawing.Point(pixel, _view.getParent.Height - 30), new System.Drawing.Point(pixel, _view.getParent.Height - 25));

                        // X축 숫자 중앙 정렬
                        string label = value.ToString("N0");
                        SizeF stringSize = graphics.MeasureString(label, drawFont);
                        graphics.DrawString(label, drawFont, GlobalVariable.defaultChartBrushColor, pixel - stringSize.Width / 2, _view.getParent.Height - 20);
                    }
                    else
                    {
                        // Y축 눈금
                        graphics.DrawLine(blackPen, new System.Drawing.Point(25, pixel), new System.Drawing.Point(30, pixel));

                        // Y축 숫자 회전 및 중앙 정렬
                        using (System.Drawing.Drawing2D.Matrix matrix = new System.Drawing.Drawing2D.Matrix())
                        {
                            matrix.RotateAt(270, new PointF(15, pixel));
                            graphics.MultiplyTransform(matrix);

                            string label = value.ToString("N0");
                            SizeF stringSize = graphics.MeasureString(label, drawFont);
                            graphics.DrawString(label, drawFont, GlobalVariable.defaultChartBrushColor, 15 - stringSize.Width / 2, pixel - stringSize.Height / 2);

                            matrix.Invert();
                            graphics.MultiplyTransform(matrix);
                        }
                    }
                }
            }
        }
        private float CalculateTickInterval(float range, int axisLength)
        {
            float[] intervals = { 1, 2, 5, 10, 20, 50, 100, 200, 500, 1000, 2000 };
            float targetTickCount = Math.Max(5, Math.Min(axisLength / 100f, 10));
            float rawInterval = range / targetTickCount;

            foreach (float interval in intervals)
            {
                if (rawInterval <= interval)
                    return interval;
            }

            return intervals[intervals.Length - 1]; // 가장 큰 간격을 반환
        }
        #endregion

        //Point 좌표 변환
        public void PointClickEvent(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (e.Location.X < 30 || e.Location.X > _view.getParent.Width - 30 || e.Location.Y < 30 || e.Location.Y > _view.getParent.Height - 30)
                    return;

                if (_view.isPoint)
                {
                    try
                    {
                        if (_zoomBackDS.Count == 0)
                            _matZoom.ZoomAngleInit(_zoomBackDS);

                        //절대 좌표 변경
                        _view.curPoint = _matPoint.InitPoint(e.Location, _zoomBackDS);

                        //화면 draw
                        Rect newRectangle = new Rect(0, 0, 0, 0);

                        // B화면 좌표를 사용하여 처리
                        var lastZoomAngle = _zoomBackDS.Peek();
                        newRectangle = new Rect((int)lastZoomAngle.xPoint, (int)lastZoomAngle.yPoint, (int)lastZoomAngle.Width, (int)lastZoomAngle.Height);
                        Mat srcImage = _view.srcImage.Clone();
                        _zoomedImage = _matPoint.drawPoint(srcImage, _view.curPoint, newRectangle, lastZoomAngle);
                        Console.WriteLine($"Point X:{_view.curPoint.X}, Y:{_view.curPoint.Y}");

                        if (_view.GetType() == typeof(OpenCvHeatmap))
                            ((IOpenCvMultiple)_view).showMultipleDrawPoint(_view.curPoint, newRectangle);
                    }
                    catch (Exception ex)
                    {
                        //logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Point Init Error" + ex.Message, LogLevel.Warning);
                        logger.Log(LogLevel.Error, _logNumber, $"Initialize point error", ex);
                    }

                    _view.getParent.Invalidate();
                }
            }                
        }

        #region Plot Select Events
        public void PlotSelectAngleStart(object sender, MouseEventArgs e)
        {
            _matSelect.InitZoomAngleStart(e.Location);
        }

        public void PlotSelectAngleMoving(object sender, MouseEventArgs e)
        {
            _matSelect.InitZoomAngleMoving(e.Location);
        }

        public void PlotSelectAngleEnd(object sender, MouseEventArgs e)
        {
            try
            {
                //var selectAngle = _matSelect.InitZoomAngleEnd(_zoomBackDS);
                //((IOpenCvPanel)_view).particleSelectAngle(selectAngle);
            }
            catch (Exception ex)
            {
                //logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Zoom Angle End Error: " + ex.Message, LogLevel.Warning);
                logger.Log(LogLevel.Error, _logNumber, $"Select plot angle error(end)", ex);
            }
        }
        #endregion

        #region Zoom Init Events        
        public void ZoomAngleStart(object sender, MouseEventArgs e)
        {
            _matZoom.InitZoomAngleStart(e.Location);
        }

        public void ZoomAngleMoving(object sender, MouseEventArgs e)
        {
            _matZoom.InitZoomAngleMoving(e.Location);
        }

        public void ZoomAngleEnd(object sender, MouseEventArgs e)
        {
            try
            {
                _matZoom.InitZoomAngleEnd(_zoomedImage, _zoomBackDS, _zoomForwardDS);
                _matZoom.ZoomBtnEnabledUpdate(_zoomBackDS, _zoomForwardDS);
                var curangle = _zoomBackDS.Peek();
                Mat srcImage = _view.srcImage.Clone();
                _zoomedImage = _matPoint.drawPoint(srcImage, _view.curPoint, _view.zoomAngle, curangle);

                if (_view.GetType() == typeof(OpenCvHeatmap))
                    ((IOpenCvMultiple)_view).showMultipleDrawPoint(_view.curPoint, _view.zoomAngle);

                _view.getParent.Invalidate();

                ResizePlot(_view.getParentPanel, _view); // resize plot
            }
            catch (Exception ex)
            {
                //logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Zoom Angle End Error: " + ex.Message, LogLevel.Warning);
                logger.Log(LogLevel.Error, _logNumber, $"Zoom angle error(end)", ex);
            }
        }

        public void MultiAnglePointUpdate()
        {
            _matZoom.SelectionRectEmpty();
        }
        #endregion

        #region Angle Moving Events
        public void AngleMovingStart(object sender, MouseEventArgs e)
        {
            if (e.Location.X < 30 || e.Location.X > _view.getParent.Width - 30 || e.Location.Y < 30 || e.Location.Y > _view.getParent.Height - 30)
                return;
            _matZoom.ZoomMoveStart(e.Location, _zoomBackDS);
        }

        public void AngleMoving(object sender, MouseEventArgs e)
        {
            //_zoomedImage = _matZoom.ZoomAngleMoving(_view.srcImage.ToBitmap(), e.Location);
            _zoomedImage = _matZoom.ZoomAngleMoving(_view.srcImage, e.Location);
            _view.getParent.Invalidate();
        }

        public void AngleMovingEnd(object sender, MouseEventArgs e)
        {
            try
            {
                _matZoom.ZoomAngleMoveEnd(_zoomBackDS);

                _matZoom.ZoomBtnEnabledUpdate(_zoomBackDS, _zoomForwardDS);

                var point = new System.Drawing.Point(_view.curPoint.X, _view.curPoint.Y);

                if (!point.IsEmpty)
                {
                    var curangle = _zoomBackDS.Peek();
                    Mat srcImage = _view.srcImage.Clone();
                    _zoomedImage = _matPoint.drawPoint(srcImage, _view.curPoint, _view.zoomAngle, curangle);
                }

                _view.getParent.Invalidate();
            }
            catch (Exception ex)
            {
                //logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Angle Moving End Error" + ex.Message, LogLevel.Warning);
                logger.Log(LogLevel.Error, _logNumber, $"Moving angle error(end)", ex);
            }
        }

        public void MultiAngleZoomUpdate()
        {
            //_matZoom.ZoomAngleMoveEnd(_zoomBackDS);
        }
        #endregion

        #region Ruler Events
        public void RulerMeasuringStart(object sender, MouseEventArgs e)
        {
            _matRuler.Panel_MouseDown(sender, e);
        }

        public void RulerMeasuringMoving(object sender, MouseEventArgs e)
        {
            _matRuler.Panel_MouseMove(sender, e);
        }

        public void RulerMeasuringEnd(object sender, MouseEventArgs e)
        {
            _matRuler.Panel_MouseUp(sender, e);
        }

        public void RulerClear()
        {
            _matRuler.RulerClear();

            if (_view.GetType() == typeof(OpenCvHeatmap))
                ((IOpenCvMultiple)_view).multipleRulerClear();

        }
        #endregion

        #region Zoom Navigation Events
        //public void SelectedChangeZoomAngleUpdate(double centX, double centY, EnviHeaderStruct structInfo)
        //{
        //    int newX = 0;
        //    int newY = 0;
        //    float newWidth = 0f;
        //    float newHeight = 0f;

        //    if (GetBackDS().Count <= 1)
        //    {
        //        if (GetBackDS().Count == 0)
        //            _matZoom.ZoomAngleInit(_zoomBackDS);

        //        newWidth = (structInfo.samples / 3);
        //        newHeight = (structInfo.lines / 3);
        //        newX = (int)(centX - (newWidth / 2));
        //        newY = (int)(centY - (newHeight / 2));

        //        ZoomEdit(new Rectangle(newX, newY, (int)newWidth, (int)newHeight));
        //    }
        //    else
        //    {
        //        ZoomAngle lastZoomAngle = GetBackDS().Peek();

        //        newX = (int)(centX - (_view.zoomAngle.Width / 2));
        //        newY = (int)(centY - (_view.zoomAngle.Height / 2));

        //        if (newX < 0)
        //            newX = 0;
        //        else if (newX + _view.zoomAngle.Width > _view.srcImage.Width)
        //            newX = _view.srcImage.Width - _view.zoomAngle.Width;

        //        if (newY < 0)
        //            newY = 0;
        //        else if (newY + _view.zoomAngle.Height > _view.srcImage.Height)
        //            newY = _view.srcImage.Height - _view.zoomAngle.Height;

        //        newWidth = _view.zoomAngle.Width;
        //        newHeight = _view.zoomAngle.Height ;

        //        //_view.zoomAngle = new Rectangle(newX, newY, (int)newWidth, (int)newHeight);
        //        var angle = new Rectangle(newX, newY, (int)newWidth, (int)newHeight);
        //        _matZoom.SpectrumSelectZoomAngleUpdate(angle, _zoomBackDS, _zoomForwardDS);
        //    }
        //}
        public void SelectedChangeZoomAngleUpdate(double centX, double centY, EnviHeaderStruct structInfo)
        {
            int newX = 0;
            int newY = 0;
            float newWidth = 0f;
            float newHeight = 0f;

            if (GetBackDS().Count <= 1)
            {
                newWidth = (float)(structInfo.image_width / 3);
                newHeight = (float)(structInfo.image_height / 3);
                newX = (int)(centX - (newWidth / 2));
                newY = (int)(centY - (newHeight / 2));

                ZoomEdit(new Rectangle(newX, newY, (int)newWidth, (int)newHeight), structInfo);
            }
            else
            {
                newX = (int)(centX - (_view.zoomAngle.Width / 2));
                newY = (int)(centY - (_view.zoomAngle.Height / 2));

                if (newX < 0)
                    newX = 0;
                else if (newX + _view.zoomAngle.Width > _view.srcImage.Width)
                    newX = _view.srcImage.Width - _view.zoomAngle.Width;

                if (newY < 0)
                    newY = 0;
                else if (newY + _view.zoomAngle.Height > _view.srcImage.Height)
                    newY = _view.srcImage.Height - _view.zoomAngle.Height;

                newWidth = _view.zoomAngle.Width;
                newHeight = _view.zoomAngle.Height;

                //_view.zoomAngle = new Rectangle(newX, newY, (int)newWidth, (int)newHeight);
                var angle = new Rectangle(newX, newY, (int)newWidth, (int)newHeight);

                ZoomEdit(angle, structInfo);
            }
        }
        public void ZoomEdit(Rectangle angle, EnviHeaderStruct structInfo)
        {
            var lastZoomAngle = _zoomBackDS.Peek();

            // 새로운 크기 계산
            float newWidth = angle.Width;
            float newHeight = angle.Height;
            float newXRange = newWidth/(float)structInfo.image_width;
            float newYRange = newHeight/ (float)structInfo.image_height;

            // 새로운 좌표 계산
            float newXPoint = angle.X;
            float newYPoint = angle.Y;
            //Angle 범위 제한
            newXPoint = _matZoom.LimitAngleRange(newXPoint, newWidth, (float)structInfo.image_width);
            newYPoint = _matZoom.LimitAngleRange(newYPoint, newHeight, (float)structInfo.image_height);

            // 확대 영역의 변환 값 계산
            double zoomXUnit = (structInfo.end_x - structInfo.start_x) / structInfo.image_width;
            double zoomYUnit = (structInfo.end_y - structInfo.start_y) / structInfo.image_height;

            // 새로운 변환 시작/끝 값 계산
            double newXStart = structInfo.start_x + (angle.X * zoomXUnit);
            double newYStart = structInfo.end_y - (angle.Y * zoomYUnit);
            double newXEnd = newXStart + (angle.Width * zoomXUnit);
            double newYEnd = newYStart - (angle.Height * zoomYUnit);

            // 새 ZoomAngle 객체 추가
            _matZoom.PushNewZoomAngle(_zoomBackDS, newXRange, newYRange, newXPoint, newYPoint, newWidth, newHeight, newXStart, newYEnd, newXEnd, newYStart);           

            _matZoom.ZoomAngleUpdate(out _zoomedImage, _zoomBackDS);

            _matZoom.ZoomBtnEnabledUpdate(_zoomBackDS, _zoomForwardDS);
            var curangle = _zoomBackDS.Peek();
            Mat srcImage = _view.srcImage.Clone();
            _zoomedImage = _matPoint.drawPoint(srcImage, _view.curPoint, _view.zoomAngle, curangle);
        }

        public void ZoomHome()
        {
            _zoomedImage = _view.srcImage;
            _matZoom.ZoomHome(_zoomBackDS, _zoomForwardDS);
            _view.curPoint = new OpenCvSharp.Point(0, 0);

            ResizePlot(_view.getParentPanel, _view); // resize plot
        }
        public void ZoomBack()
        {
            try
            {
                if (_zoomBackDS != null && _zoomBackDS.Count > 0)
                {
                    _zoomForwardDS.Push(_zoomBackDS.Pop());

                    var angle = _zoomBackDS.Peek();
                    //_view.zoomAngle = new Rectangle((int)angle.xPoint, (int)angle.yPoint, (int)angle.Width, (int)angle.Height);
                    _view.zoomAngle = new Rect((int)angle.xPoint, (int)angle.yPoint, (int)angle.Width, (int)angle.Height);

                    //drawPoint(_view.curPoint, _view.zoomAngle);
                    var curangle = _zoomBackDS.Peek();
                    //_zoomedImage = _matPoint.drawPoint(_view.srcImage.ToBitmap(), _view.curPoint, _view.zoomAngle, curangle);
                    Mat srcImage = _view.srcImage.Clone();
                    _zoomedImage = _matPoint.drawPoint(srcImage, _view.curPoint, _view.zoomAngle, curangle);
                    _view.getParent.Invalidate();
                }

                _matZoom.ZoomBtnEnabledUpdate(_zoomBackDS, _zoomForwardDS);

                ResizePlot(_view.getParentPanel, _view); // resize plot
            }
            catch (Exception ex)
            {
                //logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Back Event Error" + ex.Message, LogLevel.Warning);
                logger.Log(LogLevel.Error, _logNumber, $"Back event error", ex);
            }
        }

        public void ZoomForward()
        {
            try
            {
                if (_zoomForwardDS != null && _zoomForwardDS.Count > 0)
                {
                    _zoomBackDS.Push(_zoomForwardDS.Pop());

                    var angle = _zoomBackDS.Peek();
                    _view.zoomAngle = new Rect((int)angle.xPoint, (int)angle.yPoint, (int)angle.Width, (int)angle.Height);

                    var curangle = _zoomBackDS.Peek();
                    Mat srcImage = _view.srcImage.Clone();
                    _zoomedImage = _matPoint.drawPoint(srcImage, _view.curPoint, _view.zoomAngle, curangle);
                    _view.getParent.Invalidate();
                }

                _matZoom.ZoomBtnEnabledUpdate(_zoomBackDS, _zoomForwardDS);

                ResizePlot(_view.getParentPanel, _view); // resize plot
            }
            catch (Exception ex)
            {
                //logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Forward Event Error" + ex.Message, LogLevel.Warning);
                logger.Log(LogLevel.Error, _logNumber, $"Forward event error", ex);
            }
        }
        #endregion

        public void MultiViewShowZoomImage()
        {
            try
            {
                bool val = _matZoom.ZoomAngleSet(_view.zoomAngle, _zoomBackDS, _zoomForwardDS);
                if (!val)
                    return;
                _matZoom.ZoomAngleUpdate(out _zoomedImage, _zoomBackDS);
                //_matZoom.OriginAngleInit(_zoomBackDS.Peek());
                _matZoom.SelectionRectEmpty();

                ResizePlot(_view.getParentPanel, _view); // resize plot
            }
            catch (Exception ex)
            {
                //logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Multi Panel Image Zoom Error" + ex.Message, LogLevel.Warning);
                logger.Log(LogLevel.Error, _logNumber, $"Multi panel image zoom error", ex);
            }

        }

        public void DrawPoint()
        {
            if (_zoomBackDS.Count == 0)
                _matZoom.ZoomAngleInit(_zoomBackDS);
            
            var angle = _zoomBackDS.Peek();
            //_matZoom.OriginAngleInit(angle);
            Mat srcImage = _view.srcImage.Clone();
            _zoomedImage = _matPoint.drawPoint(srcImage, _view.curPoint, _view.zoomAngle, angle);
        }

        public void multiRulerClear()
        {
            _matRuler.RulerClear();
        }

        //public Bitmap getZoomImage()
        //{
        //    return _zoomedImage != null ? _zoomedImage.ToBitmap() : _view.srcImage.ToBitmap();
        //}
        //public Mat getZoomImageMat()
        //{
        //    return _zoomedImage != null ? _zoomedImage : _view.srcImage;
        //}

        // 화면 Save
        public void SavePlot()
        {
            SaveFileDialog dialog = Helpers.DialogManager.saveImageDialog(); // 이미지 저장
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                // 현재 display 된 panel 저장
                UserControl displayPanel = _view.getParent;

                // UserControl의 크기와 동일한 크기의 비트맵을 생성합니다.
                Bitmap bitmap = new Bitmap(displayPanel.Width, displayPanel.Height);

                // 비트맵의 그래픽 객체를 가져옵니다.
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // UserControl의 현재 화면을 비트맵에 그립니다.
                    Rectangle rect = new Rectangle(0, 0, displayPanel.Width, displayPanel.Height);
                    displayPanel.DrawToBitmap(bitmap, rect);
                }

                // 비트맵을 파일로 저장합니다.
                bitmap.Save(dialog.FileName);
            }
        }

        // 화면 Resize
        public void ResizePlot(Panel plotPanel, IMatPanel plot)
        {
            if (plotPanel == null)
                return;
            if (plot == null)
                return;

            float plotWidth = plotPanel.Width;
            float plotHeight = plotPanel.Height;
            float zoomWidth = plot.zoomAngle.Width < 1 ? plot.srcImage.Width : plot.zoomAngle.Width;
            float zoomHeight = plot.zoomAngle.Height < 1 ? plot.srcImage.Height : plot.zoomAngle.Height;

            // 비율 계산
            float plotRatio = plotWidth / plotHeight;
            float zoomRatio = zoomWidth / zoomHeight;

            // 레이아웃 테스트
            //plotPanel.BackColor = Color.LightGray;

            // 위치 기본 값
            plot.getParent.Location = new System.Drawing.Point(0, 0);
            if (plotRatio > 1)
            {
                if (plotRatio > zoomRatio || zoomRatio < 1)
                {
                    plot.getParent.Width = (int)(plotHeight * zoomRatio);
                    plot.getParent.Height = (int)plotHeight;
                    plot.getParent.Location = new System.Drawing.Point((int)((plotWidth - plot.getParent.Width) / 2), 0);
                }
                else
                {
                    plot.getParent.Width = (int)plotWidth;
                    plot.getParent.Height = (int)(plotWidth * (1 / zoomRatio));
                    plot.getParent.Location = new System.Drawing.Point(0, (int)((plotHeight - plot.getParent.Height) / 2));
                }
            }
            else
            {
                if (plotRatio < zoomRatio || zoomRatio > 1)
                {
                    plot.getParent.Width = (int)plotWidth;
                    plot.getParent.Height = (int)(plotWidth * (1 / zoomRatio));
                    plot.getParent.Location = new System.Drawing.Point(0, (int)((plotHeight - plot.getParent.Height) / 2));
                }
                else
                {
                    plot.getParent.Width = (int)(plotHeight * zoomRatio);
                    plot.getParent.Height = (int)plotHeight;
                    plot.getParent.Location = new System.Drawing.Point((int)((plotWidth - plot.getParent.Width) / 2), 0);
                }
            }
        }
    }
}
