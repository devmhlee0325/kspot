using KSPOT.Helpers.Database;
using System;
using System.Data;

namespace KSPOT.Models
{
    class ThemeInfoModel
    {
        private SQLiteSingleton instance;
        public ThemeInfoModel()
        {
            Setup();
        }

        private void Setup()
        {
            instance = SQLiteSingleton.Instance;
        }

        #region Load Query
        internal DataTable InitProjectId()
        {
            string sql = " SELECT COALESCE(MAX(PROJ_SEQ) + 1, 1) AS NEW_SEQ FROM PROJECT; ";
            var dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }

        internal DataTable loadItemClassList()
        {
            string sql = $"SELECT CD, CD_DESC_EN FROM CODE_MASTER WHERE MODULE='ITEM_CLS' AND DEL_YN='N' ORDER BY SORT_NO";
            var dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }
        internal DataTable loadItemClassDetailList(string parentCode = "")
        {
            string sql = $"SELECT CD, CD_DESC_KO, ATTR1 FROM CODE_MASTER WHERE MODULE='ITEM_DET' AND DEL_YN='N'";
            if (parentCode.Length > 0)
                sql += $" AND CD LIKE '{parentCode}%' ";
            var dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }

        internal DataTable loadProjectInfo(string seq)
        {
            string sql = $" SELECT * FROM PROJECT WHERE PROJ_SEQ = '{seq}'";
            var dt = (DataTable)instance.LoadQuery(sql);
            return dt;
        }

        internal string loadDefaultTitle()
        {
            //GlobalVariable.defaultTitle;
            //string sql = $" SELECT * FROM PROJECT WHERE PROJ_NM LIKE '{GlobalVariable.defaultProjectTitle} %' AND DEL_YN='N' ORDER BY PROJ_NM DESC";
            string sql = $" SELECT * FROM PROJECT WHERE PROJ_NM LIKE '{GlobalVariable.defaultProjectTitle} %' AND DEL_YN='N'"
                       + $" ORDER BY CAST(SUBSTR(PROJ_NM, LENGTH('{GlobalVariable.defaultProjectTitle}') + 2) AS INTEGER) DESC"
                       + $" LIMIT 1";
            var dt = (DataTable)instance.LoadQuery(sql);

            string title = string.Empty;
            if (dt.Rows.Count > 0)
            {
                string num = dt.Rows[0]["PROJ_NM"].ToString().Replace($"{GlobalVariable.defaultProjectTitle}", "").Trim();
                try { title = (int.Parse(num) + 1).ToString(); }
                catch (FormatException ex)
                {
                    Console.WriteLine($"loadDefaultTitle Error: {ex.Message}");
                    return GlobalVariable.defaultProjectTitle;
                }
                title = $"{GlobalVariable.defaultProjectTitle} {title}";
            }
            else
                title = $"{GlobalVariable.defaultProjectTitle} 1";

            return title;
        }

        internal bool isDuplicateTitle(string id, string title)
        {
            if (string.IsNullOrEmpty(title))
                return false;

            string sql = $"SELECT PROJ_NM FROM PROJECT WHERE PROJ_SEQ != '{id}' AND PROJ_NM='{title}' AND DEL_YN='N'";
            var dt = (System.Data.DataTable)instance.LoadQuery(sql);
            return dt.Rows.Count > 0 ? true : false;
        }
        #endregion
        #region Save Query
        //internal void ProjectInfoSave(string projId, string projName, string projObj, string projRemark, string itemClassCode)
        //{
        //    string sql = "INSERT OR REPLACE INTO PROJECT (PROJ_SEQ, PROJ_NM, PROJ_OBJ, PROJ_RMK, ITEM_CLS_CM, DEL_YN, FRST_REG_USR, LAST_UPDT_USR) VALUES "
        //               + $" ( '{projId}', '{projName}', '{projObj}', '{projRemark}', '{itemClassCode}', 'N', '{GlobalVariable.programUser}', '{GlobalVariable.programUser}')";
        //    instance.SaveQuery(sql);
        //}
        internal bool ProjectInfoSave(string projId, string projName, string projObj, string projRemark)
        {
            // valiation
            if (string.IsNullOrEmpty(projName) == true) { return false; }

            string sql = $" INSERT OR REPLACE INTO PROJECT (PROJ_SEQ, PROJ_NM, PROJ_OBJ, PROJ_RMK, DEL_YN, FRST_REG_DT, FRST_REG_USR, LAST_UPDT_DT, LAST_UPDT_USR) VALUES("
                       + $" '{projId}',"
                       + $" '{SQLQueryOption.Equal(projName)}',"
                       + $" '{SQLQueryOption.Equal(projObj)}',"
                       + $" '{SQLQueryOption.Equal(projRemark)}',"
                       + $" 'N',"
                       + $" (SELECT FRST_REG_DT FROM PROJECT WHERE PROJ_SEQ='{projId}'), '{GlobalVariable.programUser}',"
                       + $" NULL, '{GlobalVariable.programUser}')";
            instance.SaveQuery(sql);
            return true;
        }
        #endregion

    }
}
