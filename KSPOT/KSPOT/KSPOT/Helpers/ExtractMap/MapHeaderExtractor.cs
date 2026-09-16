using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.ComponentModel;
using System.Reflection;
using KSPOT.Models;

namespace KSPOT.Helpers.ExtractMap
{
    public enum MapUnitX
    {
        [Description("Wavenumbers (cm-1)")] Wavenumbers = 1,
        [Description("Raman Shift (cm-1)")] RamanShift = 32,
    }
    public enum MapUnitY
    {
        [Description("Absorbance")] Absorbance = 17,
        [Description("%Transmittance")] Transmittance = 16,
        [Description("Reflectance (%)")] Reflectance = 11,
        [Description("Raman Signal (CPS)")] RamanSignal = 31,
    }

    public class MapHeaderExtractor
    {
        public EnviHeaderStruct LoadData(string mapFilePath)
        {
            using (var fileStream = new FileStream(mapFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var mapData = new BinaryReader(fileStream))
            {
                int numSection = GetNumSections(mapData);
                var indexTable = BuildIdxTable(mapData, numSection);
                var (hdrInfo, hdrContent) = GetHdrData(mapData, mapFilePath, indexTable);
                // 필요한 경우 hdrContent를 파일로 저장하거나 다른 작업 수행
                return hdrInfo;
            }
        }

        private int GetNumSections(BinaryReader mapData)
        {
            // 아래 python 코드 참고
            // num_section = int(np.frombuffer(map_data.read(2), dtype=np.uint16)[0])
            mapData.BaseStream.Seek(0, SeekOrigin.Begin); // 파일의 시작으로 이동
            return (int)mapData.ReadUInt16(); // 첫 2바이트를 읽어 섹션 수 반환
        }

        private (EnviHeaderStruct, string) GetHdrData(BinaryReader mapData, string mapFilePath, (ushort[], long[], uint[], uint[], uint[], int) indexTable)
        {
            var sectionOffset = indexTable.Item2;
            int numSection = indexTable.Item6;

            EnviHeaderStruct hdrInfo = new EnviHeaderStruct();

            hdrInfo.file_name = Path.GetFileNameWithoutExtension(mapFilePath);
            hdrInfo.file_directory = mapFilePath;

            if (numSection > 0)
            {
                ExtractSpectralInfo(mapData, sectionOffset[0], ref hdrInfo);
            }

            if (numSection > 4)
            {
                ExtractPositionInfo(mapData, sectionOffset[4], ref hdrInfo);
            }

            string hdrContent = WriteHdrFile(ref hdrInfo);
            return (hdrInfo, hdrContent);
        }

        private void ExtractSpectralInfo(BinaryReader mapData, long position, ref EnviHeaderStruct hdrInfo)
        {
            mapData.BaseStream.Seek(position, SeekOrigin.Begin);

            uint data_type = mapData.ReadUInt32();
            uint bandCount = mapData.ReadUInt32();
            int xUnit = mapData.ReadInt32();
            int yUnit = mapData.ReadInt32();

            // X-Unit 매핑
            if (!Enum.IsDefined(typeof(MapUnitX), xUnit))
            {
                LogSingleton.Instance.Log(LogLevel.Warning, LogNumber.ExtractMap.ToInteger(), $"X-Unit '{xUnit}' is not mapped");
                throw new Exception($"X-Unit '{xUnit}' is not mapped.");
            }
            string xUnitStr = ((MapUnitX)xUnit).ToDescription();

            // Y-Unit 매핑
            if (!Enum.IsDefined(typeof(MapUnitY), yUnit))
            {
                LogSingleton.Instance.Log(LogLevel.Warning, LogNumber.ExtractMap.ToInteger(), $"Y-Unit '{yUnit}' is not mapped");
                throw new Exception($"Y-Unit '{yUnit}' is not mapped.");
            }
            string yUnitStr = ((MapUnitY)yUnit).ToDescription();

            float firstWavelength = mapData.ReadSingle();
            float lastWavelength = mapData.ReadSingle();

            mapData.BaseStream.Seek(68, SeekOrigin.Current); // Skip 68 bytes
            mapData.ReadBytes(12); // Skip additional 12 bytes

            hdrInfo.data_type = sizeof(float);
            hdrInfo.bands = (int)bandCount;
            hdrInfo.wavelength = new double[bandCount];
            for (int i = 0; i < bandCount; i++)
            {
                hdrInfo.wavelength[i] = firstWavelength + (i * (lastWavelength - firstWavelength) / (bandCount - 1));
            }

            // Spectrum 관련
            hdrInfo.wavelength_units = xUnitStr;
            hdrInfo.zplot_type = yUnitStr;
        }

        private void ExtractPositionInfo(BinaryReader mapData, long position, ref EnviHeaderStruct hdrInfo)
        {
            mapData.BaseStream.Seek(position + 66, SeekOrigin.Begin);

            float yStart = mapData.ReadSingle();
            float yEnd = mapData.ReadSingle();
            float yRes = mapData.ReadSingle();
            float xStart = mapData.ReadSingle();
            float xEnd = mapData.ReadSingle();
            float xRes = mapData.ReadSingle();

            hdrInfo.pixel_x = (double)xRes / (1000f * 1000f);
            hdrInfo.pixel_y = (double)yRes / (1000f * 1000f);
            //hdrInfo.pixel_size = $"{{{hdrInfo.pixel_x:F8}, {hdrInfo.pixel_x:F8}}}";
            //hdrInfo.pixel_size = string.Format("{{{0:F8}, {0:F8}}}", hdrInfo.pixel_x);
            hdrInfo.pixel_size = "{" + hdrInfo.pixel_x.ToString("F8") + ", " + hdrInfo.pixel_x.ToString("F8") + "}";

            hdrInfo.start_x = xStart; //Math.Round(xStart, 2);
            hdrInfo.end_x = xEnd;
            hdrInfo.start_y = yStart; //Math.Round(yStart, 2);
            hdrInfo.end_y = yEnd;

            hdrInfo.samples = (int)Math.Round(Math.Abs(xStart - xEnd) / xRes) + 1;
            hdrInfo.lines = (int)Math.Round(Math.Abs(yStart - yEnd) / yRes) + 1;

            // 이미지 사이즈 적용
            string valResolution = new PreferenceModel().loadPreferenceData(PreferenceModel.MatImage.Module, PreferenceModel.MatImage.Resolution, PreferenceModel.MatImage.Resolution_High.ToString());
            double ratio = Convert.ToDouble(valResolution);

            // 임시 적용
            // 사유1: zoom move 계수 적용 안됨
            // 사유2: particle 선택 시 좌표 적용 안됨
            //double ratio = 0;
            System.Drawing.Size pixelSize = new System.Drawing.Size((int)(hdrInfo.pixel_x * 1000000), (int)(hdrInfo.pixel_y * 1000000));
            var (map_width, map_height) = new ExtractMap.MapImageExtractor().GetImageDimensions(hdrInfo.file_directory, hdrInfo.samples, hdrInfo.lines, pixelSize);
            int target_width = (int)(((1 - ratio) * hdrInfo.samples) + (ratio * map_width));
            int target_height = (int)(((1 - ratio) * hdrInfo.lines) + (ratio * map_height));
            hdrInfo.image_width = target_width;
            hdrInfo.image_height = target_height;
        }

        private (ushort[], long[], uint[], uint[], uint[], int) BuildIdxTable(BinaryReader mapData, int numSection)
        {
            mapData.BaseStream.Seek(304, SeekOrigin.Begin); // 시작 위치로 이동
            ushort[] sectionType = new ushort[numSection];
            long[] sectionOffset = new long[numSection];
            uint[] sectionLength = new uint[numSection];
            uint[] sectionIdxUnsigned = new uint[numSection];
            uint[] sectionLong = new uint[numSection];

            for (int i = 0; i < numSection; i++)
            {
                sectionType[i] = mapData.ReadUInt16();
                sectionOffset[i] = mapData.ReadUInt32();
                mapData.ReadUInt32(); // Skip one value
                sectionLength[i] = mapData.ReadUInt32();
                sectionIdxUnsigned[i] = mapData.ReadUInt32();
                sectionLong[i] = mapData.ReadUInt32();
            }

            return (sectionType, sectionOffset, sectionLength, sectionIdxUnsigned, sectionLong, numSection);
        }

        private string WriteHdrFile(ref EnviHeaderStruct hdrInfo)
        {
            //double pixelSize = (double)hdrInfo.pixel_x * (1000 * 1000); // pixel size in meters
            //hdrInfo.description = $"Pixel {hdrInfo.pixel_x}, XPos={hdrInfo.start_x}, YPos={hdrInfo.start_y}, "
            //                    + $"X={hdrInfo.start_x}, Y={hdrInfo.start_y}";
            //System.Drawing.Size pixelSize = new System.Drawing.Size((int)(hdrInfo.pixel_x * 1000000), (int)(hdrInfo.pixel_y * 1000000));
            double pixelSizeX = hdrInfo.pixel_x * 1000000;
            double pixelSizeY = hdrInfo.pixel_y * 1000000;
            hdrInfo.description = $"Pixel=[{pixelSizeX},{pixelSizeY}], "
                                + $"XPos={FormatSignificantFigures(hdrInfo.start_x, 7)}, "
                                + $"YPos={FormatSignificantFigures(hdrInfo.start_y, 7)}, "
                                + $"X={FormatSignificantFigures(hdrInfo.start_x, 7)}, "
                                + $"Y={FormatSignificantFigures(hdrInfo.start_y, 7)}";

            StringBuilder hdrContent = new StringBuilder();
            hdrContent.AppendLine("ENVI");
            hdrContent.AppendLine($"description = {{{hdrInfo.description}}}");
            hdrContent.AppendLine("byte order = 0");
            hdrContent.AppendLine($"samples = {hdrInfo.samples}");
            hdrContent.AppendLine($"lines = {hdrInfo.lines}");
            hdrContent.AppendLine($"bands = {hdrInfo.bands}");
            hdrContent.AppendLine("header offset = 0");
            hdrContent.AppendLine("data type = 0");
            hdrContent.AppendLine("interleave = bip");
            hdrContent.AppendLine($"z plot titles = {{{hdrInfo.wavelength_units}}}");
            hdrContent.AppendLine($"pixel size = {{{pixelSizeX:F8}, {pixelSizeY:F8}}}");
            hdrContent.AppendLine($"wavelength = {{{string.Join(", ", hdrInfo.wavelength)}}}");

            return hdrContent.ToString();
        }

        // 유효숫자 구하는 함수
        public static string FormatSignificantFigures(double value, int significantDigits)
        {
            if (value == 0)
                return "0"; // or return "0.00000" if you want a consistent output

            double scale = Math.Pow(10, significantDigits - Math.Floor(Math.Log10(Math.Abs(value))) - 1);
            double roundedValue = Math.Round(value * scale) / scale;

            return roundedValue.ToString("G" + significantDigits); // "G" 포맷 사용
        }
    }
}
