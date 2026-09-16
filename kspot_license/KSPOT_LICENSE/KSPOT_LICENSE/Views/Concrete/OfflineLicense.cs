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

using System.IO;
using KSPOT_LICENSE.Models;
using KSPOTHelper.License;
using DevExpress.Xpo.Logger.Transport;

namespace KSPOT_LICENSE.Views.Concrete
{
    public partial class OfflineLicense : DevExpress.XtraEditors.XtraForm
    {
        // 라이선스 경로
        public static string OUTPUT_DIR = System.IO.Path.Combine(System.Windows.Forms.Application.StartupPath, "..", "Output");
        public static string LICENSE_DIR = System.IO.Path.Combine(OUTPUT_DIR, "License"); // Output > License
        public static string LICENSE_PATH = System.IO.Path.Combine(LICENSE_DIR, "Activation.txt");
        private static string _licenseKey = string.Empty;

        public OfflineLicense()
        {
            InitializeComponent();
            _licenseKey = string.Empty;
        }
        public OfflineLicense(string key)
        {
            InitializeComponent();
            _licenseKey = key;
        }

        private void OfflineLicense_Load(object sender, EventArgs e)
        {
            initControls();
        }

        private void initControls()
        {
            // control box 설정
            textEdit3.ReadOnly = true;
            textEdit4.ReadOnly = true;
            textEdit5.ReadOnly = true;

            DataTable dt_key = LicenseModel.loadOfflineKeyList();
            new Helpers.LookUpEditHelper(lookUpEdit1, dt_key, "lic_key", "lic_key_desc", "라이선스 키 선택", new string[] { null, "제품번호", "라이선스", null });

            // 라이선스 불러오기
            if (string.IsNullOrEmpty(_licenseKey) == false)
            {
                lookUpEdit1.EditValue = _licenseKey;
                lookUpEdit1.Enabled = false;
            }
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            string licenseKey = "";// textEdit1.Text.Trim().Replace("-", "");
            string pcKey = textEdit2.Text;

            // 데이터 로드
            DataTable dt = LicenseModel.loadOfflineKeyInfo(licenseKey);
            if (dt.Rows.Count == 0)
            {
                XtraMessageBox.Show("라이선스 정보가 없습니다", "알림");
                return;
            }

            // 조회 전 확인
            if (LicenseModel.isLicensePCKey(licenseKey, pcKey) == false)
            {
                XtraMessageBox.Show("이미 등록된 라이선스입니다", "알림");
                return;
            }

            // 조회
            textEdit3.Text = dt.Rows[0]["LIC_TYPE_CM"].ToString();
            textEdit4.Text = Convert.ToDateTime(dt.Rows[0]["ACTIVE_DT"].ToString()).ToString("yyyy-MM-dd");
            textEdit5.Text = Convert.ToDateTime(dt.Rows[0]["EXPIRE_DT"].ToString()).ToString("yyyy-MM-dd");
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            // 예외처리
            //if (textEdit1.Text.Trim().Length == 0) { XtraMessageBox.Show("라이선스 키를 입력하세요", "알림"); return; }
            if (lookUpEdit1.EditValue == null || lookUpEdit1.EditValue.ToString().Trim().Length == 0) { XtraMessageBox.Show("라이선스 키를 입력하세요", "알림"); return; }
            if (textEdit2.Text.Trim().Length == 0) { XtraMessageBox.Show("PC 고유번호를 입력하세요", "알림"); return; }
            if (textEdit3.Text.Trim().Length == 0) { XtraMessageBox.Show("라이선스를 조회하세요", "알림"); return; }
            if (textEdit4.Text.Trim().Length == 0) { XtraMessageBox.Show("라이선스를 조회하세요", "알림"); return; }
            if (textEdit5.Text.Trim().Length == 0) { XtraMessageBox.Show("라이선스를 조회하세요", "알림"); return; }

            // 데이터 입력
            //string licenseKey = textEdit1.Text;
            string licenseKey = lookUpEdit1.EditValue.ToString();
            string pcKey = textEdit2.Text;
            string licenseType = textEdit3.Text;
            string activeDate = Convert.ToDateTime(textEdit4.Text).ToString("yyyy-MM-dd");
            string expireDate = Convert.ToDateTime(textEdit5.Text).ToString("yyyy-MM-dd");

            // 생성 전 PostgreSQL DB 반영
            if (LicenseModel.savePCKey(licenseKey, pcKey) > 0)
            {
                // 파일 경로
                string fileName = textEdit6.Text.Trim().Length == 0 ? "Activation.txt" : $"{textEdit6.Text}.txt";
                string licensePath = System.IO.Path.Combine(LICENSE_DIR, fileName);

                // 라이선스 정보
                LicenseFileStruct licenseInfo = new LicenseFileStruct();
                licenseInfo.lic_key = licenseKey;
                licenseInfo.lic_type_cm = licenseType;
                licenseInfo.pc_key = pcKey;
                licenseInfo.active_dt = Convert.ToDateTime(activeDate);
                licenseInfo.expire_dt = Convert.ToDateTime(expireDate);
                licenseInfo.last_updt_dt = DateTime.Today;

                // 파일 저장
                LicenseFileHelper.CreateLicenseFile(licensePath, licenseInfo, LicenseStatus.Valid.ToDescription());
                DialogResult dr = XtraMessageBox.Show("파일이 생성되었습니다\n저장된 파일이 위치한 폴더를 열까요?", "알림", MessageBoxButtons.YesNo);
                if (dr == DialogResult.Yes)
                {
                    string licenseDirectory = Path.GetDirectoryName(licensePath);
                    try { System.Diagnostics.Process.Start("explorer.exe", licenseDirectory); }
                    catch (Exception ex) { XtraMessageBox.Show($"실패: 아래 경로를 직접 찾아주세요\n{licenseDirectory}\n\n{ex.Message}"); }
                }

                // Form 종료
                DialogResult = DialogResult.OK;
            }            
        }

        private void simpleButton3_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void lookUpEdit1_EditValueChanged(object sender, EventArgs e)
        {
            string licenseKey = lookUpEdit1.EditValue.ToString().Trim().Replace("-", "");
            string pcKey = textEdit2.Text;

            // 데이터 로드
            DataTable dt = LicenseModel.loadOfflineKeyInfo(licenseKey);
            if (dt.Rows.Count == 0)
            {
                XtraMessageBox.Show("라이선스 정보가 없습니다", "알림");
                DialogResult = DialogResult.Cancel;
            }

            // 조회 전 확인
            if (LicenseModel.isLicensePCKey(licenseKey, pcKey) == false)
            {
                XtraMessageBox.Show("이미 등록된 라이선스 정보입니다", "알림");
                DialogResult = DialogResult.Cancel;
            }

            // 조회
            textEdit3.Text = dt.Rows[0]["LIC_TYPE_CM"].ToString();
            textEdit4.Text = Convert.ToDateTime(dt.Rows[0]["ACTIVE_DT"].ToString()).ToString("yyyy-MM-dd");
            textEdit5.Text = Convert.ToDateTime(dt.Rows[0]["EXPIRE_DT"].ToString()).ToString("yyyy-MM-dd");
            textEdit6.Text = dt.Rows[0]["REMARK"].ToString();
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