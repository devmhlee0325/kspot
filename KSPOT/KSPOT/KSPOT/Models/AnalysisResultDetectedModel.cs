using KSPOT.Helpers;
using KSPOT.Helpers.Database;
using System;
using System.Data;

namespace KSPOT.Models
{
    class AnalysisResultDetectedModel
    {
        private PythonExecute pyDotNet;
        private SQLiteSingleton instance;

        public AnalysisResultDetectedModel()
        {
            Setup();
        }

        public void Setup()
        {
            instance = SQLiteSingleton.Instance;
            pyDotNet = PythonExecute.Instance;
        }

        #region Load Query
        public bool isResultData(AnalyzeType analyzeType, int dataSeq, string anlySeq)
        {
            string sql = $" SELECT PTC_SEQ FROM PARTICLE_RESULT PR"
                       + $" LEFT OUTER JOIN DATA_ANALYZE DA ON DA.DATA_SEQ=PR.DATA_SEQ AND DA.ANLY_SEQ=PR.ANLY_SEQ AND DA.ANLY_CLS_CM=PR.ANLY_CLS_CM"
                       + $" WHERE PR.DATA_SEQ='{dataSeq}' AND DA.DEL_YN='N'";
            if (string.IsNullOrEmpty(anlySeq) == false)
                sql += $" AND PR.ANLY_SEQ = '{anlySeq}'";

            if (analyzeType != AnalyzeType.Total)
                sql += $" AND PR.ANLY_CLS_CM='{analyzeType.ToDescription()}'";
            else
                sql += $" AND PR.ANLY_CLS_CM IN (SELECT CD FROM CODE_MASTER WHERE MODULE='ANLY_CLS' AND DEL_YN='N')";

            var dt = (DataTable)instance.LoadQuery(sql);
            bool isData = dt.Rows.Count > 0 ? true : false;
            return isData;
        }

        public DataTable loadMergeSeqs(int themeSeq)
        {
            // Particle Result Merge 조건문 생성
            string dataSeqInQuery = string.Empty;
            DataTable dt_list = new Models.SampleListModel().loadDataList(themeSeq);
            for (int row = 0; row < dt_list.Rows.Count; row++)
            {
                dataSeqInQuery += $"{dt_list.Rows[row]["DATA_SEQ"].ToString()},";
            }
            if (dataSeqInQuery.Length > 0)
                dataSeqInQuery = $" AND DATA_SEQ IN ({dataSeqInQuery.Substring(0, dataSeqInQuery.Length - 1)})";

            string sql = $" SELECT DATA_SEQ, FILE_SEQ, ANLY_CLS_CM, ANLY_SEQ, PTC_MERGE_SEQS FROM PARTICLE_RESULT"
                       + $" WHERE PTC_MERGE_SEQS IS NOT NULL {dataSeqInQuery}";
            var dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }
        public string loadParticleMergeCondition(int themeSeq, string alias="")
        {
            string sql = string.Empty;

            // merge sequence 조건문
            DataTable dt_merge = loadMergeSeqs(themeSeq);
            for (int row = 0; row < dt_merge.Rows.Count; row++)
            {
                string mergeSeqs = dt_merge.Rows[row]["PTC_MERGE_SEQS"].ToString();
                string mergeFileSeq = dt_merge.Rows[row]["FILE_SEQ"].ToString();
                string mergeDataSeq = dt_merge.Rows[row]["DATA_SEQ"].ToString();
                string mergeAnlySeq = dt_merge.Rows[row]["ANLY_SEQ"].ToString();

                //sql += $" AND ((PTC_SEQ NOT IN {mergeSeqs} AND FILE_SEQ='{mergeFileSeq}') OR FILE_SEQ != '{mergeFileSeq}')";
                sql += $" AND ((PTC_SEQ NOT IN {mergeSeqs}" 
                     + $"  AND {alias}DATA_SEQ='{mergeDataSeq}' AND {alias}FILE_SEQ='{mergeFileSeq}' AND {alias}ANLY_SEQ='{mergeAnlySeq}'"
                     + $" ) OR {alias}DATA_SEQ != '{mergeDataSeq}' OR {alias}FILE_SEQ != '{mergeFileSeq}' OR {alias}ANLY_SEQ != '{mergeAnlySeq}')";
            }

            return sql;
        }

        public string loadParticleMergeCondition(string anlyClsCm, int dataSeq, string fileSeq, string anlySeq)
        {
            string sql = string.Empty;
            AnalyzeType analyzeType = AnalyzeType.AI;
            if (anlyClsCm.Equals("A")) { analyzeType = AnalyzeType.AI; }

            // merge sequence 조건문
            DataTable dt_merge = loadMergeSeqs(analyzeType, dataSeq.ToString(), fileSeq, anlySeq);
            for (int row = 0; row < dt_merge.Rows.Count; row++)
            {
                string mergeSeqs = dt_merge.Rows[row]["PTC_MERGE_SEQS"].ToString();
                string mergeFileSeq = dt_merge.Rows[row]["FILE_SEQ"].ToString();
                sql += $" AND ((PTC_SEQ NOT IN {mergeSeqs} AND FILE_SEQ='{mergeFileSeq}') OR FILE_SEQ != '{mergeFileSeq}')";
            }

            return sql;
        }
        public string loadParticleMergeCondition(AnalyzeType analyzeType, int dataSeq, string fileSeq, string anlySeq)
        {
            string sql = string.Empty;

            // merge sequence 조건문
            DataTable dt_merge = loadMergeSeqs(analyzeType, dataSeq.ToString(), fileSeq, anlySeq);
            for (int row = 0; row < dt_merge.Rows.Count; row++)
            {
                string mergeSeqs = dt_merge.Rows[row]["PTC_MERGE_SEQS"].ToString();
                string mergeFileSeq = dt_merge.Rows[row]["FILE_SEQ"].ToString();
                sql += $" AND ((PTC_SEQ NOT IN {mergeSeqs} AND FILE_SEQ='{mergeFileSeq}') OR FILE_SEQ != '{mergeFileSeq}')";
            }

            return sql;
        }
        public DataTable loadMergeSeqs(AnalyzeType analyzeType, string dataSeq, string fileSeq, string anlySeq)
        {
            // Particle Result Merge 조건문 생성
            string sql = $" SELECT FILE_SEQ, PTC_MERGE_SEQS FROM PARTICLE_RESULT"
                       + $" WHERE DATA_SEQ='{dataSeq}'"
                       + $"  AND PTC_MERGE_SEQS IS NOT NULL";
            if (analyzeType != AnalyzeType.Total) // analyze type
                sql += $" AND ANLY_CLS_CM='{analyzeType.ToDescription()}'";
            if (string.IsNullOrEmpty(fileSeq) == false)
                sql += $"  AND FILE_SEQ='{fileSeq}'";
            if (string.IsNullOrEmpty(anlySeq) == false) // analyze sequence
                sql += $" AND ANLY_SEQ='{anlySeq}'";

            var dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }
        public DataTable loadParticleResult(AnalyzeType analyzeType, int dataSeq, int fileSeq, string anlySeq, string materialName = "", bool isEditable = true)
        {
            string sqlShapeType = isEditable == true ? "SHP_TYP_CM" : "(SELECT CM.CD FROM CODE_MASTER CM WHERE CM.MODULE='SHP_TYP' AND CM.CD=SHP_TYP_CM AND CM.DEL_YN='N' ORDER BY CM.SORT_NO)";
            string unknownType = isEditable == true ? "'UNK'" : "(SELECT CM.CD FROM CODE_MASTER CM WHERE CM.MODULE='SHP_TYP' AND CM.CD='UNK' AND CM.DEL_YN='N')";
            string sql = $" SELECT"
                       + $"  PR.PTC_SEQ AS 'PTC_SEQ',"
                       + $"  UPPER(PR.CLS_NM) AS 'CLS_NM',"
                       + $"  PR.CENT_X AS 'CENT_X',"
                       + $"  PR.CENT_Y AS 'CENT_Y',"
                       + $"  PR.SIZE AS 'SIZE',"
                       + $"  PR.AREA AS 'AREA',"
                       + $"  PR.LENGTH AS 'LENGTH',"
                       + $"  PR.WIDTH AS 'WIDTH',"
                       + $"  PR.MATCH_MAX AS 'MATCH_MAX',"
                       + $"  PR.MATCH_MIN AS 'MATCH_MIN',"
                       + $"  PR.MATCH_AVG AS 'MATCH_AVG',"
                       + $"  (CASE WHEN PR.SHP_TYP_CM IS NULL THEN {unknownType} ELSE {sqlShapeType} END) AS 'SHP_TYP', "
                       + $"  PR.ANNOTATION "
                       + $" FROM PARTICLE_RESULT PR"
                       + $" LEFT OUTER JOIN DATA_ANALYZE DA ON DA.DATA_SEQ=PR.DATA_SEQ AND DA.ANLY_SEQ=PR.ANLY_SEQ AND DA.ANLY_CLS_CM=PR.ANLY_CLS_CM"
                       + $" WHERE PR.DATA_SEQ = '{dataSeq}' AND DA.DEL_YN='N'";

            if (string.IsNullOrEmpty(anlySeq) == false) // analyze sequence
                sql += $" AND PR.ANLY_SEQ='{anlySeq}'";
            if (analyzeType != AnalyzeType.Total) // analyze type
                sql += $" AND PR.ANLY_CLS_CM='{analyzeType.ToDescription()}'";
            else
                sql += $" AND PR.ANLY_CLS_CM IN (SELECT CD FROM CODE_MASTER WHERE MODULE='ANLY_CLS' AND DEL_YN='N')";
            if (fileSeq > 0) // file seqeunce
                sql += $" AND PR.FILE_SEQ='{fileSeq}'";
            if (!string.IsNullOrEmpty(materialName)) // material name
                sql += $" AND UPPER(PR.CLS_NM)='{materialName}'";

            // merge sequence 조건문
            sql += loadParticleMergeCondition(analyzeType, dataSeq, (fileSeq == 0 ? null : fileSeq.ToString()), anlySeq);
            sql += $" ORDER BY DA.ANLY_SEQ, DA.ANLY_CLS_CM, PR.FILE_SEQ, PR.PTC_SEQ";
            var dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public bool isEditParticleResult(AnalyzeType analyzeType, string dataSeq, string fileSeq, string anlySeq)
        {
            string sql = $" SELECT PTC_SEQ FROM PARTICLE_RESULT PR"
                       + $" WHERE PR.DATA_SEQ='{dataSeq}'"
                       + $" AND PR.ANLY_SEQ='{anlySeq}'"
                       + $" AND PR.ANLY_CLS_CM='{analyzeType.ToDescription()}'"
                       + $" AND PR.FILE_SEQ='{fileSeq}'"
                       + $" AND PTC_MERGE_SEQS IS NOT NULL";
            var dt = (DataTable)instance.LoadQuery(sql);
            bool isData = dt.Rows.Count > 0 ? true : false;
            return isData;
        }

        public DataTable loadEditParticleResult(AnalyzeType analyzeType, string dataSeq, string fileSeq, string anlySeq)
        {
            string sql = $" SELECT "
                       + $"  PR.PTC_SEQ AS 'PTC_SEQ',"
                       + $"  UPPER(PR.CLS_NM) AS 'CLS_NM',"
                       + $"  '{(int)ParticleEditState.Delete}' AS 'STATUS'"
                       + $" FROM PARTICLE_RESULT PR"
                       + $" WHERE PR.DATA_SEQ='{dataSeq}'"
                       + $" AND PR.ANLY_SEQ='{anlySeq}'"
                       + $" AND PR.ANLY_CLS_CM='{analyzeType.ToDescription()}'"
                       + $" AND PR.FILE_SEQ='{fileSeq}'"
                       + $" AND PR.PTC_MERGE_SEQS LIKE '%'||PTC_SEQ||'%'"
                       + $" UNION"
                       + $" SELECT "
                       + $"  PR.PTC_SEQ AS 'PTC_SEQ',"
                       + $"  UPPER(PR.CLS_NM) AS 'CLS_NM',"
                       + $"  '{(int)ParticleEditState.Merge}' AS 'STATUS'"
                       + $" FROM PARTICLE_RESULT PR"
                       + $" WHERE PR.DATA_SEQ='{dataSeq}'"
                       + $" AND PR.ANLY_SEQ='{anlySeq}'"
                       + $" AND PR.ANLY_CLS_CM='{analyzeType.ToDescription()}'"
                       + $" AND PR.FILE_SEQ='{fileSeq}'"
                       + $" AND PR.PTC_MERGE_SEQS IS NOT NULL";
            // merge sequence 조건문
            //DataTable dt_merge = loadMergeSeqs(analyzeType, dataSeq.ToString(), fileSeq.ToString(), anlySeq);
            //for (int row = 0; row < dt_merge.Rows.Count; row++)
            //    sql += $" AND PR.PTC_SEQ NOT IN {dt_merge.Rows[row]["PTC_MERGE_SEQS"].ToString()}";
            sql += loadParticleMergeCondition(analyzeType, Convert.ToInt32(dataSeq), fileSeq.ToString(), anlySeq);

            var dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public DataTable loadParticleInfo(AnalyzeType analyzeType, string dataSeq, string fileSeq, string anlySeq, string ptcSeq)
        {
            string sqlShapeType = "(SELECT CM.CD_DESC_EN FROM CODE_MASTER CM WHERE CM.MODULE='SHP_TYP' AND CM.CD=SHP_TYP_CM AND CM.DEL_YN='N' ORDER BY CM.SORT_NO)";
            string unknownType = "(SELECT CM.CD_DESC_EN FROM CODE_MASTER CM WHERE CM.MODULE='SHP_TYP' AND CM.CD='UNK' AND CM.DEL_YN='N')";
            string sql = $" SELECT"
                       + $"  PR.PTC_SEQ AS 'PTC_SEQ',"
                       + $"  UPPER(PR.CLS_NM) AS 'CLS_NM',"
                       + $"  PR.CENT_X AS 'CENT_X',"
                       + $"  PR.CENT_Y AS 'CENT_Y',"
                       + $"  PR.SIZE AS 'SIZE',"
                       + $"  PR.AREA AS 'AREA',"
                       + $"  PR.LENGTH AS 'LENGTH',"
                       + $"  PR.WIDTH AS 'WIDTH',"
                       + $"  PR.MATCH_MAX AS 'MATCH_MAX',"
                       + $"  PR.MATCH_MIN AS 'MATCH_MIN',"
                       + $"  PR.MATCH_AVG AS 'MATCH_AVG',"
                       + $"  (CASE WHEN PR.SHP_TYP_CM IS NULL THEN {unknownType} ELSE {sqlShapeType} END) AS 'SHP_TYP'"
                       + $" FROM PARTICLE_RESULT PR"
                       + $" LEFT OUTER JOIN DATA_ANALYZE DA ON DA.DATA_SEQ=PR.DATA_SEQ AND DA.ANLY_SEQ=PR.ANLY_SEQ AND DA.ANLY_CLS_CM=PR.ANLY_CLS_CM"
                       + $" WHERE PR.DATA_SEQ='{dataSeq}'"
                       + $" AND PR.ANLY_SEQ='{anlySeq}'"
                       + $" AND PR.ANLY_CLS_CM='{analyzeType.ToDescription()}'"
                       + $" AND PR.FILE_SEQ='{fileSeq}'"
                       + $" AND PR.PTC_SEQ='{ptcSeq}'";
            var dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public DataTable loadMaterialCode()
        {
            string sql = $" SELECT CD FROM CODE_MASTER WHERE MODULE='MTRL_CLS' AND DEL_YN='N'"
                       + $"  AND ATTR2 LIKE '%{GlobalVariable.licenseType.ToDescription()}%'"
                       + $" ORDER BY SORT_NO ";
            var dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public DataTable loadShapeCode()
        {
            string sql = "SELECT CD, CD||' ('||CD_DESC_EN||')' AS CD_DESC_EN FROM CODE_MASTER WHERE MODULE = 'SHP_TYP' AND DEL_YN = 'N' ORDER BY SORT_NO ";
            var dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public DataTable loadHistogramData(AnalyzeType analyzeType, int dataSeq, int fileSeq, string anlySeq, string materialName = "")
        {
            string sql = $" SELECT CAST(LENGTH AS DOUBLE) AS 'SIZE', 1 As COUNT FROM PARTICLE_RESULT PR"
                       + $" LEFT OUTER JOIN DATA_ANALYZE DA ON DA.DATA_SEQ=PR.DATA_SEQ AND DA.ANLY_SEQ=PR.ANLY_SEQ AND DA.ANLY_CLS_CM=PR.ANLY_CLS_CM"
                       + $" WHERE PR.DATA_SEQ = '{dataSeq}' AND DA.DEL_YN='N'";
            sql += loadParticleMergeCondition(analyzeType, dataSeq, (fileSeq == 0 ? null : fileSeq.ToString()), anlySeq);

            if (analyzeType != AnalyzeType.Total)
                sql += $" AND PR.ANLY_CLS_CM = '{analyzeType.ToDescription()}'";
            if (fileSeq > 0)
                sql += $" AND PR.FILE_SEQ = '{fileSeq}'";
            if (string.IsNullOrEmpty(anlySeq) == false)
                sql += $" AND PR.ANLY_SEQ = '{anlySeq}'";
            if (!string.IsNullOrEmpty(materialName))
                sql += "AND UPPER(PR.CLS_NM) = '" + materialName + "'";
            sql += " ORDER BY PR.SIZE ASC ";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public DataTable loadCodeMaster(string moduleName)
        {
            string sql = $" SELECT * FROM CODE_MASTER "
                       + $" WHERE MODULE = '{moduleName}' AND DEL_YN = 'N'"
                       + $" ORDER BY SORT_NO";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public System.Drawing.Point loadSeqLocation(string fileSeq, string anlySeq, AnalyzeType analyzeType, string ptc_seq)
        {
            string sql = $" SELECT POINT_LOC_REP FROM PARTICLE_RESULT "
                       + $" WHERE DATA_SEQ = '{GlobalVariable.dataSeq}' "
                       + $"  AND FILE_SEQ = '{fileSeq}' "
                       + $"  AND ANLY_SEQ = '" + anlySeq + "'"
                       + $"  AND ANLY_CLS_CM = '{analyzeType.ToDescription()}' "
                       + $"  AND PTC_SEQ = '{ptc_seq}' ";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            if (dt.Rows.Count == 0) { return new System.Drawing.Point(0, 0); } // 결과 예외처리
            string[] locText = dt.Rows[0][0].ToString().Replace("(", "").Replace(")", "").Split(',');
            System.Drawing.Point locPoint = new System.Drawing.Point(Convert.ToInt32(locText[0]), Convert.ToInt32(locText[1]));
            return locPoint;
        }
        #endregion

        public DataTable loadSelectParticleSeq(OpenCvSharp.Rect selectAngle, AnalyzeType analyzeType, string dataSeq, string fileSeq, string anlySeq)
        {
            string sql = $" SELECT PTC_SEQ FROM PARTICLE_RESULT"
           + $" WHERE DATA_SEQ='{dataSeq}' "
           + $" AND FILE_SEQ='{fileSeq}' "
           + $" AND ANLY_CLS_CM='{analyzeType.ToDescription()}' "
           + $" AND ANLY_SEQ='{anlySeq}'"
           + $" AND CAST(SUBSTR(POINT_LOC_REP, 2, INSTR(POINT_LOC_REP, ',') - 2) AS INTEGER) >= {selectAngle.X} "
           + $" AND CAST(SUBSTR(POINT_LOC_REP, 2, INSTR(POINT_LOC_REP, ',') - 2) AS INTEGER) <= {selectAngle.X + selectAngle.Width} "
           + $" AND CAST(SUBSTR(POINT_LOC_REP, INSTR(POINT_LOC_REP, ',') + 1, LENGTH(POINT_LOC_REP) - INSTR(POINT_LOC_REP, ',') - 1) AS INTEGER) >= {selectAngle.Y - selectAngle.Height} "
           + $" AND CAST(SUBSTR(POINT_LOC_REP, INSTR(POINT_LOC_REP, ',') + 1, LENGTH(POINT_LOC_REP) - INSTR(POINT_LOC_REP, ',') - 1) AS INTEGER) <= {selectAngle.Y} ";
            var dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public void updateParticleAnnotation(string fileSeq, AnalyzeType analyzeType, DataRow dataRow)
        {
            //string particleSeq = dataRow.Field<string>("PTC_SEQ");
            //string annotation = dataRow.Field<string>("ANNOTATION");
            string particleSeq = dataRow.ItemArray[0].ToString();
            string annotation = dataRow.ItemArray[12].ToString();

            string sql = "";
            sql = $" UPDATE PARTICLE_RESULT"
                + $" SET ANNOTATION = '{annotation}' "
                + $" WHERE DATA_SEQ = '{GlobalVariable.dataSeq}'"
                + $"  AND FILE_SEQ = '{fileSeq}'"
                + $"  AND ANLY_CLS_CM = '{analyzeType.ToDescription()}'"
                + $"  AND PTC_SEQ = '{particleSeq}'";
            instance.SaveQuery(sql);
        }
    }
}
