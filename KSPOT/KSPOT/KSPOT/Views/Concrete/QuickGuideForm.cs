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
    public partial class QuickGuideForm : DevExpress.XtraEditors.XtraForm
    {
        public QuickGuideForm()
        {
            InitializeComponent();
        }

        private void QuickGuide_Load(object sender, EventArgs e)
        {
            this.Width = (int)(Program.MAIN_FORM.Width * 0.5);
            this.Height = (int)(Program.MAIN_FORM.Height * 0.6);
            this.Location = new Point((int)(Program.MAIN_FORM.Location.X + (Program.MAIN_FORM.Width * 0.25)), (int)(Program.MAIN_FORM.Location.Y + (Program.MAIN_FORM.Height * 0.2)));
            this.TopMost = true;

            // startup alert 설정
            string valQuickguide = new PreferenceModel().loadPreferenceData(PreferenceModel.StartupAlert.Module, PreferenceModel.StartupAlert.Quickguide, PreferenceModel.StartupAlert.Quickguide_Default.ToString());
            bool isQuickguide = Convert.ToBoolean(valQuickguide);
            checkEdit1.Checked = isQuickguide;
        }

        private void QuickGuide_FormClosed(object sender, FormClosedEventArgs e)
        {
            bool isChecked = checkEdit1.Checked;
            new Models.PreferenceModel().savePreferenceData(PreferenceModel.StartupAlert.Module, PreferenceModel.StartupAlert.Quickguide, isChecked.ToString());

            //DevExpressHelper.ToastAlert.ShowNotification("알림", "토스트 알림 테스트", "프로그램 아이콘이 나오는지 확인", Properties.Resources.Security_WarningCircled2);
        }


        #region 단축키
        // ESC 키로 Form 종료
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
            }
            if (keyData == Keys.F1)
            {
                DialogResult = DialogResult.Cancel;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
        #endregion

    }
}