using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows.Forms;
using DevExpress.XtraReports.UI;
using DevExpress.XtraBars;
using DevExpress.XtraPrinting;
using KSPOT.Helpers;
using KSPOT.Views.Abstract;

namespace KSPOT.Views.Concrete
{
    public partial class ResultReportPreview : DevExpress.XtraEditors.XtraForm
    {
        private readonly IAnalysisDataView _view;
        private AnalyzeType _analyzeType;
        private string[] _fileSeqList;
        private bool[] _isCheckedFiles;
        private bool[] _isSelectedItem;
        private int _intIntervalSize;
        private bool[] _isSelectedType;

        public ResultReportPreview(IAnalysisDataView view, AnalyzeType analyzeType)
        {
            InitializeComponent();

            _view = view;
            _analyzeType = analyzeType;

            //XtraReport report = new ReportManager().loadResultReport(analyzeType);
            //documentViewer1.DocumentSource = report;
        }

        private void ResultReportPreview_Load(object sender, EventArgs e)
        {
            // Report Preview 초기화
            initCommandMenu();
        }

        public void showPreviewDialog()
        {
            XtraReport report = new ReportManager().loadResultReport(_analyzeType);
            documentViewer1.DocumentSource = report;

            this.ShowDialog();

            // Report Preview 초기화
            //initCommandMenu();
        }

        public void showPrintDialog()
        {
            XtraReport report = new ReportManager().loadResultReport(_analyzeType);
            documentViewer1.DocumentSource = report;

            // Report Preview 초기화
            initCommandMenu();

            ReportPrintTool printTool = new ReportPrintTool(report);
            printTool.PrintDialog();
        }

        public void initCommandMenu()
        {
            // ExportFile 숨김 처리
            documentViewer1.PrintingSystem.SetCommandVisibility(new PrintingSystemCommand[] {
                PrintingSystemCommand.View, PrintingSystemCommand.SendFile
            }, CommandVisibility.None);
            Helpers.License.LicenseAuthManager.showReportPreview(this);
        }

        //public void trialToolbar()
        //{
        //    // ExportFile, SendFile, Watermark 숨김 처리
        //    documentViewer1.PrintingSystem.SetCommandVisibility(new PrintingSystemCommand[] { 
        //        PrintingSystemCommand.ExportFile, PrintingSystemCommand.SendFile, PrintingSystemCommand.Watermark 
        //    }, CommandVisibility.None);

        //    // Option 메뉴 숨김 처리
        //    barSubItem1.Enabled = false;
        //}
        public void hideExportFileMenu()
        {
            // ExportFile 숨김 처리
            documentViewer1.PrintingSystem.SetCommandVisibility(new PrintingSystemCommand[] {
                PrintingSystemCommand.ExportFile
            }, CommandVisibility.None);
        }
        public void hideWatermarkMenu()
        {
            // ExportFile 숨김 처리
            documentViewer1.PrintingSystem.SetCommandVisibility(new PrintingSystemCommand[] {
                PrintingSystemCommand.Watermark
            }, CommandVisibility.None);
        }
        public void hideOptionMenu()
        {
            // Option 메뉴 숨김 처리
            //barSubItem1.Enabled = false;
            barSubItem1.Visibility = BarItemVisibility.Never;
        }

        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            //PreferenceForm form = new PreferenceForm(10);
            PreferenceForm form = new PreferenceForm(PreferenceType.Logo);
            DialogResult dr = form.ShowDialog();

            if (PreferenceForm.isCloseReload == true)
            {
                // 리포트 재 실행
                XtraReport report = new ReportManager().loadResultReport(_analyzeType, _fileSeqList, _isSelectedItem, _intIntervalSize, _isSelectedType);
                documentViewer1.DocumentSource = report;
            }

            // Report Preview 초기화
            initCommandMenu();
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // 초기화
            if (_isSelectedItem == null)
                _isSelectedItem = new ReportManager().loadSelectedItems();
            if (_intIntervalSize == 0)
                _intIntervalSize = new ReportManager().loadIntervalSize();
            if (_isSelectedType == null)
                _isSelectedType = new ReportManager().loadSelectedTypes();

            //ResultReportSettingView form = new ResultReportSettingView(_isCheckedFiles, _isSelectedItem);
            ResultReportSettingView form = new ResultReportSettingView(_view) {
                isCheckedFiles = _isCheckedFiles,
                isSelectedItems = _isSelectedItem,
                intIntervalSize = _intIntervalSize,
                isSelectedTypes = _isSelectedType
            }.Run();
            DialogResult dr = form.ShowDialog();
            if (dr == DialogResult.OK)
            {
                _fileSeqList = new ReportManager().loadFileSequenceList(form.fileListBox);
                _isCheckedFiles = form.isCheckedFiles;
                _isSelectedItem = form.isSelectedItems;
                _intIntervalSize = form.intIntervalSize;
                _isSelectedType = form.isSelectedTypes;

                // 리포트 재 실행
                XtraReport report = new ReportManager().loadResultReport(_analyzeType, _fileSeqList, _isSelectedItem, _intIntervalSize, _isSelectedType);
                documentViewer1.DocumentSource = report;

                // Report Preview 초기화
                initCommandMenu();
            }
        }

        private void ResultReportPreview_FormClosed(object sender, FormClosedEventArgs e)
        {
            //this.Dispose();

            if (documentViewer1.DocumentSource != null)
            {
                var report = documentViewer1.DocumentSource as XtraReport;
                if (report != null)
                {
                    report.Dispose();
                }
            }
            documentViewer1.Dispose();
            this.Dispose();
        }
    }
}