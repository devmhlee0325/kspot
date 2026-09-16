using KSPOT.Helpers.Database;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSPOT.Models
{
    class SpectrumFileEditModel
    {
        private SQLiteSingleton instance;

        public SpectrumFileEditModel()
        {
            Setup();
        }

        private void Setup()
        {
            instance = SQLiteSingleton.Instance;
        }

        #region Load Query
        public string[] LoadMaterialCode(string seq)
        {
            string[] mCode = null;

            string query = $" SELECT SPT_NM, MTRL_CLS_CM FROM LIBRARY_SPECTRUM WHERE SPT_SEQ = '{seq}' AND DEL_YN = 'N' ";
            var rslt = (DataTable)instance.LoadQuery(query);

            if (rslt != null && rslt.Rows.Count > 0)
            {
                mCode = new string[2];

                mCode[0] = rslt.Rows[0]["SPT_NM"].ToString();
                mCode[1] = rslt.Rows[0]["MTRL_CLS_CM"].ToString(); 
            }

            return mCode;
        }

        public DataTable LoadSpectrumCoordinate(string seq)
        {
            string sql = "SELECT POS_X, CAST(POS_Y AS REAL) AS POS_Y FROM LIBRARY_SPECTRUM_DATA WHERE 1=1"
                       + $" AND SPT_SEQ = '{seq}' AND DEL_YN = 'N' ";
            var dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }
        #endregion
        #region Save Query
        public void EditLibrarySpectrum(string fileName, string seq)
        {
            string sql = $" UPDATE LIBRARY_SPECTRUM SET" 
                       + $"  SPT_NM = '{SQLQueryOption.Equal(fileName)}'," 
                       + $"  LAST_UPDT_DT=datetime('now','localtime'), LAST_UPDT_USR='{GlobalVariable.programUser}'" 
                       + $" WHERE SPT_SEQ = '{seq}'";
            instance.SaveQuery(sql);
        }

        public void EditLibrarySpectrumData(DataTable table , string seq)
        {
            if(table != null && table.Rows.Count > 0)
            {
                string query = " INSERT OR REPLACE INTO LIBRARY_SPECTRUM_DATA (SPT_SEQ, POS_X, POS_Y) VALUES ";

                for (int row = 0; row < table.Rows.Count; row++)
                {
                    query += "("
                        + $" '{seq}', "
                        + $" '{table.Rows[row][0]}', "
                        + $" '{table.Rows[row][1]}' "
                        + "),";
                }

                query = query.Substring(0, query.Length - 1);

                instance.SaveQuery(query);
            }
        }

        public void DeleteLibrarySpectrumData(string seq)
        {
            string sql = $"DELETE FROM LIBRARY_SPECTRUM_DATA WHERE SPT_SEQ = '{seq}'";
            instance.SaveQuery(sql);
        }
        #endregion

    }
}
