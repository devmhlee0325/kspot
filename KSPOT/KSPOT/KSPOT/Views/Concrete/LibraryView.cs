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

using KSPOT.Views.Abstract;
using KSPOT.Presenters;

namespace KSPOT.Views.Concrete
{
    public partial class LibraryView : DevExpress.XtraEditors.XtraForm, ILibraryView
    {
        public Panel mainPanel
        {
            get { return MainPanel; }
            set { MainPanel = value; }
        }

        public LibraryView()
        {
            InitializeComponent();

            new LibraryPresenter(this);
        }

        public event EventHandler LoadView;
        public event FormClosingEventHandler CloseForm;
        private void LibrarySettingForm_Load(object sender, EventArgs e)
        {
            if (LoadView != null)
                LoadView(sender, e);
        }

        private void LibraryView_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (CloseForm != null)
                CloseForm(sender, e);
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