using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using KSPOT.Helpers.Database;

namespace KSPOT.Models
{
    class PreferenceModel
    {
        private SQLiteSingleton instance;

        public PreferenceModel()
        {
            Setup();
        }

        public void Setup()
        {
            instance = SQLiteSingleton.Instance;
        }

        #region Load Query
        public string loadPreferenceData(string module, string code, string defaultItems = "")
        {
            string sql = $" SELECT MODULE, CODE, ITEMS FROM PREFERENCE"
                       + $" WHERE MODULE = '{module}' AND CODE = '{code}' ";
            DataTable dt = (DataTable)instance.LoadQuery(sql);

            // 값이 없는경우 기본 값 입력 후 조회
            if (dt.Rows.Count == 0)
            {
                savePreferenceData(module, code, defaultItems);
                dt = (DataTable)instance.LoadQuery(sql);
            }

            return dt.Rows[0]["ITEMS"].ToString();
        }
        public string loadVersionNumber()
        {
            string sql = $" SELECT MAX(VERSION) AS VERSION FROM Z_VERSION";
            DataTable dt = (DataTable)instance.LoadQuery(sql);

            if (dt.Rows.Count == 0)
                return "";

            string versionNumber = dt.Rows[0]["VERSION"].ToString();
            versionNumber = versionNumber.Replace("V", "");
            return versionNumber;
        }
        #endregion
        #region Save Query
        public bool savePreferenceData(string module, string code, string items)
        {
            string sql = $" INSERT OR REPLACE INTO PREFERENCE VALUES"
                       + $" ('{module}', '{code}', '{items}') ";
            instance.SaveQuery(sql);
            return true;
        }

        //public bool clearPreferenceData(string module)
        //{
        //    string sql = $" DELETE FROM PREFERENCE WHERE MODULE = '{module}'";
        //    instance.SaveQuery(sql);
        //    return true;
        //}
        public bool clearPreferenceData()
        {
            string sql = $" DELETE FROM PREFERENCE";
            instance.SaveQuery(sql);
            return true;
        }
        #endregion

        //public struct License
        //{
        //    public static string Module { get { return "License"; } }
        //    public static string Key { get { return "Key"; } }
        //    public static string Type { get { return "Type"; } }
        //    public static string CreatedDate { get { return "CreatedDate"; } }
        //    public static string ExpiresDate { get { return "ExpiredDate"; } }
        //    public static string MachineCode { get { return "MachineCode"; } }
        //    public static string TrialActivation { get { return "TrialActivation"; } }
        //    public static string isTimeLimit { get { return "isTimeLimit"; } }
        //    public static string isTrial { get { return "isTrial"; } }
        //    public static string AuthenticationMethod { get { return "AuthenticationMethod"; } }
        //}

        public struct StartupAlert
        {
            public static string Module { get { return "StartupAlert"; } }
            public static string Quickguide { get { return "Quickguide"; } }
            public static bool Quickguide_Default { get { return true; } }
        }

        public struct Environment
        {
            public static string Module { get { return "Environment"; } }
            public static string Theme { get { return "Theme"; } }
            public static string CurrentFolder { get { return "CurrentFolder"; } }
            public static string CurrentFolder_Default { get { return System.Environment.GetFolderPath(System.Environment.SpecialFolder.DesktopDirectory); } }
        }

        public struct MatImage
        {
            public static string Module { get { return "MatImage"; } }
            public static string Resolution { get { return "Resolution"; } }

            public static double Resolution_Original { get { return 1; } }
            public static double Resolution_High { get { return 0.75; } }
            public static double Resolution_Medium { get { return 0.5; } }
            public static double Resolution_Low { get { return 0.25; } }
            public static double Resolution_VeryLow { get { return 0; } }
        }

        public struct Analysis
        {
            public static string Module { get { return "Analysis"; } }
            public static string Threshold_AI { get { return "Threshold_AI"; } }
            public static string Threshold_PS { get { return "Threshold_PS"; } }
            public static string Threshold_AI16 { get { return "Threshold_AI16"; } }

            public static double Threshold_AI_Default { get { return 0.9; } }
            public static double Threshold_AI_Maximum { get { return 1.0; } }
            public static double Threshold_AI_Minimum { get { return 0; } }
            public static int Threshold_AI_DivideNumber { get { return 1000; } }

            //public static double Threshold_AI16_Default { get { return 0.995; } }
            //public static double Threshold_AI16_Maximum { get { return 1.000; } }
            //public static double Threshold_AI16_Minimum { get { return 0.990; } }
            //public static int Threshold_AI16_DivideNumber { get { return 1000; } }
            public static double Threshold_AB_Default { get { return 0.9; } }
            public static double Threshold_AB_Maximum { get { return 1.0; } }
            public static double Threshold_AB_Minimum { get { return 0; } }
            public static int Threshold_AB_DivideNumber { get { return 10; } }

            public static int Threshold_PS_Default { get { return 70; } }
            public static int Threshold_PS_Maximum { get { return 100; } }
            public static int Threshold_PS_Minimum { get { return 50; } }
            public static int Threshold_PS_DivideNumber { get { return 1; } }
        }
        public struct Report
        {
            public static string Module { get { return "Report"; } }
            public static string Match { get { return "Match"; } }
            public static string Area { get { return "Area"; } }
            public static string Length { get { return "Length"; } }
            public static string Width { get { return "Width"; } }
            public static string Shape { get { return "Shape"; } }
            public static string ReportFile { get { return "ReportFile"; } }
            public static string IntervalSize { get { return "IntervalSize"; } }
            public static string VideoImage { get { return "VideoImage"; } }
            public static string ChemImage { get { return "ChemImage"; } }
            public static string NoneImage { get { return "NoneImage"; } }
            public static string CoverTitle01 { get { return "CoverTitle01"; } }
            public static string MainTitle01 { get { return "MainTitle01"; } }
            public static string MainTitle02 { get { return "MainTitle02"; } }
            public static string MainTitle03 { get { return "MainTitle03"; } }
            public static string MainTitle04 { get { return "MainTitle04"; } }
            public static string MainTitle05 { get { return "MainTitle05"; } }
            public static string MainTitle06 { get { return "MainTitle06"; } }

            public static bool Match_Default { get { return true; } }
            public static bool Area_Default { get { return true; } }
            public static bool Length_Default { get { return true; } }
            public static bool Width_Default { get { return true; } }
            public static bool Shape_Default { get { return false; } }
            public static bool ReportFile_Default { get { return false; } }
            public static int IntervalSize_Default { get { return 100; } }
            public static bool VideoImage_Default { get { return true; } }
            public static bool ChemImage_Default { get { return false; } }
            public static bool NoneImage_Default { get { return false; } }
            public static string CoverTitle01_Default { get { return "Microplastic analysis report"; } }
            public static string MainTitle01_Default { get { return "Collected spectra"; } }
            public static string MainTitle02_Default { get { return "Identified library components"; } }
            public static string MainTitle03_Default { get { return "Size distribution interval list"; } }
            public static string MainTitle04_Default { get { return "Libaray spectrum"; } }
            public static string MainTitle05_Default { get { return "Analyzed image"; } }
            public static string MainTitle06_Default { get { return "Merged image"; } }
        }
    }
}
