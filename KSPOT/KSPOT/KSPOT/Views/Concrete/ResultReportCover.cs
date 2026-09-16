using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;

using KSPOT.Models;
using KSPOT.Helpers;
using DevExpress.XtraCharts;
using DevExpress.XtraReports.UI;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrinting.Native;
using System.Windows.Forms;

namespace KSPOT.Views.Concrete
{
    public partial class ResultReportCover : DevExpress.XtraReports.UI.XtraReport
    {
        private ResultReportModel _model;
        private string[] _fileSeqList = null;

        public ResultReportCover(AnalyzeType analyzeType)
        {
            InitializeComponent();
            _fileSeqList = null;
            Setup();
            initReportDesign();
            loadCoverData(analyzeType);
        }

        public ResultReportCover(AnalyzeType analyzeType, string[] fileSeqList)
        {
            InitializeComponent();
            _fileSeqList = fileSeqList;
            Setup();
            initReportDesign();
            loadCoverData(analyzeType);
        }

        #region Settings
        private void Setup()
        {
            InstanceSetting();
            TitleSetting();
        }

        private void InstanceSetting()
        {
            _model = new ResultReportModel();
        }

        private void TitleSetting()
        {
            //xrLabel1.Text = Properties.Settings.Default.REPORT_COVER_TITLE01;
            xrLabel1.Text = new PreferenceModel().loadPreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.CoverTitle01, PreferenceModel.Report.CoverTitle01_Default.ToString());

        }
        #endregion

        private void initReportDesign()
        {
            // 로고 설정
            string imagePath = GlobalVariable.LOGO_PATH;
            if (System.IO.File.Exists(imagePath) == true)
                new ReportHelper().ViewImage(xrPictureBox1, imagePath);
        }

        private void loadCoverData(AnalyzeType analyzeType)
        {
            // cover data load
            System.Data.DataTable dt = _model.loadReportCover(GlobalVariable.anlySeq, analyzeType, _fileSeqList);

            if (dt.Rows.Count == 0)
                return;

            string projectName = dt.Rows[0]["PROJ_NM"].ToString();
            string dataName = dt.Rows[0]["DATA_NM"].ToString();
            string threahold = dt.Rows[0]["THRESHOLD"].ToString();
            string fileCount = dt.Rows[0]["FILE_CNT"].ToString();
            string particleCount = dt.Rows[0]["PARTICLE_CNT"].ToString();
            string nowDateTime = DateTime.Now.ToLocalTime().ToString("MM/dd/yyyy"); // hh:mm
            string itemClassName = dt.Rows[0]["ITEM_CLS_NM"].ToString();

            xrTableCell_ProjNm.Text = projectName;
            xrTableCell_SampNm.Text = dataName;
            xrTableCell_FileCnt.Text = fileCount;
            xrTableCell_PtcCnt.Text = particleCount;
            xrTableCell_Threshold.Text = threahold;
            xrTableCell_RptDate.Text = nowDateTime;
            xrTableCell_itemClassName.Text = itemClassName;
        }
    }
}
