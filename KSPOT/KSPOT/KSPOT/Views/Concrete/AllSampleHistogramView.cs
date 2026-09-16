using DevExpress.XtraBars;
using DevExpress.XtraBars.Docking;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using KSPOT.Presenters;
using KSPOT.Views.Abstract;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace KSPOT.Views.Concrete
{
    public partial class AllSampleHistogramView : XtraForm, IAllSampleHistogramView
    {
        public int projSeq { get; set; }
        public string classSeq { get; set; }
        public string materialName { get; set; }
        public ChartControl histogramChart
        {
            get { return HistogramChart; }
            set { HistogramChart = value; }
        }

        public DockManager dockManager
        {
            get { return dockManager1; }
            set { dockManager1 = value; }
        }
        public ListBoxControl classBox
        {
            get { return ClassListBox; }
            set { ClassListBox = value; }
        }
        public ImageListBoxControl materialBox
        {
            get { return MaterialImageBox; }
            set { MaterialImageBox = value; }
        }

        public BarEditItem sizeRange
        {
            get { return SizeRange; }
            set { SizeRange = value; }
        }

        public AllSampleHistogramView(int sampleSeq)
        {
            InitializeComponent();
            projSeq = sampleSeq;

            new AllSampleHistogramPresenter(this);

            // Dock Panel 초기화
            new Helpers.UI.DockPanelManager().initDockManager(dockManager1);

            // Bar Manager Design 설정
            Helpers.UI.BarHelper.initBarManager(barManager2);

            // 폰트 적용
            labelControl1.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
            labelControl2.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
            btnSaveImage.ItemAppearance.SetFont(Helpers.FontManager.customBarFont());
            SizeRange.ItemAppearance.SetFont(Helpers.FontManager.customBarFont(9));
        }

        public event EventHandler MaterialBoxSelectedValueChanged;
        public event EventHandler LoadView;
        public event EventHandler ClassSelectedValueChanged;
        public event EventHandler SizeRangeEditValueChanged;
        //public event item

        private void MaterialImageBox_SelectedValueChanged(object sender, EventArgs e)
        {
            if (MaterialBoxSelectedValueChanged != null)
                MaterialBoxSelectedValueChanged(sender, e);
        }

        private void AllSampleHistogramView_Load(object sender, EventArgs e)
        {
            if (LoadView != null)
                LoadView(sender, e);
        }

        private void SizeRange_EditValueChanged(object sender, EventArgs e)
        {
            if (SizeRangeEditValueChanged != null)
                SizeRangeEditValueChanged(sender, e);            
        }

        private void barButtonItem5_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SaveFileDialog dialog = Helpers.DialogManager.saveImageDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                Image image = null;
                using (System.IO.MemoryStream s = new System.IO.MemoryStream())
                {
                    HistogramChart.ExportToImage(s, System.Drawing.Imaging.ImageFormat.Png);
                    image = Image.FromStream(s);
                }
                image.Save(dialog.FileName);
            }
        }

        private void ClassListBox_SelectedValueChanged(object sender, EventArgs e)
        {
            if (ClassSelectedValueChanged != null)
                ClassSelectedValueChanged(sender, e);
        }


        #region 단축키
        // ESC 키로 Form 종료
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                this.Close();
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
        #endregion
    }
}