using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace KSPOT.Helpers.ExtractMap
{
    public class MapDataExtractor
    {
        #region 2d data
        public List<float[]> LoadData(EnviHeaderStruct header, int bandNumber, LoadingType loadingType = LoadingType.None)
        {
            return GetArray(header, bandNumber, loadingType);
        }

        private List<float[]> GetArray(EnviHeaderStruct header, int bandNumber, LoadingType loadingType)
        {
            string mapFilePath = header.file_directory;
            using (BinaryReader mapData = new BinaryReader(File.Open(mapFilePath, FileMode.Open)))
            {
                mapData.BaseStream.Seek(30, SeekOrigin.Begin);
                mapData.ReadBytes(256); // Skip 256 bytes

                ushort[] headerInfo = new ushort[4];
                for (int i = 0; i < headerInfo.Length; i++)
                {
                    headerInfo[i] = mapData.ReadUInt16();
                }
                int numSection = mapData.ReadUInt16();

                // BuildIdxTable을 호출하여 인덱스를 생성합니다.
                var indexTable = new MapExtractor().BuildIdxTable(mapData, numSection);

                // GetDatData를 호출하여 데이터를 읽어옵니다.
                List<float[]> datData = GetDatData(header, bandNumber, mapData, indexTable, loadingType);

                // datData의 크기를 확인하여 스트림의 끝을 넘지 않도록 확인합니다.
                if (datData.Count == 0)
                {
                    LogSingleton.Instance.Log(LogLevel.Warning, LogNumber.ExtractMap.ToInteger(), "No data retrieved from the file");
                    throw new Exception("No data retrieved from the file.");
                }

                return datData;
            }
        }

        private List<float[]> GetDatData(EnviHeaderStruct header, int bandNumber, BinaryReader mapData, Tuple<ushort[], uint[], uint[], uint[], uint[], int> indexTable, LoadingType loadingType)
        {
            int sampleNum = header.samples;
            int lineNum = header.lines;
            int bandNum = header.bands;

            var (sectionType, sectionOffset, sectionLength, _, _, numSection) = indexTable;
            List<int> indices301 = new List<int>();
            for (int idx = 0; idx < numSection; idx++)
            {
                if (sectionType[idx] == 301)
                {
                    indices301.Add(idx);
                }
            }
            if (indices301.Count == 0)
            {
                LogSingleton.Instance.Log(LogLevel.Warning, LogNumber.ExtractMap.ToInteger(), "No section with type 301 found");
                throw new Exception("No section with type 301 found.");
            }
            int targetIdx = indices301[0];

            if (numSection > targetIdx)
            {
                // num_3d와 num_2d 정의
                int num3D = (int)sectionLength[targetIdx];
                int num2D = sampleNum * lineNum;

                // BIP 방식으로 전체 데이터를 한 번에 읽어옵니다.
                float[] array = ExtractArrayInfo(mapData, sectionOffset[targetIdx], num3D);

                List<float[]> result = new List<float[]>();

                // lineNum과 sampleNum에 따라 2D 형태로 특정 밴드 데이터를 추출
                for (int l = 0; l < lineNum; l++)
                {
                    float[] lineData = new float[sampleNum];
                    for (int s = 0; s < sampleNum; s++)
                    {
                        // BIP 방식 인덱스 계산: 밴드가 가장 안쪽에 있음
                        //lineData[s] = array[(l * sampleNum * bandNum) + (s * bandNum) + bandNumber];

                        int pixelIndex = l * sampleNum + s; // 현재 픽셀의 1D 인덱스
                        lineData[s] = array[pixelIndex * (bandNum + 25) + bandNumber]; // 새로운 인덱스 계산
                    }
                    result.Add(lineData);
                    if (loadingType == LoadingType.Wait) { DevExpressHelper.Loading.Text(null, $"Loading ({((l / (double)lineNum) * 100).ToString("#,###")}%)"); }
                }
                return result;
            }

            LogSingleton.Instance.Log(LogLevel.Warning, LogNumber.ExtractMap.ToInteger(), "Invalid section index");
            throw new Exception("Invalid section index.");
        }
        #endregion
        #region spectrum data (error)
        public List<double> LoadSpectrum(EnviHeaderStruct header, int pixelX, int pixelY)
        {
            return GetSpectrum(header, pixelX, pixelY);
        }

        private List<double> GetSpectrum(EnviHeaderStruct header, int pixelX, int pixelY)
        {
            string mapFilePath = header.file_directory;
            using (BinaryReader mapData = new BinaryReader(File.Open(mapFilePath, FileMode.Open)))
            {
                mapData.BaseStream.Seek(30, SeekOrigin.Begin);
                mapData.ReadBytes(256); // Skip 256 bytes

                ushort[] headerInfo = new ushort[4];
                for (int i = 0; i < headerInfo.Length; i++)
                {
                    headerInfo[i] = mapData.ReadUInt16();
                }
                int numSection = mapData.ReadUInt16();

                // BuildIdxTable을 호출하여 인덱스를 생성합니다.
                var indexTable = new MapExtractor().BuildIdxTable(mapData, numSection);

                // 유효한 섹션 타입(301)을 가진 인덱스를 찾습니다.
                List<int> indices301 = new List<int>();
                for (int idx = 0; idx < numSection; idx++)
                {
                    if (indexTable.Item1[idx] == 301)
                    {
                        indices301.Add(idx);
                    }
                }

                if (indices301.Count == 0)
                {
                    LogSingleton.Instance.Log(LogLevel.Warning, LogNumber.ExtractMap.ToInteger(), "No section with type 301 found");
                    throw new Exception("No section with type 301 found.");
                }

                int targetIdx = indices301[0];

                // num_3d 정의 및 데이터 로드
                int num3D = (int)indexTable.Item3[targetIdx];
                float[] allData = ExtractArrayInfo(mapData, indexTable.Item2[targetIdx], num3D);

                // 좌표 유효성 검사
                if (pixelX < 0 || pixelX >= header.samples || pixelY < 0 || pixelY >= header.lines)
                {
                    LogSingleton.Instance.Log(LogLevel.Warning, LogNumber.ExtractMap.ToInteger(), "The coordinates are invalid");
                    throw new ArgumentOutOfRangeException("The coordinates are invalid."); // 좌표값이 유효하지 않습니다
                }

                // 지정된 좌표에 대한 스펙트럼 데이터 가져오기
                List<double> spectrumData = GetSpectrumData(allData, header, pixelX, pixelY);

                return spectrumData;
            }
        }

        private List<double> GetSpectrumData(float[] allData, EnviHeaderStruct header, int pixelX, int pixelY)
        {
            int pixelIndex = (pixelY * header.samples) + pixelX;

            // 스펙트럼 데이터 리스트 초기화
            List<double> bandSpectrum = new List<double>(header.bands);

            // BIP 방식 인덱스로 각 밴드의 데이터 읽기
            for (int band = 0; band < header.bands; band++)
            {
                bandSpectrum.Add(Convert.ToDouble(allData[pixelIndex * header.bands + band]));
            }

            return bandSpectrum;
        }
        #endregion

        private float[] ExtractArrayInfo(BinaryReader mapData, long position, int totalSamples)
        {
            // Python 코드의 map_data.seek(position + 49 * 4)에 해당하는 부분
            mapData.BaseStream.Seek(position, SeekOrigin.Begin);

            // Python 코드의 num_3d - 49 * 4에 맞춰서 읽기 크기를 조정
            int readLength = totalSamples;
            byte[] buffer = mapData.ReadBytes(readLength);
            float[] rawData = new float[readLength / sizeof(float)];

            Buffer.BlockCopy(buffer, 0, rawData, 0, buffer.Length);

            return rawData;
        }
    }
}
