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
using KSPOT.Models;

namespace KSPOT.Views.Concrete
{
    public partial class CategoryEditForm : DevExpress.XtraEditors.XtraForm
    {
        SampleInfoModel _model;
        private string _projSeq = null;
        private string _cateSeq = null;

        public CategoryEditForm(string projSeq, string cateSeq = null)
        {
            InitializeComponent();

            _projSeq = projSeq;
            _cateSeq = cateSeq;
            _model = new SampleInfoModel();
        }

        private void CategoryEditForm_Load(object sender, EventArgs e)
        {
            // Create or Edit
            if (_cateSeq != null)
                this.Text = "Edit classification";
            else
            {
                this.Text = "Create classification";
                _cateSeq = _model.createCategorySeq(_projSeq); // 키 생성
            }

            initializeControl();
            loadCategoryInfo();

            // control 설정
            if (_projSeq != null)
                lookUpEdit1.Enabled = false;
            else
            {
                lookUpEdit1.Enabled = true;
                lookUpEdit1.ItemIndex = 0;
                _projSeq = lookUpEdit1.EditValue.ToString();
            }

            // 폰트 적용
            labelControl1.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
            labelControl2.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
            labelControl8.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
        }

        private void initializeControl()
        {
            // 데이터 로드: combobox
            SampleInfoModel model = new SampleInfoModel();
            DataTable dt_theme = model.loadThemeList();

            // 예외처리
            if (dt_theme.Rows.Count == 0)
                return;

            // 데이터 바인딩
            lookUpEdit1.Properties.DataSource = dt_theme;
            lookUpEdit1.Properties.ValueMember = "PROJ_SEQ";
            lookUpEdit1.Properties.DisplayMember = "PROJ_NM";
        }

        private void loadCategoryInfo()
        {
            // 데이터 로드
            DataTable dt_cate = _model.loadCategoryInfo(_projSeq, _cateSeq);

            // 데이터 바인딩
            lookUpEdit1.ItemIndex = lookUpEdit1.Properties.GetDataSourceRowIndex("PROJ_SEQ", _projSeq);

            // 예외처리
            if (dt_cate.Rows.Count == 0)
                return;

            textEdit2.Text = dt_cate.Rows[0]["CATE_NM"].ToString();
            textEdit3.Text = dt_cate.Rows[0]["CATE_RMK"].ToString();
        }

        private void simpleButton_Save_Click(object sender, EventArgs e)
        {
            _projSeq = lookUpEdit1.EditValue.ToString();
            string[] arr = { _projSeq, _cateSeq, textEdit2.Text, textEdit3.Text };
            if (_model.saveCategoryInfo(arr) == true)
                DialogResult = DialogResult.OK;
            else
                XtraMessageBox.Show("Check the required information.", "notice");
        }

        private void simpleButton_closeForm_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void textEdit2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                simpleButton_Save_Click(sender, null);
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