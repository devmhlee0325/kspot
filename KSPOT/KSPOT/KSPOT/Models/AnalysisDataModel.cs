using KSPOT.Helpers;
using KSPOT.Helpers.Database;
using System;
using System.Data;

namespace KSPOT.Models
{
    class AnalysisDataModel
    {
        private PythonExecute pyDotNet;
        private SQLiteSingleton instance;

        public AnalysisDataModel()
        {
            Setup();
        }

        public void Setup()
        {
            instance = SQLiteSingleton.Instance;
            pyDotNet = PythonExecute.Instance;
        }
        #region Python
        public bool runAIResult(string fileSeq, string anlySeq, AnalyzeType analyzeType, double thresholdValue, LoadingType loadingType = LoadingType.Splash)
        {
            // file open
            int fileIdx = Convert.ToInt32(fileSeq) - 1;
            string hdrPath = DataFileManager.headerFilePath[fileIdx];
            string datPath = DataFileManager.dataFilePath[fileIdx];
            pyDotNet.pyOpenEnviData(hdrPath, datPath, fileSeq);

            return pyDotNet.runAIResult(fileSeq, anlySeq, analyzeType, thresholdValue, loadingType);
        }

        public bool runCorrelationResult(string fileSeq, string anlySeq, AnalyzeType analyzeType, double thresholdValue, LoadingType loadingType = LoadingType.Splash)
        {
            // file open
            int fileIdx = Convert.ToInt32(fileSeq) - 1;
            string hdrPath = DataFileManager.headerFilePath[fileIdx];
            string datPath = DataFileManager.dataFilePath[fileIdx];
            pyDotNet.pyOpenEnviData(hdrPath, datPath, fileSeq);

            return pyDotNet.runCorrelationResult(fileSeq, anlySeq, analyzeType, thresholdValue, loadingType);
        }
        #endregion
        #region Load Query
        public string loadSampleName()
        {
            string sql = $"SELECT DATA_NM FROM DATA WHERE DATA_SEQ='{GlobalVariable.dataSeq}'";
            var dt = (DataTable)instance.LoadQuery(sql);
            return dt.Rows[0][0].ToString();
        }

        public System.Data.DataTable loadMaterial(string fileSeq, string anlySeq, AnalyzeType analyzeType, string materialName = "")
        {
            // particle result의 particle sequence
            string sqlInParticleSequence = loadParticleMergeQuery(fileSeq, anlySeq, analyzeType);
            if (sqlInParticleSequence.Length > 0) { sqlInParticleSequence = $"AND PTC_SEQ IN {sqlInParticleSequence}"; }
            else { sqlInParticleSequence = $"AND PTC_SEQ=''"; } // 값이 없는 경우 미 출력

            string sql = $" SELECT DISTINCT UPPER(CLS_NM) AS NAME,"
                       + $"  IFNULL((SELECT ATTR1 FROM CODE_MASTER CM WHERE CM.MODULE = 'MTRL_CLS' AND CM.CD = UPPER(CLS_NM)), '#ffffff') AS ATTR1"
                       + $" FROM PARTICLE"
                       + $" WHERE 1=1"
                       + $"  AND DATA_SEQ = '{GlobalVariable.dataSeq}' "
                       + $"  AND ANLY_SEQ = '{anlySeq}' "
                       + $"  AND ANLY_CLS_CM = '{analyzeType.ToDescription()}' "
                       + $"  {sqlInParticleSequence}";
            if (fileSeq != null)
                sql += " AND FILE_SEQ = '" + fileSeq + "' ";
            if (!string.IsNullOrEmpty(materialName))
                sql += "AND UPPER(CLS_NM) = '" + materialName + "'";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public System.Data.DataTable loadSpot(string fileSeq, string anlySeq, AnalyzeType analyzeType, string materialName = "")
        {
            // particle result의 particle sequence
            string sqlInParticleSequence = loadParticleMergeQuery(fileSeq, anlySeq, analyzeType);
            if (sqlInParticleSequence.Length > 0) { sqlInParticleSequence = $"AND PTC_SEQ IN {sqlInParticleSequence}"; }
            else { sqlInParticleSequence = $"AND PTC_SEQ=''"; } // 값이 없는 경우 미 출력

            string sql = $" SELECT UPPER(CLS_NM), COORDINATES, MATCH,"
                       + $"  IFNULL((SELECT CM.ATTR1 FROM CODE_MASTER CM WHERE CM.CD = UPPER(CLS_NM)), '#ffffff') AS HEX_CD"
                       + $" FROM PARTICLE"
                       + $" WHERE 1=1"
                       + $"  AND DATA_SEQ = '" + GlobalVariable.dataSeq + "'"
                       + $"  AND ANLY_SEQ = '" + anlySeq + "'"
                       + $"  AND ANLY_CLS_CM = '" + analyzeType.ToDescription() + "'"
                       + $"  AND FILE_SEQ = '" + fileSeq + "'"
                       + $"  {sqlInParticleSequence}";
            if (!string.IsNullOrEmpty(materialName))
                sql += "AND UPPER(CLS_NM) = '" + materialName + "'";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public System.Data.DataTable loadSpots(string fileSeq, string anlySeq, AnalyzeType analyzeType, string[] particleSeqs)
        {
            // particle result의 particle sequence
            string sqlInParticleSequence = loadParticleMergeQuery(fileSeq, anlySeq, analyzeType, particleSeqs);
            if (sqlInParticleSequence.Length > 0) { sqlInParticleSequence = $"AND PTC_SEQ IN {sqlInParticleSequence}"; }

            // particle 조회
            string sql = $" SELECT UPPER(CLS_NM), COORDINATES, MATCH,"
                       + $"  IFNULL((SELECT CM.ATTR1 FROM CODE_MASTER CM WHERE CM.CD = UPPER(CLS_NM)), '#ffffff') AS HEX_CD"
                       + $" FROM PARTICLE"
                       + $" WHERE 1=1"
                       + $"  AND DATA_SEQ='{GlobalVariable.dataSeq}'"
                       + $"  AND ANLY_SEQ='{anlySeq}'"
                       + $"  AND ANLY_CLS_CM='{analyzeType.ToDescription()}'"
                       + $"  AND FILE_SEQ='{fileSeq}'"
                       + $"  {sqlInParticleSequence}";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            return dt;
        }
        public DataTable loadParticleRepLocation(string fileSeq, string anlySeq, AnalyzeType analyzeType, string particleSeq)
        {
            string sql = $" SELECT POINT_LOC_REP FROM PARTICLE_RESULT WHERE 1=1"
                       + $"  AND DATA_SEQ='{GlobalVariable.dataSeq}' AND FILE_SEQ='{fileSeq}'"
                       + $"  AND ANLY_SEQ='{anlySeq}' AND ANLY_CLS_CM='{analyzeType.ToDescription()}'"
                       + $"  AND PTC_SEQ='{particleSeq}'";
            var dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }

        private string loadParticleMergeQuery(string fileSeq, string anlySeq, AnalyzeType analyzeType)
        {
            // particle condition query
            string sql_Condition = new Models.AnalysisResultDetectedModel().loadParticleMergeCondition(analyzeType, Convert.ToInt32(GlobalVariable.dataSeq), null, anlySeq);

            // particle result의 particle sequence
            string sql_load = $" SELECT '(' || GROUP_CONCAT(POINT_SEQS, ', ') || ')' FROM ("
                            + $"  SELECT REPLACE(REPLACE(POINT_SEQS, '[', ''), ']', '') AS 'POINT_SEQS'"
                            + $"  FROM PARTICLE_RESULT"
                            + $"  WHERE 1=1"
                            + $"   AND DATA_SEQ='{GlobalVariable.dataSeq}'"
                            + $"   AND ANLY_SEQ='{anlySeq}'"
                            + $"   AND ANLY_CLS_CM='{analyzeType.ToDescription()}'"
                            + $"   AND FILE_SEQ='{fileSeq}'"
                            + $"  {sql_Condition}"
                            + $" )";
            DataTable dt_load = (DataTable)instance.LoadQuery(sql_load);
            if (dt_load.Rows.Count > 0)
                return dt_load.Rows[0][0].ToString();
            return string.Empty;
        }
        private string loadParticleMergeQuery(string fileSeq, string anlySeq, AnalyzeType analyzeType, string[] particleSeqs)
        {
            // particle condition query
            string sql_Condition = new Models.AnalysisResultDetectedModel().loadParticleMergeCondition(analyzeType, Convert.ToInt32(GlobalVariable.dataSeq), null, anlySeq);
            string sqlInParticle = SQLQueryOption.ConditionArrToIn(particleSeqs);
            if (sqlInParticle.Length > 0) { sqlInParticle = $"AND PTC_SEQ IN {sqlInParticle}"; }

            // particle result의 particle sequence
            string sql_load = $" SELECT '(' || GROUP_CONCAT(POINT_SEQS, ', ') || ')' FROM ("
                            + $"  SELECT REPLACE(REPLACE(POINT_SEQS, '[', ''), ']', '') AS 'POINT_SEQS'"
                            + $"  FROM PARTICLE_RESULT"
                            + $"  WHERE 1=1"
                            + $"   AND DATA_SEQ='{GlobalVariable.dataSeq}'"
                            + $"   AND ANLY_SEQ='{anlySeq}'"
                            + $"   AND ANLY_CLS_CM='{analyzeType.ToDescription()}'"
                            + $"   AND FILE_SEQ='{fileSeq}'"
                            + $"  {sqlInParticle}"
                            + $"  {sql_Condition}"
                            + $" )";
            DataTable dt_load = (DataTable)instance.LoadQuery(sql_load);
            if (dt_load.Rows.Count > 0)
                return dt_load.Rows[0][0].ToString();
            return string.Empty;
        }

        public string loadLocationSeq(string fileSeq, string anlySeq, AnalyzeType analyzeType, int pixelX, int pixelY)
        {
            // 실제 좌표 찾기
            //EnviHeaderStruct structs = new DataFileManager().loadEnviInfo(GlobalVariable.dataSeq, fileSeq);
            //EnviHeaderStruct structs = new DataFileManager().loadEnviStruct(fileSeq);
            EnviHeaderStruct structs = DataFileManager.getEnviStruct(fileSeq);
            double realX = new DataFileManager().convertRealXCoordinate(structs, pixelX);
            double realY = new DataFileManager().convertRealYCoordinate(structs, pixelY);
            int point = (pixelY * Convert.ToInt32(structs.lines)) + pixelX;

            //string sql = $" SELECT (CASE WHEN COUNT(*) = 0 THEN 'point: {realX}㎛, {realY}㎛, sequence #{point}' ELSE 'point #'||PTC_SEQ END) "
            string sql = $" SELECT (CASE WHEN COUNT(*) = 0 THEN 'X: {realX}㎛, Y: {realY}㎛' ELSE 'PID '||PTC_SEQ END) "
                       + $" FROM PARTICLE_RESULT "
                       + $" WHERE DATA_SEQ = '{GlobalVariable.dataSeq}' "
                       + $"  AND FILE_SEQ = '{fileSeq}' "
                       + $"  AND ANLY_SEQ = '" + anlySeq + "'"
                       + $"  AND ANLY_CLS_CM = '{analyzeType.ToDescription()}' "
                       + $"  AND POINT_LOCS LIKE '%({pixelX}, {pixelY})%' ";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            if (dt.Rows.Count == 0) { return string.Empty; } // 결과 예외처리
            return dt.Rows[0][0].ToString();
        }

        /// <summary>
        /// Particle Spot 조건문 생성
        /// </summary>
        public DataTable loadParticleSpots(AnalyzeType analyzeType, string dataSeq, string fileSeq, string anlySeq)
        {
            string sql = $" SELECT REPLACE(REPLACE(POINT_SEQS, '[', ''), ']', '') FROM PARTICLE_RESULT"
                       + $" WHERE DATA_SEQ='{dataSeq}'"
                       + $" AND ANLY_SEQ='{anlySeq}'"
                       + $" AND ANLY_CLS_CM='{analyzeType.ToDescription()}'"
                       + $" AND FILE_SEQ='{fileSeq}'";
            var dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }
        #endregion
        #region Save Query
        public void saveThreshold(string p_seq, string anlySeq, AnalyzeType analyzeType, double thresholdValue)
        {
            string sql = $" INSERT OR REPLACE INTO DATA_ANALYZE (DATA_SEQ, ANLY_CLS_CM, THRESHOLD, DEL_YN, FRST_REG_DT, FRST_REG_USR, LAST_UPDT_DT, LAST_UPDT_USR, ANLY_SEQ) VALUES(" 
                       + $"  '{p_seq}',"
                       + $"  '{analyzeType.ToDescription()}',"
                       + $"  '{thresholdValue}',"
                       + $"  'N',"
                       + $"  (SELECT FRST_REG_DT FROM DATA_ANALYZE WHERE DATA_SEQ = '{p_seq}' AND ANLY_CLS_CM = '{analyzeType.ToDescription()}'), '{GlobalVariable.programUser}',"
                       + $"  NULL, '{GlobalVariable.programUser}',"
                       + $"  '{anlySeq}'"
                       + $" )";
            instance.SaveQuery(sql);
        }

        public bool saveParticle(System.Data.DataTable dt, string fileSeq, string anlySeq, AnalyzeType analyzeType)
        {
            string sql = "";

            // 데이터 초기화
            //sql = "DELETE FROM PARTICLE WHERE DATA_SEQ = '" + GlobalVariable.dataSeq + "' " 
            //    + " AND ANLY_CLS_CM = '" + analyzeType.ToDescription() + "' AND FILE_SEQ = '" + fileSeq + "'; ";
            //instance.SaveQuery(sql);

            // 데이터 입력
            sql = "INSERT OR REPLACE INTO PARTICLE (DATA_SEQ, FILE_SEQ, ANLY_CLS_CM, PTC_SEQ, CLS_NM, COORDINATES, MATCH, ANLY_SEQ) VALUES ";
            for (int row = 0; row < dt.Rows.Count; row++)
            {
                sql += "("
                    + $"'{GlobalVariable.dataSeq}'," // DATA_SEQ
                    + $"'{fileSeq}'," // FILE_SEQ
                    + $"'{analyzeType.ToDescription()}'," // ANLY_CLS_CM
                    + $"'{dt.Rows[row]["Row"].ToString()}'," // PTC_SEQ
                    + $"'{SQLQueryOption.Equal(dt.Rows[row]["Material"].ToString())}'," // CLS_NM
                    + $"'{dt.Rows[row]["Coordinates"].ToString()}'," // COORDINATES
                    + $"'{dt.Rows[row]["Match"].ToString()}'," // MATCH
                    + $"'{anlySeq}'"
                    + "),";
            }
            sql = sql.Substring(0, sql.Length - 1);

            // 예외처리
            if (dt.Rows.Count == 0)
                return false;

            instance.SaveQuery(sql);
            return true;
        }
        public bool saveParticleResult(System.Data.DataTable dt, string fileSeq, string anlySeq, AnalyzeType analyzeType)
        {
            string sql = "";

            // 데이터 초기화
            //sql = "DELETE FROM PARTICLE_RESULT WHERE DATA_SEQ = '" + GlobalVariable.dataSeq + "' " 
            //    + " AND ANLY_CLS_CM = '" + analyzeType.ToDescription() + "' AND FILE_SEQ = '" + fileSeq + "'; ";
            //instance.SaveQuery(sql);

            // 데이터 입력
            sql = "INSERT OR REPLACE INTO PARTICLE_RESULT (DATA_SEQ, FILE_SEQ, ANLY_CLS_CM, PTC_SEQ, CLS_NM, CENT_X, CENT_Y, "
                + " SIZE, AREA, LENGTH, WIDTH, MATCH_MAX, MATCH_MIN, MATCH_AVG, POINT_LOCS, POINT_SEQS, POINT_LOC_REP, ANLY_SEQ) VALUES ";
            for (int row = 0; row < dt.Rows.Count; row++)
            {
                sql += "("
                    + $"'{GlobalVariable.dataSeq}'," // DATA_SEQ
                    + $"'{fileSeq}'," // FILE_SEQ
                    + $"'{analyzeType.ToDescription()}'," // ANLY_CLS_CM
                    + $"'{(row + 1).ToString()}'," // PTC_SEQ
                    + $"'{SQLQueryOption.Equal(dt.Rows[row]["Material"].ToString())}'," // CLS_NM
                    + $"'{dt.Rows[row]["CentX"].ToString()}'," // CENT_X
                    + $"'{dt.Rows[row]["CentY"].ToString()}'," // CENT_Y
                    + $"'{dt.Rows[row]["Size"].ToString()}'," // SIZE
                    + $"'{dt.Rows[row]["Area"].ToString()}'," // AREA
                    + $"'{dt.Rows[row]["Length"].ToString()}'," // LENGTH
                    + $"'{dt.Rows[row]["Width"].ToString()}'," // WIDTH
                    + $"'{dt.Rows[row]["MatchMax"].ToString()}'," // MATCH_MAX
                    + $"'{dt.Rows[row]["MatchMin"].ToString()}'," // MATCH_MIN
                    + $"'{dt.Rows[row]["MatchAvg"].ToString()}'," // MATCH_AVG
                    + $"\"{dt.Rows[row]["PointLocs"].ToString()}\"," // MATCH_AVG
                    + $"\"{dt.Rows[row]["PointSeqs"].ToString()}\"," // MATCH_AVG
                    + $"\"{dt.Rows[row]["PointLocRep"].ToString()}\"," // MATCH_AVG
                    + $"'{anlySeq}'"
                    + "),";
            }
            sql = sql.Substring(0, sql.Length - 1);

            // 예외처리
            if (dt.Rows.Count == 0)
                return false;

            instance.SaveQuery(sql);
            return true;
        }

        public bool updateParticleResult(string fileSeq, string anlySeq, AnalyzeType analyzeType, string particleSeq, string columnName, string str_value)
        {
            // 변환
            if (columnName.Equals("WIDTH") || columnName.Equals("LENGTH"))
            {
                double.TryParse(str_value, out double value);
                str_value = value.ToString();
            }

            string sql = "";
            sql = $" UPDATE PARTICLE_RESULT"
                + $" SET {columnName} = '{str_value}' "
                + $" WHERE DATA_SEQ = '{GlobalVariable.dataSeq}'"
                + $"  AND FILE_SEQ = '{fileSeq}'"
                + $"  AND ANLY_CLS_CM = '{analyzeType.ToDescription()}'"
                + $"  AND PTC_SEQ = '{particleSeq}'"
                + $"  AND ANLY_SEQ = '{anlySeq}'";
            instance.SaveQuery(sql);

            return true;
        }
        public bool updateParticleClassName(string fileSeq, string anlySeq, AnalyzeType analyzeType, string particleSeq, string value)
        {
            string sql = "";
            sql = $" UPDATE PARTICLE_RESULT"
                + $" SET CLS_NM = '{SQLQueryOption.Equal(value)}' "
                + $" WHERE DATA_SEQ = '{GlobalVariable.dataSeq}'"
                + $"  AND FILE_SEQ = '{fileSeq}'"
                + $"  AND ANLY_SEQ = '{anlySeq}'"
                + $"  AND ANLY_CLS_CM = '{analyzeType.ToDescription()}'"
                + $"  AND PTC_SEQ = '{particleSeq}'";
            instance.SaveQuery(sql);

            // pixel 데이터 조건문
            sql = $" SELECT REPLACE(REPLACE(POINT_SEQS,'[','('),']',')') FROM PARTICLE_RESULT "
                + $" WHERE DATA_SEQ = '{GlobalVariable.dataSeq}'"
                + $"  AND FILE_SEQ = '{fileSeq}'"
                + $"  AND ANLY_SEQ = '{anlySeq}'"
                + $"  AND ANLY_CLS_CM = '{analyzeType.ToDescription()}'"
                + $"  AND PTC_SEQ = '{particleSeq}'";
            var dt = (DataTable)instance.LoadQuery(sql);
            if (dt.Rows.Count == 0) { return false; } // 결과 예외처리
            string pixelSequences = dt.Rows[0][0].ToString();
            if (pixelSequences.Length > 0)
                pixelSequences = $" AND PTC_SEQ IN {pixelSequences}";

            sql = $" UPDATE PARTICLE"
                + $" SET CLS_NM = '{SQLQueryOption.Equal(value)}'"
                + $" WHERE DATA_SEQ = '{GlobalVariable.dataSeq}'"
                + $"  AND FILE_SEQ = '{fileSeq}'"
                + $"  AND ANLY_SEQ = '{anlySeq}'"
                + $"  AND ANLY_CLS_CM = '{analyzeType.ToDescription()}'"
                + $"  {pixelSequences} ";
            instance.SaveQuery(sql);

            return true;
        }

        public bool mergeParticleResult(string fileSeq, string anlySeq, AnalyzeType analyzeType, int[] particleSeqs)
        {
            // particle condition query
            string sqlInParticle = SQLQueryOption.ConditionArrToIn(particleSeqs);
            string mergeParticleText = SQLQueryOption.Equal(sqlInParticle);
            string sqlParticleCondition = string.Empty;
            if (sqlInParticle.Length > 0)
                sqlParticleCondition = $" AND PTC_SEQ IN {sqlInParticle}";

            // merge data 생성
            string sql = "";
            sql = $" INSERT OR REPLACE INTO PARTICLE_RESULT (DATA_SEQ, FILE_SEQ, ANLY_SEQ, ANLY_CLS_CM, PTC_SEQ, CLS_NM, CENT_X, CENT_Y,"
                + $"  SIZE, AREA, LENGTH, WIDTH, MATCH_MAX, MATCH_MIN, MATCH_AVG, POINT_LOCS, POINT_SEQS, POINT_LOC_REP, SHP_TYP_CM, PTC_MERGE_SEQS)"
                + $" SELECT DATA_SEQ, FILE_SEQ, ANLY_SEQ, ANLY_CLS_CM,"
                + $"  (SELECT MAX(PTC_SEQ)+1 FROM PARTICLE_RESULT WHERE DATA_SEQ=M.DATA_SEQ AND FILE_SEQ=M.FILE_SEQ AND ANLY_SEQ=M.ANLY_SEQ AND ANLY_CLS_CM=M.ANLY_CLS_CM) AS PTC_SEQ_NEW,"
                + $"  CLS_NM, AVG(CENT_X), AVG(CENT_Y), SUM(SIZE), SUM(AREA), SUM(0), SUM(0),"
                + $"  MAX(MATCH_MAX), MIN(MATCH_MIN), AVG(MATCH_AVG),"
                + $"  (SELECT '[' || REPLACE(REPLACE(GROUP_CONCAT(POINT_LOCS, ', '), '[', ''), ']', '') || ']' FROM PARTICLE_RESULT S WHERE S.DATA_SEQ = M.DATA_SEQ AND S.FILE_SEQ = M.FILE_SEQ AND S.ANLY_CLS_CM = M.ANLY_CLS_CM AND S.PTC_SEQ IN {sqlInParticle} ORDER BY S.MATCH_MAX DESC LIMIT 1) AS POINT_LOCS,"
                + $"  (SELECT '[' || REPLACE(REPLACE(GROUP_CONCAT(POINT_SEQS, ', '), '[', ''), ']', '') || ']' FROM PARTICLE_RESULT S WHERE S.DATA_SEQ = M.DATA_SEQ AND S.FILE_SEQ = M.FILE_SEQ AND S.ANLY_CLS_CM = M.ANLY_CLS_CM AND S.PTC_SEQ IN {sqlInParticle} ORDER BY S.MATCH_MAX DESC LIMIT 1) AS POINT_SEQS,"
                + $"  (SELECT POINT_LOC_REP FROM PARTICLE_RESULT S WHERE S.DATA_SEQ = M.DATA_SEQ AND S.FILE_SEQ = M.FILE_SEQ AND S.ANLY_CLS_CM = M.ANLY_CLS_CM AND S.PTC_SEQ IN {sqlInParticle} ORDER BY S.MATCH_MAX DESC LIMIT 1) AS POINT_LOC_REP,"
                + $"  NULL, '{mergeParticleText}'"
                + $" FROM PARTICLE_RESULT M"
                + $" WHERE DATA_SEQ = '{GlobalVariable.dataSeq}'"
                + $"  AND FILE_SEQ = '{fileSeq}'"
                + $"  AND ANLY_SEQ = '{anlySeq}'"
                + $"  AND ANLY_CLS_CM = '{analyzeType.ToDescription()}'"
                + $"  {sqlParticleCondition}";
            instance.SaveQuery(sql);

            // 데이터 삭제 (particle)
            //sql = $" DELETE FROM PARTICLE_RESULT WHERE 1=1"
            //    + $"  AND DATA_SEQ = '" + GlobalVariable.dataSeq + "'"
            //    + $"  AND FILE_SEQ = '" + fileSeq + "'"
            //    + $"  AND ANLY_SEQ = '{anlySeq}'"
            //    + $"  AND ANLY_CLS_CM = '" + analyzeType.ToDescription() + "'"
            //    + $"  AND PTC_SEQ IN " + sqlInParticle + " ";
            //instance.SaveQuery(sql);

            // PTC_SEQ 업데이트
            //sql = $" UPDATE PARTICLE_RESULT SET PTC_SEQ = '" + particleSeqs.Min() + "'"
            //    + $" WHERE DATA_SEQ = '" + GlobalVariable.dataSeq + "'"
            //    + $"  AND FILE_SEQ = '" + fileSeq + "'"
            //    + $"  AND ANLY_SEQ = '{anlySeq}'"
            //    + $"  AND ANLY_CLS_CM = '" + analyzeType.ToDescription() + "'"
            //    + $"  AND PTC_SEQ = -1";
            //instance.SaveQuery(sql);

            return true;
        }
        public bool undoMergeParticleResult(string fileSeq, string anlySeq, AnalyzeType analyzeType, string particleSeq)
        {
            string sql = "";
            // 데이터 되돌리기 (particle)
            sql = $" DELETE FROM PARTICLE_RESULT WHERE 1=1"
                + $"  AND DATA_SEQ = '{GlobalVariable.dataSeq}'"
                + $"  AND FILE_SEQ = '{fileSeq}'"
                + $"  AND ANLY_SEQ = '{anlySeq}'"
                + $"  AND ANLY_CLS_CM = '{analyzeType.ToDescription()}'"
                + $"  AND PTC_SEQ IN ('{particleSeq}')";
            instance.SaveQuery(sql);
            return true;
        }
        public bool deleteParticleResult(string fileSeq, string anlySeq, AnalyzeType analyzeType, int[] deleteParticleSeq)
        {
            // particle condition query
            string sqlInParticle = SQLQueryOption.ConditionArrToIn(deleteParticleSeq);
            if (sqlInParticle.Length > 0)
                sqlInParticle = $" AND PTC_SEQ IN {sqlInParticle}";

            string sql = "";
            sql = $" UPDATE PARTICLE_RESULT SET"
                //+ $"  PTC_MERGE_SEQS = '(''' || PTC_SEQ || ''')' "
                + $"  PTC_MERGE_SEQS = "
                + $"   (CASE WHEN PTC_MERGE_SEQS IS NOT NULL THEN '(' || REPLACE(REPLACE(PTC_MERGE_SEQS, '(', ''), ')', '') || ',''' || PTC_SEQ || ''')' "
                + $"    ELSE '(''' || PTC_SEQ || ''')' END)"
                + $" WHERE DATA_SEQ = '{GlobalVariable.dataSeq}'"
                + $"  AND FILE_SEQ = '{fileSeq}'"
                + $"  AND ANLY_SEQ = '{anlySeq}'"
                + $"  AND ANLY_CLS_CM = '{analyzeType.ToDescription()}'"
                + $"  {sqlInParticle}";
            instance.SaveQuery(sql);
            return true;
        }
        public bool undoDeleteParticleResult(string fileSeq, string anlySeq, AnalyzeType analyzeType, string particleSeq)
        {
            string sql = "";
            // 데이터 되돌리기 (particle)
            sql = $" UPDATE PARTICLE_RESULT"
                //+ $" SET PTC_MERGE_SEQS = NULL"
                + $" SET PTC_MERGE_SEQS ="
                + $"  (CASE WHEN LENGTH(REPLACE(REPLACE(REPLACE(REPLACE(PTC_MERGE_SEQS, PTC_SEQ, ''), '''', ''), '(', ''), ')', '')) = 0 "
                + $"   THEN NULL ELSE REPLACE(PTC_MERGE_SEQS, PTC_SEQ, '') END)"
                + $" WHERE DATA_SEQ = '{GlobalVariable.dataSeq}'"
                + $"  AND FILE_SEQ = '{fileSeq}'"
                + $"  AND ANLY_SEQ = '{anlySeq}'"
                + $"  AND ANLY_CLS_CM = '{analyzeType.ToDescription()}'"
                + $"  AND PTC_SEQ IN ('{particleSeq}')";
            instance.SaveQuery(sql);
            return true;
        }
        //public bool deleteParticleResult(string fileSeq, string anlySeq, AnalyzeType analyzeType, int deleteParticleSeq)
        //{
        //    string sql = "";
        //    // 데이터 삭제 (particle)
        //    sql = $" DELETE FROM PARTICLE_RESULT WHERE 1=1"
        //        + $"  AND DATA_SEQ = '{GlobalVariable.dataSeq}'"
        //        + $"  AND FILE_SEQ = '{fileSeq}'"
        //        + $"  AND ANLY_SEQ = '{anlySeq}'"
        //        + $"  AND ANLY_CLS_CM = '{analyzeType.ToDescription()}'"
        //        + $"  AND PTC_SEQ = '{deleteParticleSeq}'";
        //    instance.SaveQuery(sql);
        //    return true;
        //}
        //public bool deleteParticleResult(string fileSeq, string anlySeq, AnalyzeType analyzeType, int[] deleteParticleSeq)
        //{
        //    // particle condition query
        //    string sqlInParticle = SQLQueryOption.ConditionArrToIn(deleteParticleSeq);

        //    string sql = "";
        //    // pixel 데이터 조건문
        //    sql = $" SELECT REPLACE(REPLACE(POINT_SEQS,'[','('),']',')') FROM PARTICLE_RESULT "
        //        + $" WHERE DATA_SEQ = '{GlobalVariable.dataSeq}'"
        //        + $"  AND FILE_SEQ = '{fileSeq}'"
        //        + $"  AND ANLY_SEQ = '{anlySeq}'"
        //        + $"  AND ANLY_CLS_CM = '{analyzeType.ToDescription()}'"
        //        + $"  AND PTC_SEQ IN {sqlInParticle}";
        //    var dt = (DataTable)instance.LoadQuery(sql);

        //    // pixel 데이터 계산
        //    string pixels = "";
        //    for (int row = 0; row < dt.Rows.Count; row++)
        //        pixels += dt.Rows[row][0].ToString().Replace("(", "").Replace(")", ",");
        //    pixels += pixels.Substring(0, pixels.Length - 1);

        //    // 데이터 삭제 (pixel)
        //    sql = $" DELETE FROM PARTICLE "
        //        + $" WHERE DATA_SEQ = '{GlobalVariable.dataSeq}'"
        //        + $"  AND FILE_SEQ = '{fileSeq}'"
        //        + $"  AND ANLY_SEQ = '{anlySeq}'"
        //        + $"  AND ANLY_CLS_CM = '{analyzeType.ToDescription()}'";
        //    sql += $" AND PTC_SEQ IN ({pixels})";
        //    instance.SaveQuery(sql);

        //    // 데이터 삭제 (particle)
        //    sql = $" DELETE FROM PARTICLE_RESULT WHERE 1=1"
        //        + $"  AND DATA_SEQ = '{GlobalVariable.dataSeq}'"
        //        + $"  AND FILE_SEQ = '{fileSeq}'"
        //        + $"  AND ANLY_SEQ = '{anlySeq}'"
        //        + $"  AND ANLY_CLS_CM = '{analyzeType.ToDescription()}'"
        //        + $"  AND PTC_SEQ IN {sqlInParticle} ";
        //    instance.SaveQuery(sql);
        //    return true;
        //}
        #endregion

    }
}
