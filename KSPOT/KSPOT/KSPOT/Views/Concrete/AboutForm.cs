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
using KSPOT.Helpers.License;
using System.IO;

namespace KSPOT.Views.Concrete
{
    public partial class AboutForm : DevExpress.XtraEditors.XtraForm
    {
        public AboutForm()
        {
            InitializeComponent();
        }

        private void InformationForm_Load(object sender, EventArgs e)
        {
            //Models.PreferenceModel model = new Models.PreferenceModel();
            //labelControl1.Text = $"Version {model.loadVersionNumber()}";
            //labelControl2.Text = $"License key: {model.loadPreferenceData(Models.PreferenceModel.License.Module, Models.PreferenceModel.License.Key)}";
            //labelControl3.Text = $"License type: {model.loadPreferenceData(Models.PreferenceModel.License.Module, Models.PreferenceModel.License.Type)}";
            //labelControl4.Text = $"Created date: {model.loadPreferenceData(Models.PreferenceModel.License.Module, Models.PreferenceModel.License.CreatedDate)}";
            //labelControl5.Text = $"Expires date: {model.loadPreferenceData(Models.PreferenceModel.License.Module, Models.PreferenceModel.License.ExpiresDate)}";
            //labelControl7.Text = $"Authentication method: {model.loadPreferenceData(Models.PreferenceModel.License.Module, Models.PreferenceModel.License.AuthenticationMethod)}";
            //labelControl6.Text = $"Copyright";

            // 프로그램 명칭
            string programTitle = Configuration.loadAssemblyTitle();
            string programName = Configuration.loadAssemblyProduct();

            // 기본 정보
            this.Text = $"About {programTitle}";
            labelControl6.Text = programName;

            // 빌드 버전 정보
            Version version = System.Reflection.Assembly.GetEntryAssembly().GetName().Version;
            string buildVersion = $"{version.Major}.{version.Minor}.{version.Build}.{version.Revision}";

            // 패키지 버전 정보(우선)
            string packageVersion = new Helpers.RegisterHelper().loadPackageVersion(programTitle);
            packageVersion = packageVersion.Equals(string.Empty) ? new Helpers.RegisterHelper().loadPackageVersion("K-SPOT") : packageVersion;

            labelControl1.Text = packageVersion == string.Empty ? $"{programTitle} (Build {buildVersion})" : $"{programTitle} (Version {packageVersion})";

            // 라이선스 정보 예외처리
            if (File.Exists(GlobalVariable.LICENSE_PATH) == true)
            {
                // 라이선스 정보
                Models.PreferenceModel model = new Models.PreferenceModel();
                KSPOTHelper.License.LicenseFileStruct licenseInfo = KSPOTHelper.License.LicenseFileHelper.LoadLicenseFile(GlobalVariable.LICENSE_PATH);
                string licenseKeyText = licenseInfo.lic_key.Insert(15, "-").Insert(10, "-").Insert(5, "-");
                //labelControl1.Text = $"K-SPOT Version {model.loadVersionNumber()}";
                labelControl2.Text = $"{licenseKeyText}";
                labelControl3.Text = $"{LicenseModel.getLicenseTypeName(licenseInfo)} ({licenseInfo.active_dt.ToString("yyyy.MM.dd")} - {licenseInfo.expire_dt.ToString("yyyy.MM.dd")})";
            }
            else
            {
                //tablePanel2.Visible = false;
                pictureBox1.Visible = false;
                simpleButton1.Visible = false;
                labelControl2.Text = $"No license key";
                labelControl3.Text = $"{LicenseModel.getLicenseTypeName(GlobalVariable.licenseType)}";
            }

            initFontDesign(); // 폰트 추가설정
            pictureEdit1.Properties.ContextMenuStrip = new ContextMenuStrip(); // 마우스 우클릭 비활성화
        }

        private void initFontDesign()
        {
            labelControl6.Font = Helpers.FontManager.customFont(11, Helpers.ExtFontStyle.ExtraBold);
            labelControl4.Font = Helpers.FontManager.customFont(10, Helpers.ExtFontStyle.SemiBold);
        }

        private void simpleButton5_Click(object sender, EventArgs e)
        {
            // 라이선스 재 등록
            LicenseInputForm licenseForm = new LicenseInputForm();
            DialogResult dr = licenseForm.ShowDialog();
            if (dr == DialogResult.OK)
            {
                var verificationItem = Helpers.License.LicenseManager.verificationLicenseFile();
                if (verificationItem.Item1 == false)
                    return;
                else
                {
                    // 새로운 라이선스 키를 적용하기 위해 프로그램을 재 시작합니다
                    XtraMessageBox.Show("Restarting the program to apply the new license key", "notice");
                    Application.Restart();
                    Environment.Exit(0);
                }
            }
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            DialogResult dr = XtraMessageBox.Show("Do you want to deactivate the license?", "notice", MessageBoxButtons.YesNo); // 라이선스를 해제 하시겠습니까?
            if (dr == DialogResult.Yes)
            {
                // 라이선스 초기화
                if (Helpers.License.LicenseManager.deactivateLicense() == false)
                    return;
                else
                {
                    // 정상적으로 라이선스가 해제되었습니다 프로그램을 종료합니다
                    XtraMessageBox.Show("The license has been successfully deactivated.\nThe program is closing.", "notice");
                    Environment.Exit(0);
                }
            }
        }

        private void simpleButton_System_Click(object sender, EventArgs e)
        {
            DialogResult dr = new SystemInfoForm().ShowDialog();
            if (dr == DialogResult.OK) { }
        }

        private void simpleButton_closeForm_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        #region 단축키
        // ESC 키로 Form 종료
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
        #endregion
    }
}