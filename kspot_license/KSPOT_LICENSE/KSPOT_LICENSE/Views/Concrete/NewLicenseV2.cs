using DevExpress.XtraEditors;
using KSPOT_LICENSE.Helpers;
using KSPOT_LICENSE.Helpers.Database;
using KSPOT_LICENSE.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace KSPOT_LICENSE.Views.Concrete
{
    public partial class NewLicenseV2 : DevExpress.XtraEditors.XtraForm
    {
        public int viewType { get; set; } = 0; // 0 : 신규 생성, 1 : 수정

        public NewLicenseV2()
        {
            InitializeComponent();
            viewType = 0;
            textEdit_ProdNum.Text = LicenseModel.loadNewProdNum();
            Setup();
        }
        public NewLicenseV2(string lic_key)
        {
            InitializeComponent();
            viewType = 1;
            textEdit_LicKey.Text = lic_key;
            Setup();
        }
        #region Setup
        private void Setup()
        {
            ComboBoxSetup();
        }
        private void ComboBoxSetup()
        {
            // 라이선스 기간 combobox 설정
            Helpers.LicenseDateManager.SetDateComboBox(comboBoxEdit1, lookUpEdit_ProdType, dateEdit1, dateEdit2);
        }
        #endregion

        private void NewLicenseV2_Load(object sender, EventArgs e)
        {
            LoadControlData();
            LoadLicenseData();
        }

        private void LoadControlData()
        {
            if (viewType == 0)
            {
                this.Text = "라이선스 생성"; // Form 이름
                this.btnRegister.Text = "저장"; // 저장 버튼명
                this.flowLayoutPanel_EditTool.Visible = false; // 편집도구 표시
                setEditControls(true); // 수정가능여부

            }
            if (viewType == 1)
            {
                this.Text = "라이선스 수정"; // Form 이름
                this.btnRegister.Text = "저장"; // 저장 버튼명
                this.flowLayoutPanel_EditTool.Visible = true; // 편집도구 표시
                setEditControls(false); // 수정가능여부
            }

            // 거래처 ComboBox
            DataTable dt_client = LicenseModel.loadClientList();
            new LookUpEditHelper(lookUpEdit_Client, dt_client, "client_uid", "client_nm", "거래처 선택", new string[] { "코드", "거래처", null });

            // 배포 형태 ComboBox
            DataTable dt_prodType = LicenseModel.loadProdTypeList();
            new LookUpEditHelper(lookUpEdit_ProdType, dt_prodType, "cd", "cd_desc_ko", "제품형태 선택", new string[] { "코드", "제품형태", null });

            // 라이선스 형태 ComboBox

            // 버전 정보 기본값
            DataTable dt_maxVersion = LicenseModel.loadMaxVersion();
            if (dt_maxVersion.Rows.Count > 0)
            {
                textEdit_VerMajor.Text = dt_maxVersion.Rows[0]["PROD_VER_MAJOR"].ToString();
                textEdit_VerMinor.Text = dt_maxVersion.Rows[0]["PROD_VER_MINOR"].ToString();
            }
        }

        private void LoadLicenseData()
        {
            string licenseKey = textEdit_LicKey.Text;
            if (string.IsNullOrEmpty(licenseKey) == false)
            {
                DataTable dt = LicenseModel.loadLicenseInfo(licenseKey);
                DateTime active_dt = Convert.ToDateTime(dt.Rows[0]["ACTIVE_DT"].ToString());
                DateTime expire_dt = Convert.ToDateTime(dt.Rows[0]["EXPIRE_DT"].ToString());

                textEdit_ProdNum.Text = dt.Rows[0]["PROD_NUM"].ToString(); // 제품 번호
                lookUpEdit_Client.EditValue = dt.Rows[0]["CLIENT_UID"].ToString(); // 거래처
                lookUpEdit_ProdType.EditValue = dt.Rows[0]["PROD_TYPE_CM"].ToString(); // 제품 형태
                textEdit_VerMajor.Text = dt.Rows[0]["PROD_VER_MAJOR"].ToString(); // 제품 버전
                textEdit_VerMinor.Text = dt.Rows[0]["PROD_VER_MINOR"].ToString(); // 제품 상세버전
                dateEdit1.EditValue = active_dt; // 라이선스 기간(시작)
                dateEdit2.EditValue = expire_dt; // 라이선스 기간(만료)
                textEdit_LicKey.Text = dt.Rows[0]["LIC_KEY"].ToString(); // 라이선스 키
                textEdit_Remark.Text = dt.Rows[0]["REMARK"].ToString(); // 비고
            }
            else
            {
                dateEdit1.DateTime = DateTime.Now; // 라이선스 기간(시작)
                dateEdit2.DateTime = DateTime.Now; // 라이선스 기간(만료)
            }
        }

        private void setEditControls(bool isEdit)
        {
            // control 편집여부
            textEdit_ProdNum.Enabled = isEdit;
            lookUpEdit_Client.Enabled = isEdit;
            lookUpEdit_ProdType.Enabled = isEdit;
            dateEdit1.Enabled = isEdit;
            dateEdit2.Enabled = isEdit;
            comboBoxEdit1.Enabled = isEdit;
            textEdit_VerMajor.Enabled = isEdit;
            textEdit_VerMinor.Enabled = isEdit;
            textEdit_LicKey.Enabled = isEdit;
            textEdit_Remark.Enabled = isEdit;

            // 버튼 구성
            btnNewKey.Enabled = viewType == 0 ? true : false;
            btnRegister.Visible = isEdit;
        }

        private static Random random = new Random(); // Random 객체는 클래스 수준에서 한번만 생성
        private string GenerateRandomString(int length = 20)
        {
            // 랜덤 문자열 생성
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            StringBuilder result = new StringBuilder(length);

            for (int i = 0; i < length; i++)
            {
                int index = random.Next(chars.Length);
                result.Append(chars[index]);
            }

            // newKey 생성
            string newKey = result.ToString().Insert(15, "-").Insert(10, "-").Insert(5, "-");

            // 중복체크
            DataTable dt = Models.LicenseModel.loadLicense();
            if (dt != null)
            {
                // 중복 체크
                string formattedKey = newKey.Replace("-", "");
                bool isDuplicate = dt.AsEnumerable().Any(row => row.Field<string>("lic_key").ToString() == formattedKey);

                if (isDuplicate)
                {
                    // 중복된 경우 새로운 키를 재귀 호출로 생성
                    return GenerateRandomString(length);
                }
            }

            return newKey;
        }

        private void lookUpEdit_Client_EditValueChanged(object sender, EventArgs e)
        {
            // 거래처 LookUpEdit 선택시
        }

        private void btnNewKey_Click(object sender, EventArgs e)
        {
            textEdit_LicKey.Text = GenerateRandomString();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            //string licenseKey = textEdit_ProdNum.Text.ToString().Replace("-", "");
            string prodNum = textEdit_ProdNum.Text.Trim();
            string msg = "라이선스를 삭제하시겠습니까?";
            var rsult = XtraMessageBox.Show(msg, "[알 림]", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (rsult == DialogResult.Yes)
            {
                // 로그인 검증
                var result = new Login().ShowDialog();
                if (result == DialogResult.OK)
                {
                    LicenseModel.deleteLicense(prodNum);
                    XtraMessageBox.Show("삭제되었습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                }
            }
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            setEditControls(true);
        }
        private void btnDownload_Click(object sender, EventArgs e)
        {
            // 오프라인 라이선스 실행
            string key = textEdit_LicKey.Text.Trim().Replace("-", "");
            DialogResult dr = new OfflineLicense(key).ShowDialog();
            if (dr == DialogResult.OK)
                DialogResult = DialogResult.OK; // 폼 닫기
        }
        private void btnReport_Click(object sender, EventArgs e)
        {
            // 사용권 증서 출력 실행
            string key = textEdit_LicKey.Text.Trim().Replace("-", "");
            new ReportManager().showResultReport(key);
            DialogResult = DialogResult.OK; // 폼 닫기
        }
        private void btnClearKey_Click(object sender, EventArgs e)
        {
            string key = textEdit_LicKey.Text.Trim().Replace("-", "");

            // 조회 전 확인
            if (LicenseModel.isExistPCKey(key) == false)
            {
                XtraMessageBox.Show("이 라이선스는 비활성화 상태입니다", "알림");
                return;
            }

            string msg = "라이선스 활성화 상태를 초기화 하시겠습니까?";
            var rsult = XtraMessageBox.Show(msg, "[알 림]", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (rsult == DialogResult.Yes)
            {
                // 로그인 검증
                var result = new Login().ShowDialog();
                if (result == DialogResult.OK)
                {
                    LicenseModel.clearPCKey(key);
                    XtraMessageBox.Show("초기화 되었습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                }
            }
        }

        private void btnLog_Click(object sender, EventArgs e)
        {
            string key = textEdit_LicKey.Text.Trim().Replace("-", "");
            new LicenseLogView(key).ShowDialog();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string key = textEdit_LicKey.Text.Trim().Replace("-", "");
            string activeDate = dateEdit1.DateTime.ToString("yyyy-MM-dd");
            string expireDate = dateEdit2.DateTime.ToString("yyyy-MM-dd");

            if (string.IsNullOrEmpty(textEdit_ProdNum.Text) == true) { XtraMessageBox.Show("제품 번호가 없어 진행할 수 없습니다", "알림"); return; }
            if (lookUpEdit_Client.EditValue == null) { XtraMessageBox.Show("거래처를 선택하세요", "알림"); return; }
            if (lookUpEdit_ProdType.EditValue == null) { XtraMessageBox.Show("제품 형태를 선택하세요", "알림"); return; }
            if (string.IsNullOrEmpty(activeDate) == true) { XtraMessageBox.Show("발급일을 선택하세요", "알림"); return; }
            if (string.IsNullOrEmpty(expireDate) == true) { XtraMessageBox.Show("만료일을 선택하세요", "알림"); return; }
            if (string.IsNullOrEmpty(key) == true) { XtraMessageBox.Show("라이선스 키가 없어 진행할 수 없습니다", "알림"); return; }
            if (key.Length != 20) { XtraMessageBox.Show("라이선스 키 길이가 맞지 않습니다", "알림"); return; }
            string userId = GlobalVariable.userId;
#if DEBUG
            userId = "DevAdmin";
#endif
            // 구조체 선언
            SaveLicenseStruct structs;

            // lc_product 테이블
            structs.prod_num = textEdit_ProdNum.Text.Trim();
            structs.client_uid = lookUpEdit_Client.EditValue.ToString();
            structs.order_num = string.Empty;
            structs.prod_type_cm = lookUpEdit_ProdType.EditValue.ToString();
            structs.prod_ver_major = textEdit_VerMajor.Text.Trim();
            structs.prod_ver_minor = textEdit_VerMinor.Text.Trim();
            structs.prod_cnt = "1";
            structs.prod_remark = textEdit_Remark.Text;

            // license 테이블
            structs.lic_key = key;
            structs.lic_type_cm = LicenseModel.loadLicType(structs.prod_type_cm);
            structs.active_dt = activeDate;
            structs.expire_dt = expireDate;

            // 공통변수
            structs.user_id = userId;

            if (LicenseModel.saveNewLicense(structs) > 0)
            {
                XtraMessageBox.Show("저장되었습니다", "알림");
                DialogResult = DialogResult.OK;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            // 닫기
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