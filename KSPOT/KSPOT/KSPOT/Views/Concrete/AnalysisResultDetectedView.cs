using DevExpress.Data;
using DevExpress.XtraBars;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.BandedGrid;
using DevExpress.XtraEditors.Repository;
using KSPOT.Presenters;
using KSPOT.Views.Abstract;
using System;
using DevExpress.Utils.Layout;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.Utils;
using System.Windows.Forms;
using System.Drawing;
using DevExpress.XtraTab;
using OpenCvSharp;

namespace KSPOT.Views.Concrete
{
    public partial class AnalysisResultDetectedView : XtraUserControl, IAnalysisResultDetectedView
    {
        public AnalyzeType analyzeType { get; set; }
        public int dataSeq { get; set; }
        public int fileSeq { get; set; }
        public string anlySeq { get; set; }
        public string materialName { get; set; }
        public bool isEditable { get; set; } = false;
        public string subTitle { get; set; }

        public GridControl resultListGridControl
        {
            get { return gridControlResultList; }
            set { gridControlResultList = value; }
        }
        public GridView resultListGridView
        {
            get { return gridViewResultList; }
            set { gridViewResultList = value; }
        }

        private BandedGridView bandGridView;
        public BandedGridView bandedGridView
        {
            get { return bandGridView; }
            set { bandGridView = value; }
        }
        private RepositoryItemButtonEdit buttonEdit;
        public RepositoryItemButtonEdit gridButtonEdit
        {
            get { return buttonEdit; }
            set { buttonEdit = value; }
        }
        private RepositoryItemComboBox materialEdit;
        public RepositoryItemComboBox materialComboEdit
        {
            get { return materialEdit; }
            set { materialEdit = value; }
        }
        private RepositoryItemLookUpEdit shapeEdit;
        public RepositoryItemLookUpEdit shapeLookupEdit
        {
            get { return shapeEdit; }
            set { shapeEdit = value; }
        }
        public ChartControl histogramChart
        {
            get { return HistogramChart; }
            set { HistogramChart = value; }
        }
        //public TextEdit sizeRange
        //{
        //    get { return tbSizeRange; }
        //    set { tbSizeRange = value; }
        //}
        public BarEditItem sizeRange
        {
            get { return barEditItem3; }
            set { barEditItem3 = value; }
        }
        public Bar toolBarControl
        {
            get { return bar11; }
            set { bar11 = value; }
        }
        //public BarButtonItem[] toolBarButtonItems
        //{
        //    get { return new BarButtonItem[] { barButtonItem7, barButtonItem3, barButtonItem4, barButtonItem2 }; }
        //    set { }
        //}
        public BarButtonItem toolBarEditItem1
        {
            get { return barButtonItem7; }
            set { barButtonItem7 = value; }
        }
        public BarButtonItem toolBarEditItem2
        {
            get { return barButtonItem3; }
            set { barButtonItem3 = value; }
        }
        public BarButtonItem toolBarEditItem3
        {
            get { return barButtonItem4; }
            set { barButtonItem4 = value; }
        }
        public BarButtonItem toolBarEditItem4
        {
            get { return barButtonItem2; }
            set { barButtonItem2 = value; }
        }
        public BarSubItem toolBarEditItem5
        {
            get { return barSubItem1; }
            set { barSubItem1 = value; }
        }
        //public DevExpress.XtraBars.Bar toolBarPlotControl
        //{
        //    get { return bar1; }
        //    set { bar1 = value; }
        //}

        private NoDataView _noDataView;
        public NoDataView noDataView
        {
            get { return _noDataView; }
            set { _noDataView = value; }
        }
        public XtraTabControl tabPanel
        {
            get { return TabPanel; }
            set { TabPanel = value; }
        }

        public BarManager barManager
        {
            get { return barManager1; }
            set { barManager1 = value; }
        }

        public BarEditItem cbMaterialClass
        {
            get { return barEditItem4; }
            set { barEditItem4 = value; }
        }
        public BarSubItem shapeTypeMenu
        {
            get { return barSubItem1; }
            set { barSubItem1 = value; }
        }

        public TokenEdit ParticleTokenEdit
        {
            get { return particleToken; }
            set { particleToken = value; }
        }

        public TablePanel mainTablePanel
        {
            get { return tablePanel1; }
            set { tablePanel1 = value; }
        }

        public BarButtonItem editDataBarButton
        {
            get { return barButtonItem2; }
            set { barButtonItem2 = value; }
        }
        public BarButtonItem mergeParticleBarButton
        {
            get { return barButtonItem3; }
            set { barButtonItem3 = value; }
        }

        public BarButtonItem deleteParticleBarButton
        {
            get { return barButtonItem4; }
            set { barButtonItem4 = value; }
        }

        //public BarEditItem barCheckItem1
        public AnalysisResultDetectedView(AnalyzeType analType, int d_seq, string a_seq)
        {
            InitializeComponent();

            analyzeType = analType;
            dataSeq = d_seq;
            anlySeq = a_seq;

            // nodataview 설정
            _noDataView = new NoDataView();
            _noDataView.initializeView(this);

            gridButtonEdit = new DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit();
            resultListGridControl.RepositoryItems.Add(gridButtonEdit);

            new AnalysisResultDetectedPresenter(this);

            // Bar Manager Design 설정
            Helpers.UI.BarHelper.initBarManager(barManager1);
            Helpers.UI.BarHelper.initBarManager(barManager2);

            // 폰트 적용
            TabPanel.Appearance.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
            barButtonItem7.ItemAppearance.SetFont(Helpers.FontManager.customBarFont());
            barButtonItem3.ItemAppearance.SetFont(Helpers.FontManager.customBarFont());
            barButtonItem4.ItemAppearance.SetFont(Helpers.FontManager.customBarFont());
            barButtonItem2.ItemAppearance.SetFont(Helpers.FontManager.customBarFont());
            barSubItem1.ItemAppearance.SetFont(Helpers.FontManager.customBarFont());
            barButtonItem1.ItemAppearance.SetFont(Helpers.FontManager.customBarFont());
            barButtonItem5.ItemAppearance.SetFont(Helpers.FontManager.customBarFont());
            barEditItem3.ItemAppearance.SetFont(Helpers.FontManager.customBarFont(9));
        }

        public event EventHandler LoadView;
        public event EventHandler DownloadExcelEvent;
        //public event EventHandler MaterialSelectEvent;
        public event RowCellCustomDrawEventHandler RowCellDrawEvent;
        public event EventHandler rangeEnterEvent;
        public event EventHandler savePlotImageEvent;
        public event FocusedRowChangedEventHandler FocusRowChangedEvent;
        public event EventHandler ShapeTypeChangedEvent;
        public event ItemClickEventHandler BarManagerItemClickEvent;
        public event EventHandler tokenValueChanged;
        public event EventHandler selectParticleEvent;


        public delegate void SelectionChangedEvent(object sender, EventArgs e);
        public event SelectionChangedEvent sndSelectionChangedEvent;
        public delegate void ColumnFilterChangedEvent(object sender, EventArgs e);
        public event ColumnFilterChangedEvent sndColumnFilterChangedEvent;
        public delegate void ComboBoxEditValueChanged(object sender, EventArgs e);
        public event ComboBoxEditValueChanged sndComboBoxEditValueChanged;
        public delegate void CellEditValueEvent(object sender, EventArgs e);
        public event CellEditValueEvent sndCellEditValueEvent;
        public delegate void CellMergeEvent(object sender, EventArgs e);
        public event CellMergeEvent sndCellMergeEvent;
        public delegate void CellRemoveEvent(object sender, EventArgs e);
        public event CellRemoveEvent sndCellDeleteEvent;
        public delegate void ParticleEditHistoryEvent(object sender, EventArgs e);
        public event ParticleEditHistoryEvent sndParticleEditHistoryEvent;
        public delegate void PanelUpdateEvent();
        public event PanelUpdateEvent sndPanelUpdateEvent;
        public delegate void TokenValueChangedEvent();
        public event TokenValueChangedEvent sndTokenValueChangedEvent;

        private void AnalysisResultDetectedView_Load(object sender, EventArgs e)
        {
            if (LoadView != null)
                LoadView(sender, e);
        }

        public void DataUpdate(AnalyzeType type, int dataseq, int fileseq, string anlyseq, string materialname = "")
        {
            analyzeType = type;
            dataSeq = dataseq;
            fileSeq = fileseq;
            if (materialname == "ALL")
                materialname = "";
            materialName = materialname;

            if (LoadView != null)
                LoadView(this, null);
        }
        public void DataUpdate(AnalyzeType type, int dataseq, string anlyseq)
        {
            analyzeType = type;
            dataSeq = dataseq;
            anlySeq = anlyseq;

            if (LoadView != null)
                LoadView(this, null);
        }

        private void gridViewResultList_CustomDrawCell(object sender, RowCellCustomDrawEventArgs e)
        {
            if (RowCellDrawEvent != null)
                RowCellDrawEvent(sender, e);
        }

        public void cbEditValueChangedEvent(object sender, EventArgs e)
        {
            if (sndComboBoxEditValueChanged != null)
                sndComboBoxEditValueChanged(sender, e);
        }

        public void selectionChangedEvent(object sender, EventArgs e)
        {
            if (sndSelectionChangedEvent != null)
                sndSelectionChangedEvent(sender, e);
        }

        public void columnFilterChangedEvent(object sender, EventArgs e)
        {
            if (sndColumnFilterChangedEvent != null)
                sndColumnFilterChangedEvent(sender, e);
        }

        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // 엑셀다운로드
            if (DownloadExcelEvent != null)
                DownloadExcelEvent(sender, e);
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // value edit
            if (sndCellEditValueEvent != null)
                sndCellEditValueEvent(sender, e);
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // cell merge
            if (sndCellMergeEvent != null)
                sndCellMergeEvent(sender, e);
        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // cell delete
            if (sndCellDeleteEvent != null)
                sndCellDeleteEvent(sender, e);
        }

        private void barButtonItem7_ItemClick(object sender, ItemClickEventArgs e)
        {
            // particle edit history
            if (sndParticleEditHistoryEvent != null)
                sndParticleEditHistoryEvent(sender, e);
        }

        private void barEditItem3_EditValueChanged(object sender, EventArgs e)
        {
            // range
            if (rangeEnterEvent != null)
                rangeEnterEvent(sender, e);
        }

        private void barButtonItem5_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // plot save
            if (savePlotImageEvent != null)
                savePlotImageEvent(sender, e);
        }

        internal void gridViewFocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        {
            if (FocusRowChangedEvent != null)
                FocusRowChangedEvent(sender, e);
        }

        private void barEditItem4_EditValueChanged(object sender, EventArgs e)
        {
            if (ShapeTypeChangedEvent != null)
                ShapeTypeChangedEvent(sender, e);
        }

        private void barManager1_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (BarManagerItemClickEvent != null)
                BarManagerItemClickEvent(sender, e);
        }

        private void particleToken_EditValueChanged(object sender, EventArgs e)
        {
            if (tokenValueChanged != null)
                tokenValueChanged(sender, e);
        }

        private void particleToken_Properties_TokenRemoved(object sender, TokenEditTokenRemovedEventArgs e)
        {
            ParticleTokenEdit.Properties.Tokens.Remove(e.Token);
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            // reset particle token
            ParticleTokenEdit.Properties.Tokens.Clear();
            ParticleTokenEdit.EditValue = null;
        }

        private void particleToken_MouseClick(object sender, MouseEventArgs e)
        {
            var checkedItem = (sender as TokenEdit).CheckedItem;

            if (checkedItem != null && !checkedItem.Description.Contains("PID"))
            {
                if (e.Button.IsRight())
                {
                    contextMenuStrip1.Show(Cursor.Position.X, Cursor.Position.Y);
                }
            }
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            var checkedItem = ParticleTokenEdit.CheckedItem;

            if(checkedItem.Description.Contains("PID"))
            {
                //새로운 좌표만 추가 가능 msg
                return;
            }

            var view = new AddParticleView(analyzeType, dataSeq, fileSeq, anlySeq, checkedItem);
            string pid = view.ptcSeq;
            var rsult = view.ShowDialog();

            if(rsult == DialogResult.OK)
            {
                checkedItem.Description = $"PID {pid}";

                if (LoadView != null)
                    LoadView(this, null);

                if (sndPanelUpdateEvent != null)
                    sndPanelUpdateEvent();
            }
        }

        public void plotSelectEvent(Rect selectAngle)
        {
            if (selectParticleEvent != null)
                selectParticleEvent(selectAngle, null);
        }

        public void tokenValueChangedEvent()
        {
            if (sndTokenValueChangedEvent != null)
                sndTokenValueChangedEvent();
        }
    }
}
