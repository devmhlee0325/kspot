using DevExpress.XtraCharts;
using DevExpress.XtraCharts.Heatmap;
using KSPOT.Helpers;
using Python.Runtime;
using System;
using System.Drawing;
using System.Windows.Forms;

using System.IO;
using System.Linq;
using KSPOT.Views.Concrete;
using System.Xml;
using System.Drawing.Imaging;
using DevExpress.XtraEditors;

namespace KSPOT.Test
{
    public partial class EnviHeatmap : DevExpress.XtraEditors.XtraUserControl
    {
        private string hdrFilePath = "";
        private string datFilePath = "";
        private string imgFilePath = "";

        private static readonly Lazy<PythonExecute> lazyInstance = new Lazy<PythonExecute>(() => new PythonExecute());
        Python.Runtime.PyList pyEnviList = null;
        Python.Runtime.PyList pySpectrumList = null;

        private int band_index = 1;
        int xPoint = 34;
        int yPoint = 47;
        public EnviHeatmap()
        {
            InitializeComponent();

            pictureBox1.MouseClick += heatmap_MouseClick;
        }

        private void EnviPrintTest_Load(object sender, EventArgs e)
        {
            if (this.ParentForm != null)
            {
                this.ParentForm.Width = this.Width + 6;
                this.ParentForm.Height = this.Height + 36;
                this.Dock = DockStyle.Fill;
            }

            heatmap.DrawToBitmap(Properties.Resources.bg_kspot01, System.Drawing.Rectangle.FromLTRB(
                    heatmap.Location.X,
                    heatmap.Location.Y,
                    heatmap.Width,
                    heatmap.Height
                ));

            heatmap.BackgroundImage = Properties.Resources.bg_kspot01;
            heatmap.BackgroundImageLayout = ImageLayout.Stretch;

            //heatmap.Diagram.BackColor = Color.Blue;

            
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            // load file path
            if (openDialog() == true)
            {
                // load data(python)
                runEnviPlot();

                //DataTable dt = new DataTable();
                //for (int col = 0; col < pyEnviList[0].Length(); col++)
                //{
                //    dt.Columns.Add();
                //}
                //for (int row = 0; row < pyEnviList.Length(); row++)
                //{
                //    DataRow dr = dt.NewRow();
                //    for (int col = 0; col < pyEnviList[row].Length(); col++)
                //    {
                //        dr[col] = pyEnviList[row][col];
                //    }
                //    dt.Rows.Add(dr);
                //}

                double[,] pyValues = new double[pyEnviList.Length(), pyEnviList[0].Length()];
                string[] xArg = new string[] { };
                string[] yArg = new string[] { };


                for (int row = 0; row < pyEnviList.Length(); row++)
                {

                    for (int col = 0; col < pyEnviList[0].Length(); col++)
                    {
                        pyValues[row, col] = Convert.ToDouble(pyEnviList[row][col]);
                        //if (row > 100 && row < 400 && col > 100 && col < 400) { }
                        //else
                        //    pyValues[row, col] = Convert.ToDouble(pyEnviList[row][col]);

                        if (row == 0)
                        {
                            Array.Resize(ref xArg, xArg.Length + 1);
                            xArg[xArg.Length - 1] = col.ToString();
                        }
                        if (col == 0)
                        {
                            Array.Resize(ref yArg, yArg.Length + 1);
                            yArg[yArg.Length - 1] = row.ToString();
                        }
                    }
                }

                HeatmapMatrixAdapter dataAdapter = new HeatmapMatrixAdapter();
                dataAdapter.XArguments = xArg;
                dataAdapter.YArguments = yArg;
                dataAdapter.Values = pyValues;

                heatmap.DataAdapter = dataAdapter;

                Palette palette = new Palette("Custom") {
                    //Color.Transparent,
                    Color.LightSkyBlue,
                    Color.Green,
                    Color.Yellow,
                    Color.Orange,
                    Color.Brown
                };

                HeatmapRangeColorProvider colorProvider = new HeatmapRangeColorProvider()
                {
                    Palette = palette,
                    ApproximateColors = true
                };
                
                heatmap.PaletteRepository.Add("HeatmapPalette", palette);
                colorProvider.PaletteName = "HeatmapPalette";

                colorProvider.RangeStops.Add(new HeatmapRangeStop(0, HeatmapRangeStopType.Percentage));
                colorProvider.RangeStops.Add(new HeatmapRangeStop(2, HeatmapRangeStopType.Absolute));
                colorProvider.RangeStops.Add(new HeatmapRangeStop(4, HeatmapRangeStopType.Absolute));
                colorProvider.RangeStops.Add(new HeatmapRangeStop(6, HeatmapRangeStopType.Absolute));
                colorProvider.RangeStops.Add(new HeatmapRangeStop(8, HeatmapRangeStopType.Absolute));
                colorProvider.RangeStops.Add(new HeatmapRangeStop(10, HeatmapRangeStopType.Absolute));
                colorProvider.RangeStops.Add(new HeatmapRangeStop(1, HeatmapRangeStopType.Percentage));

                heatmap.ColorProvider = colorProvider;
                

                heatmap.Titles.Add(new HeatmapTitle { Text = "filename - band " + band_index.ToString() });

                heatmap.Label.Visible = false; // 내부 수치
                heatmap.Label.Pattern = "{V}";

                heatmap.AxisX.Label.Visible = true; // x축 설명
                heatmap.AxisY.Label.Visible = true; // y축 설명

                heatmap.EnableAxisXZooming = true; // x축 zoom
                heatmap.EnableAxisYZooming = true; // y축 zoom

                // 
                heatmap.HighlightMode = HeatmapHighlightMode.Cell;
                
                // y 좌표 reverse
                //heatmap.AxisY.Reverse = true;

                //heatmap.Diagram.
                //((XYDiagram)chartControl2.Diagram).AxisX.Reverse = true;
                //((XYDiagram)heatmap.Diagram).DefaultPane.BackImage = Image.FromFile("");

                labelControl1.Text = "Complete";
                
            }
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.OpenFileDialog _openDlg = new System.Windows.Forms.OpenFileDialog();
            _openDlg.Multiselect = false;

            // 필터링할 파일 형식 지정 (예: 이미지 파일)
            //_openDlg.Filter = "모든 파일(*.*)|*.*";
            _openDlg.Filter = "Photographic Experts Group(*.jpg)|*.jpg|Portable Network Graphic(*.png)|*.png";

            if (_openDlg.ShowDialog() == DialogResult.OK)
            {
                imgFilePath = _openDlg.FileName;
                Bitmap bgImage = new Bitmap(Bitmap.FromFile(imgFilePath));

                //heatmap.BackgroundImage = bgImage;
                //heatmap.BackgroundImageLayout = ImageLayout.Stretch;
                //heatmap.DrawToBitmap(bgImage, heatmap.DisplayRectangle);

                Opacity(ref bgImage, 80);
                //this.Controls.Add(bgImage);

                //originalImage = bgImage;
                //pictureBox1.Image = originalImage;
                //heatmap.Controls.Add(pictureBox1);
                ////pi.Dock = DockStyle.Fill;
                //pictureBox1.BackColor = Color.Transparent;
                //pictureBox1.Parent = heatmap;
                //pictureBox1.Location = new Point(36, 48);
                //pictureBox1.Size = new Size(411, 374);
                //pictureBox1.MouseClick += heatmap_MouseClick;
                //pictureBox1.MouseWheel += pictureBox_MouseWheel;
                heatmap.ResetZoom();
                pictureEdit1.Properties.ZoomPercent = 100;

                pictureEdit1.Image = bgImage;
                heatmap.Controls.Add(pictureEdit1);
                
                pictureEdit1.BackColor = Color.Transparent;
                pictureEdit1.Parent = heatmap;

                var totalSize = heatmap.Size;
                var legendSize = heatmap.Legend.MarkerSize;

                int width = totalSize.Width - xPoint - legendSize.Width - 62 - 62;
                int heigh = totalSize.Height - yPoint - 24;

                pictureEdit1.Location = new Point(xPoint, yPoint);
                //pictureEdit1.Size = new Size(411, 374);
                pictureEdit1.Size = new Size(width, heigh);
                pictureEdit1.MouseClick += heatmap_MouseClick;
                //pictureEdit1.MouseWheel += pictureEdit_MouseWheel;
                //heatmap.MouseWheel += heatMap_MouseWheel;
                
                //pictureBox1.Image = bgImage;
                //pictureBox1.BackColor = Color.Transparent;
                //pictureBox1.BringToFront();
                //pictureBox1.Parent = heatmap;

                //((XYDiagram)heatmap.Diagram).DefaultPane.
                //heatmap.ClientSize
                //pictureBox1.Size = heatmap.ClientSize;

                //pictureBox1.Dock = DockStyle.Fill;
                //pictureBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            }
        }

        private void pictureEdit_MouseWheel(object sender, MouseEventArgs e)
        {
            const int zoompercent = 20;
            // 마우스 휠의 방향에 따라 이미지를 확대 또는 축소
            if (e.Delta > 0)
            {
                if (pictureEdit1.Properties.ZoomPercent + zoompercent < 200)
                {
                    // 이미지 확대
                    pictureEdit1.Properties.ZoomPercent += zoompercent;
                    heatmap.ZoomIn();
                }
            }
            else
            {
                if(pictureEdit1.Properties.ZoomPercent - zoompercent >= 100)
                {
                    // 이미지 축소
                    pictureEdit1.Properties.ZoomPercent -= zoompercent;
                    heatmap.ZoomOut();
                }
                else
                {
                    pictureEdit1.Properties.ZoomPercent = 100;
                    heatmap.ResetZoom();
                }
            }
        }

        private void Opacity(ref Bitmap image, int opacity)
        {
            for (int w = 0; w < image.Width; w++)
            {
                for (int h = 0; h < image.Height; h++)
                {
                    Color c = image.GetPixel(w, h);
                    if (c != Color.Transparent) /*<- it only change colours different than transparency color.*/
                    {
                        //Color newC = Color.FromArgb(c.A * (opacity / 100), c.R * (opacity / 100), c.G * (opacity / 100), c.B * (opacity / 100)); /*<- this gives real opacity.*/

                        int alpha = Convert.ToInt32(c.A * (opacity / 100.0));
                        int red = Convert.ToInt32(c.R * (opacity / 100.0));
                        int green = Convert.ToInt32(c.G * (opacity / 100.0));
                        int blue = Convert.ToInt32(c.B * (opacity / 100.0));
                        Color newC = Color.FromArgb(alpha, red, green, blue);

                        image.SetPixel(w, h, newC);
                    }
                }
            }
        }

        private bool openDialog()
        {
            System.Windows.Forms.OpenFileDialog _openDlg = new System.Windows.Forms.OpenFileDialog();
            _openDlg.Multiselect = false;

            // 필터링할 파일 형식 지정 (예: 이미지 파일)
            //_openDlg.Filter = "모든 파일(*.*)|*.*";
            _openDlg.Filter = "ENVI Header File(*.hdr)|*.hdr|ENVI Data File(*.dat)|*.dat";

            if (_openDlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                // hdr 파일 선택하여 dat 파일경로 가져옴
                string[] filePaths = _openDlg.FileNames;
                hdrFilePath = filePaths[0].Replace(".dat", ".hdr");
                datFilePath = filePaths[0].Replace(".hdr", ".dat");

                return true;
            }
            return false;
        }

        private dynamic runPython(string pythonFilePath)
        {
            // python code 설정
            dynamic os = Python.Runtime.Py.Import("os");
            dynamic sys = Python.Runtime.Py.Import("sys");
            sys.path.append(os.path.dirname(os.path.expanduser(pythonFilePath)));

            // python code 실행
            return Python.Runtime.Py.Import(System.IO.Path.GetFileNameWithoutExtension(pythonFilePath));
        }

        private void runEnviPlot()
        {
            // python 실행
            dynamic dynamicInstance = null;
            using (Py.GIL())
            {
                // python code 실행
                string pythonFilePath = System.IO.Path.Combine(GlobalVariable.PYCODE_DIR, "csharpWrapper", "enviImageCSharp.py");
                dynamicInstance = runPython(pythonFilePath);

                // def processPlotImage(self, hdr_file_path, dat_file_path, mosaic_file_path, band_index=1):
                var runClass = dynamicInstance.EnviImageCSharp();
                //var resultValue = runClass.processPlotImage(hdrFilePath, datFilePath, null, 1);

                // blackboard pyobject
                runClass.loadEnviData(hdrFilePath, datFilePath, null);
                pyEnviList = runClass.getEnviPrintList(band_index);
            }
        }

        private void runSpectrum(int pointX, int pointY)
        {
            // python 실행
            dynamic dynamicInstance = null;
            using (Py.GIL())
            {
                // python code 실행
                string pythonFilePath = System.IO.Path.Combine(GlobalVariable.PYCODE_DIR, "csharpWrapper", "enviImageCSharp.py");
                dynamicInstance = runPython(pythonFilePath);

                // def processPlotImage(self, hdr_file_path, dat_file_path, mosaic_file_path, band_index=1):
                var runClass = dynamicInstance.EnviImageCSharp();
                //var resultValue = runClass.processPlotImage(hdrFilePath, datFilePath, null, 1);

                // blackboard pyobject
                runClass.loadEnviData(hdrFilePath, datFilePath, null);
                pySpectrumList = runClass.getEnviSpectrumList(pointX, pointY);
            }
        }

        private void heatmap_MouseClick(object sender, MouseEventArgs e)
        {
            Point mousePoint = e.Location;
            if (sender.GetType() == typeof(PictureEdit))
                mousePoint = new Point(e.Location.X + xPoint, e.Location.Y + yPoint);

            HeatmapHitInfo hi = heatmap.CalcHitInfo(mousePoint);

            if (hi.InCell)
            {
                int posX = Convert.ToInt32(hi.Cell.XArgument);
                int posY = Convert.ToInt32(hi.Cell.YArgument);
                runSpectrum(posX, posY);

                // line chart
                DevExpress.XtraCharts.Series series1 = new DevExpress.XtraCharts.Series("(" + posX + "," + posY + ")", DevExpress.XtraCharts.ViewType.Line);
                for (int row = 0; row < pySpectrumList[0].Length(); row++)
                {
                    string pos_x = pySpectrumList[0][row].ToString();
                    double pos_y = Convert.ToDouble(pySpectrumList[1][row]);
                    series1.Points.Add(new DevExpress.XtraCharts.SeriesPoint(pos_x, pos_y));
                }
                chartControl2.Series.Clear();
                chartControl2.Series.Add(series1);

                // 좌우 반전
                ((XYDiagram)chartControl2.Diagram).AxisX.Reverse = true;
            }
        }

        private void heatmap_MouseMove(object sender, MouseEventArgs e)
        {
            HeatmapHitInfo hi = heatmap.CalcHitInfo(e.Location);
            if (hi.InCell)
                labelControl2.Text = "(" + hi.Cell.XArgument + ", " + hi.Cell.YArgument + ")";
        }

        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            heatmap.ResetZoom();
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            heatmap.ZoomIn();
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            heatmap.ZoomOut();
        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SaveFileDialog _saveDlg = new SaveFileDialog();
            _saveDlg.Filter = "Portable Network Graphic(*.png)|*.png";

            if (_saveDlg.ShowDialog() == DialogResult.OK)
            {
                heatmap.ExportToImage(_saveDlg.FileName, System.Drawing.Imaging.ImageFormat.Png);
            }
        }

        private void heatmap_Resize(object sender, EventArgs e)
        { 
            var totalSize = heatmap.Size;
            var legendSize = heatmap.Legend.MarkerSize;

            int width = totalSize.Width - xPoint - legendSize.Width - 62 - 62;
            int heigh = totalSize.Height - yPoint - 24;

            pictureEdit1.Location = new Point(xPoint, yPoint);
            pictureEdit1.Size = new Size(width, heigh);
        }

        //void SetDataAdapter(string imgFileName)
        //{
        //    Bitmap image = new Bitmap(GetRelativePath(imgFileName));
        //    double[,] matrix = new double[image.Height, image.Width];
        //    for (int i = 0; i < image.Height; i++)
        //        for (int j = 0; j < image.Width; j++)
        //            matrix[i, j] = image.GetPixel(j, i).ToArgb();
        //    heatmap.DataAdapter = new HeatmapMatrixAdapter()
        //    {
        //        XArguments = HeatmapDataSourceGenerator.GetArray(image.Width),
        //        YArguments = HeatmapDataSourceGenerator.GetArray(image.Height),
        //        Values = matrix
        //    };
        //}

        //public static string GetRelativePath(string name)
        //{
        //    //name = "Data\\" + name;
        //    DirectoryInfo dir = new DirectoryInfo(Application.StartupPath);
        //    for (int i = 0; i <= 10; i++)
        //    {
        //        string filePath = Path.Combine(dir.FullName, name);
        //        if (File.Exists(filePath))
        //            return filePath;
        //        dir = Directory.GetParent(dir.FullName);
        //    }
        //    return string.Empty;
        //}
    }

    public class HeatmapDataSourceGenerator
    {
        const int offset = 15;
        const int speedRange = 7;
        const int velocity = 10;
        public const int SizeX = 1000, SizeY = 1000;

        Random random = new Random(100);

        int[,] speed;
        int[,] values;

        int min = 0;
        int delta = 0;

        int LengthX { get { return SizeX + offset; } }
        int LengthY { get { return SizeY + offset; } }

        public HeatmapDataSourceGenerator()
        {
            InitializeMatrix();
        }

        void InitializeMatrix()
        {
            speed = new int[SizeX + offset, SizeY + offset];
            values = new int[SizeX + offset, SizeY + offset];
            values[0, 0] = 0;
            speed[0, 0] = 0;
            int minLength = Math.Min(LengthX, LengthY);
            for (int i = 1; i < minLength; i++)
            {
                values[i, 0] = values[i - 1, 0] + speed[i - 1, 0];
                values[0, i] = values[0, i - 1] + speed[0, i - 1];
                speed[i, 0] = speed[i - 1, 0] + random.Next(0 - speedRange, 1 + speedRange);
                speed[0, i] = speed[0, i - 1] + random.Next(0 - speedRange, 1 + speedRange);
            }
            for (int i = minLength; i < LengthX; i++)
            {
                values[i, 0] = values[i - 1, 0] + speed[i - 1, 0];
                speed[i, 0] = speed[i - 1, 0] + random.Next(0 - speedRange, 1 + speedRange);
            }
            for (int i = minLength; i < LengthY; i++)
            {
                values[0, i] = values[0, i - 1] + speed[0, i - 1];
                speed[0, i] = speed[0, i - 1] + random.Next(0 - speedRange, 1 + speedRange);
            }
            for (int i = 1; i < LengthX; i++)
            {
                for (int j = 1; j < LengthY; j++)
                {
                    values[i, j] = (values[i - 1, j - 1] + speed[i - 1, j - 1] + speed[i - 1, j] + speed[i, j - 1]) / 2;
                    speed[i, j] = (speed[i - 1, j] + speed[i, j - 1]) / 2 + random.Next(0 - speedRange, 1 + speedRange);
                }
            }
            for (int i = 0; i < LengthX; i++)
            {
                for (int j = 0; j < LengthY; j++)
                {
                    if (values[i, j] > delta)
                        delta = values[i, j];
                    if (values[i, j] < min)
                        min = values[i, j];
                }
            }
            delta -= min;
        }

        void UpdateMatrix()
        {
            for (int i = 0; i < LengthX; i++)
            {
                for (int j = 0; j < LengthY - velocity; j++)
                {
                    values[i, j] = values[i, j + velocity];
                    speed[i, j] = speed[i, j + velocity];
                }
            }
            for (int i = LengthY - velocity; i < LengthY; i++)
            {
                values[0, i] = values[0, i - 1] + speed[0, i - 1];
                speed[0, i] = speed[0, i - 1] + random.Next(0 - speedRange, 1 + speedRange);
                for (int j = 1; j < LengthX; j++)
                {
                    values[j, i] = (values[j - 1, i - 1] + speed[j - 1, i - 1] + speed[j, i - 1] + speed[j - 1, i]) / 2;
                    speed[j, i] = (speed[j, i - 1] + speed[j - 1, i]) / 2 + random.Next(0 - speedRange, 1 + speedRange);
                }
            }
        }

        public static int[] GetArray(int size)
        {
            return new int[size].Select((v, i) => i).ToArray();
        }

        public double[,] GetMatrix()
        {
            UpdateMatrix();
            double[,] matrix = new double[SizeX, SizeY];
            for (int i = 0; i < SizeX; i++)
                for (int j = 0; j < SizeY; j++)
                    matrix[i, j] = (values[i + offset, j + offset] - min) * 16777216.0 / delta - 8388608;
            return matrix;
        }
    }
}
