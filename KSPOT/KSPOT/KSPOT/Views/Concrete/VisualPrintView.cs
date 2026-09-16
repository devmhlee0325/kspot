using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using KSPOT.Presenters;
using KSPOT.Views.Abstract;

namespace KSPOT.Views.Concrete
{
    public partial class VisualPrintView : DevExpress.XtraEditors.XtraUserControl, IVisualPrintView
    {
        internal VisualPrintPresenter visualPrintPresenter;

        public System.Windows.Forms.UserControl visualPrintView { get { return this; } }
        public PanelControl descriptionPanel { get { return DescriptionPanel; } set { DescriptionPanel = value; } }

        public TextEdit textEdit_Filename { get { return TextEdit_Filename; } set { TextEdit_Filename = value; } }
        public TextEdit textEdit_Binary { get { return TextEdit_Binary; } set { TextEdit_Binary = value; } }
        public MemoEdit memoEdit_Directory { get { return MemoEdit_Directory; } set { MemoEdit_Directory = value; } }
        public TextEdit textEdit_Samples { get { return TextEdit_Samples; } set { TextEdit_Samples = value; } }
        public TextEdit textEdit_Lines { get { return TextEdit_Lines; } set { TextEdit_Lines = value; } }
        public TextEdit textEdit_Bands { get { return TextEdit_Bands; } set { TextEdit_Bands = value; } }
        public TextEdit textEdit_WavelengthUnits { get { return TextEdit_WavelengthUnits; } set { TextEdit_WavelengthUnits = value; } }
        public TextEdit textEdit_ZPlot { get { return TextEdit_ZPlot; } set { TextEdit_ZPlot = value; } }
        public TextEdit textEdit_PixelSize { get { return TextEdit_PixelSize; } set { TextEdit_PixelSize = value; } }
        public MemoEdit memoEdit_Description { get { return MemoEdit_Description; } set { MemoEdit_Description = value; } }
        public TabPane navigationTabPage { get { return tabPane1; } set { tabPane1 = value; } }
        //public ChartControl spectrumChart { get { return chartControl; } set { chartControl = value; } }
        public PanelControl spectrumPanel { get { return panelControl1; } set { panelControl1 = value; } }
        public DevExpress.XtraBars.Docking.DockPanel dockPanelImageView { get { return dockPanel1; } set { dockPanel1 = value; } }

        public VisualPrintView()
        {
            InitializeComponent();

            visualPrintPresenter = new VisualPrintPresenter(this);

            // Dock Panel 초기화
            new Helpers.UI.DockPanelManager().initDockManager(dockManager1);

            // Bar Manager Design 설정
            Helpers.UI.BarHelper.initBarManager(barManager1);
        }

        public event EventHandler LoadView;
        //public event ItemClickEventHandler LoadMosaicEvent;
        //public event EventHandler RunAIEvent;
        //public event EventHandler RunLibrarySearchEvent;
        public event EventHandler ResizePanelEvent;
        public event EventHandler OpenDialogEvent;
        public event EventHandler TabPaneChangeEvent;

        public delegate void OpenDialogMsg(bool dialogRslt);
        public event OpenDialogMsg sndOpenDialogMsg;

        private void VisualPrintView_Load(object sender, EventArgs e)
        {
            if (LoadView != null)
                LoadView(sender, e);
        }

        internal void VisualPrintViewLoad()
        {
            visualPrintPresenter.initializeLoadView();
        }

        private void dockPanel1_SizeChanged(object sender, EventArgs e)
        {
            if (ResizePanelEvent != null)
                ResizePanelEvent(sender, e);
        }

        private void tabPane1_SelectedPageIndexChanged(object sender, EventArgs e)
        {
            if (TabPaneChangeEvent != null)
                TabPaneChangeEvent(sender, e);
        }

        public void OpenDialogEvents()
        {
            if (OpenDialogEvent != null)             
                OpenDialogEvent(this, null);                    
        }

        public void rcvOpenDialogEvents(bool rslt)
        {
            sndOpenDialogMsg(rslt);
        }
    }
}
