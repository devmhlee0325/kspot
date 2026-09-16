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

namespace KSPOT.Views.Concrete
{
    public partial class AnalysisResultEditForm : DevExpress.XtraEditors.XtraForm
    {
        private string changedValue;
        public string newValue { get; set; }

        public AnalysisResultEditForm(string value, string columnName = "")
        {
            InitializeComponent();

            changedValue = value;

            if (columnName.Length > 0)
                labelControl1.Text = $"Change {columnName} value";
        }

        private void EditDataForm_Load(object sender, EventArgs e)
        {
            textEdit1.Text = changedValue;
            textEdit1.Enabled = false;

            // 폰트 적용
            labelControl1.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
            labelControl2.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
            labelControl3.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
        }

        private void simpleButton_RunAnalysis_Click(object sender, EventArgs e)
        {
            if (textEdit2.Text.Trim().Length > 0)
            {
                newValue = textEdit2.Text;
                DialogResult = DialogResult.OK;
            }
            else
            {
                XtraMessageBox.Show("Enter the data to modify.", "notice");
            }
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