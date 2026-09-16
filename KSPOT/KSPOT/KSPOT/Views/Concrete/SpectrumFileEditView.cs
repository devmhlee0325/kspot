using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using KSPOT.Presenters;
using KSPOT.Views.Abstract;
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
    public partial class SpectrumFileEditView : XtraForm, ISpectrumFileEditView
    {
        public TextEdit tbMaterialCode
        {
            get { return tb_CD; }
            set { tb_CD = value; }
        }

        public TextEdit tbFileName
        {
            get { return tb_FILE_NAME; }
            set { tb_FILE_NAME = value; }
        }

        public GridControl spectrumCoordinateGridControl
        {
            get { return gridControl1; }
            set { gridControl1 = value; }

        }

        public string matetrialCode { get; set; }
        public string sptSeq { get; set; }

        public SpectrumFileEditView(string seq)
        {
            InitializeComponent();

            sptSeq = seq;

            new SpectrumFileEditPresenter(this);
        }

        public event EventHandler LoadView;
        public event EventHandler btnEditClick;
        

        private void SpectrumFileEditView_Load(object sender, EventArgs e)
        {
            if (LoadView != null)
                LoadView(sender, e);
        }

        private void btn_Edit_Click(object sender, EventArgs e)
        {
            if (btnEditClick != null)
            { 
                btnEditClick(sender, e);
                this.DialogResult = System.Windows.Forms.DialogResult.OK;
                this.Close();
            }
        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Close();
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