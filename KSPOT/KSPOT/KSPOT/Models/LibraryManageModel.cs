using KSPOT.Helpers.Database;
using System.Data;

namespace KSPOT.Models
{
    class LibraryManageModel
    {
        private SQLiteSingleton instance;

        public LibraryManageModel()
        {
            Setup();
        }

        public void Setup()
        {
            instance = SQLiteSingleton.Instance;
        }

        #region Load Query
        public DataTable loadMaterialInfo(string materialCode)
        {
            string sql = $" SELECT CD_DESC_REP, CD_DESC_KO, CD_DESC_EN, ATTR1 FROM CODE_MASTER" 
                       + $" WHERE MODULE='MTRL_CLS' AND CD='{materialCode}'"
                       + $"  AND ATTR2 LIKE '%{GlobalVariable.licenseType.ToDescription()}%'";
            var dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }
        public DataTable loadMaterialSortNo(string materialName = "")
        {
            string sql = $" SELECT (CASE"
                       + $"  WHEN (SELECT SORT_NO FROM CODE_MASTER WHERE MODULE='MTRL_CLS' AND CD_DESC_REP='{materialName}') IS NULL"
                       + $"  THEN COUNT(SORT_NO) + 1"
                       + $"  ELSE (SELECT SORT_NO FROM CODE_MASTER WHERE MODULE='MTRL_CLS' AND CD_DESC_REP='{materialName}') END) AS LAST_NO"
                       + $" FROM CODE_MASTER WHERE MODULE='MTRL_CLS'"
                       + $"  AND ATTR2 LIKE '%{GlobalVariable.licenseType.ToDescription()}%'";
            var dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public DataTable loadLibraryMaterial()
        {
            string sql = $" SELECT CD AS CODE, CD_DESC_REP AS NAME, ATTR1 FROM CODE_MASTER WHERE 1=1"
                       + $"  AND MODULE='MTRL_CLS' AND DEL_YN='N'"
                       + $"  AND ATTR2 LIKE '%{GlobalVariable.licenseType.ToDescription()}%'"
                       + $" ORDER BY SORT_NO";
            var dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public DataTable loadSpectrumFile(string materialName)
        {
            string sql = $" SELECT SPT_SEQ AS CODE, SPT_NM AS NAME FROM LIBRARY_SPECTRUM WHERE 1=1"
                       + $" AND DEL_YN='N'";
            if (!string.IsNullOrEmpty(materialName))
                sql += $" AND MTRL_CLS_CM='{materialName}'";

            var dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public DataTable loadSpectrumCoordinate(string spectrumSeq)
        {
            string sql = $" SELECT CAST(POS_X AS REAL) AS POS_X, CAST(POS_Y AS REAL) AS POS_Y FROM LIBRARY_SPECTRUM_DATA WHERE 1=1"
                       + $" AND SPT_SEQ='{spectrumSeq}' AND DEL_YN='N'";
            var dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }

        public string loadMaterialName(string spectrumSeq)
        {
            string sql = $" SELECT MTRL_CLS_CM FROM LIBRARY_SPECTRUM WHERE DEL_YN='N'"
                       + $" AND SPT_SEQ='{spectrumSeq}'";
            var dt = (DataTable)instance.LoadQuery(sql);

            if (dt.Rows.Count > 0)
                return dt.Rows[0]["MTRL_CLS_CM"].ToString();
            else
                return null;
        }
        public string loadMaterialHex(string materialCode)
        {
            string sql = $" SELECT CD, ATTR1 FROM CODE_MASTER"
                       + $" WHERE MODULE='MTRL_CLS' AND CD='{materialCode}'";
            var dt = (DataTable)instance.LoadQuery(sql);
            if (dt.Rows.Count == 0)
                return null; // 예외처리

            return dt.Rows[0]["ATTR1"].ToString();
        }
        #endregion
        #region Save Query
        /*
        public void saveMaterialInfo(string strCode, string strEng, string hexCode, int sortNo)
        {
            string sql = $" INSERT OR REPLACE INTO CODE_MASTER (MODULE, MODULE_CMT, CD, CD_DESC_REP, CD_DESC_KO, CD_DESC_EN, ATTR1, ATTR2, SORT_NO, DEL_YN, FRST_REG_USR, LAST_UPDT_USR)"
                       + $" VALUES ("
                       + $" 'MTRL_CLS',"
                       + $" '라이브러리 물질',"
                       + $" '{strCode}',"
                       + $" '{strCode}',"
                       + $" '{SQLQueryOption.Equal(strEng)}'," // CD_DESC_KO
                       + $" '{SQLQueryOption.Equal(strEng)}'," // CD_DESC_EN
                       + $" '{hexCode}'," // ATTR1: HexCode
                       + $" '{Helpers.License.LicenseAuthManager.loadMaterialAuth()}'," // ATTR2: LicenseType
                       + $" '{sortNo}',"
                       + $" 'N',"
                       + $" 'SYSTEM',"
                       + $" 'SYSTEM')";
            instance.SaveQuery(sql);
        }*/
        public void updateMaterialColor(string strCode, string hexCode)
        {
            string sql = $" UPDATE CODE_MASTER SET"
                       + $"  ATTR1='{hexCode}',"
                       + $"  LAST_UPDT_DT=datetime('now','localtime'),"
                       + $"  LAST_UPDT_USR='{GlobalVariable.programUser}'"
                       + $" WHERE MODULE='MTRL_CLS' AND CD='{strCode}'";
            instance.SaveQuery(sql);
        }

        public string saveSptectrumFile(string spectrumNam, string materialCode)
        {
            string rsltVal = "";
            //SPT_SEQ LastNumber Inquiry
            string sptSeqQuery = " SELECT count(SPT_SEQ) AS LAST_NO FROM LIBRARY_SPECTRUM "; //  WHERE DEL_YN = 'N'
            var sptNum = (DataTable)instance.LoadQuery(sptSeqQuery);
            
            if (sptNum != null && sptNum.Rows.Count > 0)
            {
                rsltVal = sptNum.Rows[0].ItemArray[0].ToString();
                int sptSeq = int.Parse(rsltVal) + 1;
                string query = $" INSERT OR REPLACE INTO LIBRARY_SPECTRUM (SPT_SEQ, SPT_NM, MTRL_CLS_CM, FRST_REG_USR, LAST_UPDT_USR)"
                             + $" VALUES ("
                             + $" '{sptSeq}',"    //SPT_SEQ
                             + $" '{SQLQueryOption.Equal(spectrumNam)}',"    //SPT_NM
                             + $" '{materialCode}',"   //MTRL_CLS_CM
                             + $" 'SYSTEM','SYSTEM')";
                instance.SaveQuery(query);
                rsltVal = sptSeq.ToString();
            }

            return rsltVal;
        }
        public bool saveSptectrumFileData(DataTable table)
        {
            bool returnval = false;
            instance.SaveDataTable(table, "LIBRARY_SPECTRUM_DATA");
            return returnval;
        }

        public void removeLibraryMaterial(string materialCode)
        {
            string materialQuery = $" UPDATE CODE_MASTER SET DEL_YN='Y',"
                                 + $"  LAST_UPDT_DT=datetime('now','localtime'), LAST_UPDT_USR='{GlobalVariable.programUser}'"
                                 + $" WHERE CD='{materialCode}' AND MODULE='MTRL_CLS'";
            instance.DeleteQuery(materialQuery);

            string sptSeqQuery = $" SELECT SPT_SEQ FROM LIBRARY_SPECTRUM WHERE MTRL_CLS_CM='{materialCode}' AND DEL_YN='N'";
            var sptSeq = (DataTable)instance.LoadQuery(sptSeqQuery);

            
            if(sptSeq != null && sptSeq.Rows.Count > 0)
            {
                string spectrumFileQuery = $" UPDATE LIBRARY_SPECTRUM_DATA SET DEL_YN='Y',"
                                         + $"  LAST_UPDT_DT=datetime('now','localtime'), LAST_UPDT_USR='{GlobalVariable.programUser}'" 
                                         + $" WHERE";
                for (int row = 0; row < sptSeq.Rows.Count; row++)
                {
                    spectrumFileQuery += $" SPT_SEQ='{sptSeq.Rows[row]["SPT_SEQ"].ToString()}'";

                    if (row != sptSeq.Rows.Count - 1)
                        spectrumFileQuery += " OR";
                }

                instance.DeleteQuery(spectrumFileQuery);

                string spectrumQuery = $" UPDATE LIBRARY_SPECTRUM SET DEL_YN='Y',"
                                     + $"  LAST_UPDT_DT=datetime('now','localtime'), LAST_UPDT_USR='{GlobalVariable.programUser}'" 
                                     + $" WHERE MTRL_CLS_CM='{materialCode}'";
                instance.DeleteQuery(spectrumQuery);
            }            
        }

        public void removeSpectrumFile(string sptSeq)
        {
            string spectrumFileQuery = $" UPDATE LIBRARY_SPECTRUM_DATA SET DEL_YN='Y'," 
                                     + $"  LAST_UPDT_DT=datetime('now','localtime'), LAST_UPDT_USR='{GlobalVariable.programUser}'" 
                                     + $" WHERE SPT_SEQ='{sptSeq}'";
            instance.DeleteQuery(spectrumFileQuery);

            string spectrumQuery = $" UPDATE LIBRARY_SPECTRUM SET DEL_YN='Y',"
                                 + $"  LAST_UPDT_DT=datetime('now','localtime'), LAST_UPDT_USR='{GlobalVariable.programUser}'"
                                 + $" WHERE SPT_SEQ='{sptSeq}'";
            instance.DeleteQuery(spectrumQuery);
        }
        #endregion

    }
}
