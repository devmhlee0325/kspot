using DevExpress.XtraEditors;
using KSPOT.Helpers.Database;
using System.Data;

namespace KSPOT.Models
{
    class AddParticleModel
    {
        private SQLiteSingleton instance;
        public struct strParticleInfo
        {
            public strParticleInfo(int dataSeq, int fileSeq, string anlyClsCm, string ptcSeq, string clsNm, string centX, string centY, string size, string area,
                string length, string width, string matchMax, string matchMin, string matchAvg, string point, string pointSeq, string shape, string anlySeq)
            {
                this.dataSeq = dataSeq;
                this.fileSeq = fileSeq;
                this.anlyClsCm = anlyClsCm;
                this.ptcSeq = ptcSeq;
                this.clsNm = clsNm;
                this.centX = centX;
                this.centY = centY;
                this.size = size;
                this.area = area;
                this.length = length;
                this.width = width;
                this.matchMax = matchMax;
                this.matchMin = matchMin;
                this.matchAvg = matchAvg;
                this.point = point;
                this.pointSeq = pointSeq;
                this.shape = shape;
                this.anlySeq = anlySeq;                
            }

            public int dataSeq { get; }
            public int fileSeq { get; }
            public string anlyClsCm { get; }            
            public string ptcSeq { get; }
            public string clsNm { get; }
            public string centX { get; }
            public string centY { get; }
            public string size { get; }
            public string area { get; }
            public string length { get; }
            public string width { get; }
            public string matchMax { get; }
            public string matchMin { get; }
            public string matchAvg { get; }
            public string shape { get; }
            public string point { get; }
            public string pointSeq { get; }
            public string anlySeq { get; }

        }

        public AddParticleModel()
        {
            Setup();
        }

        public void Setup()
        {
            instance = SQLiteSingleton.Instance;
        }

        public DataTable loadMaterialCode()
        {
            string sql = $" SELECT CD, CD_DESC_REP FROM CODE_MASTER WHERE MODULE='MTRL_CLS'"
                       + $"  AND ATTR2 LIKE '%{GlobalVariable.licenseType.ToDescription()}%'";
            var dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public DataTable loadShapeCode()
        {
            string sql = "SELECT CD, CD_DESC_REP FROM CODE_MASTER WHERE MODULE='SHP_TYP' ORDER BY SORT_NO";
            var dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public DataTable loadThreshold(int dataSeq, string anlyClsCm, string anlySeq)
        {
            string sql = " SELECT THRESHOLD FROM DATA_ANALYZE "
           + $" WHERE DATA_SEQ ='{dataSeq}' "
           + $" AND ANLY_CLS_CM ='{anlyClsCm}' "
           + $" AND ANLY_SEQ ='{anlySeq}' "
           + $" AND DEL_YN ='N' ";
            var dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public DataTable InitPtcSeq(int dataSeq, int fileSeq, string anlySeq, string clsNm = "")
        {
            string sql = " SELECT PTC_SEQ FROM PARTICLE "
                       + $" WHERE DATA_SEQ ='{dataSeq}' "
                       + $" AND FILE_SEQ ='{fileSeq}' "
                       + $" AND ANLY_CLS_CM ='{anlySeq}' ";
            if (clsNm != "")
                sql += $" AND CLS_NM ='{clsNm}' ";

            sql += " ORDER BY PTC_SEQ DESC ";
            var dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public DataTable InitResultPtcSeq(int dataSeq, int fileSeq, string anlySeq)
        {
            string sql = " SELECT PTC_SEQ FROM PARTICLE_RESULT " 
                       + $" WHERE DATA_SEQ ='{dataSeq}' "
                       + $" AND FILE_SEQ ='{fileSeq}' "
                       + $" AND ANLY_CLS_CM ='{anlySeq}' "
                       + " ORDER BY PTC_SEQ DESC ";
            var dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }
        public void saveParticleInfo(int dataSeq, int fileSeq, string anlyClsCm, int ptcSeq, string material, string point, string match, string anlySeq)
        {
            string sql = $" INSERT OR REPLACE INTO PARTICLE (DATA_SEQ, FILE_SEQ, ANLY_CLS_CM, PTC_SEQ, CLS_NM, COORDINATES, MATCH, ANLY_SEQ) VALUES("
           + $"  '{dataSeq}',"
           + $"  '{fileSeq}',"
           + $"  '{anlyClsCm}',"
           + $"  '{ptcSeq}',"
           + $"  '{material}',"
           + $"  '({point})',"
           + $"  '{match}',"
           + $"  '{anlySeq}'"
           + $" )";
            instance.SaveQuery(sql);
        }

        public void saveParticleResultInfo(strParticleInfo info)
        {
            string sql = $" INSERT OR REPLACE INTO PARTICLE_RESULT (DATA_SEQ, FILE_SEQ, ANLY_CLS_CM, PTC_SEQ, CLS_NM, CENT_X, CENT_Y, SIZE, AREA, LENGTH, WIDTH, MATCH_MAX, MATCH_MIN, MATCH_AVG, POINT_LOCS, POINT_SEQS, POINT_LOC_REP, SHP_TYP_CM, ANLY_SEQ) VALUES("
                       + $"  '{info.dataSeq}',"
                       + $"  '{info.fileSeq}',"
                       + $"  '{info.anlyClsCm}',"
                       + $"  '{info.ptcSeq}',"
                       + $"  '{info.clsNm}',"
                       + $"  '{info.centX}',"
                       + $"  '{info.centY}',"
                       + $"  '{info.size}',"
                       + $"  '{info.area}',"
                       + $"  '{info.length}',"
                       + $"  '{info.width}',"
                       + $"  '{info.matchMax}',"
                       + $"  '{info.matchMin}',"
                       + $"  '{info.matchAvg}',"
                       + $"  '[({info.point})]',"
                       + $"  '[({info.pointSeq})]',"
                       + $"  '({info.point})',"
                       + $"  '{info.shape}',"
                       + $"  '{info.anlySeq}'"
                       + $" )";
            instance.SaveQuery(sql);
        }
    }
}
