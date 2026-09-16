using DevExpress.XtraEditors;
using KSPOT.Presenters;
using KSPOT.Views.Abstract;
using System;
using System.Windows.Forms;

namespace KSPOT.Views.Concrete
{
    public partial class MaterialAddView : XtraForm, IMaterialAddView
    {
        public TextEdit tbDescCode
        {
            get { return tb_CD; }
            set { tb_CD = value; }
        }

        public TextEdit tbDescEng
        {
            get { return tb_DESC_EN; }
            set { tb_DESC_EN = value; }
        }

        public ColorPickEdit colorBoxEdit
        {
            get { return colorPickEdit1; }
            set { colorPickEdit1 = value; }
        }

        public SimpleButton btnOK
        {
            get { return btn_Add; }
            set { btn_Add = value; }
        }

        public string materialCode { get; set; }

        public MaterialAddView(string mCode)
        {
            InitializeComponent();

            materialCode = mCode;

            new MaterialAddPresenter(this);
        }

        public event EventHandler btnAddClick;

        private void btn_Add_Click(object sender, EventArgs e)
        {
            if (btnAddClick != null)
            { 
                btnAddClick(sender, e);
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