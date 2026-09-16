using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Drawing.Text;
using System.Text;

namespace KSPOT_LICENSE.Views.Concrete
{
    public partial class CertificateView : DevExpress.XtraReports.UI.XtraReport
    {
        public CertificateView(string licenseKey)
        {
            InitializeComponent();

            initDesign();
            loadData(licenseKey);
        }

        private void initDesign()
        {
            //Font reportFont = new Font(Helpers.FontManager.fontFamilys[0], 12, FontStyle.Regular, GraphicsUnit.Point, ((byte)(129)));
            Font reportFont = new Font(Helpers.FontManager.fontFamilys[5], 14, FontStyle.Regular, GraphicsUnit.Point, ((byte)(129)));

            xrLabel1.Font = reportFont;
            //xrLabel1.Font = new Font("맑은 고딕", 14, FontStyle.Regular, GraphicsUnit.Point, ((byte)(129))); 
            xrLabel2.Font = reportFont;
            xrLabel3.Font = reportFont;
            xrLabel4.Font = reportFont;
            xrLabel9.Font = reportFont;
            xrLabel5.Font = reportFont;
            xrLabel6.Font = reportFont;
            xrLabel7.Font = reportFont;
            xrLabel8.Font = reportFont;
        }

        private void loadData(string licenseKey)
        {
            if (string.IsNullOrEmpty(licenseKey) == true)
                return;

            DataTable dt = Models.LicenseModel.loadCertificateInfo(licenseKey.Replace("-",""));

            if(dt != null && dt.Rows.Count > 0)
            {                                
                xrLabel1.Text = dt.Rows[0]["CUST_NM"].ToString(); // Customer name                
                xrLabel2.Text = dt.Rows[0]["ADDRESS"].ToString(); // Customer address 
                if (xrLabel2.Text.Length > 30)
                { 
                    Font reportFont = new Font(Helpers.FontManager.fontFamilys[5], 12, FontStyle.Regular, GraphicsUnit.Point, ((byte)(129)));
                    xrLabel2.Font = reportFont;
                }
                xrLabel3.Text = dt.Rows[0]["EMAIL"].ToString(); // Customer E-Mail
                xrLabel4.Text = dt.Rows[0]["PROD_NM"].ToString(); // Software name
                xrLabel9.Text = dt.Rows[0]["PROD_VER"].ToString(); // Software version
                xrLabel5.Text = dt.Rows[0]["PROD_CD"].ToString(); // Software Product Code
                xrLabel6.Text = dt.Rows[0]["USR_CNT"].ToString(); // Number of users
                xrLabel7.Text = $"{dt.Rows[0]["ACTIVE_DT"].ToString()} - {dt.Rows[0]["EXPIRE_DT"].ToString()}"; // Subscription Period

                if (licenseKey.Length == 20)
                    xrLabel8.Text = licenseKey.Insert(15, "-").Insert(10, "-").Insert(5, "-"); // License key
                else
                    xrLabel8.Text = licenseKey;
            }
        }
    }
}
