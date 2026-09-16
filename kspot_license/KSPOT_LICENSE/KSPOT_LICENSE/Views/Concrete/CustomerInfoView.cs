using DevExpress.XtraEditors;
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
using static KSPOT_LICENSE.Models.CustomerModel;

namespace KSPOT_LICENSE.Views.Concrete
{
    public partial class CustomerInfoView : DevExpress.XtraEditors.XtraForm
    {
        private int viewType { get; set; } = 0; //0 : 신규등록, 1 : 수정
        internal string userType { get; set; }
        public CustomerInfoView(string usrType)
        {
            InitializeComponent();

            userType = usrType;

            Setup();
        }

        public CustomerInfoView(string usrType, string usrId)
        {
            InitializeComponent();

            viewType = 1;
            textEdit4.Text = usrId;
            userType = usrType;

            Setup();
        }

        private void Setup()
        {
            if(viewType == 0)
            {
                BtnDelete.Visible = false;
            }
            else if(viewType == 1)
            {
                this.Text = "Update customer";
                simpleButton2.Text = "수정";
                labelControl1.Text = "고객 수정";
                BtnDelete.Visible = true;
            }

            if (userType == "CU")
            {
                tablePanel1.Rows[1].Height = 0;
                tablePanel1.Height -= 33;
                this.Height -= 33;
            }
        }

        private void CustomerInfoView_Load(object sender, EventArgs e)
        {
            if (textEdit4.Text == "")
                initControls();
            else
            {
                initControls();
                LoadCustomerData();
                ControlReadOnlySet();
            }
        }

        private void initControls()
        {
            lookUpEdit1.Properties.NullText = "고객 타입 선택";            

            // 라이선스 타입 ComboBox
            DataTable dt_licType = CustomerModel.loadCustomerTypeList(userType);
            if (dt_licType.Rows.Count > 0)
            {
                // 데이터 바인딩
                lookUpEdit1.Properties.DataSource = dt_licType;
                lookUpEdit1.Properties.ValueMember = "cd";
                lookUpEdit1.Properties.DisplayMember = "cd_desc_ko";

                // 디자인 설정
                lookUpEdit1.Properties.PopulateColumns();
                lookUpEdit1.Properties.Columns[0].Visible = false;
                lookUpEdit1.Properties.Columns[2].Visible = false;
                lookUpEdit1.Properties.ShowHeader = false;
            }
        }
        private void LoadCustomerData()
        {
            DataTable dt_cutomer = CustomerModel.loadUserIdList(textEdit4.Text);

            textEdit6.Text = dt_cutomer.Rows[0]["user_pwd"].ToString();
            textEdit1.Text = dt_cutomer.Rows[0]["user_nm"].ToString();
            lookUpEdit1.EditValue = dt_cutomer.Rows[0]["user_role_cm"].ToString();
            textEdit2.Text = dt_cutomer.Rows[0]["email"].ToString();
            textEdit3.Text = dt_cutomer.Rows[0]["address"].ToString();
            textEdit5.Text = dt_cutomer.Rows[0]["user_dept_nm"].ToString();
            textEdit8.Text = dt_cutomer.Rows[0]["mobile"].ToString();
        }

        private void ControlReadOnlySet()
        {
            textEdit4.ReadOnly = true;
        }
        private void simpleButton2_Click(object sender, EventArgs e)
        {
            string userId = "";
            if (viewType == 0)
                userId = InitUserId();
            else if (viewType == 1)
                userId = textEdit4.Text.Trim();

            string userPw = textEdit6.Text;
            string userName = textEdit1.Text;
            string userRoleType = lookUpEdit1.EditValue == null ? "" : lookUpEdit1.EditValue.ToString();
            string userDeptName = textEdit5.Text;
            string email = textEdit2.Text;
            string frstRegDate = DateTime.Now.ToString("yyyy-MM-dd");
            string lastUpdtDate = DateTime.Now.ToString("yyyy-MM-dd");
            string address = textEdit3.Text;
            string mobileNum = textEdit8.Text;

            //Validation Check
            if (string.IsNullOrEmpty(userId) == true) { MessageBox.Show("아이디를 입력하세요.", "알림"); return; }
            if (string.IsNullOrEmpty(userName) == true) { MessageBox.Show("고객명을 입력하세요.", "알림"); return; }
            if (string.IsNullOrEmpty(userRoleType) == true) { MessageBox.Show("고객 타입을 입력하세요.", "알림"); return; }            
            //중복체크
            if(viewType == 0)
                if (!DuplicateCheck(userId)) { MessageBox.Show("중복된 아이디가 존재합니다.", "알림"); return; }

            StrSaveCustomer structs = new StrSaveCustomer
            {
                userId = userId,
                userPw = userPw,
                userName = userName,
                userRoleType = userRoleType,
                userDeptName = userDeptName,
                email = email,
                frstRegDate = frstRegDate,
                lastUpdtDate = lastUpdtDate,
                address = address,
                mobile = mobileNum
            };

            if (CustomerModel.saveNewCustomer(structs) > 0)
            {
                MessageBox.Show("저장되었습니다", "알림");
                this.Close();
            }

        }

        private string InitUserId()
        {
            string userId = textEdit4.Text.Trim();
            string roleType = lookUpEdit1.EditValue == null ? "" : lookUpEdit1.EditValue.ToString();
            string newId = $"{roleType}-{userId}";
            return newId;
        }

        private bool DuplicateCheck(string newId)
        {
            bool flag = true;

            DataTable dt_userId = CustomerModel.loadUserIdList();

            if(dt_userId.Rows.Count > 0)
            {
                bool isDuplicate = dt_userId.AsEnumerable().Any(row => row.Field<string>("user_id").ToString() == newId);

                //isDuplicate = true
                // Msg
                if(isDuplicate)     
                    flag = false;
            }

            return flag;
        }

        private void simpleButton3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            string userId = textEdit4.Text;

            string msg = "사용자를 삭제하시겠습니까?";
            var rsult = MessageBox.Show(msg, "[알 림]", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (rsult == DialogResult.Yes)
            {
                CustomerModel.deleteCustomer(userId);
                MessageBox.Show("삭제되었습니다.", "[알 림]", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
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