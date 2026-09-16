using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace KSPOT.Helpers.ExtractMap
{
    public class MapImageExtractor
    {
        public float[,,] LoadData(EnviHeaderStruct header)
        {
            return GetVideoImage(header);
        }

        public (int width, int height) GetImageDimensions(string mapFilePath, int samples, int lines, System.Drawing.Size pixelSize)
        {
            using (FileStream fs = new FileStream(mapFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (BinaryReader mapData = new BinaryReader(fs))
            {
                // 헤더 처리 및 인덱스 테이블 빌드
                mapData.BaseStream.Seek(30, SeekOrigin.Begin);
                mapData.ReadBytes(256); // 헤더 데이터 스킵
                mapData.ReadBytes(8);   // 추가 데이터 스킵

                int numSection = mapData.ReadUInt16();
                var indexTable = new MapExtractor().BuildIdxTable(mapData, numSection);
                var (_, sectionOffset, sectionLength, _, _, _) = indexTable;

                List<Tuple<int, int>> imageDimensions = new List<Tuple<int, int>>();

                // 유효한 BMP 섹션 찾기
                for (int i = 0; i < sectionLength.Length; i++)
                {
                    if (sectionLength[i] == 14460) // 유효한 섹션 확인
                    {
                        int position = (int)sectionOffset[i];
                        mapData.BaseStream.Seek(position + 4, SeekOrigin.Begin);

                        // BMP 데이터에서 크기 추출
                        byte[] bmpData = mapData.ReadBytes((int)sectionLength[i]);
                        int width = BitConverter.ToInt32(bmpData, 18);
                        int height = BitConverter.ToInt32(bmpData, 22);

                        imageDimensions.Add(new Tuple<int, int>(width, height));
                    }
                }

                if (imageDimensions.Count == 0)
                {
                    LogSingleton.Instance.Log(LogLevel.Info, LogNumber.ExtractMap.ToInteger(), "No valid BMP section found in the Map file");
                    //throw new Exception("No valid BMP section found in the Map file.");
                    return (samples, lines);
                }

                // FindClosestComb을 사용하여 적절한 조합 계산
                //var closestComb = FindClosestComb(imageDimensions.Count, imageDimensions[0].Item1, imageDimensions[0].Item2, pixelSize);
                var closestComb = FindClosestComb(imageDimensions.Count, samples, lines, pixelSize);

                // 최종 width와 height 계산
                int finalWidth = imageDimensions[0].Item1 * closestComb.Item2;
                int finalHeight = imageDimensions[0].Item2 * closestComb.Item1;

                return (finalWidth, finalHeight);
            }
        }

        private float[,,] GetVideoImage(EnviHeaderStruct header)
        {
            string mapFilePath = header.file_directory;
            using (FileStream fs = new FileStream(mapFilePath, FileMode.Open, FileAccess.Read))
            using (BinaryReader mapData = new BinaryReader(fs))
            {
                // 헤더 부분을 읽어와 필요한 정보 추출
                mapData.BaseStream.Seek(30, SeekOrigin.Begin);
                mapData.ReadBytes(256); // 일부 헤더 데이터를 스킵
                mapData.ReadBytes(8);   // 추가 데이터 스킵
                int numSection = mapData.ReadUInt16();

                // 인덱스 테이블 빌드
                var indexTable = new MapExtractor().BuildIdxTable(mapData, numSection);

                // ImgData를 불러오기
                System.Drawing.Size pixelSize = new System.Drawing.Size((int)(header.pixel_x * 1000000), (int)(header.pixel_y * 1000000));
                return GetImgData(header.samples, header.lines, header.bands, pixelSize, mapData, indexTable);
            }
        }

        private float[,,] GetImgData(int sampleNum, int lineNum, int bandNum, System.Drawing.Size pixelSize, BinaryReader mapData, Tuple<ushort[], uint[], uint[], uint[], uint[], int> indexTable)
        {
            var (_, sectionOffset, sectionLength, _, _, _) = indexTable;

            List<float[,,]> images = new List<float[,,]>();
            for (int i = 0; i < sectionLength.Length; i++)
            {
                if (sectionLength[i] == 14460)
                {
                    images.Add(ExtractVideoImg(mapData, (int)sectionOffset[i], (int)sectionLength[i]));
                }
            }

            int rows = lineNum <= sampleNum ? sampleNum : lineNum;
            int cols = lineNum <= sampleNum ? lineNum : sampleNum;

            var closestComb = FindClosestComb(images.Count, sampleNum, lineNum, pixelSize);
            if (closestComb == null)
            {
                LogSingleton.Instance.Log(LogLevel.Info, LogNumber.ExtractMap.ToInteger(), "Could not find closest combination for restructuring images");
                throw new Exception("Could not find closest combination for restructuring images.");
            }

            float[,,] restructedImage = RestructVideoImg(images, closestComb.Item1, closestComb.Item2);
            return restructedImage;
        }

        private float[,,] ExtractVideoImg(BinaryReader mapData, int position, int length)
        {
            mapData.BaseStream.Seek(position + 4, SeekOrigin.Begin);
            byte[] bmpData = mapData.ReadBytes(length);

            int pixelOffset = BitConverter.ToInt32(bmpData, 10);
            int imWidth = BitConverter.ToInt32(bmpData, 18);
            int imHeight = BitConverter.ToInt32(bmpData, 22);

            int imWidthPadded = (int)Math.Ceiling((imWidth * 3) / 4.0) * 4;

            float[,,] image = new float[imHeight, imWidth, 3];

            for (int r = 0; r < imHeight; r++)
            {
                for (int c = 0; c < imWidth; c++)
                {
                    int index = pixelOffset + r * imWidthPadded + c * 3;
                    image[r, c, 0] = bmpData[index];     // R
                    image[r, c, 1] = bmpData[index + 1]; // G
                    image[r, c, 2] = bmpData[index + 2]; // B
                }
            }
            return image;
        }

        private Tuple<int, int> FindClosestComb(int numImages, int sampleNum, int lineNum, System.Drawing.Size pixelSize)
        {
            List<Tuple<int, int>> factors = new List<Tuple<int, int>>();

            // 모든 약수 조합을 찾기
            for (int i = 1; i <= Math.Sqrt(numImages); i++)
            {
                if (numImages % i == 0)
                {
                    factors.Add(new Tuple<int, int>(i, numImages / i));
                    if (i != numImages / i) // 동일한 경우를 피함
                    {
                        factors.Add(new Tuple<int, int>(numImages / i, i));
                    }
                }
            }

            // mat의 목표 비율
            float targetRatio = (float)sampleNum / (float)lineNum;

            // 각 조각의 크기는 pieceSize에서 고정된 크기(예: 80x60)로 사용
            float pieceWidth = 80f + 2f; // 조각의 가로 margin 1px 적용
            float pieceHeight = 60f + 2f; // 조각의 세로 margin 1px 적용

            Tuple<int, int> closestComb = null;
            float minDiff = float.MaxValue;

            foreach (var factor in factors)
            {
                int rows = factor.Item1;
                int cols = factor.Item2;

                // 현재 조합이 만들어내는 실제 크기
                float combWidth = cols * pieceWidth;
                float combHeight = rows * pieceHeight;
                float combRatio = combWidth / combHeight;

                // row와 col의 차이 계산
                float diff = Math.Abs(combRatio - targetRatio);
                if (diff < minDiff)
                {
                    minDiff = diff;
                    closestComb = new Tuple<int, int>(rows, cols);
                }
            }

            return closestComb;
        }

        private float[,,] RestructVideoImg(List<float[,,]> images, int rows, int cols)
        {
            int imgHeight = images[0].GetLength(0);
            int imgWidth = images[0].GetLength(1);
            float[,,] restructedImage = new float[rows * imgHeight, cols * imgWidth, 3];

            for (int i = 0; i < images.Count; i++)
            {
                int row = i / cols;
                int col = i % cols;

                int startRow = row * imgHeight;
                int startCol = col * imgWidth;

                for (int r = 0; r < imgHeight; r++)
                {
                    for (int c = 0; c < imgWidth; c++)
                    {
                        for (int ch = 0; ch < 3; ch++)
                        {
                            restructedImage[startRow + r, startCol + c, ch] = images[i][r, c, ch];
                        }
                    }
                }
            }
            return restructedImage;
        }
    }

}
