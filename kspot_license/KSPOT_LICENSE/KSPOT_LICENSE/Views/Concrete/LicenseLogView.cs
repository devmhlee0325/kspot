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
    public partial class LicenseLogView : DevExpress.XtraEditors.XtraForm
    {
        private string LICENSE_KEY = string.Empty;

        public LicenseLogView(string lic_key)
        {
            InitializeComponent();
            LICENSE_KEY = lic_key;
        }

        private void LicenseLogView_Load(object sender, EventArgs e)
        {
            DataTable dt_log = Models.LicenseModel.loadLicenseLog(LICENSE_KEY);
            for (int row = 0; row < dt_log.Rows.Count; row++)
            {
                string eventDesc = dt_log.Rows[row]["LIC_EVENT_REP"].ToString();
                string eventDate = dt_log.Rows[row]["LOG_DT"].ToString();
                string eventLog = dt_log.Rows[row]["REMARK"].ToString();
                memoEdit1.Text += $"[{eventDate}][{eventDesc}] {eventLog}{Environment.NewLine}";
            }

            if (dt_log.Rows.Count == 0)
                memoEdit1.Text = "이력 정보가 없습니다";
        }

        private void LicenseLogView_Shown(object sender, EventArgs e)
        {
            // memo edit 모든 블록 선택 해제
            memoEdit1.SelectionStart = 0;
            memoEdit1.SelectionLength = 0;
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