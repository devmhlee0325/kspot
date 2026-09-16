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

namespace KSPOT.Helpers.OpenCv
{
    internal class MatPanelZoom
    {
        private IMatPanel _view;
        private bool isSelecting = false;
        
        private Rect _selectionRect;
        private const int _angleInterval = 30;
        private System.Drawing.Point startPoint;
        public MatPanelZoom(IMatPanel view)
        {
            _view = view;
        }

        public void Panel_Paint(object sender, PaintEventArgs e)
        {
            // 패널의 그래픽 객체 생성
            Graphics panelGraphics = e.Graphics;

            // 범위 그리기
            using (Pen pen = new Pen(Color.Blue))
            {
                if (_selectionRect.Width < 0)
                {
                    _selectionRect.X = _selectionRect.X + _selectionRect.Width;
                    _selectionRect.Width = Math.Abs(_selectionRect.Width);
                }

                if (_selectionRect.Height < 0)
                {
                    _selectionRect.Y = _selectionRect.Y + _selectionRect.Height;
                    _selectionRect.Height = Math.Abs(_selectionRect.Height);
                }

                //return rect;
                Rectangle  newAngle = new Rectangle(_selectionRect.X, _selectionRect.Y, _selectionRect.Width, _selectionRect.Height);
                panelGraphics.DrawRectangle(pen, newAngle);
            }            
        }

        #region ZoomAngle Create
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

        public void InitZoomAngleEnd(Mat image, Stack<ZoomAngle> zoomBackDS, Stack<ZoomAngle> zoomForwardDS)
        {
            if (isSelecting)
            {
                // 이미지 줌 인 또는 줌 아웃
                if (_selectionRect.Width > 5 && _selectionRect.Height > 5) // 선택한 영역이 너무 작을 경우 줌 인하지 않음
                {
                    bool val = ZoomAngleSet(_selectionRect, zoomBackDS, zoomForwardDS);
                    if (!val)
                    {
                        SelectionRectEmpty();
                        return;
                    }

                    ZoomAngleUpdate(out image, zoomBackDS);

                    // 이미지 줌 인
                    if (_view.GetType() == typeof(OpenCvHeatmap))
                    {
                        ((IOpenCvMultiple)_view).showMultipleZoomImage(_selectionRect);
                    }
                }

                SelectionRectEmpty();
            }
        }

        public void SelectionRectEmpty()
        {
            // 선택 영역 초기화
            isSelecting = false;
            //_selectionRect = Rectangle.Empty;
            _selectionRect = new Rect(0, 0, 0, 0);
        }
        #endregion

        #region ZoomAngle Moving
        internal ZoomAngle zoomMoveAngle = null;

        public void ZoomMoveStart(System.Drawing.Point pPoint, Stack<ZoomAngle> zoomDS)
        {
            // zoom stack이 비어있는 경우 예외처리
            if (zoomDS.Count == 0)
                return;

            zoomMoveAngle = null;
            startPoint = pPoint;
            zoomMoveAngle = zoomDS.Pop();
        }

        public Mat ZoomAngleMoving(Mat image, System.Drawing.Point pPoint)
        {
            OpenCvSharp.Mat returnImage = null;
            if (_view.isZoomMove && zoomMoveAngle != null)
            {
                int curXPoint = pPoint.X;
                int curYPoint = pPoint.Y;

                int newXPosition = startPoint.X - curXPoint;
                int newYPosition = startPoint.Y - curYPoint;

                returnImage = ZoomAngleMove(image, newXPosition, newYPosition);

                startPoint = pPoint;
            }
            return returnImage;
        }

        public void ZoomAngleMoveEnd(Stack<ZoomAngle> zoomDS)
        {
            if (_view.isZoomMove)
            {
                zoomDS.Push(zoomMoveAngle);
                zoomMoveAngle = null;
                //_view.isZoomMove = false;
            }
        }
        private OpenCvSharp.Mat ZoomAngleMove(OpenCvSharp.Mat image, int newX, int newY)
        {
            // EnviHeaderStruct를 한 번만 로드
            EnviHeaderStruct structs = Helpers.DataFileManager.getEnviStruct(_view.fileSeq);

            // 공통 상수 캐싱
            float pixelXFactor = 25.0f / (float)(structs.pixel_x * 1000000); // pixel size에 따른 보정
            float pixelYFactor = 25.0f / (float)(structs.pixel_y * 1000000); // pixel size에 따른 보정
            float xScaleFactor = (float)structs.image_width / (float)structs.samples; // video image 관련 보정
            float yScaleFactor = (float)structs.image_height / (float)structs.lines; // video image 관련 보정

            // 마우스 이동 거리 조정
            float newXPoint = AdjustMoveDistance(newX * zoomMoveAngle.xRange * pixelXFactor * xScaleFactor);
            float newYPoint = AdjustMoveDistance(newY * zoomMoveAngle.yRange * pixelYFactor * yScaleFactor);
            Console.WriteLine($"zoomMoveAngle.xRange:{zoomMoveAngle.xRange} / zoomMoveAngle.yRange:{zoomMoveAngle.yRange}");

            // 클램핑 및 이동 거리 계산
            int imageWidth = (int)structs.image_width;// Math.Abs((int)(zoomMoveAngle.Width / zoomMoveAngle.xRange));
            int imageHeight = (int)structs.image_height;// Math.Abs((int)(zoomMoveAngle.Height / zoomMoveAngle.yRange));

            int moveXPoint = ClampXMovement(structs, zoomMoveAngle.xPoint + newXPoint, imageWidth, out double newTransStartX, out double newTransEndX);
            int moveYPoint = ClampYMovement(structs, zoomMoveAngle.yPoint + newYPoint, imageHeight, out double newTransStartY, out double newTransEndY);

            // ZoomAngle 업데이트
            UpdateZoomMoveAngle(moveXPoint, moveYPoint, newTransStartX, newTransEndX, newTransStartY, newTransEndY);

            // ZoomAngle 업데이트 후 축 눈금 이동
            //MoveAxisTicks(newX, newY);

            // 이동 및 스케일링 처리
            return CreateZoomedImageMat(image, imageWidth, imageHeight);
        }

        private OpenCvSharp.Mat CreateZoomedImageMat(OpenCvSharp.Mat image, int zoomedWidth, int zoomedHeight)
        {
            // 현재 줌 영역에서 ROI(Rect of Interest) 추출
            OpenCvSharp.Rect roi = new OpenCvSharp.Rect(
                (int)zoomMoveAngle.xPoint,  // ROI 시작 X 좌표
                (int)zoomMoveAngle.yPoint,  // ROI 시작 Y 좌표
                (int)zoomMoveAngle.Width,   // ROI 너비
                (int)zoomMoveAngle.Height   // ROI 높이
            );

            // ROI가 원본 이미지를 벗어나지 않도록 조정
            roi = OpenCvSharp.Rect.Intersect(roi, new OpenCvSharp.Rect(0, 0, image.Width, image.Height));

            // ROI가 유효하지 않을 경우 빈 이미지를 반환
            if (roi.Width <= 0 || roi.Height <= 0)
                return new OpenCvSharp.Mat(zoomedHeight, zoomedWidth, image.Type(), OpenCvSharp.Scalar.All(0));

            // 원본 이미지에서 ROI 영역 추출
            OpenCvSharp.Mat cropped = new OpenCvSharp.Mat(image, roi);

            // ROI를 줌 크기에 맞게 리스케일
            OpenCvSharp.Mat zoomedImage = new OpenCvSharp.Mat();
            OpenCvSharp.Cv2.Resize(cropped, zoomedImage, new OpenCvSharp.Size(zoomedWidth, zoomedHeight), 0, 0, OpenCvSharp.InterpolationFlags.Linear);

            return zoomedImage;
        }

        private float AdjustMoveDistance(float moveDistance)
        {
            const int minMoveDistance = 1;  // 최소 이동 거리 설정
            const float baseAmplificationFactor = 1.5f; // 기본 이동 거리 증폭 배율

            if (Math.Abs(moveDistance) < minMoveDistance && moveDistance != 0)
            {
                // 소수점 첫째 자리부터 시작하는 배율 계산
                int decimalPlaces = GetFirstDecimalPlace(moveDistance);
                float amplificationFactor = baseAmplificationFactor * (float)Math.Pow(10, decimalPlaces);
                moveDistance *= amplificationFactor;
            }

            return moveDistance;
        }

        private int GetFirstDecimalPlace(float number)
        {
            // 소수점 첫째 자리부터 시작하는 배율 계산
            float absNumber = Math.Abs(number);
            int decimalPlaces = -1;

            while (absNumber < 1)
            {
                absNumber *= 10;
                decimalPlaces++;
            }
            return decimalPlaces;
        }
        private int ClampXMovement(EnviHeaderStruct structs, float moveXPoint, int imageWidth, out double transStartX, out double transEndX)
        {
            if (moveXPoint < 0)
            {
                moveXPoint = 0;
                transStartX = _view.originStartX;
                transEndX = (_view.originStartX + (zoomMoveAngle.Width * ((_view.originEndX - _view.originStartX) / structs.image_width)));
            }
            else if (moveXPoint + zoomMoveAngle.Width > imageWidth)
            {
                moveXPoint = imageWidth - (int)zoomMoveAngle.Width;
                transStartX = (_view.originEndX - (zoomMoveAngle.Width * ((_view.originEndX - _view.originStartX) / structs.image_width)));
                transEndX = _view.originEndX;
            }
            else
            {
                //transStartX = zoomMoveAngle.TransStartX + ((moveXPoint - zoomMoveAngle.xPoint) * ((zoomMoveAngle.TransEndX - zoomMoveAngle.TransStartX) / structs.samples));
                //transEndX = zoomMoveAngle.TransEndX + ((moveXPoint - zoomMoveAngle.xPoint) * ((zoomMoveAngle.TransEndX - zoomMoveAngle.TransStartX) / structs.samples));
                transStartX = (zoomMoveAngle.TransStartX + ((moveXPoint - zoomMoveAngle.xPoint) * ((_view.originEndX - _view.originStartX) / structs.image_width)));
                transEndX = (zoomMoveAngle.TransEndX + ((moveXPoint - zoomMoveAngle.xPoint) * ((_view.originEndX - _view.originStartX) / structs.image_width)));
            }

            return (int)Math.Round(moveXPoint);
        }

        private int ClampYMovement(EnviHeaderStruct structs, float moveYPoint, int imageHeight, out double transStartY, out double transEndY)
        {
            if (moveYPoint < 0)
            {
                moveYPoint = 0;
                transStartY = (_view.originEndY - (zoomMoveAngle.Height * ((_view.originEndY - _view.originStartY) / structs.image_height))); // _view.originEndY + (zoomMoveAngle.Height * ((_view.originEndY - _view.originStartY) / structs.lines));
                transEndY = _view.originEndY;
            }
            else if (moveYPoint + zoomMoveAngle.Height > imageHeight)
            {
                moveYPoint = imageHeight - (int)zoomMoveAngle.Height;
                transStartY = _view.originStartY;
                transEndY = (_view.originStartY + (zoomMoveAngle.Height * ((_view.originEndY - _view.originStartY) / structs.image_height)));
            }
            else
            {
                //transStartY = zoomMoveAngle.TransStartY - ((moveYPoint - zoomMoveAngle.yPoint) * ((zoomMoveAngle.TransEndY - zoomMoveAngle.TransStartY) / structs.lines));//(_view.getParent.Height - _angleInterval * 2)));
                //transEndY = zoomMoveAngle.TransEndY - ((moveYPoint - zoomMoveAngle.yPoint) * ((zoomMoveAngle.TransEndY - zoomMoveAngle.TransStartY) / structs.lines)); //(_view.getParent.Height - _angleInterval * 2)));
                transStartY = (zoomMoveAngle.TransStartY - ((moveYPoint - zoomMoveAngle.yPoint) * ((_view.originEndY - _view.originStartY) / structs.image_height)));
                transEndY = (zoomMoveAngle.TransEndY - ((moveYPoint - zoomMoveAngle.yPoint) * ((_view.originEndY - _view.originStartY) / structs.image_height)));
            }

            return (int)Math.Round(moveYPoint);
        }

        private void UpdateZoomMoveAngle(int moveXPoint, int moveYPoint, double transStartX, double transEndX, double transStartY, double transEndY)
        {
            zoomMoveAngle.xPoint = moveXPoint;
            zoomMoveAngle.yPoint = moveYPoint;
            zoomMoveAngle.TransStartX = (float)transStartX;
            zoomMoveAngle.TransEndX = (float)transEndX;
            zoomMoveAngle.TransStartY = (float)transStartY;
            zoomMoveAngle.TransEndY = (float)transEndY;

            _view.zoomAngle = new Rect(moveXPoint, moveYPoint, (int)zoomMoveAngle.Width, (int)zoomMoveAngle.Height);
        }
        #endregion



        internal void ZoomAngleInit(Stack<ZoomAngle> zoomDS)
        {
            zoomDS.Push(new ZoomAngle
            {
                xRange = 1,
                yRange = 1,
                xPoint = 0,
                yPoint = 0,
                Width = _view.srcImage.Width,
                Height = _view.srcImage.Height,
                TransStartX = _view.originStartX,
                TransStartY = _view.originStartY,
                TransEndX = _view.originEndX,
                TransEndY = _view.originEndY
            });
        }
        //float originWidth = 0;
        //float originHeight = 0;
        //internal void OriginAngleInit(ZoomAngle angle)
        //{
        //    if (angle != null)
        //    {
        //        originWidth = angle.Width;
        //        originHeight = angle.Height;
        //    }
        //}



        public bool ZoomAngleSet(Rect selectionRect, Stack<ZoomAngle> zoomBackDS, Stack<ZoomAngle> zoomForwardDS)
        {
            if (zoomBackDS.Count == 0)
            {
                ZoomAngleInit(zoomBackDS);
            }

            var lastZoomAngle = zoomBackDS.Peek();

            // 기본 단위 계산
            var baseRange = CalAngleRange(_view.srcImage.Width, _view.getParent.Size.Width);
            var baseHeight = CalAngleRange(_view.srcImage.Height, _view.getParent.Size.Height);

            // 현재 Zoom 상태의 범위 계산
            float newXRange = CalculateNewRange(lastZoomAngle.xRange, selectionRect.Width, _view.getParent.Width);
            float newYRange = CalculateNewRange(lastZoomAngle.yRange, selectionRect.Height, _view.getParent.Height);

            float maxSize = 0.05f;
            if (IsZoomMaxReached(newXRange, newYRange, maxSize))
            {
                DevExpressHelper.AlertHelper.ShowAlert("Zoom limit reached", "The selected zoom level exceeds the allowed range. Please adjust the zoom level.", Properties.Resources.Security_Warning);
                return false;
            }

            // 새로운 좌표 계산
            float newXPoint = CalculateNewPoint(lastZoomAngle.xPoint, selectionRect.X, lastZoomAngle.xRange, baseRange);
            float newYPoint = CalculateNewPoint(lastZoomAngle.yPoint, selectionRect.Y, lastZoomAngle.yRange, baseHeight);

            // 새로운 크기 계산
            float newWidth = _view.srcImage.Width * newXRange;
            float newHeight = _view.srcImage.Height * newYRange;

            newXPoint = LimitAngleRange(newXPoint, newWidth, _view.srcImage.Width);
            newYPoint = LimitAngleRange(newYPoint, newHeight, _view.srcImage.Height);

            // 확대 영역의 변환 값 계산
            double zoomXUnit = CalculateZoomUnit(lastZoomAngle.TransEndX, lastZoomAngle.TransStartX, _view.srcImage.Width);
            double zoomYUnit = CalculateZoomUnit(lastZoomAngle.TransEndY, lastZoomAngle.TransStartY, _view.srcImage.Height);

            // 기본 축척 계산
            var initPlotSize = CalcInitPlotSize(_view.getParentPanel.Size, _view.srcImage.Size());
            var (defaultX, defaultY) = CalculateDefaultScaling(initPlotSize);

            // 새로운 변환 시작/끝 값 계산
            double newXStart = CalculateNewTransformStart(lastZoomAngle.TransStartX, zoomXUnit, selectionRect.X, defaultX);
            double newYStart = CalculateNewTransformStart(lastZoomAngle.TransStartY, zoomYUnit, selectionRect.Y, defaultY, selectionRect.Height);
            double newXEnd = newXStart + CalculateTransformEnd(zoomXUnit, selectionRect.Width, defaultX);
            double newYEnd = newYStart + CalculateTransformEnd(zoomYUnit, selectionRect.Height, defaultY);

            // 새 ZoomAngle 객체 추가
            PushNewZoomAngle(zoomBackDS, newXRange, newYRange, newXPoint, newYPoint, newWidth, newHeight, newXStart, newYStart, newXEnd, newYEnd);

            _view.zoomAngle = new Rect((int)Math.Round(newXPoint), (int)Math.Round(newYPoint), (int)Math.Round(newWidth), (int)Math.Round(newHeight));
            //if(newXRange <= maxSize || newYRange <= maxSize)
            //{
            //    zoomMoveAngle = zoomBackDS.Peek();
            //}

            zoomForwardDS?.Clear();

            return true;
        }

        internal float CalAngleRange(float defSize, float parentSize)
        {
            //return defSize / parentSize;
            return defSize / (parentSize - (_angleInterval * 2));
        }

        internal float LimitAngleRange(float point, float angleSize, float limitSize)
        {
            if (point < 0)
            {
                angleSize += Math.Abs(point);
                point = 0;
            }
            else if (point + angleSize > limitSize)
            {
                point = point - (point + angleSize - limitSize);
            }

            return point;
        }

        internal float CalculateNewRange(float lastRange, int selectionSize, int parentSize)
        {
            return lastRange * ((float)selectionSize / (parentSize - _angleInterval * 2));
        }

        internal System.Drawing.Size CalcInitPlotSize(System.Drawing.Size plotSize, OpenCvSharp.Size srcSize)
        {
            float plotRatio = (float)plotSize.Width / plotSize.Height;
            float srcRatio = (float)srcSize.Width / srcSize.Height;
            float resultWidth, resultHeight = 0;

            // plot의 너비가 더 길쭉할 때
            // 실제 높이는 plot에 맞추고 너비는 비율에 맞춰 줄인다
            if (plotRatio > srcRatio)
            {
                resultWidth = plotSize.Height * srcRatio;
                resultHeight = plotSize.Height;
            }
            // src의 너비가 더 길쭉할 때
            // 실제 너비는 plot에 맞추고 높이는 비율에 맞춰 줄인다
            else
            {
                resultWidth = plotSize.Width;
                resultHeight = plotSize.Width / srcRatio;
            }

            return new System.Drawing.Size((int)Math.Round(resultWidth), (int)Math.Round(resultHeight));
        }

        internal bool IsZoomMaxReached(float newXRange, float newYRange, float minSize)
        {
            return newXRange < minSize || newYRange < minSize;
        }

        internal float CalculateNewPoint(float lastPoint, int selectionCoord, float lastRange, float baseRange)
        {
            return lastPoint + ((selectionCoord - _angleInterval) * lastRange) * baseRange;
        }

        internal double CalculateZoomUnit(double transEnd, double transStart, int imageSize)
        {
            return (transEnd - transStart) / imageSize;
        }

        internal (float defaultX, float defaultY) CalculateDefaultScaling(System.Drawing.Size initPlotSize)
        {
            return (
                _view.srcImage.Width / (float)(initPlotSize.Width - _angleInterval * 2),
                _view.srcImage.Height / (float)(initPlotSize.Height - _angleInterval * 2)
            );
        }

        internal double CalculateNewTransformStart(double transStart, double zoomUnit, int selectionCoord, float defaultScale, int selectionSize = 0)
        {
            if (selectionSize > 0)
            {
                return transStart + zoomUnit * (_view.srcImage.Height - (((selectionCoord - _angleInterval) * defaultScale) + selectionSize * defaultScale));
            }
            return transStart + zoomUnit * (selectionCoord - _angleInterval) * defaultScale;
        }

        internal double CalculateTransformEnd(double zoomUnit, int selectionSize, float defaultScale)
        {
            return zoomUnit * selectionSize * defaultScale;
        }

        internal void PushNewZoomAngle(Stack<ZoomAngle> zoomBackDS, float newXRange, float newYRange, float newXPoint, float newYPoint, float newWidth, float newHeight, double newXStart, double newYStart, double newXEnd, double newYEnd)
        {
            zoomBackDS.Push(new ZoomAngle
            {
                xRange = newXRange,
                yRange = newYRange,
                xPoint = (int)Math.Round(newXPoint),
                yPoint = (int)Math.Round(newYPoint),
                Width = (int)Math.Round(newWidth),
                Height = (int)Math.Round(newHeight),
                TransStartX = (float)newXStart,
                TransStartY = (float)newYStart,
                TransEndX = (float)newXEnd,
                TransEndY = (float)newYEnd
            });
        }

        internal void ZoomAngleUpdate(out Mat updateImage, Stack<ZoomAngle> zoomDS)
        {
            if (zoomDS.Count == 0)
                ZoomAngleInit(zoomDS);

            var lastZoomAngle = zoomDS.Peek();

            // 확대된 이미지의 크기 계산
            int zoomedWidth = Math.Abs((int)Math.Round((lastZoomAngle.Width / lastZoomAngle.xRange)));
            int zoomedHeight = Math.Abs((int)Math.Round((lastZoomAngle.Height / lastZoomAngle.yRange)));

            // 확대된 이미지 생성
            Mat srcImage = _view.srcImage; // Mat 타입으로 이미지를 가져옴

            // 예외처리1
            // 소스 이미지가 비어 있습니다
            if (srcImage == null || srcImage.Empty())
                throw new Exception("The source image is empty.");

            Rect zoomRect = new Rect(lastZoomAngle.xPoint, lastZoomAngle.yPoint, lastZoomAngle.Width, lastZoomAngle.Height);

            // 예외처리2: zoomRect 값이 유효한지 확인
            // ROI의 x, y 좌표 또는 width, height가 올바르지 않습니다
            if (zoomRect.X < 0 || zoomRect.Y < 0 || zoomRect.Width <= 0 || zoomRect.Height <= 0)
                throw new ArgumentException("The ROI's x, y coordinates or width and height are invalid.");
            // ROI가 이미지 크기를 초과합니다
            if (zoomRect.X + zoomRect.Width > srcImage.Cols || zoomRect.Y + zoomRect.Height > srcImage.Rows)
                throw new ArgumentException("The ROI exceeds the image size.");

            // 확대 영역 추출
            Mat croppedImage = new Mat(srcImage, zoomRect);

            // 확대된 이미지 크기로 리사이즈
            Mat zoomedImage = new Mat();
            Cv2.Resize(croppedImage, zoomedImage, new OpenCvSharp.Size(zoomedWidth, zoomedHeight), interpolation: InterpolationFlags.Lanczos4);

            // 결과 이미지 할당
            updateImage = zoomedImage;

            // _view.zoomAngle 갱신
            _view.zoomAngle = zoomRect;

            _view.refreshImage(); // 화면 갱신
        }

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

        internal void ZoomHome(Stack<ZoomAngle> zoomBackDS, Stack<ZoomAngle> zoomForwardDS)
        {
            zoomBackDS.Clear();
            zoomForwardDS.Clear();

            ZoomAngleInit(zoomBackDS);
        }
    }
}
