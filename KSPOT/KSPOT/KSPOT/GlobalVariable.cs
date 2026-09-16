using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel;
using System.Reflection;
using System.Configuration;

namespace KSPOT
{
    class GlobalVariable
    {
        public static string SYSTEM_DIR = System.IO.Path.Combine(System.Windows.Forms.Application.StartupPath, "..", "System");
        public static string PYWORK_DIR = System.IO.Path.Combine(System.Windows.Forms.Application.StartupPath, "..", "..", "Python");
        public static string PYCODE_DIR = System.IO.Path.Combine(PYWORK_DIR, "code");
        public static string PYDATA_DIR = System.IO.Path.Combine(PYWORK_DIR, "data");

        // System Root 경로
        public static string OUTPUT_DIR = System.IO.Path.Combine(System.Windows.Forms.Application.StartupPath, "..", "Output");
        public static string ENVI_DIR = System.IO.Path.Combine(OUTPUT_DIR, "Envi"); // Output > Envi
        public static string REPORT_DIR = System.IO.Path.Combine(OUTPUT_DIR, "Report"); // Output > Report
        //public static string LICENSE_DIR = System.IO.Path.Combine(OUTPUT_DIR, "License"); // Output > License
        public static string LOGO_DIR = System.IO.Path.Combine(REPORT_DIR, "Logo"); // Output > Report > Logo
        public static string LOGO_PATH = System.IO.Path.Combine(LOGO_DIR, "logo.png");
        public static string LOG_DIR = System.IO.Path.Combine(SYSTEM_DIR, "Logs");
        public static string LOG_ERROR_PATH = System.IO.Path.Combine(LOG_DIR, "KSPOT_ERROR.log");
        public static string LOG_TEST_PATH = System.IO.Path.Combine(LOG_DIR, "KSPOT_TEST.log");
        public static string RELEASE_PATH = System.IO.Path.Combine(SYSTEM_DIR, "ReleaseNotes.txt");
        public static string APPICON_PATH = System.IO.Path.Combine(System.Windows.Forms.Application.StartupPath, "..", "..", "logo_kspot_128.ico");

        // Local App Data(Config) 경로
        public static string CONFIG_DIR = $"{System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CHEMINET", "KSPOT")}";
        public static string LICENSE_DIR = System.IO.Path.Combine(CONFIG_DIR, "Activation"); // LocalAppData > KSPOT > Activation
        public static string LICENSE_PATH = System.IO.Path.Combine(LICENSE_DIR, "Activation.txt");

        public static string MOSAIC_PATH(string p_seq, string f_seq) { return System.IO.Path.Combine(GlobalVariable.ENVI_DIR, p_seq, f_seq + ".png"); }
        //public static string REPORT_VIDEO_PATH(string p_seq, AnalyzeType analyzeType, int fileIdx) { return System.IO.Path.Combine(GlobalVariable.REPORT_DIR, p_seq, analyzeType.ToDescription() + (fileIdx + 1).ToString() + ".png"); }
        public static string REPORT_IMAGE_PATH(string p_seq, int fileIdx) { return System.IO.Path.Combine(GlobalVariable.REPORT_DIR, p_seq, AnalyzeType.AI.ToDescription() + (fileIdx + 1).ToString() + ".png"); }
        public static string REPORT_IMAGE_PATH(string p_seq, int fileIdx, ImageTypeSuffix imageType) { return System.IO.Path.Combine(GlobalVariable.REPORT_DIR, p_seq, AnalyzeType.AI.ToDescription() + (fileIdx + 1).ToString() + imageType.ToDescription() + ".png"); }

        public static string programUser { get; set; } = "USER";
        public static string dataSeq { get; set; } = null;
        public static string anlySeq { get; set; } = null;

        // License Type
        public static LicenseType licenseType { get; set; }
        //public static LicenseType licenseType { get; set; } = LicenseType.Trial;

        public static System.Drawing.Color defaultChartForeColor = System.Drawing.Color.WhiteSmoke;
        public static System.Drawing.Brush defaultChartBrushColor = System.Drawing.Brushes.WhiteSmoke;
        public static string defaultChartPalette = "Slipstream"; // default palette
        public static string defaultProjectTitle = "Project"; // default title
        public static string defaultSampleTitle = "Sample"; // default title

        // OpenCv 관련
        public const int MATPANEL_MARGIN = 30;
    }

    public enum AuthenticationType
    {
        [Description("Online")] Online,
        [Description("Offline")] Offline,
    }

    public enum ProgramStep
    {
        Initialize = 0,
        themeList = 1,
        ProjectList = 2,
        VisualPrint = 3,
        AnalysisData = 4,
    }

    public enum LoadingType
    {
        None = 0,
        Wait = 1,
        Splash = 2,
    }

    public enum LicenseType
    {
        [Description("")] NoLicense = 0,
        [Description("L001")] Perpetual = 1,
        [Description("L002")] Subscription = 2,
        [Description("L003")] Lite = 3,
        [Description("L009")] Trial = 9,
    }

    public enum DataFileType
    {
        [Description("ENVI")] Envi = 1,
        [Description("MAP")] Map = 2,
    }

    // AnalysisData
    public enum AnalyzeType
    {
        [Description("A")] AI,
        [Description("C")] PS,
        [Description("AB")] AB,
        [Description("Total")] Total
    }

    public enum AnalyzeState
    {
        [Description("No analyze")] RED = 0,
        [Description("Completed")] GREEN = 1,
        [Description("Analyzing")] YELLOW = 2,
        [Description("Passed")] Blue = 3,
        [Description("Unknown")] GRAY=9,
    }

    public enum ParticleEditState
    {
        [Description("Merge")] Merge = 1,
        [Description("Delete")] Delete = 2,
        [Description("Edit")] Edit = 3,
    }

    // Report
    public enum ImageTypeSuffix
    {
        [Description("V")] Video = 0,
        [Description("C")] Chemical = 1,
        [Description("")] None = 2,
    }

    public enum PreferenceType
    {
        [Description("Theme")] Theme = 1,
        [Description("Working default folder")] CurrentFolder = 2,
        [Description("Video image resolution")] ImageResolution = 3,
        [Description("Classification")] Classification = 4,
        [Description("Threshold")] Threshold = 5,
        [Description("Materials")] Material = 6,
        [Description("Logo")] Logo = 7,
        [Description("Data")] ReportData = 8,
    }

    //public enum ZPlotType
    //{
    //    [Description("Unknown")] Unknown = 0,
    //    [Description("Absorbance")] Absorbance = 1,
    //    [Description("transmittance")] Transmittance = 2,
    //    [Description("Reflectance (%)")] Reflectance = 3,
    //    [Description("Raman Signal (CPS)")] RamanSignal = 4,
    //}

    public enum SQLiteCultureDate
    {
        [Description("%Y-%m-%d")] ISO = 0,
        [Description("%m/%d/%Y")] US = 1,
        [Description("%d/%m/%Y")] GB = 2,
    }
    public enum SQLiteCultureDateTime
    {
        [Description("%Y-%m-%d %H:%M")] ISO = 0,
        [Description("%m/%d/%Y %H:%M")] US = 1,
        [Description("%d/%m/%Y %H:%M")] GB = 2,
    }

    public enum SearchPeriod
    {
        [Description("1 Year")] oneYear = 1,
        [Description("6 Month")] halfYear = 2,
        [Description("1 Month")] oneMonth = 3,
        [Description("1 Week")] oneWeek = 4,
    }

    public static class Utils
    {
        // 확장메서드 사용
        public static string ToDescription(this Enum source)
        {
            // Get the Description attribute value for the enum value
            //FieldInfo fi = value.GetType().GetField(value.ToString());
            //DescriptionAttribute[] attributes = (DescriptionAttribute[])fi.GetCustomAttributes(typeof(DescriptionAttribute), false);
            //return (attributes.Length > 0) ? attributes[0].Description : value.ToString();

            FieldInfo fi = source.GetType().GetField(source.ToString());
            var att = (DescriptionAttribute)fi.GetCustomAttribute(typeof(DescriptionAttribute));
            if (att != null)
                return att.Description;
            else
                return source.ToString();
        }
        public static int ToInteger(this Enum source)
        {
            FieldInfo fi = source.GetType().GetField(source.ToString());
            var att = (DescriptionAttribute)fi.GetCustomAttribute(typeof(DescriptionAttribute));
            if (att != null)
                return Convert.ToInt32(att.Description);
            else
                return Convert.ToInt32(source.ToString());
        }
    }
}
