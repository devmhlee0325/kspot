using DevExpress.XtraEditors;
using KSPOT.Views.Abstract;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OpenCvSharp;

namespace KSPOT.Helpers.OpenCv
{
    class MatPanelParticleSelect
    {
        private IMatPanel _view;
        private bool isSelecting = false;

        //private Rectangle _selectionRect;
        private Rect _selectionRect;
        private const int _angleInterval = 30;
        private System.Drawing.Point startPoint;

        LogSingleton logger;
        private int _logNumber = LogNumber.MatPanelParticleSelect.ToInteger();

        public MatPanelParticleSelect(IMatPanel view)
        {
            _view = view;
        }

        public void Panel_Paint(object sender, PaintEventArgs e)
        {
            // 패널의 그래픽 객체 생성
            Graphics panelGraphics = e.Graphics;

            // 범위 그리기
            using (Pen pen = new Pen(Color.Blue))
                panelGraphics.DrawRectangle(pen, GetNormalizedRectangle(_selectionRect));

        }

        private Rectangle GetNormalizedRectangle(Rect rect)
        {
            if (rect.Width < 0)
            {
                rect.X = rect.X + rect.Width;
                rect.Width = Math.Abs(rect.Width);
            }

            if (rect.Height < 0)
            {
                rect.Y = rect.Y + rect.Height;
                rect.Height = Math.Abs(rect.Height);
            }

            //return rect;
            return new Rectangle(rect.X, rect.Y, rect.Width, rect.Height);
        }

        public void InitZoomAngleStart(System.Drawing.Point pPoint)
        {
            // 왼쪽 마우스 버튼이 눌린 경우                
            startPoint = pPoint;
            isSelecting = true;
            _view.refreshImage(); // 화면 갱신
        }

        public void InitZoomAngleMoving(System.Drawing.Point pPoint)
        {
            if (isSelecting)
            {
                //최대최소값
                int startPointX = startPoint.X < pPoint.X ? startPoint.X : pPoint.X;
                int startPointY = startPoint.Y < pPoint.Y ? startPoint.Y : pPoint.Y;

                if (startPointX < _angleInterval)
                    startPointX = _angleInterval;
                else if (startPointX > _view.getParent.Width - _angleInterval)
                    startPointX = _view.getParent.Width - _angleInterval;

                if (startPointY < _angleInterval)
                    startPointY = _angleInterval;
                else if (startPointY > _view.getParent.Height - _angleInterval)
                    startPointY = _view.getParent.Height - _angleInterval;

                int endPointX = pPoint.X;
                int endPointY = pPoint.Y;

                if (endPointX < _angleInterval)
                    endPointX = _angleInterval;
                else if (endPointX > _view.getParent.Width - _angleInterval)
                    endPointX = _view.getParent.Width - _angleInterval;

                if (endPointY < _angleInterval)
                    endPointY = _angleInterval;
                else if (endPointY > _view.getParent.Height - _angleInterval)
                    endPointY = _view.getParent.Height - _angleInterval;

                int width = Math.Abs(endPointX - startPoint.X);
                int height = Math.Abs(endPointY - startPoint.Y);

                _selectionRect = new Rect(startPointX, startPointY, width, height);

                _view.refreshImage(); // 화면 갱신
            }
        }

        public void InitZoomAngleEnd(Stack<ZoomAngle> zoomBackDS)
        {
            try
            {
                Rect selectAngle = new Rect();
                if (isSelecting)
                {
                    //Angle 위치의 Plot Search
                    // 선택한 영역이 일정 길이 이상인 경우 줌 인 실행
                    if (_selectionRect.Width > 5 && _selectionRect.Height > 5)
                    {
                        var curZoomAngle = zoomBackDS.Peek();
                        selectAngle = ZoomAngleSet(_selectionRect, curZoomAngle);
                    }
                    SelectionRectEmpty();
                    _view.refreshImage(); // 화면 갱신
                }

                ((IOpenCvPanel)_view).particleSelectAngle(selectAngle);
            }
            catch (Exception ex)
            {
                logger.Log(LogLevel.Error, _logNumber, $"Select plot select angle error(end)", ex);
            }
        }

        public void SelectionRectEmpty()
        {
            // 선택 영역 초기화
            isSelecting = false;
            //_selectionRect = Rectangle.Empty;
            _selectionRect = new Rect(0, 0, 0, 0);
        }

        public Rect ZoomAngleSet(Rect selectionRect, ZoomAngle zoomBackDS)
        {
            Rect newAngle = new Rect();
            var lastZoomAngle = zoomBackDS;

            // 기본 단위 계산
            var baseRange = (float)_view.srcImage.Width / (_view.getParent.Size.Width - _angleInterval * 2);
            var baseHeight = (float)_view.srcImage.Height / (_view.getParent.Size.Height - _angleInterval * 2);

            // 현재 Zoom 상태의 범위 계산
            float newXRange = CalculateNewRange(lastZoomAngle.xRange, selectionRect.Width, _view.getParent.Width);
            float newYRange = CalculateNewRange(lastZoomAngle.yRange, selectionRect.Height, _view.getParent.Height);

            if (IsZoomMaxReached(newXRange, newYRange))
            {
                XtraMessageBox.Show("Zoom angle magnification at maximum", "Notice");
                return newAngle;
            }

            // 새로운 좌표 계산
            float newXPoint = CalculateNewPoint(lastZoomAngle.xPoint, selectionRect.X, lastZoomAngle.xRange, baseRange);
            float newYPoint = CalculateNewPoint(lastZoomAngle.yPoint, selectionRect.Y, lastZoomAngle.yRange, baseHeight);

            // 새로운 크기 계산
            float newWidth = _view.srcImage.Width * newXRange;
            float newHeight = _view.srcImage.Height * newYRange;

            if (newXPoint < 0)
            {
                newWidth += Math.Abs(newXPoint);
                newXPoint = 0;
            }
            else if (newXPoint + newWidth > _view.srcImage.Width)
            {
                newXPoint = newXPoint - (newXPoint + newWidth - _view.srcImage.Width);
            }

            if (newYPoint < 0)
            {
                newHeight += Math.Abs(newYPoint);
                newYPoint = 0;
            }
            else if (newYPoint + newHeight > _view.srcImage.Height)
            {
                newYPoint = newYPoint - (newYPoint + newHeight - _view.srcImage.Height);
            }

            EnviHeaderStruct structs = Helpers.DataFileManager.getEnviStruct(_view.fileSeq);

            float widthRange = structs.samples / (float)structs.image_width;
            float heightRange = structs.lines / (float)structs.image_height;

            newAngle = new Rect((int)(newXPoint * widthRange), (int)((_view.srcImage.Height - (int)newYPoint) * heightRange), (int)(newWidth * widthRange), (int)(newHeight * heightRange));

            return newAngle;
        }

        private float CalculateNewRange(float lastRange, int selectionSize, int parentSize)
        {
            return lastRange * ((float)selectionSize / (parentSize - _angleInterval * 2));
        }

        private bool IsZoomMaxReached(float newXRange, float newYRange)
        {
            return newXRange < 0.005f || newYRange < 0.005f;
        }

        private float CalculateNewPoint(float lastPoint, int selectionCoord, float lastRange, float baseRange)
        {
            return lastPoint + ((selectionCoord - _angleInterval) * lastRange) * baseRange;
        }
    }
}
