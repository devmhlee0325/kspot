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
using DevExpress.XtraTreeList;
using DevExpress.XtraTreeList.Nodes;

namespace KSPOT.Views.Concrete
{
    public partial class PreferenceForm : DevExpress.XtraEditors.XtraForm
    {
        private PreferenceView preferenceView;

        public static bool isCloseReload { get; set; }

        private PreferenceType _preferenceType;
        public PreferenceForm(PreferenceType type = PreferenceType.Theme)
        {
            InitializeComponent();
            _preferenceType = type;
        }

        private void PreferenceView_Load(object sender, EventArgs e)
        {
            // Preference View 초기화
            preferenceView = new PreferenceView();
            preferenceView.isCloseReload = false;

            // treeLIst 초기화
            treeList1.ExpandAll();

            // node search
            string findText = _preferenceType.ToDescription();
            TreeListNode findNode = treeList1.FindNode(node => node.GetValue(treeList1.Columns[0]).ToString() == findText);
            if (findNode != null)
            {
                treeList1.FocusedNode = findNode;
                treeList1.MakeNodeVisible(findNode);
            }

            // 폰트 적용
            labelControl1.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);

            // 노드 숨기기: Video image resolution
            //var hideNode1 = treeList1.FindNodeByFieldValue("treeListColumn1", "Video image resolution");
            //hideNode1.Visible = false;
        }

        private void showPreference(string preferenceName)
        {
            // panelControl 초기화
            panelControl1.Controls.Clear();

            // preferenceView 초기화
            preferenceView.Dock = DockStyle.Fill;

            // Environment
            if (preferenceName.Equals(PreferenceType.Theme.ToDescription()))
            {
                panelControl1.Controls.Add(preferenceView.showTheme());
            }
            if (preferenceName.Equals(PreferenceType.CurrentFolder.ToDescription()))
            {
                panelControl1.Controls.Add(preferenceView.showCurrentFolder());
            }
            if (preferenceName.Equals(PreferenceType.ImageResolution.ToDescription()))
            {
                panelControl1.Controls.Add(preferenceView.showImageResolution());
            }
            // Project
            if (preferenceName.Equals(PreferenceType.Classification.ToDescription()))
            {
                panelControl1.Controls.Add(preferenceView.showCategory());
            }
            // Analysis
            if (preferenceName.Equals(PreferenceType.Threshold.ToDescription()))
            {
                panelControl1.Controls.Add(preferenceView.showThreshold());
            }
            // Library
            if (preferenceName.Equals(PreferenceType.Material.ToDescription()))
            {
                panelControl1.Controls.Add(preferenceView.showMaterial());
            }
            //if (preferenceName.Equals("Standard spectrum"))
            //{
            //    panelControl1.Controls.Add(preferenceView.showStandardSpectrum());
            //}
            // Report
            if (preferenceName.Equals(PreferenceType.Logo.ToDescription()))
            {
                panelControl1.Controls.Add(preferenceView.showReportLogo());
            }
            if (preferenceName.Equals(PreferenceType.ReportData.ToDescription()))
            {
                panelControl1.Controls.Add(preferenceView.showReportContent());
            }
            //if (preferenceName.Equals("File output method"))
            //{
            //    panelControl1.Controls.Add(preferenceView.showReportFile());
            //}
            //if (preferenceName.Equals("Watermark"))
            //{
            //    panelControl1.Controls.Add(preferenceView.showWatermark());
            //}
            //if (preferenceName.Equals("Print options"))
            //{
            //    panelControl1.Controls.Add(preferenceView.showPrintOption());
            //}
        }

        private void treeList1_FocusedNodeChanged(object sender, FocusedNodeChangedEventArgs e)
        {
            TreeList treeList = sender as TreeList;

            if (treeList1.FocusedNode.HasChildren == true)
                treeList1.FocusedNode = treeList1.FocusedNode.Nodes[0];
            else
            {
                string name = treeList1.FocusedNode.GetValue("treeListColumn1").ToString();
                labelControl1.Text = name;
                showPreference(name);
            }
        }
        private void simpleButton_Defaults_Click(object sender, EventArgs e)
        {
            // 기본값 복원
            new Models.PreferenceModel().clearPreferenceData();
            XtraMessageBox.Show("The default settings have been restored.", "notice");
            this.Close();
        }

        private void simpleButton_Close_Click(object sender, EventArgs e)
        {
            // 종료 후 이벤트 처리여부
            isCloseReload = preferenceView.isCloseReload;

            DialogResult = DialogResult.Cancel;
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