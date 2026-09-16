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

namespace KSPOT.Views.Concrete
{
    public partial class ReleaseNoteForm : DevExpress.XtraEditors.XtraForm
    {
        public ReleaseNoteForm()
        {
            InitializeComponent();
        }

        private void ReleaseNoteForm_Load(object sender, EventArgs e)
        {
            string releasePath = GlobalVariable.RELEASE_PATH;
            if (File.Exists(releasePath))
            {
                using (var reader = new StreamReader(releasePath, Encoding.UTF8))
                {
                    while (!reader.EndOfStream)
                    {
                        var line = reader.ReadLine();
                        memoEdit1.Text += $"{line}{Environment.NewLine}";
                    }
                }
            }
            memoEdit1.ReadOnly = true;
        }

        private void ReleaseNoteForm_Shown(object sender, EventArgs e)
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