using DevExpress.XtraEditors;
using KSPOT.Presenters;
using KSPOT.Views.Abstract;
using System;

namespace KSPOT.Views.Concrete
{
    public partial class AddParticleView : XtraForm, IAddParticleView
    {
        public AnalyzeType analyzeType { get; set; }
        public int dataSeq { get; set; }
        public int fileSeq { get; set; }
        public string anlySeq { get; set; }
        public string ptcSeq { get; set; }
        public TokenEditToken tokenItem { get; set; }

        public LookUpEdit luMaterial
        {
            get { return lookUpEdit1; }
            set { lookUpEdit1 = value; }
        }
        public TextEdit tbCentX
        {
            get { return textEdit2; }
            set { textEdit2 = value; }
        }
        public TextEdit tbCentY
        {
            get { return textEdit3; }
            set { textEdit3 = value; }
        }
        public TextEdit tbSize
        {
            get { return textEdit1; }
            set { textEdit1 = value; }
        }
        public TextEdit tbArea
        {
            get { return textEdit4; }
            set { textEdit4 = value; }
        }
        public TextEdit tbLength
        {
            get { return textEdit5; }
            set { textEdit5 = value; }
        }
        public TextEdit tbWidth
        {
            get { return textEdit6; }
            set { textEdit6 = value; }
        }
        public LookUpEdit luShape
        {
            get { return lookUpEdit2; }
            set { lookUpEdit2 = value; }
        }
        public AddParticleView(AnalyzeType analyzeType, int dataSeq, int fileSeq, string anlySeq, TokenEditToken checkedItem)
        {
            InitializeComponent();

            this.analyzeType = analyzeType;
            this.dataSeq = dataSeq;
            this.fileSeq = fileSeq;
            this.anlySeq = anlySeq;
            this.tokenItem = checkedItem;

            new AddParticlePresenter(this);
        }

        public event EventHandler LoadView;
        public event EventHandler SaveEvent;
        private void AddParticleView_Load(object sender, EventArgs e)
        {
            if (LoadView != null)
                LoadView(sender, e);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (SaveEvent != null)
                SaveEvent(sender, e);
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Close();
        }
    }
}