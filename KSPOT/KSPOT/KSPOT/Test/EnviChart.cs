using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.IO;
using Python.Runtime;
using DevExpress.XtraCharts;
using KSPOT.Helpers;
using KSPOT.Helpers.Database;

namespace KSPOT.Test
{
    public partial class EnviChart : DevExpress.XtraEditors.XtraUserControl
    {
        private string hdrFilePath = "";
        private string datFilePath = "";
        private string imgFilePath = "";

        private static readonly Lazy<PythonExecute> lazyInstance = new Lazy<PythonExecute>(() => new PythonExecute());
        private SQLiteSingleton instance;
        Python.Runtime.PyList pyEnviList = null;
        //Python.Runtime.PyList pySpectrumList = null;

        private int band_index = 1;

        public EnviChart()
        {
            InitializeComponent();

            instance = SQLiteSingleton.Instance;
        }

        private void EnviChart_Load(object sender, EventArgs e)
        {
            if (this.ParentForm != null)
            {
                this.ParentForm.Width = this.Width + 6;
                this.ParentForm.Height = this.Height + 36;
                this.Dock = DockStyle.Fill;
            }
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            // load file path
            //if (openDialog() == true)
            //{
            //    double[,] pyValues = pyEnviListToArray();
            //}

            //Models.AnalysisDataModel _model = new Models.AnalysisDataModel();
            GlobalVariable.dataSeq = "1";
            //DataTable dt = _model.loadAnalysisResult("1");

            DataTable dt_material = loadMaterial("1");
            for (int row = 0; row < dt_material.Rows.Count; row++)
            {
                string materialName = dt_material.Rows[row]["NAME"].ToString();

                DataTable dt_result = loadResultData("1", materialName);


                Series series1 = new Series(materialName, ViewType.Point);
                series1.ArgumentScaleType = ScaleType.Numerical;

                for (int row2 = 0; row2 < dt_result.Rows.Count; row2++)
                {
                    for (int col = 0; col < dt_result.Columns.Count; col++)
                    {
                        string coordinate = dt_result.Rows[row2]["COORDINATES"].ToString();
                        coordinate = coordinate.Replace("(", "").Replace(")", "");
                        string[] coordinates = coordinate.Split(',');
                        int pos_x = Convert.ToInt32(coordinates[0]);
                        int pos_y = Convert.ToInt32(coordinates[1]);
                        series1.Points.Add(new SeriesPoint(pos_y, pos_x));
                    }
                }
                //series1.View.Colorizer = new ColorObjectColorizer();
                //series1.ValueDataMembers.AddRange(new string[] { "MAXVALUE" });

                //((PointSeriesView)series1.View).PointMarkerOptions.Kind = MarkerKind.Square;
                ((PointSeriesView)series1.View).PointMarkerOptions.Size = 5;

                chartControl1.Series.Add(series1);
            }

            ((XYDiagram)chartControl1.Diagram).EnableAxisXZooming = true;
            ((XYDiagram)chartControl1.Diagram).EnableAxisYZooming = true;

            ((XYDiagram)chartControl1.Diagram).AxisY.Reverse = true;
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            // load data(python)
            //runEnviPlot();

            System.Windows.Forms.OpenFileDialog _openDlg = new System.Windows.Forms.OpenFileDialog();
            _openDlg.Multiselect = false;

            // 필터링할 파일 형식 지정 (예: 이미지 파일)
            //_openDlg.Filter = "모든 파일(*.*)|*.*";
            _openDlg.Filter = "Photographic Experts Group(*.jpg)|*.jpg|Portable Network Graphic(*.png)|*.png";

            if (_openDlg.ShowDialog() == DialogResult.OK)
            {
                imgFilePath = _openDlg.FileName;
                Bitmap bgImage = new Bitmap(Bitmap.FromFile(imgFilePath));
                                
                ((XYDiagramPaneBase)((XYDiagram)chartControl1.Diagram).DefaultPane).BackImage.Image = bgImage;
                ((XYDiagramPaneBase)((XYDiagram)chartControl1.Diagram).DefaultPane).BackImage.Stretch = true;
                ((XYDiagram)chartControl1.Diagram).DefaultPane.BorderVisible = false;
                ((XYDiagram)chartControl1.Diagram).AxisX.GridLines.Visible = false;
                ((XYDiagram)chartControl1.Diagram).AxisY.GridLines.Visible = false;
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

        private double[,] pyEnviListToArray()
        {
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
            return pyValues;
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

        public System.Data.DataTable loadMaterial(string fileSeq)
        {
            string sql = "SELECT DISTINCT CLS_NM AS NAME FROM PARTICLE WHERE 1=1"
                       + " AND DATA_SEQ = '" + GlobalVariable.dataSeq + "' "
                       + " AND FILE_SEQ = '" + fileSeq + "' ";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public System.Data.DataTable loadResultData(string fileSeq, string materialName = "")
        {
            string sql = "SELECT CLS_NM, COORDINATES, MATCH FROM PARTICLE WHERE 1=1 "
                       + " AND DATA_SEQ = '" + GlobalVariable.dataSeq + "' "
                       + " AND FILE_SEQ = '" + fileSeq + "' ";
            if (!string.IsNullOrEmpty(materialName))
                sql += "AND CLS_NM = '" + materialName + "'";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            return dt;
        }
    }
}
