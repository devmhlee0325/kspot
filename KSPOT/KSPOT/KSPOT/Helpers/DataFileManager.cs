using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Data;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraBars;
using KSPOT.Helpers.ExtractMap;

namespace KSPOT.Helpers
{
    public struct EnviHeaderStruct
    {
        public string file_name;
        public string file_directory;
        public int samples;
        public int lines;
        public int bands;
        public int data_type;
        public string wavelength_units;
        public double[] wavelength;
        public string zplot_type;
        public string pixel_size;
        public string description;

        public double pixel_x;
        public double pixel_y;
        public double start_x;
        public double end_x;
        public double start_y;
        public double end_y;
        public double image_width;
        public double image_height;
    }

    class DataFileManager
    {
        private Helpers.Database.SQLiteSingleton instance;
        private LogSingleton logger;
        private int _logNumber = LogNumber.DataFileManager.ToInteger();

        public static List<string> headerFilePath = null;
        public static List<string> dataFilePath = null;
        //private static EnviHeaderStruct[] enviStructs;
        private static EnviHeaderStruct[] _enviStructs;
        public static EnviHeaderStruct[] enviStructs
        {
            get { return _enviStructs; }
            set { _enviStructs = value; }
        }

        public static void initializeFilePath()
        {
            headerFilePath = new List<string>();
            dataFilePath = new List<string>();
        }

        public DataFileManager()
        {
            instance = Helpers.Database.SQLiteSingleton.Instance;
            logger = LogSingleton.Instance;
        }

        public string findHdrFilePath(string fileDir, string fileName)
        {
            string hdrFilePath = Path.Combine(fileDir, fileName);
            if (File.Exists(Path.Combine(hdrFilePath + ".hdr")) == true)
                hdrFilePath = Path.Combine(fileDir, fileName + ".hdr");
            else if (File.Exists(Path.Combine(hdrFilePath + ".map")) == true)
                hdrFilePath = Path.Combine(fileDir, fileName + ".map");
            return hdrFilePath;
        }
        public string findDatFilePath(string fileDir, string fileName)
        {
            string datFilePath = Path.Combine(fileDir, fileName);
            if (File.Exists(Path.Combine(datFilePath + ".dat")) == true)
                datFilePath = Path.Combine(fileDir, fileName + ".dat");
            else if (File.Exists(Path.Combine(datFilePath + ".map")) == true)
                datFilePath = Path.Combine(fileDir, fileName + ".map");
            return datFilePath;
        }

        public string findHdrFileName(string fileDir, string fileName)
        {
            string hdrFileName = Path.Combine(fileName);
            if (File.Exists(Path.Combine(fileDir, fileName + ".hdr")) == true)
                hdrFileName = Path.Combine(fileName + ".hdr");
            else if (File.Exists(Path.Combine(fileDir, fileName + ".map")) == true)
                hdrFileName = Path.Combine(fileName + ".map");
            return hdrFileName;
        }
        public string findDatFileName(string fileDir, string fileName)
        {
            string datFileName = Path.Combine(fileName);
            if (File.Exists(Path.Combine(fileDir, fileName + ".dat")) == true)
                datFileName = Path.Combine(fileName + ".dat");
            else if (File.Exists(Path.Combine(fileDir, fileName + ".map")) == true)
                datFileName = Path.Combine(fileName + ".map");
            return datFileName;
        }

        public DataFileType loadFileType(string dataSeq, string fileSeq)
        {
            DataTable dt = loadFileInfo(dataSeq, fileSeq);
            string filePath = Path.Combine(dt.Rows[0]["FILE_DIR"].ToString(), dt.Rows[0]["FILE_NM"].ToString());

            DataFileType type = DataFileType.Envi;
            if (File.Exists(Path.Combine(filePath + ".hdr")) == true)
                type = DataFileType.Envi;
            else if (File.Exists(Path.Combine(filePath + ".map")) == true)
                type = DataFileType.Map;
            return type;
        }

        //public bool isEnviLocationInfo(string dataSeq, string fileSeq)
        //{
        //    EnviHeaderStruct structs = loadEnviInfo(dataSeq, fileSeq, true);

        //    bool isEnviLocation = true;
        //    if (structs.samples < 0) { isEnviLocation = false; }
        //    if (structs.lines < 0) { isEnviLocation = false; }
        //    if (structs.bands < 0) { isEnviLocation = false; }
        //    //if (string.IsNullOrEmpty(structs.wavelength_units)) { isEnviLocation = false; }
        //    if (string.IsNullOrEmpty(structs.zplot_type)) { isEnviLocation = false; }
        //    if (string.IsNullOrEmpty(structs.pixel_size)) { isEnviLocation = false; }
        //    if (double.IsNaN(structs.pixel_x)) { isEnviLocation = false; }
        //    if (double.IsNaN(structs.pixel_y)) { isEnviLocation = false; }
        //    if (double.IsNaN(structs.start_x)) { isEnviLocation = false; }
        //    if (double.IsNaN(structs.start_y)) { isEnviLocation = false; }

        //    return isEnviLocation;
        //}
        public bool isEnviLocationInfo(EnviHeaderStruct structs, string dataSeq, string fileSeq)
        {
            bool isEnviLocation = true;
            if (structs.samples < 0) { isEnviLocation = false; }
            if (structs.lines < 0) { isEnviLocation = false; }
            if (structs.bands < 0) { isEnviLocation = false; }
            //if (string.IsNullOrEmpty(structs.wavelength_units)) { isEnviLocation = false; }
            if (string.IsNullOrEmpty(structs.zplot_type)) { isEnviLocation = false; }
            if (string.IsNullOrEmpty(structs.pixel_size)) { isEnviLocation = false; }
            if (double.IsNaN(structs.pixel_x)) { isEnviLocation = false; }
            if (double.IsNaN(structs.pixel_y)) { isEnviLocation = false; }
            if (double.IsNaN(structs.start_x)) { isEnviLocation = false; }
            if (double.IsNaN(structs.start_y)) { isEnviLocation = false; }

            return isEnviLocation;
        }
        public bool isEnviRunable(string dataSeq, string fileSeq)
        {
            //EnviHeaderStruct structs = loadEnviInfo(dataSeq, fileSeq, true);
            EnviHeaderStruct structs = getEnviStruct(fileSeq);

            bool isRunable = true;
            if (structs.samples < 0) { isRunable = false; }
            if (structs.lines < 0) { isRunable = false; }
            if (structs.bands < 0) { isRunable = false; }
            //if (string.IsNullOrEmpty(structs.wavelength_units)) { isRunable = false; }
            if (string.IsNullOrEmpty(structs.zplot_type)) { isRunable = false; }
            //if (string.IsNullOrEmpty(structs.pixel_size)) { isRunable = false; }
            //if (double.IsNaN(structs.pixel_x)) { isRunable = false; }
            //if (double.IsNaN(structs.pixel_y)) { isRunable = false; }
            //if (double.IsNaN(structs.start_x)) { isRunable = false; }
            //if (double.IsNaN(structs.start_y)) { isRunable = false; }

            return isRunable;
        }

        /// <summary>
        /// Data File 에서 Load
        /// </summary>
        /// <param name="dataSeq"></param>
        /// <param name="fileSeq"></param>
        /// <param name="isInitialize"></param>
        /// <returns></returns>
        public EnviHeaderStruct loadEnviInfo(string dataSeq, string fileSeq, bool isInitialize = false)
        {
            // EnviHeaderStruct 초기화
            EnviHeaderStruct structs = new EnviHeaderStruct();
            if (isInitialize == true) { structs = EnviLoader.initEnviInfo(structs); } // isEnviLocationInfo

            // 데이터 입력
            DataTable dt = loadFileInfo(dataSeq, fileSeq);
            if (dt.Rows.Count > 0)
            {
                //string hdrFileName = dt.Rows[0]["FILE_NM"].ToString() + ".hdr";
                //string hdrFileName = findHdrFileName(dt.Rows[0]["FILE_DIR"].ToString(), dt.Rows[0]["FILE_NM"].ToString());
                //string hdrFilePath = Path.Combine(dt.Rows[0]["FILE_DIR"].ToString(), hdrFileName);
                string hdrFilePath = findHdrFilePath(dt.Rows[0]["FILE_DIR"].ToString(), dt.Rows[0]["FILE_NM"].ToString());

                // hdr 파일 확인
                structs = new EnviLoader().loadHeader(hdrFilePath);
            }
            return structs;
        }

        /// <summary>
        /// 저장된 Struct 에서 Load
        /// </summary>
        /// <param name="fileSeq"></param>
        /// <returns></returns>
        public static EnviHeaderStruct getEnviStruct(string fileSeq)
        {
            // file index
            int fileIdx = Convert.ToInt32(fileSeq) - 1;

            if (enviStructs.Length > fileIdx)
                return enviStructs[fileIdx];
            else
                return new EnviHeaderStruct();
        }

        public static void addEnviHeaderStruct(EnviHeaderStruct structs)
        {
            if (_enviStructs == null)
                _enviStructs = new EnviHeaderStruct[0];

            Array.Resize(ref _enviStructs, _enviStructs.Length + 1);
            _enviStructs[_enviStructs.Length - 1] = structs;
        }

        public List<float[]> loadEnvi2dData(string dataSeq, string fileSeq, int bandNumber = 0)
        {
            List<float[]> envi2dData = new List<float[]>();
            DataTable dt = loadFileInfo(dataSeq, fileSeq);
            if (dt.Rows.Count > 0)
            {
                EnviHeaderStruct structs = getEnviStruct(fileSeq);
                string datFilePath = findDatFilePath(dt.Rows[0]["FILE_DIR"].ToString(), dt.Rows[0]["FILE_NM"].ToString());
                envi2dData = new EnviLoader().Load2dData(structs, datFilePath, bandNumber, LoadingType.Wait);
            }
            return envi2dData;
        }
        public List<float[]> loadEnvi2dData(EnviHeaderStruct structs, string dataSeq, string fileSeq, int bandNumber = 0)
        {
            List<float[]> envi2dData = new List<float[]>();
            DataTable dt = loadFileInfo(dataSeq, fileSeq);
            if (dt.Rows.Count > 0)
            {
                string datFilePath = findDatFilePath(dt.Rows[0]["FILE_DIR"].ToString(), dt.Rows[0]["FILE_NM"].ToString());
                envi2dData = new EnviLoader().Load2dData(structs, datFilePath, bandNumber, LoadingType.Wait);
            }
            return envi2dData;
        }

        //public OpenCvSharp.Mat loadMapImageMat(EnviHeaderStruct structs, string dataSeq, string fileSeq)
        //{
        //    OpenCvSharp.Mat matImage = new OpenCvSharp.Mat();
        //    DataTable dt = loadFileInfo(dataSeq, fileSeq);
        //    if (dt.Rows.Count > 0)
        //    {
        //        string datFilePath = findDatFilePath(dt.Rows[0]["FILE_DIR"].ToString(), dt.Rows[0]["FILE_NM"].ToString());
        //        matImage = PythonExecute.Instance.getImageMat(datFilePath);
        //    }
        //    return matImage;
        //}
        public OpenCvSharp.Mat loadMapImageMat(EnviHeaderStruct structs, string dataSeq, string fileSeq)
        {
            OpenCvSharp.Mat matImage = new OpenCvSharp.Mat();
            DataTable dt = loadFileInfo(dataSeq, fileSeq);
            if (dt.Rows.Count > 0)
            {
                string datFilePath = findDatFilePath(dt.Rows[0]["FILE_DIR"].ToString(), dt.Rows[0]["FILE_NM"].ToString());
                try
                {
                    float[,,] imgArray = new MapImageExtractor().LoadData(structs);
                    matImage = new PythonDataFormat().float3DArrayToMat(imgArray);
                }
                catch
                {
                    // MapImageExtractor().LoadData(structs) 예외처리
                    // 데이터가 없는 경우 기본 값 출력
                    matImage = new OpenCvSharp.Mat(new OpenCvSharp.Size(structs.samples, structs.lines), OpenCvSharp.MatType.CV_8UC3, new OpenCvSharp.Scalar(0, 0, 0));
                }
            }
            return matImage;
        }

        public List<double> loadBandData(string dataSeq, string fileSeq, int posX, int posY)
        {
            List<double> bandData = new List<double>();
            DataTable dt = loadFileInfo(dataSeq, fileSeq);
            if (dt.Rows.Count > 0)
            {
                try
                {
                    EnviHeaderStruct structs = getEnviStruct(fileSeq);
                    string datFilePath = findDatFilePath(dt.Rows[0]["FILE_DIR"].ToString(), dt.Rows[0]["FILE_NM"].ToString());
                    bandData = new EnviLoader().LoadBandData(structs, datFilePath, posX, posY);
                }
                catch (Exception ex) { logger.Log(LogLevel.Warning, _logNumber, ex); }
            }
            return bandData;
        }

        private DataTable loadFileInfo(string dataSeq, string fileSeq)
        {
            string sql = $"SELECT * FROM FILE WHERE 1=1"
                       + $" AND DATA_SEQ = '{dataSeq}' AND FILE_SEQ = '{fileSeq}' ";
            var dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public DataTable loadZPlotTypeList()
        {
            string sql = $" SELECT '{ExtractMap.MapUnitY.Absorbance.ToDescription()}' AS CODE, '{ExtractMap.MapUnitY.Absorbance.ToDescription()}' AS NAME UNION ALL"
                       + $" SELECT '{ExtractMap.MapUnitY.Transmittance.ToDescription()}' AS CODE, '{ExtractMap.MapUnitY.Transmittance.ToDescription()}' AS NAME UNION ALL"
                       + $" SELECT '{ExtractMap.MapUnitY.Reflectance.ToDescription()}' AS CODE, '{ExtractMap.MapUnitY.Reflectance.ToDescription()}' AS NAME UNION ALL"
                       + $" SELECT '{ExtractMap.MapUnitY.RamanSignal.ToDescription()}' AS CODE, '{ExtractMap.MapUnitY.RamanSignal.ToDescription()}' AS NAME";
            var dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }
        public EnviHeaderStruct setZPlotStruct(BarEditItem item, EnviHeaderStruct structs)
        {
            // 설정된 값 참고
            if (item.EditValue != null)
                structs.zplot_type = item.EditValue.ToString();

            // 값이 없는 경우
            if (string.IsNullOrEmpty(structs.zplot_type) == true)
                structs.zplot_type = ExtractMap.MapUnitY.Absorbance.ToDescription();

            return structs;
        }
        public void setZPlotBox(BarEditItem item, string text)
        {
            DataTable dt = loadZPlotTypeList();
            DataRow[] rows = dt.Select($"NAME LIKE'%{text}%'");
            if (rows.Length > 0)
            {
                object value = rows[0]["CODE"];
                item.EditValue = value;
            }
        }
        public string loadZPlotAxis(string value)
        {
            string axis = string.Empty;
            if (value.Equals(ExtractMap.MapUnitY.Absorbance.ToDescription()))
                axis = $"{ExtractMap.MapUnitY.Absorbance.ToDescription()} (Abs)";
            if (value.Equals(ExtractMap.MapUnitY.Transmittance.ToDescription()))
                axis = $"{ExtractMap.MapUnitY.Transmittance.ToDescription()}";
            return axis;
        }
        //public ZPlotType loadZPlotTypeInfo(EnviHeaderStruct structs)
        //{
        //    // 값이 없는 경우
        //    if (string.IsNullOrEmpty(structs.zplot_type) == true)
        //        structs.zplot_type = ZPlotType.Absorbance.ToDescription();

        //    ZPlotType type = ZPlotType.Absorbance;
        //    if (structs.zplot_type.Equals(ZPlotType.Absorbance.ToDescription()))
        //        type = ZPlotType.Absorbance;
        //    if (structs.zplot_type.Equals(ZPlotType.Transmittance.ToDescription()))
        //        type = ZPlotType.Transmittance;

        //    return type;
        //}

        #region 좌표 변환
        //Pixel : 변환 전
        //Real : 변환 후
        public double convertRealXCoordinate(EnviHeaderStruct structs, int pixel)
        {
            //return Math.Round(structs.start_x + (pixel * structs.pixel_x * 1000000), 2);
            return Math.Round(structs.start_x + (pixel * structs.pixel_x * 1000000), 0);
        }
        public double convertRealYCoordinate(EnviHeaderStruct structs, int pixel)
        {
            //return Math.Round(structs.start_y + (pixel * structs.pixel_y * 1000000), 2);
            return Math.Round(structs.start_y + (pixel * structs.pixel_y * 1000000), 0);
        }
        public int convertPixelXCoordinate(EnviHeaderStruct structs, double pos)
        {
            return Convert.ToInt32((pos - structs.start_x) / (structs.pixel_x * 1000000));
        }
        public int convertPixelYCoordinate(EnviHeaderStruct structs, double pos)
        {
            return Convert.ToInt32((pos - structs.start_y) / (structs.pixel_y * 1000000));
        }
        public int loadMaxRealX(EnviHeaderStruct structs)
        {
            int max = Convert.ToInt32(structs.samples);
            return Convert.ToInt32(structs.start_x + (max * structs.pixel_x * 1000000));
        }
        public int loadMaxRealY(EnviHeaderStruct structs)
        {
            int max = Convert.ToInt32(structs.lines);
            return Convert.ToInt32(structs.start_y + (max * structs.pixel_y * 1000000));
        }
        #endregion
    }

    class EnviLoader
    {
        public static EnviHeaderStruct initEnviInfo(EnviHeaderStruct structs)
        {
            structs.samples = -1;
            structs.lines = -1;
            structs.bands = -1;
            structs.data_type = 4;
            structs.wavelength_units = string.Empty;
            structs.zplot_type = string.Empty;
            structs.pixel_size = string.Empty;
            structs.pixel_x = double.NaN;
            structs.pixel_y = double.NaN;
            structs.start_x = double.NaN;
            structs.start_y = double.NaN;
            return structs;
        }
        #region Load Header Info
        public EnviHeaderStruct loadHeader(string hdrFilePath)
        {
            // EnviHeaderStruct 초기화
            EnviHeaderStruct structs = new EnviHeaderStruct();
            structs = initEnviInfo(structs);

            if (Path.GetExtension(hdrFilePath).Equals(".map"))
            {
                //structs = loadMapHeader(hdrFilePath);
                structs = new MapHeaderExtractor().LoadData(hdrFilePath);
            }
            if (Path.GetExtension(hdrFilePath).Equals(".hdr"))
            {
                structs = loadEnviHeader(hdrFilePath);
            }
            return structs;
        }
        private EnviHeaderStruct loadEnviHeader(string hdrFilePath)
        {
            EnviHeaderStruct headerData = new EnviHeaderStruct();

            // 데이터 입력
            string hdrFileName = Path.GetFileNameWithoutExtension(hdrFilePath);
            headerData.file_name = hdrFileName;
            headerData.file_directory = hdrFilePath;

            string[] strLines = System.IO.File.ReadAllLines(hdrFilePath);
            if (strLines.Length > 0)
            {
                for (int row = 0; row < strLines.Length; row++)
                {
                    int idx = strLines[row].IndexOf('=') + 2;
                    int length = strLines[row].Length;
                    if (strLines[row].Contains("samples")) { headerData.samples = Convert.ToInt32(strLines[row].Substring(idx, length - idx)); }
                    if (strLines[row].Contains("lines")) { headerData.lines = Convert.ToInt32(strLines[row].Substring(idx, length - idx)); }
                    if (strLines[row].Contains("bands")) { headerData.bands = Convert.ToInt32(strLines[row].Substring(idx, length - idx)); }
                    if (strLines[row].Contains("data type")) { headerData.data_type = Convert.ToInt32(strLines[row].Substring(idx, length - idx)); }
                    if (strLines[row].Contains("wavelength units")) { headerData.wavelength_units = strLines[row].Substring(idx, length - idx); }
                    if (strLines[row].Contains("z plot titles"))
                    {
                        // zplot title 분리 (wavelength unit, zplot type)
                        string[] zplot_title = strLines[row].Substring(idx, length - idx).Split(',');
                        headerData.wavelength_units = zplot_title[0].Replace("{Wavenumbers (", "").Replace(")", "").Trim();
                        headerData.zplot_type = zplot_title[1].Replace("}", "").Trim();
                    }
                    if (strLines[row].Contains("pixel size"))
                    {
                        headerData.pixel_size = strLines[row].Substring(idx, length - idx);

                        // pixel size 상세정보 입력
                        string[] pixels = headerData.pixel_size.Split(',');
                        headerData.pixel_x = Convert.ToSingle(pixels[0].Replace("{", ""));
                        headerData.pixel_y = Convert.ToSingle(pixels[1].Replace("}", ""));
                    }
                    if (strLines[row].Contains("description"))
                    {
                        headerData.description = strLines[row].Substring(idx, length - idx);

                        // description 상세정보 입력
                        string[] descriptions = headerData.description.Split(',');
                        foreach (var item in descriptions)
                        {
                            if (item.Contains("X=")) { headerData.start_x = Convert.ToSingle(item.Replace("X=", "").Replace("{", "")); }
                            if (item.Contains("Y=")) { headerData.start_y = Convert.ToSingle(item.Replace("Y=", "").Replace("}", "")); }
                        }
                    }
                    if (strLines[row].Contains("wavelength = "))
                    {
                        headerData.wavelength = new double[] { };

                        string[] wavelengths = strLines[row].Substring(idx, length - idx).Split(',');
                        for (int sequence = 0; sequence < wavelengths.Length; sequence++)
                        {
                            Array.Resize(ref headerData.wavelength, headerData.wavelength.Length + 1);
                            wavelengths[sequence] = wavelengths[sequence].Replace("{", "").Replace("}", "");
                            headerData.wavelength[sequence] = Convert.ToSingle(wavelengths[sequence]);
                        }
                    }
                }
            }

            return headerData;
        }
        private EnviHeaderStruct loadMapHeader(string mapFilePath)
        {
            EnviHeaderStruct headerData = new EnviHeaderStruct();
            var offset = 372;

            // 데이터 입력
            string mapFileName = Path.GetFileNameWithoutExtension(mapFilePath);
            headerData.file_name = mapFileName;
            headerData.file_directory = mapFilePath;

            using (var stream = new FileStream(mapFilePath, FileMode.Open, FileAccess.Read))
            using (var reader = new BinaryReader(stream))
            {
                // infoBlockIndex 읽기
                stream.Seek(offset, SeekOrigin.Begin);
                int infoBlockIndex = (reader.ReadInt32() - 204) / 4;

                // values 읽기
                offset = infoBlockIndex * 4;
                stream.Seek(offset, SeekOrigin.Begin);
                var values = new int[13];
                for (int i = 0; i < 13; i++)
                {
                    values[i] = reader.ReadInt32();
                }

                // vFloats 읽기
                offset = (infoBlockIndex + 3) * 4;
                stream.Seek(offset, SeekOrigin.Begin);
                var vFloats = new float[47];
                for (int i = 0; i < 47; i++)
                {
                    vFloats[i] = reader.ReadSingle();
                }
                float lastX = vFloats[0];
                float firstX = vFloats[1];

                // "Position"의 위치 찾기
                //var chain = Encoding.ASCII.GetBytes("Position");
                var chain = Encoding.UTF8.GetBytes("Position");
                var positions = new List<int>();
                var dataLength = (int)stream.Length;
                var data = reader.ReadBytes(dataLength);
                int searchOffset = 0;

                while (true)
                {
                    int pos = Array.IndexOf(data, chain[0], searchOffset);
                    if (pos == -1) break;

                    // Check if the rest of the array matches
                    if (pos + chain.Length <= dataLength && ByteArrayCompare(data, pos, chain))
                    {
                        positions.Add(pos);
                        searchOffset = pos + chain.Length;
                    }
                    else
                    {
                        // Move searchOffset ahead to avoid infinite loop if the first byte matches but not the whole array
                        searchOffset = pos + 1;
                    }
                }

                // 조건에 맞는 추가 데이터 추출
                if (positions.Count > 1 && (positions[1] - positions[0]) == 66)
                {
                    // 오프셋 계산
                    int mapDescriptionOffset = positions[0] - 90;                    

                    // 24바이트 읽기
                    byte[] mapDescriptionBytes = data.Skip(mapDescriptionOffset).Take(24).ToArray();

                    // 6개의 float 값 추출
                    float[] mapDescription = new float[6];
                    Buffer.BlockCopy(mapDescriptionBytes, 0, mapDescription, 0, mapDescriptionBytes.Length);

                    float y0 = mapDescription[0];
                    float y1 = mapDescription[1];
                    float deltaY = mapDescription[2];
                    float x0 = mapDescription[3];
                    float x1 = mapDescription[4];
                    float deltaX = mapDescription[5];

                    string zPlotType = "Unknown";
                    if (values[2].Equals(17))
                        zPlotType = ExtractMap.MapUnitY.Absorbance.ToDescription();
                    if (values[2].Equals(16))
                        zPlotType = ExtractMap.MapUnitY.Transmittance.ToDescription();
                    if (values[2].Equals(11))
                        zPlotType = ExtractMap.MapUnitY.Reflectance.ToDescription();
                    if (values[2].Equals(31))
                        zPlotType = ExtractMap.MapUnitY.RamanSignal.ToDescription();

                    headerData.samples = (int)Math.Round(Math.Abs((x0 - x1) / deltaX), 0) + 1;
                    headerData.lines = (int)Math.Round(Math.Abs((y0 - y1) / deltaX), 0) + 1;
                    headerData.bands = values[0];
                    headerData.data_type = 4;
                    headerData.zplot_type = zPlotType;
                    headerData.pixel_size = $"{{{(deltaX / 1e6).ToString("F8")},{(deltaX / 1e6).ToString("F8")}}}";
                    headerData.pixel_x = deltaX / 1e6;
                    headerData.pixel_y = deltaX / 1e6;
                    headerData.start_x = x0;
                    headerData.start_y = y0;
                    headerData.wavelength_units = "cm-1";
                    headerData.wavelength = headerData.bands == 1 ? new double[] { firstX } :
                                            Enumerable.Range(0, headerData.bands)
                                                              .Select(i => (double)(firstX + i * (lastX - firstX) / (headerData.bands - 1)))
                                                              .ToArray();
                    headerData.description = $"Pixel {deltaX}, "
                                           + $"XPos={x0}, YPos={y0}, "
                                           + $"X={x0}, Y={y0}";
                }
            }

            return headerData;
        }
        private static bool ByteArrayCompare(byte[] array1, int offset, byte[] array2)
        {
            if (offset < 0 || offset + array2.Length > array1.Length) return false;
            for (int i = 0; i < array2.Length; i++)
            {
                if (array1[offset + i] != array2[i]) return false;
            }
            return true;
        }
        #endregion
        #region Load Data - 2D
        public List<float[]> Load2dData(EnviHeaderStruct structs, string datFilePath, int bandNumber, LoadingType loadingType = LoadingType.None)
        {
            int samples = structs.samples;
            int lines = structs.lines;
            int bands = structs.bands;
            int data_type = structs.data_type;

            if (bandNumber < 0 || bandNumber >= bands)
                throw new ArgumentOutOfRangeException(nameof(bandNumber), "Band number is out of range.");

            // 파일 확장자 가져오기
            string datFileExtension = Path.GetExtension(datFilePath);

            // 데이터 로드
            var envi2Ddata = new List<float[]>();
            if (datFileExtension.Equals(".dat"))
            {
                // .dat 파일에서 특정 bandNumber의 2d 데이터 가져오기
                using (var fileStream = new FileStream(datFilePath, FileMode.Open, FileAccess.Read))
                {
                    using (var binaryReader = new BinaryReader(fileStream))
                    {
                        for (int l = 0; l < lines; l++)
                        {
                            var lineData = new float[samples];
                            for (int s = 0; s < samples; s++)
                            {
                                int offset = (l * samples + s) * bands + bandNumber; // BIP
                                fileStream.Seek(offset * data_type, SeekOrigin.Begin);
                                lineData[s] = binaryReader.ReadSingle();
                            }
                            envi2Ddata.Add(lineData);

                            if (loadingType == LoadingType.Wait) { DevExpressHelper.Loading.Text(null, $"Loading ({((l / (double)lines) * 100).ToString("#,###")}%)"); }
                        }
                    }
                }
            }
            if (datFileExtension.Equals(".map"))
            {
                // #3 map file load in csharp
                envi2Ddata = new MapDataExtractor().LoadData(structs, bandNumber, loadingType);

                // #2 map file load with python
                //Python.Runtime.PyList pyList = PythonExecute.Instance.getMapData(datFilePath);
                //if (pyList != null)
                //{
                //    for (int row = 0; row < pyList[bandNumber].Length(); row++)
                //    {
                //        var lineData = new float[samples];
                //        var pyObj = pyList[bandNumber][row].ToString().Replace("\n", "").Replace("[", "").Replace("]", "").Split(' ');
                //        pyObj = pyObj.Where(x => !string.IsNullOrWhiteSpace(x)).ToArray(); //빈배열 제거
                //        lineData = pyObj.Select(float.Parse).ToArray();
                //        envi2Ddata.Add(lineData);
                //    }
                //}

                // #1 map file load in csharp
                //using (var fileStream = new FileStream(datFilePath, FileMode.Open, FileAccess.Read))
                //{
                //    using (var binaryReader = new BinaryReader(fileStream))
                //    {
                //        long fileSize = fileStream.Length / data_type;
                //        int estimatedSize = (bands + 25) * lines * samples;
                //        if (fileSize > estimatedSize)
                //        {
                //            long excessSize = fileSize - estimatedSize;
                //            int startIdx = (int)(excessSize + 25);

                //            StringBuilder strbuilder = new StringBuilder();
                //            strbuilder.Append("[ ");
                //            // 밴드 인덱스에 해당하는 2D 데이터를 읽기
                //            for (int l = 0; l < lines; l++)
                //            {
                //                strbuilder.Append("array([");
                //                var lineData = new float[samples];
                //                for (int s = 0; s < samples; s++)
                //                {
                //                    // 특정 밴드 데이터의 오프셋 계산 (BIP 방식 가정)
                //                    int offset = startIdx + ((l * samples + s) * (bands + 25) + bandNumber); // BIP
                //                    //int offset = startIdx + ((l * (samples * (bands + 25))) + (bandNumber * samples) + s); // BIL
                //                    //int offset = startIdx + (bandNumber * (lines * samples)) + (l * samples + s); // BSQ
                //                    fileStream.Seek(offset * data_type, SeekOrigin.Begin);
                //                    lineData[s] = binaryReader.ReadSingle();
                //                    if (s != samples - 1)
                //                        strbuilder.Append(lineData[s] + ",");
                //                    else
                //                        strbuilder.Append(lineData[s]);
                //                }
                //                if (l != lines - 1)
                //                    strbuilder.Append("]),\n");
                //                else
                //                    strbuilder.Append("])\n");
                //                envi2Ddata.Add(lineData); // 각 라인을 List에 추가

                //                if (loadingType == LoadingType.Wait) { DevExpressHelper.Loading.Text(null, $"Loading ({((l / (double)lines) * 100).ToString("#,###")}%)"); }
                //            }
                //            strbuilder.Append(" ]");
                //            //Console.WriteLine(envi2Ddata);
                //        }
                //        else
                //        {
                //            throw new Exception("The file size is smaller than expected.");
                //        }
                //    }
                //}
            }

            return rotate90DegreesData(envi2Ddata);
        }

        private List<float[]> reverseData(List<float[]> envi2Ddata, EnviHeaderStruct structs)
        {
            // 좌표위치 측정
            //int quadrant = 2;
            double minX = structs.start_x;
            double maxX = structs.start_x + (structs.pixel_x * 1000000 * structs.samples);
            double minY = structs.start_y;
            double maxY = structs.start_y + (structs.pixel_y * 1000000 * structs.lines);

            double midX = (minX + maxX) / 2.0;
            double midY = (minY + maxY) / 2.0;

            // 좌우반전
            // minX, maxX 중간값이 0과 더 가까울 때: 좌우반전 X
            // maxX의 절대값이 더 클때: 좌우반전 X
            // minX의 절대값이 더 클때: 좌우반전 OK
            bool isReverseLR = false;
            if (Math.Abs(midX) > Math.Abs(minX) || Math.Abs(midX) > Math.Abs(maxX))
            {
                if (Math.Abs(minX) > Math.Abs(maxX))
                    isReverseLR = true;
            }

            // 상하반전
            // minY, maxY 중간값이 0과 더 가까울 때: 상하반전 X
            // maxY의 절대값이 더 클때: 상하반전 X
            // minY의 절대값이 더 클때: 상하반전 OK
            bool isReverseTB = false;
            if (Math.Abs(midY) > Math.Abs(minY) || Math.Abs(midY) > Math.Abs(maxY))
            {
                if (Math.Abs(minY) > Math.Abs(maxY))
                    isReverseTB = true;
            }

            // 반전처리
            if (isReverseTB == true)
            {
                foreach (var line in envi2Ddata)
                    Array.Reverse(line); // 상하반전
            }
            if (isReverseLR == true)
            {
                envi2Ddata.Reverse(); // 좌우반전
            }

            return envi2Ddata;
        }
        private List<float[]> rotate90DegreesData(List<float[]> data)
        {
            // 데이터를 90도 회전시킴
            int originalRows = data.Count;
            int originalCols = data[0].Length;
            var rotatedData = new List<float[]>(originalCols);
            for (int col = 0; col < originalCols; col++)
            {
                var newRow = new float[originalRows];
                for (int row = 0; row < originalRows; row++)
                {
                    //newRow[row] = data[row][originalCols - 1 - col]; // 시계방향
                    newRow[row] = data[originalRows - 1 - row][col]; // 반시계방향
                }
                rotatedData.Add(newRow);
            }
            return rotatedData;
        }
        #endregion
        #region Load Data - Band
        public List<double> LoadBandData(EnviHeaderStruct structs, string datFilePath, int posX, int posY)
        {
            int samples = structs.samples;
            int lines = structs.lines;
            int bands = structs.bands;
            int data_type = structs.data_type;

            if (posX < 0 || posX >= samples || posY < 0 || posY >= lines)
                throw new ArgumentOutOfRangeException("Coordinates are out of range.");

            // 파일 확장자 가져오기
            string datFileExtension = Path.GetExtension(datFilePath);

            var bandData = new List<double>(bands);
            if (datFileExtension.Equals(".dat"))
            {
                using (var fileStream = new FileStream(datFilePath, FileMode.Open, FileAccess.Read))
                {
                    using (var binaryReader = new BinaryReader(fileStream))
                    {
                        for (int b = 0; b < bands; b++)
                        {
                            int offset = (posY * samples + posX) * bands * data_type + b * data_type;
                            fileStream.Seek(offset, SeekOrigin.Begin);
                            //bandData.Add(binaryReader.ReadSingle());

                            // 파일 범위를 벗어나지 않는지 확인
                            if (fileStream.Position + data_type <= fileStream.Length)
                                bandData.Add(binaryReader.ReadSingle());
                            else
                                throw new InvalidOperationException("Attempt to read beyond the end of the file.");
                        }
                    }
                }
            }
            if (datFileExtension.Equals(".map"))
            {
                // #3 spectrum data load in csharp (error)
                //bandData = new MapDataExtractor().LoadSpectrum(structs, posX, posY);

                // #2 spectrum data load with python
                Python.Runtime.PyList pyList = PythonExecute.Instance.getMapData(datFilePath);
                if (pyList != null)
                {
                    for (int bandNum = 0; bandNum < pyList.Length() - 1; bandNum++)
                    {
                        int reverseBandNum = (int)pyList.Length() - bandNum - 1;
                        var value = pyList[reverseBandNum][posY][posX].ToString();
                        bandData.Add(Convert.ToDouble(value));
                    }
                }

                // #1 spectrum data load in csharp
                //using (var fileStream = new FileStream(datFilePath, FileMode.Open, FileAccess.Read))
                //{
                //    using (var binaryReader = new BinaryReader(fileStream))
                //    {
                //        long fileSize = fileStream.Length / data_type;
                //        int estimatedSize = (bands + 25) * lines * samples;
                //        if (fileSize > estimatedSize)
                //        {
                //            long excessSize = fileSize - estimatedSize;
                //            int startIdx = (int)(excessSize + 25);

                //            for (int b = 0; b < bands; b++)
                //            {
                //                int offset = startIdx + (posY * samples + posX) * (bands + 25) + b;
                //                fileStream.Seek(offset * data_type, SeekOrigin.Begin);

                //                // 파일 범위를 벗어나지 않는지 확인
                //                if (fileStream.Position + data_type <= fileStream.Length)
                //                    bandData.Add(binaryReader.ReadSingle());
                //                else
                //                    throw new InvalidOperationException("Attempt to read beyond the end of the file.");
                //            }
                //        }
                //        else
                //        {
                //            throw new Exception("The file size is smaller than expected.");
                //        }
                //    }
                //}
            }

            return bandData;
        }

        //public List<float[]> LoadEnviData(EnviHeaderStruct structs, string datPath)
        //{
        //    var data = new List<float[]>();
        //    int dataTypeSize = structs.data_type == 4 ? 4 : throw new NotSupportedException("Only 32-bit float is supported in this example.");
        //    using (var fileStream = new FileStream(datPath, FileMode.Open, FileAccess.Read))
        //    {
        //        using (var binaryReader = new BinaryReader(fileStream))
        //        {
        //            for (int b = 0; b < structs.bands; b++)
        //            {
        //                for (int l = 0; l < structs.lines; l++)
        //                {
        //                    var lineData = new float[structs.samples];
        //                    for (int s = 0; s < structs.samples; s++)
        //                    {
        //                        int offset = (b * structs.lines * structs.samples + l * structs.samples + s) * dataTypeSize;
        //                        fileStream.Seek(offset, SeekOrigin.Begin);
        //                        lineData[s] = binaryReader.ReadSingle();
        //                    }
        //                    data.Add(lineData);
        //                }
        //            }
        //        }
        //    }
        //    return data;
        //}
        #endregion
    }
}
