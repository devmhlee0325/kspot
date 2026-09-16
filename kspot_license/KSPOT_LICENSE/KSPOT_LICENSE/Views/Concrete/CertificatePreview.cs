using DevExpress.XtraEditors;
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
using KSPOT_LICENSE.Helpers;
using DevExpress.XtraPrinting;

namespace KSPOT_LICENSE.Views.Concrete
{
    public partial class CertificatePreview : DevExpress.XtraEditors.XtraForm
    {
        public CertificatePreview(string licenseKey)
        {
            InitializeComponent();

            XtraReport report = loadResultReport(licenseKey);
            documentViewer1.DocumentSource = report;
        }

        public CertificatePreview(string[] licenseKeys)
        {
            InitializeComponent();

            XtraReport mergedReport = new XtraReport();

            foreach (string licenseKey in licenseKeys)
            {
                XtraReport report = loadResultReport(licenseKey);
                mergedReport.Pages.AddRange(report.Pages);
            }

            documentViewer1.DocumentSource = mergedReport;
        }

        public XtraReport loadResultReport(string licenseKey)
        {
            // 레포트 로드
            XtraReport reportView = new CertificateView(licenseKey);
            reportView.CreateDocument(); // 레포트 내용

            return reportView;
        }

        private void CertificatePreview_Load(object sender, EventArgs e)
        {
            documentViewer1.PrintingSystem.SetCommandVisibility(new PrintingSystemCommand[] {
            PrintingSystemCommand.ExportFile, PrintingSystemCommand.SendFile}, CommandVisibility.None);
        }
    }
}