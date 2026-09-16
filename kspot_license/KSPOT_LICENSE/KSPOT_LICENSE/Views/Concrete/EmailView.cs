using DevExpress.XtraEditors;
using KSPOT_LICENSE.Presenters;
using KSPOT_LICENSE.Views.Abstract;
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
    public partial class EmailView : DevExpress.XtraEditors.XtraForm, IEmailView
    {
        public string[] prodNums { get; set; }
        public TextEdit tbTitle
        {
            get { return Title; }
            set { Title = value; }
        }
        public TextEdit tbSender
        {
            get { return Sender; }
            set { Sender = value; }
        }
        public TokenEdit tkReceiver
        {
            get { return Receiver; }
            set { Receiver = value; }
        }
        public TokenEdit tkReference
        {
            get { return Reference; }
            set { Reference = value; }
        }
        public HtmlContentControl htmlContent
        {
            get { return htmlContentControl1; }
        }
        public EmailView(string[] prodNum)
        {
            InitializeComponent();

            if (prodNum != null)
                prodNums = prodNum;

            new EmailPresenter(this);
        }

        public event EventHandler SendEmailEvent;

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnSend_Click(object sender, EventArgs e)
        {
            if (SendEmailEvent != null)
                SendEmailEvent(sender, e);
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