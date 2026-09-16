using DevExpress.XtraEditors;
using KSPOT.Helpers;
using System;
using System.Runtime.InteropServices;

using KSPOT.Helpers.Database;

namespace KSPOT.Models
{
    class VisualPrintModel
    {
        private PythonExecute pyDotNet;
        private SQLiteSingleton instance;

        public VisualPrintModel()
        {
            Setup();
        }

        public void Setup()
        {
            pyDotNet = PythonExecute.Instance;
            instance = SQLiteSingleton.Instance;
        }

        #region Load Query
        public System.Data.DataTable loadFileList(string d_seq)
        {
            //string sql = "SELECT * FROM FILE WHERE DATA_SEQ = '" + d_seq + "'";
            string sql = $"SELECT * FROM FILE WHERE DATA_SEQ = '{d_seq}' AND DEL_YN = 'N'"
                       + $"ORDER BY DATA_SEQ, FILE_SEQ";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            return dt;
        }
        public int loadFileMaxIndex(string d_seq)
        {
            //string sql = "SELECT * FROM FILE WHERE DATA_SEQ = '" + d_seq + "'";
            string sql = $"SELECT MAX(FILE_SEQ) AS FILE_SEQ FROM FILE WHERE DATA_SEQ = '{d_seq}' AND DEL_YN = 'N'"
                       + $"ORDER BY DATA_SEQ, FILE_SEQ";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            if (dt.Rows.Count == 0)
                return 0;
            Int32.TryParse(dt.Rows[0]["FILE_SEQ"].ToString(), out int maxIndex);
            return maxIndex;
        }

        public System.Data.DataTable loadDataAnalysisList(string d_seq, AnalyzeType analyzeType)
        {
            // 파일 1건 분석 후 파일 추가 등록 시 추가된 파일은 분석이 되지 않았으므로 리스트에서 제외
            // 그냥 파일 추가시에 기존 분석된 거 DEL Y 처리하자
            //string sql = $" WITH IS_ANALYSIS AS ("
            //           + $"  SELECT ANLY_SEQ, COUNT(*) AS CNT FROM ("
            //           + $"   SELECT ANLY_SEQ, FILE_SEQ FROM ("
            //           + $"    SELECT * FROM PARTICLE_RESULT"
            //           + $"    WHERE DATA_SEQ='{d_seq}' AND ANLY_CLS_CM='{analyzeType.ToDescription()}'"
            //           + $"    GROUP BY DATA_SEQ, FILE_SEQ, ANLY_CLS_CM, ANLY_SEQ"
            //           + $"   ) GROUP BY ANLY_SEQ, FILE_SEQ"
            //           + $"  ) GROUP BY FILE_SEQ"
            //           + $" )"
            //           + $" SELECT NULL AS NO, T.ANLY_SEQ, T.THRESHOLD, T.LAST_LOAD_DT FROM ("
            //           + $"  SELECT *, COUNT(*) AS FCNT FROM DATA_ANALYZE DA"
            //           + $"  LEFT OUTER JOIN FILE F ON DA.DATA_SEQ=F.DATA_SEQ"
            //           + $"  WHERE DA.DEL_YN='N'"
            //           + $"  GROUP BY DA.ANLY_SEQ"
            //           + $" ) T"
            //           + $" INNER JOIN IS_ANALYSIS ON T.ANLY_SEQ=IS_ANALYSIS.ANLY_SEQ AND T.FCNT=IS_ANALYSIS.CNT";

            //string sql = $" SELECT NULL AS NO, ANLY_SEQ, THRESHOLD, LAST_LOAD_DT FROM DATA_ANALYZE"
            //           + $" WHERE DATA_SEQ='{d_seq}' AND ANLY_CLS_CM='{analyzeType.ToDescription()}' AND DEL_YN='N'"
            //           + $" ORDER BY LAST_LOAD_DT DESC";

            string sql = $" SELECT NULL AS NO, DA.ANLY_SEQ, DA.THRESHOLD,"
                       //+ $"  DA.LAST_LOAD_DT"
                       + $"  STRFTIME('{SQLiteCultureDateTime.US.ToDescription()}', DA.LAST_LOAD_DT) AS LAST_LOAD_DT"
                       + $" FROM DATA_ANALYZE DA"
                       + $" INNER JOIN PARTICLE_RESULT PR ON DA.DATA_SEQ=PR.DATA_SEQ AND DA.ANLY_CLS_CM=PR.ANLY_CLS_CM AND DA.ANLY_SEQ=PR.ANLY_SEQ"
                       + $" WHERE DA.DATA_SEQ='{d_seq}' AND DA.ANLY_CLS_CM='{analyzeType.ToDescription()}' AND DA.DEL_YN='N'"
                       + $" GROUP BY DA.DATA_SEQ, DA.ANLY_CLS_CM, DA.ANLY_SEQ, DA.THRESHOLD"
                       + $" ORDER BY DA.LAST_LOAD_DT DESC";

            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public string loadNewFileSeq(string p_seq)
        {
            string sql = "SELECT IFNULL((MAX(FILE_SEQ) + 1), 1) AS FILE_SEQ FROM FILE WHERE 1=1"
                       + " AND DATA_SEQ = '" + p_seq + "' AND DEL_YN = 'N'";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            return dt.Rows[0]["FILE_SEQ"].ToString();
        }

        public string loadNewAnalysisSeq(string d_seq, AnalyzeType analyzeType)
        {
            string sql = $" SELECT IFNULL((MAX(ANLY_SEQ) + 1), 1) AS ANLY_SEQ FROM DATA_ANALYZE WHERE 1=1"
                       + $"  AND DATA_SEQ='{d_seq}' AND ANLY_CLS_CM='{analyzeType.ToDescription()}'";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            return dt.Rows[0]["ANLY_SEQ"].ToString();
        }

        public string findSameThreshold(string d_seq, AnalyzeType analyzeType, double threshold)
        {
            string sql = $" SELECT ANLY_SEQ FROM DATA_ANALYZE WHERE 1=1"
                       + $"  AND DATA_SEQ='{d_seq}' AND ANLY_CLS_CM='{analyzeType.ToDescription()}' AND THRESHOLD={threshold} AND DEL_YN='N'";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);

            if (dt.Rows.Count == 0)
                return string.Empty;

            return dt.Rows[0]["ANLY_SEQ"].ToString();
        }

        public System.Data.DataTable loadFileInfo(string p_seq, string f_seq)
        {
            string sql = "SELECT * FROM FILE WHERE 1=1"
                       + " AND DATA_SEQ = '" + p_seq + "' AND FILE_SEQ = '" + f_seq + "' ";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public string loadPositionLegend(EnviHeaderStruct structs, int posX, int posY)
        {
            // 실제 좌표 찾기
            double realX = new DataFileManager().convertRealXCoordinate(structs, posX);
            double realY = new DataFileManager().convertRealYCoordinate(structs, posY);
            int point = (posY * Convert.ToInt32(structs.lines)) + posX;

            //string legend = $"point: {realX} ㎛, {realY} ㎛, sequence #{point}";
            string legend = $"X: {realX} ㎛, Y: {realY} ㎛";
            return legend;
        }
        #endregion
        #region Save Query
        public void updateAnalysisLoadDate(string dataSeq, string anlySeq, AnalyzeType analyzeType)
        {
            string sql = $" UPDATE DATA_ANALYZE SET" 
                       + $"  LAST_UPDT_DT=datetime('now','localtime'), LAST_UPDT_USR='{GlobalVariable.programUser}'" 
                       + $" WHERE DATA_SEQ='{dataSeq}' AND ANLY_SEQ='{anlySeq}' AND ANLY_CLS_CM='{analyzeType.ToDescription()}'";
            instance.SaveQuery(sql);
        }

        public void clearAllFiles(string d_seq)
        {
            string sql = $" UPDATE FILE SET DEL_YN='Y', LAST_UPDT_DT=datetime('now','localtime'), LAST_UPDT_USR='{GlobalVariable.programUser}' WHERE DATA_SEQ='{d_seq}';"
                       + $" DELETE FROM PARTICLE WHERE DATA_SEQ='{d_seq}';"
                       + $" DELETE FROM PARTICLE_RESULT WHERE DATA_SEQ='{d_seq}';";
            instance.SaveQuery(sql);
        }
        public bool clearResultData(string anlySeq, AnalyzeType analyzeType)
        {
            string sql = string.Empty;

            // 데이터 초기화
            sql = $" DELETE FROM PARTICLE WHERE DATA_SEQ='{GlobalVariable.dataSeq}' "
                + $"  AND ANLY_SEQ='{anlySeq}' AND ANLY_CLS_CM='{analyzeType.ToDescription()}'; ";
            instance.SaveQuery(sql);

            // 데이터 초기화
            sql = $" DELETE FROM PARTICLE_RESULT WHERE DATA_SEQ='{GlobalVariable.dataSeq}' "
                + $"  AND ANLY_SEQ='{anlySeq}' AND ANLY_CLS_CM='{analyzeType.ToDescription()}'; ";
            instance.SaveQuery(sql);

            return true;
        }
        #endregion

        public void OnClickEvent()
        {

        }

    }
}
