using DevExpress.XtraEditors;
using KSPOT.Presenters;
using KSPOT.Views.Abstract;
using System;
using System.Windows.Forms;
using DevExpress.Utils.Layout;

namespace KSPOT.Views.Concrete
{
    public partial class ThemeInfoView : XtraForm, IThemeInfoView
    {
        public XtraForm thisForm
        {
            get { return this; }
        }
        public TablePanel tablePanel
        {
            get { return tablePanel2; }
            set { tablePanel2 = value; }
        }
        public FlowLayoutPanel controlFlowPanel
        {
            get { return flowLayoutPanel2; }
            set { flowLayoutPanel2 = value; }
        }

        public string ProjectId { get; set; }
        public TextEdit ProjectName 
        {
            get { return tbProjectName; }
            set { tbProjectName = value; }
        }
        public TextEdit ProjectObj 
        {
            get { return tbObjective; }
            set { tbObjective = value; }
        }

        public MemoEdit ProjectRemark 
        {
            get { return tbProjectRemark; }
            set { tbProjectRemark = value; } 
        }

        public LookUpEdit ItemClassBox
        {
            get { return lookUpEdit1; }
            set { lookUpEdit1 = value; }
        }
        public LookUpEdit ItemDetailBox
        {
            get { return lookUpEdit2; }
            set { lookUpEdit2 = value; }
        }

        public ThemeInfoView(string prjSeq)
        {
            InitializeComponent();

            ProjectId = prjSeq;
            new ThemeInfoPresenter(this);

            // 폰트 적용
            labelControl8.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
            labelControl2.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
        }

        public event EventHandler LoadView;
        public event EventHandler BtnSaveClick;        

        private void ProjectInfoView_Load(object sender, EventArgs e)
        {
            if (LoadView != null)
                LoadView(sender, e);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (BtnSaveClick != null)
                BtnSaveClick(sender, e);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tbProjectName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == (char)Keys.Enter)
            {
                if (BtnSaveClick != null)
                    BtnSaveClick(sender, e);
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