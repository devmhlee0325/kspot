using KSPOT.Views.Concrete;
using OpenCvSharp;
using System;
using System.Windows.Forms;

namespace KSPOT.Test
{
    public partial class OpenCvForm : DevExpress.XtraEditors.XtraForm
    {
        OpenCvPanel _subPanel = null;
        //Helpers.OpenCvManager _manager;

        internal int _enviWidth = 0, _enviHeight = 0;

        public OpenCvForm()
        {
            InitializeComponent();

            this.DoubleBuffered = true;
        }

        private void XtraForm_OpenCv_Load(object sender, EventArgs e)
        {
            // envi 관련
            Helpers.EnviHeaderStruct structs = new Helpers.DataFileManager().loadEnviInfo("1", "1");
            _enviWidth = Convert.ToInt32(structs.lines);
            _enviHeight = Convert.ToInt32(structs.samples);

            // mat 초기화
            OpenCvSharp.Mat srcImage;

            string imagePath = System.IO.Path.Combine(GlobalVariable.SYSTEM_DIR, "Test", "test1.png");
            if (System.IO.File.Exists(imagePath))
            {
                srcImage = OpenCvSharp.Cv2.ImRead(imagePath, OpenCvSharp.ImreadModes.Color);
            }
            else
            {
                srcImage = new Mat(new OpenCvSharp.Size(_enviWidth, _enviHeight), MatType.CV_8UC3, new Scalar(0, 0, 0));
            }
            
            Mat resizedImage = new Mat();
            Cv2.Resize(srcImage, resizedImage, new OpenCvSharp.Size(_enviWidth, _enviHeight));

            // 
            GlobalVariable.dataSeq = "1";
            //string p_seq = GlobalVariable.dataSeq;
            //string f_seq = "1";
            //AnalyzeType type = AnalyzeType.AI;

            // mat 설정
            //_subPanel = new OpenCvPanel(_view, resizedImage, p_seq, f_seq, type, "");
            //panel1.Controls.Clear();
            //panel1.Controls.Add(_subPanel);
            //_subPanel.Dock = DockStyle.Fill;
            //_subPanel.Padding = new Padding(0);
            //_subPanel.Margin = new Padding(0);

            //Panel panel = new Panel();
            //_subPanel = new Helpers.OpenCvManager(panel, resizedImage);
            //panel1.Controls.Clear();
            //panel1.Controls.Add(_subPanel);
            //_subPanel.Dock = DockStyle.Fill;
            //_subPanel.Padding = new Padding(0);
            //_subPanel.Margin = new Padding(0);

            // 이벤트
            //panel.MouseClick += panel_MouseClick;
            //_subPanel.MouseMove += panel_MouseMove;
            //_subPanel.MouseLeave += panel_MouseLeave;

            // 초기화
            radioGroup1_SelectedIndexChanged(radioGroup1, null);

            //_digPanel = new DiagramPanel(this, resizedImage);
            //_digPanel.Dock = DockStyle.Fill;
            //panel1.Controls.Clear();
            //panel1.Controls.Add(_digPanel);
        }

        private void radioGroup1_SelectedIndexChanged(object sender, EventArgs e)
        {
            DevExpress.XtraEditors.RadioGroup group = sender as DevExpress.XtraEditors.RadioGroup;

            if (group.SelectedIndex == 0)
            {
                _subPanel.isPoint = true;
                _subPanel.isSelect = false;
                _subPanel.isMeasure = false;
            }

            if (group.SelectedIndex == 1)
            {
                _subPanel.isPoint = false;
                _subPanel.isSelect = true;
                _subPanel.isMeasure = false;
            }
            if (group.SelectedIndex == 2)
            {
                _subPanel.isPoint = false;
                _subPanel.isSelect = false;
                _subPanel.isMeasure = true;
            }
        }


        private void panel_MouseClick(object sender, MouseEventArgs e)
        {
            
        }

        private void panel_MouseMove(object sender, MouseEventArgs e)
        {
            // 마우스 클릭 좌표를 이미지의 픽셀 단위로 변환
            //int pixelX = (int)((e.Location.X / (float)_subPanel.Width) * _enviWidth);
            //int pixelY = (int)((e.Location.Y / (float)_subPanel.Height) * _enviHeight);

            // 좌표
            labelControl2.Text = $"({e.X}, {e.Y})";

            // 환산: OpenCvPanel 에서 적용
            //labelControl4.Text = $"{ pixelX }, { pixelY }";
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            // 강조 버튼
            int.TryParse(textEdit1.Text, out int x);
            int.TryParse(textEdit2.Text, out int y);
            //_subPanel.drawPoint(x, y);
        }

        private void panel_MouseLeave(object sender, EventArgs e)
        {
            // 좌표
            labelControl2.Text = $"point out";
            labelControl4.Text = $"point out";
        }


        //private void DrawSelectionBox()
        //{
        //    bufferGraphics.Clear(panel1.BackColor);

        //    if (isDragging)
        //    {
        //        using (Pen pen = new Pen(Color.Black))
        //        {
        //            bufferGraphics.DrawRectangle(pen, GetNormalizedRectangle(selectionRect));
        //        }
        //    }

        //    panel1.Invalidate();
        //}

        /*
        private void showWindow()
        {
            // 이미지 읽기
            Mat image = Cv2.ImRead(System.IO.Path.Combine(GlobalVariable.SYSTEM_DIR, "Test", "test.jpg"), ImreadModes.Color);

            // 이미지가 성공적으로 읽혔는지 확인
            if (image != null)
            {
                // 이미지 창 열기
                Cv2.NamedWindow("Image");

                // 마우스 이벤트 처리
                Cv2.SetMouseCallback("Image", OnMouse, image.CvPtr);

                // 입자 감지 및 좌표 설정
                OpenCvSharp.Point[] particlePositions = DetectParticles(image);

                // 이미지에 감지된 입자 좌표 표시
                foreach (OpenCvSharp.Point position in particlePositions)
                {
                    Cv2.Circle(image, position, 5, Scalar.Red, -1);
                    Cv2.PutText(image, $"({position.X}, {position.Y})", new OpenCvSharp.Point(position.X + 10, position.Y + 10), HersheyFonts.HersheySimplex, 0.5, Scalar.Blue, 1);
                }

                // 이미지 표시
                Cv2.ImShow("Image", image);
                Cv2.WaitKey(0);
                Cv2.DestroyAllWindows();
            }
            else
            {
                Console.WriteLine("이미지를 읽을 수 없습니다.");
            }
        }

        //static void OnMouse(MouseEventTypes eventType, int x, int y, MouseEventFlags flags, IntPtr userdata)
        //{
        //    if (eventType == MouseEventTypes.LButtonDown)
        //    {
        //        Mat image = new Mat(userdata);
        //        Console.WriteLine($"마우스 클릭 좌표: ({x}, {y})");
        //        Cv2.Circle(image, new OpenCvSharp.Point(x, y), 5, Scalar.Red, -1);
        //    }
        //}

        private static Rect selection;

        static void OnMouse(MouseEventTypes eventType, int x, int y, MouseEventFlags flags, IntPtr userdata)
        {
            Mat image = new Mat(userdata);

            if (eventType == MouseEventTypes.LButtonDown)
            {
                Console.WriteLine($"마우스 클릭 좌표: ({x}, {y})");
                Cv2.Circle(image, new OpenCvSharp.Point(x, y), 5, Scalar.Red, -1);
            }

            switch (eventType)
            {
                case MouseEventTypes.LButtonDown:
                    selection = new Rect(x, y, 0, 0);
                    break;
                case MouseEventTypes.LButtonUp:
                    selection.Width = x - selection.X;
                    selection.Height = y - selection.Y;
                    if (selection.Width > 0 && selection.Height > 0)
                    {
                        // 선택 영역을 확대
                        Mat zoomedImage = ZoomImage(image.SubMat(selection), 2);
                        Cv2.ImShow("Zoomed Region", zoomedImage);
                        Cv2.WaitKey(0);
                    }
                    break;
                case MouseEventTypes.MouseMove:
                    if (flags.HasFlag(MouseEventFlags.LButton))
                    {
                        selection.Width = x - selection.X;
                        selection.Height = y - selection.Y;
                    }
                    break;
                default:
                    break;
            }
        }

        // 이미지를 주어진 배율로 확대하는 함수
        static Mat ZoomImage(Mat image, double scale)
        {
            OpenCvSharp.Size newSize = new OpenCvSharp.Size((int)(image.Width * scale), (int)(image.Height * scale));
            Mat zoomedImage = new Mat();
            Cv2.Resize(image, zoomedImage, newSize);
            return zoomedImage;
        }

        // 현미경 이미지에서 입자를 감지하고 감지된 입자의 좌표를 반환하는 함수
        static OpenCvSharp.Point[] DetectParticles(Mat image)
        {
            // 여기에서 입자를 감지하고 해당 위치를 추출하는 알고리즘을 사용하여 구현합니다.
            // 예를 들어, Hough 변환, 컨투어 검출 등을 사용할 수 있습니다.
            // 여기에서는 랜덤하게 입자 위치를 생성하는 가짜 함수를 사용합니다.
            Random random = new Random();
            int numParticles = 10;
            OpenCvSharp.Point[] positions = new OpenCvSharp.Point[numParticles];
            for (int i = 0; i < numParticles; i++)
            {
                int x = random.Next(image.Width);
                int y = random.Next(image.Height);
                positions[i] = new OpenCvSharp.Point(x, y);
            }
            return positions;
        }
        */

        //protected override CreateParams CreateParams { get { CreateParams cp = base.CreateParams; cp.ExStyle |= 0x02000000; return cp; } }  // 탭 부분 깜빡임 제거
    }
}