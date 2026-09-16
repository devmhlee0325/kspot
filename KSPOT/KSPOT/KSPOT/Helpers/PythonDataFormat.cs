using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Python.Runtime;
using OpenCvSharp;

namespace KSPOT.Helpers
{
    class PythonDataFormat
    {
        public System.Data.DataTable pyListToTable(Python.Runtime.PyList pyList, string[] arrColumn)
        {
            System.Data.DataTable dt = new System.Data.DataTable();

            // 컬럼 지정
            foreach (var colName in arrColumn)
                dt.Columns.Add(colName, typeof(string));

            // 예외처리
            if (pyList == null)
                return dt;

            // 버전에 따른 물질 선정
            PyList filteredList = new PyList();
            if (License.LicenseAuthManager.isFullVersion() == false)
            {
                //string[] targetMaterials = { "PE", "PP", "PS", "PET", "PMMA" };
                string[] targetMaterials = { };
                System.Data.DataTable dt_material = new Models.AnalysisResultDetectedModel().loadMaterialCode();
                for (int row = 0; row < dt_material.Rows.Count; row++)
                {
                    Array.Resize(ref targetMaterials, targetMaterials.Length + 1);
                    targetMaterials[targetMaterials.Length - 1] = dt_material.Rows[row]["CD"].ToString();
                }

                // 결과 데이터에서 조건문 실행
                foreach (PyObject row in pyList)
                {
                    string firstColumnValue = row[0].ToString();
                    if (targetMaterials.Contains(firstColumnValue))
                        filteredList.Append(row);
                }
            }
            else
                filteredList = pyList;

            // 데이터 변환 입력
            for (int row = 0; row < filteredList.Length(); row++)
            {
                System.Data.DataRow dr = dt.NewRow();
                for (int col = 0; col < filteredList[0].Length(); col++)
                {
                    dr[arrColumn[col]] = filteredList[row][col].ToString();
                }
                dt.Rows.Add(dr);
            }

            return dt;
        }

        public double[,] pyListToDoubleArray(Python.Runtime.PyList pyList)
        {
            double[,] pyValues = new double[pyList.Length(), pyList[0].Length()];
            for (int row = 0; row < pyList.Length(); row++)
            {
                for (int col = 0; col < pyList[0].Length(); col++)
                {
                    pyValues[row, col] = Convert.ToDouble(pyList[row][col]);
                }
            }
            return pyValues;
        }

        public string[,] pyListToStringArray(Python.Runtime.PyList pyList)
        {
            string[,] pyValues = new string[pyList.Length(), pyList[0].Length()];
            for (int row = 0; row < pyList.Length(); row++)
            {
                for (int col = 0; col < pyList[0].Length(); col++)
                {
                    pyValues[row, col] = pyList[row][col].ToString();
                }
            }
            return pyValues;
        }

        public List<string[]> pyListTo2DList(Python.Runtime.PyList py3DData, int band)
        {
            List<string[]> resultList = new List<string[]>();
            using (Python.Runtime.PyList py2DData = py3DData[band].As<Python.Runtime.PyList>())
            {
                int numRows = Convert.ToInt32(py2DData.Length());
                int numCols = Convert.ToInt32(py2DData[0].Length());

                // 결과 데이터 입력: envi iamge 2차원 데이터
                for (int col = 0; col < numCols; col++)
                {
                    List<string> colValues = new List<string>();
                    for (int row = numRows - 1; row >= 0; row--)
                    {
                        // 각 행의 열 값을 추출하여 문자열로 변환합니다.
                        string value = py2DData[row].As<Python.Runtime.PyList>()[col].ToString();
                        colValues.Add(value);
                    }
                    resultList.Add(colValues.ToArray());
                }
            }

            return resultList;
        }

        public List<string> pyListToSpectrumList(Python.Runtime.PyList py3DData, int posX, int posY)
        {
            List<string> resultList = new List<string>();

            int numBand = Convert.ToInt32(py3DData.Length());

            // 예외처리
            if (posX < 0) { posX = 0; }
            if (posY < 0) { posY = 0; }

            // 결과 데이터 입력: spectrum 1차원 데이터
            for (int row = 0; row < numBand; row++)
            {
                resultList.Add(py3DData[row].As<Python.Runtime.PyList[]>()[posY].As<Python.Runtime.PyList>()[posX].ToString());
            }

            return resultList;
        }

        //public List<string[]> pyListToStringList(Python.Runtime.PyList pyList)
        //{
        //    List<string[]> resultList = new List<string[]>();

        //    foreach (dynamic pyRow in pyList)
        //    {
        //        List<string> rowValues = new List<string>();
        //        foreach (var item in pyRow)
        //        {
        //            rowValues.Add(item.ToString());
        //        }
        //        resultList.Add(rowValues.ToArray());
        //    }

        //    return resultList;
        //}

        public List<string[]> pyListToStringList(Python.Runtime.PyList pyList)
        {
            //System.Data.DataTable dt = new System.Data.DataTable();
            List<string[]> dataList = new List<string[]>();

            // 예외처리
            if (pyList == null)
                return dataList;

            int rows = Convert.ToInt32(pyList.Length());
            int cols = Convert.ToInt32(pyList[0].Length());

            // 데이터 변환 입력
            for (int row = 0; row < rows; row++)
            {
                dataList.Add(new string[cols]);
                for (int col = 0; col < cols; col++)
                {
                    dataList[row][cols - col - 1] = pyList[row][col].ToString();
                }
            }

            return dataList;
        }

        public OpenCvSharp.Mat PyObjectToMat(PyObject pyArray)
        {
            // numpy 모듈 로드
            dynamic np = Py.Import("numpy");
            dynamic npArray = np.array(pyArray, np.uint8); // uint8 형식으로 변환

            // numpy 배열을 Python 리스트로 변환
            dynamic listArray = npArray.tolist();

            // 배열의 크기 가져오기
            int height = listArray.__len__();               // 첫 번째 차원의 길이
            int width = listArray[0].__len__();             // 두 번째 차원의 길이

            // Mat 객체 생성 (3 채널)
            Mat mat = new Mat(height, width, MatType.CV_8UC3);

            // Mat 객체에 배열 복사
            for (int i = 0; i < height; i++)
            {
                for (int j = 0; j < width; j++)
                {
                    int b = (int)listArray[i][j][0];  // Blue 채널
                    int g = (int)listArray[i][j][1];  // Green 채널
                    int r = (int)listArray[i][j][2];  // Red 채널
                    mat.Set(i, j, new Vec3b((byte)b, (byte)g, (byte)r));
                }
            }
            return mat;
        }

        public byte[,,] PyListToByteArray(PyList pyList)
        {
            // PyList의 길이를 구하고 byte 배열을 초기화
            int widths = pyList.Count();
            int heights = Convert.ToInt32(pyList[0].Length());
            byte[,,] byteArray = new byte[widths, heights, 3];

            // PyList의 각 요소를 byte로 변환하여 byteArray에 저장
            for (int row = 0; row < widths; row++)
            {
                for (int col = 0; col < heights; col++)
                {
                    byteArray[row, col, 0] = (byte)Convert.ToInt32(pyList[row][col][0]);
                    byteArray[row, col, 1] = (byte)Convert.ToInt32(pyList[row][col][1]);
                    byteArray[row, col, 2] = (byte)Convert.ToInt32(pyList[row][col][2]);
                }
            }
            return byteArray;
        }


        public Mat float3DArrayToMat(float[,,] floatImage)
        {
            int height = floatImage.GetLength(0);
            int width = floatImage.GetLength(1);
            Mat matImage = new Mat(height, width, MatType.CV_8UC3); // 8비트 부호 없는 정수용 Mat 생성

            // 데이터 순서 맞춤
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    // floatImage의 값이 0.0에서 255.0 범위에 있다고 가정
                    byte r = (byte)Clamp(floatImage[(height - 1) - y, x, 0], 0, 255); // Red 채널
                    byte g = (byte)Clamp(floatImage[(height - 1) - y, x, 1], 0, 255); // Green 채널
                    byte b = (byte)Clamp(floatImage[(height - 1) - y, x, 2], 0, 255); // Blue 채널

                    // Mat에 픽셀 값 설정
                    matImage.Set(y, x, new Vec3b(b, g, r)); // OpenCV는 BGR 형식을 사용
                }
                DevExpressHelper.Loading.Text(null, $"Loading ({((y / (double)height) * 100).ToString("#,###")}%)");
            }
            //return matImage;

            OpenCvSharp.Mat resizeMat = new Helpers.OpenCv.DrawHeatmap().ResizeMat(matImage);
            return resizeMat;
        }

        public static float Clamp(float value, float min, float max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}
