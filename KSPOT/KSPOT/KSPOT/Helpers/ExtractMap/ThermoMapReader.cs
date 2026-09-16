using System;
using System.IO;
using System.Text;
using System.Data;
using System.Linq;
using System.Drawing;

#region class struct
public class Header
{
    public string Identifier { get; set; }
    public string FileID { get; set; }
    public ushort FileType { get; set; }
    public ushort SWVersion { get; set; }
    public ushort NumIndexSections { get; set; }
    public ushort NumSections { get; set; }
    public uint dwTime { get; set; }
    public uint dwExtTime { get; set; }
}

public class SpectralInfo
{
    public uint DataType { get; set; }
    public uint NumSpectralPoints { get; set; }
    public uint XUnits { get; set; }
    public uint YUnits { get; set; }
    public float firstX { get; set; }
    public float lastX { get; set; }
    public float Noise { get; set; }
    public float NumScanPts { get; set; }
    public float FinalPeakPos { get; set; }
    public uint NumScans { get; set; }
    public float InterpPeak { get; set; }
    public uint NumTransformPts { get; set; }
    public uint NumPostPeakPts { get; set; }
    public uint BKGNumScans { get; set; }
    public float BKGGain { get; set; }
    public float ApodID { get; set; }
    public float ApodValue { get; set; }
    public uint Duration { get; set; }
    public float BurstPeakHeight { get; set; }
    public uint PhaseCorrID { get; set; }
    public float LaserFreq { get; set; }
    public float SSP { get; set; }
    public float ApertureRef { get; set; }
    public float Aperture { get; set; }
    public float RamanFreq { get; set; }
    public uint StageX { get; set; }
    public uint StageY { get; set; }
    public uint StageZ { get; set; }
}

public class BenchInfo
{
    public uint BenchID { get; set; }
    public uint DetectorID { get; set; }
    public uint BeamsplitID { get; set; }
    public uint SourceID { get; set; }
    public uint ADBits { get; set; }
    public float HPF { get; set; } // High Pass Frequency
    public float LPF { get; set; } // Low Pass Frequency
    public uint SwitchGainHi { get; set; }
    public uint SwitchGainLo { get; set; }
    public uint SwitchGainP1 { get; set; }
    public float Gain { get; set; } // Detector Gain
    public float MirrorVelocity { get; set; }
    public uint AccessoryID { get; set; }
}

public class MapInfo
{
    public string Title { get; set; } // 맵 제목
    public float StartY { get; set; } // Y 시작 값
    public float EndY { get; set; } // Y 끝 값
    public float BeamSizeY { get; set; } // Y 빔 크기
    public float StartX { get; set; } // X 시작 값
    public float EndX { get; set; } // X 끝 값
    public float BeamSizeX { get; set; } // X 빔 크기
    public int nPointsX { get; set; } // X 포인트 수
    public int nPointsY { get; set; } // Y 포인트 수
    public int nSpectra { get; set; } // 스펙트럼 수

    // 생성자
    public MapInfo()
    {
        Title = string.Empty;
        StartY = 0.0f;
        EndY = 0.0f;
        BeamSizeY = 0.0f;
        StartX = 0.0f;
        EndX = 0.0f;
        BeamSizeX = 0.0f;
        nPointsX = 0;
        nPointsY = 0;
        nSpectra = 0;
    }
}

public class BMPHeader
{
    public string FileType { get; set; }
    public uint FileSize { get; set; }
    public uint PixelDataOffset { get; set; }
    public uint ImageWidth { get; set; }
    public uint ImageHeight { get; set; }
    // 필요한 경우 추가 필드
}

public class MyMapFile
{
    public Header Header { get; set; } // 헤더 정보
    public IndexTable IndexTable { get; set; } // 인덱스 테이블 정보
    public SpectralInfo SpectralInfo { get; set; } // 스펙트럼 정보
    public BenchInfo BenchInfo { get; set; } // 벤치 정보
    public float[,] DataArray { get; set; } // 데이터 배열 정보
    public MapInfo MapInfo { get; set; } // 맵 정보
    public string GroupName { get; set; } // 그룹 이름
    public float[] WaveNumbers { get; set; } // 파장 번호

    // 생성자
    public MyMapFile()
    {
        Header = new Header();
        IndexTable = new IndexTable();
        SpectralInfo = new SpectralInfo();
        BenchInfo = new BenchInfo();
        MapInfo = new MapInfo();
        GroupName = string.Empty;
        WaveNumbers = new float[0]; // 초기화
    }
}
public class IndexTable
{
    public int SectionCount { get; set; } // 섹션의 개수
    public long[] SectionOffset { get; set; } // 각 섹션의 오프셋 배열
    public long[] SectionLength { get; set; } // 각 섹션의 길이 배열

    // 생성자
    public IndexTable()
    {
        SectionCount = 0;
        SectionOffset = new long[0]; // 섹션 오프셋 초기화
        SectionLength = new long[0]; // 섹션 길이 초기화
    }
}
#endregion

#region Header Method
public class ReadMapHeader
{
    /// <summary>
    /// Header 정보를 읽어오는 메서드
    /// </summary>
    /// <param name="reader"></param>
    /// <returns></returns>
    public Header ReadHeader(BinaryReader reader)
    {
        Header header = new Header
        {
            Identifier = Encoding.ASCII.GetString(reader.ReadBytes(30)),
            FileID = Encoding.ASCII.GetString(reader.ReadBytes(256)),
            FileType = reader.ReadUInt16(),
            SWVersion = reader.ReadUInt16(),
            NumIndexSections = reader.ReadUInt16(),
            NumSections = reader.ReadUInt16(),
            dwTime = reader.ReadUInt32(),
            dwExtTime = reader.ReadUInt32()
        };
        return header;
    }

    /// <summary>
    /// Map 파일의 Spec 정보를 읽어오는 메서드
    /// </summary>
    /// <param name="reader"></param>
    /// <param name="offset"></param>
    /// <returns></returns>
    public MapInfo ReadMapSpecs(BinaryReader reader, long offset)
    {
        reader.BaseStream.Seek(offset + 2, SeekOrigin.Begin);
        MapInfo mapInfo = new MapInfo
        {
            Title = Encoding.ASCII.GetString(reader.ReadBytes(36)),
            StartY = reader.ReadSingle(),
            EndY = reader.ReadSingle(),
            BeamSizeY = reader.ReadSingle(),
            StartX = reader.ReadSingle(),
            EndX = reader.ReadSingle(),
            BeamSizeX = reader.ReadSingle()
        };

        mapInfo.nPointsX = CalculatePoints(mapInfo.StartX, mapInfo.EndX, mapInfo.BeamSizeX);
        mapInfo.nPointsY = CalculatePoints(mapInfo.StartY, mapInfo.EndY, mapInfo.BeamSizeY);
        mapInfo.nSpectra = mapInfo.nPointsX * mapInfo.nPointsY;

        reader.ReadSingle(); // skip unwanted data
        return mapInfo;
    }
    private int CalculatePoints(float start, float end, float beamSize)
    {
        return (int)(Math.Round(Math.Abs(start - end) / beamSize) + 1);
    }
}
#endregion
#region Data Method
public class ReadMapData
{
    public float[,] ReadDataArray(BinaryReader reader, MyMapFile myMapFile, int index)
    {
        long sectionOffset = myMapFile.IndexTable.SectionOffset[index] + 49 * 4; // Offset for data
        reader.BaseStream.Seek(sectionOffset, SeekOrigin.Begin);

        // Read the data as single-precision floats
        float[] rawData = reader.ReadSingles((int)(myMapFile.IndexTable.SectionLength[index] / 4));

        // Reshape the raw data into a 2D array
        float[,] dataArray = new float[myMapFile.MapInfo.nSpectra, rawData.Length / myMapFile.MapInfo.nSpectra];

        // Populate the 2D array
        for (int i = 0; i < dataArray.GetLength(0); i++)
        {
            for (int j = 0; j < dataArray.GetLength(1); j++)
            {
                dataArray[i, j] = rawData[i + j * myMapFile.MapInfo.nSpectra];
            }
        }

        // Remove the first 25 rows if necessary
        return RemoveFirstRows(dataArray, 25);
    }

    private float[,] RemoveFirstRows(float[,] array, int rowsToRemove)
    {
        // Create a new array to hold the remaining data
        int newRowCount = array.GetLength(0) - rowsToRemove;
        float[,] newArray = new float[newRowCount, array.GetLength(1)];

        // Copy the remaining data into the new array
        for (int i = rowsToRemove; i < array.GetLength(0); i++)
        {
            for (int j = 0; j < array.GetLength(1); j++)
            {
                newArray[i - rowsToRemove, j] = array[i, j];
            }
        }
        return newArray;
    }
}
#endregion
#region Image Method
public class ReadMapImage
{
    public Bitmap ConvertToBitmap(byte[] imdata)
    {
        // Initialize the BMP header structure
        var bmpHeader = new BMPHeader();
        bmpHeader.FileType = Encoding.ASCII.GetString(imdata.Take(2).ToArray());
        bmpHeader.FileSize = BitConverter.ToUInt32(imdata.Skip(2).Take(4).ToArray(), 0);
        bmpHeader.PixelDataOffset = BitConverter.ToUInt32(imdata.Skip(10).Take(4).ToArray(), 0);
        bmpHeader.ImageWidth = BitConverter.ToUInt32(imdata.Skip(18).Take(4).ToArray(), 0);
        bmpHeader.ImageHeight = BitConverter.ToUInt32(imdata.Skip(22).Take(4).ToArray(), 0);

        // Get pixel data
        byte[] pixelData = imdata.Skip((int)bmpHeader.PixelDataOffset).Take((int)bmpHeader.FileSize - (int)bmpHeader.PixelDataOffset).ToArray();

        // Create a new bitmap
        Bitmap bitmap = new Bitmap((int)bmpHeader.ImageWidth, (int)bmpHeader.ImageHeight);

        // Populate the bitmap with pixel data
        for (int y = 0; y < bitmap.Height; y++)
        {
            for (int x = 0; x < bitmap.Width; x++)
            {
                int pixelIndex = (y * bitmap.Width + x) * 3; // BMP format is BGR
                Color color = Color.FromArgb(pixelData[pixelIndex + 2], pixelData[pixelIndex + 1], pixelData[pixelIndex]);
                bitmap.SetPixel(x, y, color);
            }
        }

        return bitmap;
    }
}
#endregion

#region Extension Method
public static class BinaryReaderExtensions
{
    public static float[] ReadSingles(this BinaryReader reader, int count)
    {
        return Enumerable.Range(0, count).Select(_ => reader.ReadSingle()).ToArray();
    }
}
#endregion