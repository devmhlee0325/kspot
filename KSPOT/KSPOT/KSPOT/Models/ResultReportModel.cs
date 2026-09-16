using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using KSPOT.Helpers;
using KSPOT.Helpers.Database;

namespace KSPOT.Models
{
    class ResultReportModel
    {
        private SQLiteSingleton instance;

        //private string[] _fileSeqs = new string[] { };
        private string _fileSeqInQuery = string.Empty;

        public ResultReportModel()
        {
            Setup();
            initializeFileSeq();
        }

        public void Setup()
        {
            instance = SQLiteSingleton.Instance;
        }

        private void initializeFileSeq()
        {
            // 변수 초기화
            _fileSeqInQuery = "";

            var dt = loadFileList();
            for (int row = 0; row < dt.Rows.Count; row++)
            {
                _fileSeqInQuery += $"'{dt.Rows[row]["FILE_SEQ"]}',";
            }
            _fileSeqInQuery = _fileSeqInQuery.Substring(0, _fileSeqInQuery.Length - (",").Length);
        }

        public void initializeFileSeq(string[] fileSeqList)
        {
            // 변수 초기화
            _fileSeqInQuery = "";

            for(int cnt = 0; cnt < fileSeqList.Length; cnt++)
            {
                _fileSeqInQuery += $"'{fileSeqList[cnt]}',";
            }
            _fileSeqInQuery = _fileSeqInQuery.Substring(0, _fileSeqInQuery.Length - (",").Length);
        }

        #region Load Query
        public System.Data.DataTable loadReportCover(string anlySeq, AnalyzeType analyzeType, string[] fileSeqList)
        {
            if (fileSeqList != null)
                initializeFileSeq(fileSeqList);

            // file 관련 SubQuery
            string subQuery_File = fileSeqList == null ? "" : $" AND FILE_SEQ IN ({_fileSeqInQuery})";

            // particle 관련 SubQuery
            string subQuery_EditParticle = new Models.AnalysisResultDetectedModel().loadParticleMergeCondition(analyzeType, Convert.ToInt32(GlobalVariable.dataSeq), null, anlySeq);

            // 쿼리문 작성
            string sql = $" SELECT DATA_NM, PROJ_NM, THRESHOLD, FILE_CNT, PARTICLE_CNT,"
                       + $"  (CASE WHEN CATE_NM IS NULL THEN '' ELSE CATE_NM END) AS ITEM_CLS_NM"
                       + $" FROM ("
                       + $"  SELECT DATA_NM,"
                       + $"   (SELECT PROJ_NM FROM PROJECT WHERE PROJ_SEQ=D.PROJ_SEQ) AS PROJ_NM,"
                       + $"   DA.THRESHOLD,"
                       + $"   (SELECT COUNT(*) FROM FILE WHERE DATA_SEQ=D.DATA_SEQ {subQuery_File} AND DEL_YN='N') AS FILE_CNT,"
                       + $"   (SELECT COUNT(*) FROM PARTICLE_RESULT WHERE DATA_SEQ=D.DATA_SEQ AND ANLY_SEQ=DA.ANLY_SEQ AND ANLY_CLS_CM=DA.ANLY_CLS_CM {subQuery_File} {subQuery_EditParticle}) AS PARTICLE_CNT,"
                       + $"   (SELECT CATE_NM FROM DATA_CATEGORY WHERE PROJ_SEQ=D.PROJ_SEQ AND CATE_SEQ=D.CATE_SEQ AND DEL_YN='N') AS CATE_NM"
                       + $"  FROM DATA D"
                       + $"  LEFT OUTER JOIN DATA_ANALYZE DA ON D.DATA_SEQ=DA.DATA_SEQ"
                       + $"  LEFT OUTER JOIN PROJECT P ON D.PROJ_SEQ=P.PROJ_SEQ"
                       + $"  WHERE D.DATA_SEQ='{GlobalVariable.dataSeq}' AND DA.ANLY_SEQ='{anlySeq}' AND DA.ANLY_CLS_CM='{analyzeType.ToDescription()}'"
                       + $" )";
            return (System.Data.DataTable)instance.LoadQuery(sql);
        }

        public System.Data.DataTable loadFileList()
        {
            //string sql = $"SELECT * FROM FILE WHERE DATA_SEQ = '{GlobalVariable.dataSeq}' AND DEL_YN = 'N'";
            string subQuery = _fileSeqInQuery == "" ? _fileSeqInQuery : $" AND FILE_SEQ IN ({_fileSeqInQuery})";
            string sql = $"SELECT * FROM FILE WHERE DATA_SEQ = '{GlobalVariable.dataSeq}' AND DEL_YN = 'N' {subQuery}"
                       + $"ORDER BY SORT_NO";
            return (System.Data.DataTable)instance.LoadQuery(sql);
        }

        private string sql_Library = string.Empty;
        public System.Data.DataTable loadIdentifiedLibrary(string anlySeq, AnalyzeType analyzeType)
        {
            string subQuery_EditParticle = new Models.AnalysisResultDetectedModel().loadParticleMergeCondition(analyzeType, Convert.ToInt32(GlobalVariable.dataSeq), null, anlySeq);
            sql_Library = $" WITH CLS_LIST AS("
                        + $"  SELECT ROWID, UPPER(CLS_NM) AS CLS_NM,"
                        + $"   (SELECT CD_DESC_EN FROM CODE_MASTER CM WHERE CM.MODULE='MTRL_CLS' AND CM.CD=UPPER(CLS_NM)) CLS_FULLNM,"
                        + $"   AVG(MATCH_AVG) AvgMatch, "
                        + $"   (SELECT AVG(PR.AREA)*COUNT(UPPER(PR.CLS_NM))/SUM(AREA) FROM PARTICLE_RESULT WHERE DATA_SEQ=PR.DATA_SEQ AND ANLY_SEQ=PR.ANLY_SEQ AND ANLY_CLS_CM=PR.ANLY_CLS_CM AND FILE_SEQ=PR.FILE_SEQ) AvgArea, "
                        + $"   COUNT(UPPER(CLS_NM)) CntClass,"
                        + $"   (SELECT ATTR1 FROM CODE_MASTER CM WHERE CM.MODULE='MTRL_CLS' AND CM.CD=UPPER(CLS_NM)) HexCode"
                        + $"  FROM PARTICLE_RESULT PR"
                        + $"  WHERE DATA_SEQ='{GlobalVariable.dataSeq}' AND ANLY_SEQ='{anlySeq}' AND ANLY_CLS_CM='{analyzeType.ToDescription()}' AND FILE_SEQ IN ({_fileSeqInQuery}) {subQuery_EditParticle}"
                        + $"  GROUP BY UPPER(CLS_NM)"
                        + $" )"
                        + $" SELECT (SELECT COUNT(*) FROM CLS_LIST T2 WHERE T2.ROWID <= T1.ROWID) AS row_number," // CID#
                        + $"  UPPER(CLS_NM) AS CLS_NM," // Identified Component Name
                        + $"  CLS_FULLNM," // Identified Component Name
                        + $"  ROUND(AvgMatch*100,2) AS AvgMatch," // Match %
                        + $"  ROUND(AvgArea*100,2) AS AvgArea," // Area %
                        + $"  CntClass," // # of Particles
                        + $"  HexCode" // Color
                        + $" FROM CLS_LIST T1 ORDER BY row_number";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql_Library);
            return dt;
        }

        public System.Data.DataTable loadCollectedSpectra(string anlySeq, AnalyzeType analyzeType, string materialName = "")
        {
            string subQuery_EditParticle = new Models.AnalysisResultDetectedModel().loadParticleMergeCondition(analyzeType, Convert.ToInt32(GlobalVariable.dataSeq), null, anlySeq);
            string sql = $" SELECT NULL," // ID#
                       + $"  'X='||ROUND(CENT_X, 1)||',Y='||ROUND(CENT_Y, 1) AS COORDINATES," // #Particle/Spectrum Position
                       + $"  (SELECT T1.ROW_NUMBER FROM ({sql_Library}) T1 WHERE UPPER(CLS_NM)=UPPER(PR.CLS_NM)) AS CID," // CID
                       + $"  (SELECT CD_DESC_EN FROM CODE_MASTER WHERE MODULE='MTRL_CLS' AND CD=UPPER(PR.CLS_NM)) AS CLS_NM," // Identified Component Name
                       + $"  ROUND(MATCH_AVG*100, 2)," // Match(%)
                       + $"  ROUND(AREA, 0)," // Area(㎛)
                       + $"  ROUND(LENGTH, 2)," // Length(㎛)
                       + $"  ROUND(WIDTH, 2)," // Width(㎛)
                       + $"  (CASE WHEN PR.SHP_TYP_CM IS NULL THEN (SELECT CD_DESC_EN FROM CODE_MASTER WHERE MODULE='SHP_TYP' AND CD='UNK')"
                       + $"   ELSE (SELECT CD_DESC_EN FROM CODE_MASTER CM WHERE CM.MODULE='SHP_TYP' AND CM.CD=PR.SHP_TYP_CM) END) AS SHP_TYP_NM" // Shape
                       + $" FROM PARTICLE_RESULT PR WHERE 1=1"
                       + $"  AND DATA_SEQ = '{GlobalVariable.dataSeq}'"
                       + $"  AND ANLY_SEQ = '{anlySeq}'"
                       + $"  AND ANLY_CLS_CM = '{analyzeType.ToDescription()}'"
                       + $"  AND FILE_SEQ IN ({_fileSeqInQuery})"
                       + $"  {subQuery_EditParticle}";
            if (!string.IsNullOrEmpty(materialName))
                sql += $" AND CLS_NM = '{materialName}'";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public System.Data.DataTable loadDistributionList(string anlySeq, AnalyzeType analyzeType, int range = 100)
        {
            string subQuery_EditParticle = new Models.AnalysisResultDetectedModel().loadParticleMergeCondition(analyzeType, Convert.ToInt32(GlobalVariable.dataSeq), null, anlySeq);
            /*
            string sql = $" WITH BucketData AS ("
                       + $"  SELECT"
                       + $"   1 + ({range} * (bucket - 1)) AS range_start,"
                       + $"   {range} * bucket AS range_end,"
                       + $"   (SELECT CD_DESC_EN FROM CODE_MASTER CM WHERE CM.MODULE='MTRL_CLS' AND CM.CD=UPPER(CLS_NM)) AS CLS_NM,"
                       + $"   COUNT(*) AS count"
                       + $"  FROM PARTICLE_RESULT"
                       + $"  CLOSS JOIN (SELECT 1 AS bucket UNION SELECT 2 UNION SELECT 3 UNION SELECT 4 UNION SELECT 5 UNION SELECT 6 UNION SELECT 7 UNION SELECT 8 UNION SELECT 9 UNION SELECT 10) AS bucket_data"
                       + $"  WHERE LENGTH > (range_start - 1) AND LENGTH <= range_end"
                       + $"   AND DATA_SEQ='{GlobalVariable.dataSeq}' AND ANLY_SEQ='{anlySeq}' AND ANLY_CLS_CM='{analyzeType.ToDescription()}' AND FILE_SEQ IN ({_fileSeqInQuery}) {subQuery_EditParticle}"
                       + $"  GROUP BY range_start, range_end, UPPER(CLS_NM)"
                       + $" )"
                       + $" SELECT NULL, "
                       + $"  range_start || '-' || range_end as range,"
                       + $"  CLS_NM,"
                       + $"  COALESCE(count, 0) AS count"
                       + $" FROM BucketData"
                       + $" ORDER BY range_start, range_end, CLS_NM";*/
            /*
            string sql = $" WITH BucketData AS ("
                       + $"  SELECT"
                       + $"   1 + ({range} * (bucket - 1)) AS range_start,"
                       + $"   {range} * bucket AS range_end,"
                       + $"   (SELECT CD_DESC_EN FROM CODE_MASTER CM WHERE CM.MODULE='MTRL_CLS' AND CM.CD=UPPER(CLS_NM)) AS CLS_NM,"
                       + $"   COUNT(*) AS count"
                       + $"  FROM PARTICLE_RESULT"
                       + $"  CLOSS JOIN (SELECT 0 AS bucket UNION SELECT 1 UNION SELECT 2 UNION SELECT 3 UNION SELECT 4 UNION SELECT 5 UNION SELECT 6 UNION SELECT 7 UNION SELECT 8 UNION SELECT 9 UNION SELECT 10) AS bucket_data"
                       + $"  WHERE LENGTH > (range_start - 1) AND LENGTH <= range_end"
                       + $"   AND DATA_SEQ='{GlobalVariable.dataSeq}' AND ANLY_SEQ='{anlySeq}' AND ANLY_CLS_CM='{analyzeType.ToDescription()}' AND FILE_SEQ IN ({_fileSeqInQuery}) {subQuery_EditParticle}"
                       + $"  GROUP BY range_start, range_end, UPPER(CLS_NM)"
                       + $" )"
                       + $" SELECT NULL, "
                       + $"  (CASE WHEN range_start=0 OR range_end=0 THEN 'Unknown' ELSE range_start || '-' || range_end END) as range,"
                       + $"  CLS_NM,"
                       + $"  COALESCE(count, 0) AS count"
                       + $" FROM BucketData"
                       + $" ORDER BY range_start, range_end, CLS_NM";*/

            // max range load
            string sql_range = $" SELECT MAX(LENGTH) FROM PARTICLE_RESULT"
                             + $" WHERE DATA_SEQ='{GlobalVariable.dataSeq}' AND ANLY_SEQ='{anlySeq}' AND ANLY_CLS_CM='{analyzeType.ToDescription()}' AND FILE_SEQ IN ({_fileSeqInQuery}) {subQuery_EditParticle}";
            var dt_range = (System.Data.DataTable)instance.LoadQuery(sql_range);
            double.TryParse(dt_range.Rows[0][0].ToString(), out double max_length);

            // distribution list
            string sql = $" WITH BucketData AS ("
                       + $"  SELECT"
                       + $"   1 + ({range} * (bucket - 1)) AS range_start,"
                       + $"   {range} * bucket AS range_end,"
                       + $"   (SELECT CD_DESC_EN FROM CODE_MASTER CM WHERE CM.MODULE='MTRL_CLS' AND CM.CD=UPPER(CLS_NM)) AS CLS_NM,"
                       + $"   COUNT(*) AS count"
                       + $"  FROM PARTICLE_RESULT"
                       + $"  CLOSS JOIN (SELECT 0 AS bucket UNION";
            int num = 0;
            while (num * range < max_length)
            {
                num++;
                sql += $" SELECT {num} UNION";
            }
            sql = sql.Substring(0, sql.Length - "UNION".Length);
            sql += $"  ) AS bucket_data"
                 + $"  WHERE LENGTH > (range_start - 1) AND LENGTH <= range_end"
                 + $"   AND DATA_SEQ='{GlobalVariable.dataSeq}' AND ANLY_SEQ='{anlySeq}' AND ANLY_CLS_CM='{analyzeType.ToDescription()}' AND FILE_SEQ IN ({_fileSeqInQuery}) {subQuery_EditParticle}"
                 + $"  GROUP BY range_start, range_end, UPPER(CLS_NM)"
                 + $" )"
                 + $" SELECT NULL, "
                 + $"  (CASE WHEN range_start=0 OR range_end=0 THEN 'Unknown' ELSE range_start || '-' || range_end END) as range,"
                 + $"  CLS_NM,"
                 + $"  COALESCE(count, 0) AS count"
                 + $" FROM BucketData"
                 + $" ORDER BY range_start, range_end, CLS_NM";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public System.Data.DataTable loadMaterialList(string anlySeq, AnalyzeType analyzeType)
        {
            string subQuery_EditParticle = new Models.AnalysisResultDetectedModel().loadParticleMergeCondition(analyzeType, Convert.ToInt32(GlobalVariable.dataSeq), null, anlySeq);
            string sql = $" SELECT CLS_NM FROM PARTICLE_RESULT WHERE 1=1"
                       + $"  AND DATA_SEQ = '{GlobalVariable.dataSeq}'"
                       + $"  AND ANLY_SEQ = '{anlySeq}'"
                       + $"  AND ANLY_CLS_CM = '{analyzeType.ToDescription()}'"
                       + $"  AND FILE_SEQ IN ({_fileSeqInQuery})"
                       + $"  {subQuery_EditParticle}"
                       + $" GROUP BY CLS_NM";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public System.Data.DataTable loadStandardSpectrum(string materialName)
        {
            string sql = $" SELECT POS_X, POS_Y FROM LIBRARY_SPECTRUM_DATA WHERE SPT_SEQ IN ("
                       + $"  SELECT SPT_SEQ FROM LIBRARY_SPECTRUM WHERE MTRL_CLS_CM=UPPER('{materialName}')"
                       + $"  GROUP BY MTRL_CLS_CM)";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            return dt;
        }


        public System.Data.DataTable loadMaterialList(string fileSeq, string anlySeq, AnalyzeType analyzeType)
        {
            string sql = $" SELECT CLS_NM FROM PARTICLE_RESULT WHERE 1=1"
                       + $"  AND DATA_SEQ = '{GlobalVariable.dataSeq}' "
                       + $"  AND ANLY_SEQ = '{anlySeq}'"
                       + $"  AND ANLY_CLS_CM = '{analyzeType.ToDescription()}'"
                       + $"  AND FILE_SEQ = '{fileSeq}'"
                       + $" GROUP BY CLS_NM";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            return dt;
        }
        public System.Data.DataTable loadResultPoint(string fileSeq, string anlySeq, AnalyzeType analyzeType, string materialName)
        {
            string sql = $" SELECT CLS_NM, COORDINATES, MATCH FROM PARTICLE WHERE 1=1"
                       + $"  AND DATA_SEQ = '{GlobalVariable.dataSeq}'"
                       + $"  AND ANLY_SEQ = '{anlySeq}'"
                       + $"  AND ANLY_CLS_CM = '{analyzeType.ToDescription()}'"
                       + $"  AND FILE_SEQ = '{fileSeq}'";
            if (!string.IsNullOrEmpty(materialName))
                sql += $" AND CLS_NM = UPPER('{materialName}')";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            return dt;
        }
        #endregion

    }
}
