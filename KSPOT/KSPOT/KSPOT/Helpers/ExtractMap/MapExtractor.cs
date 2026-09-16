using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace KSPOT.Helpers.ExtractMap
{
    public class MapExtractor
    {
        public Tuple<ushort[], uint[], uint[], uint[], uint[], int> BuildIdxTable(BinaryReader mapData, int numSection)
        {
            mapData.BaseStream.Seek(304, SeekOrigin.Begin);

            ushort[] sectionType = new ushort[numSection];
            uint[] sectionOffset = new uint[numSection];
            uint[] sectionLength = new uint[numSection];
            uint[] sectionIdxUnsigned = new uint[numSection];
            uint[] sectionLong = new uint[numSection];

            for (int i = 0; i < numSection; i++)
            {
                sectionType[i] = mapData.ReadUInt16();
                sectionOffset[i] = mapData.ReadUInt32();
                mapData.ReadUInt32();  // 필요 없는 데이터
                sectionLength[i] = mapData.ReadUInt32();
                sectionIdxUnsigned[i] = mapData.ReadUInt32();
                sectionLong[i] = mapData.ReadUInt32();
            }

            return Tuple.Create(sectionType, sectionOffset, sectionLength, sectionIdxUnsigned, sectionLong, numSection);
        }
    }
}
