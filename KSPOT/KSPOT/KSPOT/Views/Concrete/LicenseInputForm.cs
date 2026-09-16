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

//using SKM.V3.Methods;

namespace KSPOT.Views.Concrete
{
    public partial class LicenseInputForm : DevExpress.XtraEditors.XtraForm
    {
        public AuthenticationType authMethod { get; set; }
        public string licenseKey { get; set; }
        public string licenseFilePath { get; set; }

        public LicenseInputForm()
        {
            InitializeComponent();

            // Bar Manager Design 설정
            Helpers.UI.BarHelper.initBarManager(barManager1);
        }

        private void LicenseForm_Load(object sender, EventArgs e)
        {
            initializeForm();

            // 폰트 적용
            labelControl1.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
            labelControl2.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
            labelControl3.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
            labelControl4.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
        }

        private void initializeForm()
        {
            // table panel location
            tablePanel2.Location = tablePanel1.Location;

            // text edit 설정
            textEdit2.ReadOnly = true;

            // machine code 입력
            //textEdit3.Text = SKM.V3.Methods.Helpers.GetMachineCode();
            textEdit3.Text = Helpers.License.LicenseManager.getPCKey();
            textEdit3.ReadOnly = true;

            radioGroup1_SelectedIndexChanged(radioGroup1, null);
        }

        private void simpleButton5_Click(object sender, EventArgs e)
        {
            // 파일 업로드
            licenseFilePath = dialogLicenseFile();
            textEdit2.Text = licenseFilePath;
        }

        private static string dialogLicenseFile()
        {
            // 라이선스 파일 업로드 (Dialog)
            OpenFileDialog dialog = Helpers.DialogManager.openLicenseDialog();
            if (dialog.ShowDialog() == DialogResult.OK) // 선택 완료 시 파일 등록
            {
                //System.IO.File.Copy(dialog.FileName, GlobalVariable.LICENSE_PATH);
                return dialog.FileName;
            }
            return string.Empty;
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            // 클립보드 복사
            Clipboard.SetText(textEdit3.Text.Trim());
            Helpers.UI.BarHelper.showStatusLabel(barStaticItem1, "Copied to clipboard");
        }

        private void radioGroup1_SelectedIndexChanged(object sender, EventArgs e)
        {
            RadioGroup box = sender as RadioGroup;
            if (box.SelectedIndex == 0)
            {
                tablePanel1.Visible = true;
                tablePanel2.Visible = false;
                this.Height -= flowLayoutPanel2.Location.Y - (tablePanel1.Location.Y + tablePanel1.Height) - 10;
            }
            if (box.SelectedIndex == 1)
            {
                tablePanel1.Visible = false;
                tablePanel2.Visible = true;
                this.Height -= flowLayoutPanel2.Location.Y - (tablePanel2.Location.Y + tablePanel2.Height) - 10;
            }
        }

        private void textEdit1_EditValueChanged(object sender, EventArgs e)
        {
            TextEdit box = sender as TextEdit;
            licenseKey = box.Text.Trim().Replace("-", "");

            if (licenseKey.Length == 0)
                pictureBox1.Image = null;
            else if (licenseTextValidation(licenseKey) == false)
                pictureBox1.Image = Properties.Resources.Cancel_16x16;
            else
                pictureBox1.Image = Properties.Resources.Apply_16x16;

        }

        private bool licenseTextValidation(string key)
        {
            //if (key.Replace("-", "").Length != 20 || key.Length != 23)
            //    return false;
            //return true;

            // 예외처리
            if (key == null)
                return false;
            if (key.Length == 0)
                return false;

            if (key.Replace("-", "").Length != 20)
                return false;
            return true;
        }
        private bool licenseFileValidation()
        {
            if (System.IO.File.Exists(licenseFilePath) == false)
                return false;
            return true;
        }

        private void simpleButton_activeKey_Click(object sender, EventArgs e)
        {
            // 인증 방법
            // 온라인 인증 시 라이선스 파일 삭제?
            if (radioGroup1.SelectedIndex == 0)
            {
                if (licenseTextValidation(licenseKey) == false)
                {
                    // 라이선스를 올바른 형식으로 입력하세요
                    XtraMessageBox.Show("Please enter the license in the correct format.", "notice");
                    return;
                }
                authMethod = AuthenticationType.Online;
            }
            if (radioGroup1.SelectedIndex == 1)
            {
                // 파일 저장 실행
                //if (string.IsNullOrEmpty(licenseFilePath) == false)
                //    System.IO.File.Copy(licenseFilePath, Helpers.License.LicenseManager.LICENSE_PATH, true);

                if (licenseFileValidation() == false)
                {
                    // 라이선스 파일이 존재하는지 확인하세요
                    XtraMessageBox.Show("Please check if the license file exists", "notice");
                    return;
                }

                authMethod = AuthenticationType.Offline;
            }
            DialogResult = DialogResult.OK;
        }

        private void simpleButton_closeForm_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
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