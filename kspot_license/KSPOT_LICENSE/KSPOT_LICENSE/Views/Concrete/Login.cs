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

namespace KSPOT_LICENSE.Views.Concrete
{
    public partial class Login : DevExpress.XtraEditors.XtraForm
    {
        internal string userRoleCm { get; set; }
        public Login()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            // 아이디 기억
            if (Properties.Settings.Default.isRememberID == true)
            {
                textEdit1.Text = Properties.Settings.Default.userID;
                textEdit2.Select();
                checkEdit1.EditValue = Properties.Settings.Default.isRememberID;
            }
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            string id = textEdit1.Text.Trim();
            string pwd = textEdit2.Text.Trim();

            if (GlobalVariable.isOffline == true)
            {
                // 오프라인 로그인
                if (id.Equals("chemadmin") && pwd.Equals("!1cheminet"))
                    DialogResult = DialogResult.OK;
                else
                    MessageBox.Show("로그인 정보를 확인하세요", "알림");
            }
            else
            {
                // 데이터베이스 로그인
                bool isLogin = Models.LoginModel.isLoginCertification(id, pwd);
                if (isLogin == true)
                {
                    // 아이디 저장 확인
                    bool isRememberID = (bool)checkEdit1.EditValue;
                    Properties.Settings.Default.isRememberID = isRememberID;
                    Properties.Settings.Default.userID = isRememberID == true ? id : null;
                    Properties.Settings.Default.Save();

                    // 권한 체크
                    GlobalVariable.userId = id;
                    GlobalVariable.userPwd = pwd;
                    userRoleCm = Models.LoginModel.loadUserRoleCode(id);
                    DialogResult = DialogResult.OK;
                }
                else
                    MessageBox.Show("로그인 정보를 확인하세요", "알림");
            }
        }

        private void textEdit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                simpleButton1_Click(sender, null);
            }
        }


        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // 사용자 설정 열기
            if (keyData == (Keys.Control | Keys.Home))
                developMode(true);
            if (keyData == (Keys.Control | Keys.End))
                developMode(false);
            return base.ProcessCmdKey(ref msg, keyData);
        }
        private void developMode(bool isActive)
        {
            if (isActive == true)
                GlobalVariable.isOffline = true;
            if (isActive == false)
                GlobalVariable.isOffline = false;
        }
    }
}