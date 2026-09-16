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
using KSPOT.Models;
using DevExpress.XtraGrid.Views.Grid;

namespace KSPOT.Views.Concrete
{
    public partial class CategorySettingForm : DevExpress.XtraEditors.XtraForm
    {
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit gridButtonEdit;
        private int _projSeq = 0;

        public CategorySettingForm(int p_seq = 0)
        {
            InitializeComponent();

            _projSeq = p_seq;

            // Bar Manager Design 설정
            Helpers.UI.BarHelper.initBarManager(barManager1);

            // 폰트 적용
            labelControl16.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
            AddCategory.ItemAppearance.SetFont(Helpers.FontManager.customBarFont());
            DeleteCategory.ItemAppearance.SetFont(Helpers.FontManager.customBarFont());
        }

        private void CategorySettingForm_Load(object sender, EventArgs e)
        {
            // lookUpEdit1 변경 불가
            lookUpEdit1.Enabled = false;

            // 프로젝트 선택
            if (_projSeq > 0)
                lookUpEdit1.ItemIndex = lookUpEdit1.Properties.GetDataSourceRowIndex("PROJ_SEQ", _projSeq);
            lookUpEdit1.ListChanged -= lookUpEdit1_ListChanged;
        }

        private void panelControl1_Layout(object sender, LayoutEventArgs e)
        {
            initializeControl();
        }

        private void initializeControl()
        {
            // 데이터 로드: combobox
            SampleInfoModel model = new SampleInfoModel();
            DataTable dt_theme = model.loadThemeList();

            // 초기 설정
            lookUpEdit1.Properties.NullText = "No Project";
            Helpers.UI.GridManager.gridSimpleDesign(gridView1);

            // 예외처리
            if (dt_theme.Rows.Count == 0)
                return;

            // 데이터 바인딩
            lookUpEdit1.Properties.DataSource = dt_theme;
            lookUpEdit1.Properties.ValueMember = "PROJ_SEQ";
            lookUpEdit1.Properties.DisplayMember = "PROJ_NM";
        }

        private void loadCategoryList()
        {
            // 예외처리
            if (lookUpEdit1.EditValue == null)
                return;

            // 데이터 로드: GridControl
            string projectSeq = lookUpEdit1.EditValue.ToString();
            SampleInfoModel model = new SampleInfoModel();
            DataTable dt_cate = model.loadCategoryList(projectSeq);

            // 데이터 바인딩
            gridView1.Columns.Clear();
            gridControl1.DataSource = dt_cate;

            // 순번 처리
            Helpers.UI.GridManager.gridRowNumber(gridView1, "NO");

            // gridview design
            Helpers.UI.GridManager.gridSimpleDesign(gridView1);
            gridView1.Columns[0].Caption = "No";
            gridView1.Columns[1].Caption = "CATE_SEQ";
            gridView1.Columns[2].Caption = "Classification name";
            gridView1.Columns[3].Caption = "Description";

            // 버튼컬럼 추가
            initControlColumn(gridView1);

            gridView1.Columns[0].Width = 40;
            gridView1.Columns[1].Width = 40;
            gridView1.Columns[2].Width = 200;
            gridView1.Columns[3].Width = 200;
            gridView1.Columns[4].Width = 40;

            gridView1.Columns[0].MaxWidth = 40;
            gridView1.Columns[1].MaxWidth = 40;
            gridView1.Columns[4].MaxWidth = 40;

            // hide column
            gridView1.Columns[1].Visible = false;
        }

        private void initControlColumn(GridView view)
        {
            // add column
            DevExpress.XtraGrid.Columns.GridColumn buttonColumn = new DevExpress.XtraGrid.Columns.GridColumn();
            view.Columns.Add(buttonColumn);
            view.Columns[view.Columns.Count() - 1].Visible = true;

            // add button
            gridButtonEdit = new DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit();
            gridButtonEdit.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor;
            gridButtonEdit.Buttons.Clear();
            gridButtonEdit.Buttons.Add(new DevExpress.XtraEditors.Controls.EditorButton());
            gridButtonEdit.Buttons[0].Kind = DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph;
            gridButtonEdit.Buttons[0].ImageOptions.Image = Properties.Resources.PictureShapeOutlineColor_16x16;
            view.GridControl.RepositoryItems.Add(gridButtonEdit);

            // set column
            view.Columns[view.Columns.Count() - 1].ColumnEdit = gridButtonEdit;
            view.Columns[view.Columns.Count() - 1].OptionsColumn.ReadOnly = true;
            view.Columns[view.Columns.Count() - 1].ShowButtonMode = DevExpress.XtraGrid.Views.Base.ShowButtonModeEnum.ShowAlways;

            // 이벤트 추가
            gridButtonEdit.ButtonClick += gridButtonEdit_Click;
        }

        private void lookUpEdit1_ListChanged(object sender, ListChangedEventArgs e)
        {
            // 초기값 설정
            lookUpEdit1.ItemIndex = 0;
        }

        private void lookUpEdit1_EditValueChanged(object sender, EventArgs e)
        {
            loadCategoryList();

            // 디자인 설정
            lookUpEdit1.Properties.PopulateColumns();
            lookUpEdit1.Properties.ShowHeader = false;
            lookUpEdit1.Properties.Columns[0].Visible = false;
        }

        private void gridButtonEdit_Click(object sender, EventArgs e)
        {
            string projectSeq = lookUpEdit1.EditValue.ToString();
            string categorySeq = gridView1.GetFocusedRowCellValue("CATE_SEQ").ToString();
            
            // Category Edit Form Load
            CategoryEditForm form = new CategoryEditForm(projectSeq, categorySeq);
            DialogResult dr = form.ShowDialog();
            if (dr == DialogResult.OK)
                loadCategoryList();
        }

        private void AddCategory_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // 예외처리
            if (lookUpEdit1.EditValue == null)
            {
                XtraMessageBox.Show("Project does not exist", "notice");
                return;
            }

            string projectSeq = lookUpEdit1.EditValue.ToString();

            // Category Edit Form Load
            CategoryEditForm form = new CategoryEditForm(projectSeq);
            DialogResult dr = form.ShowDialog();
            if (dr == DialogResult.OK)
                loadCategoryList();
        }

        private void DeleteCategory_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // 예외처리
            if (lookUpEdit1.EditValue == null)
            {
                XtraMessageBox.Show("Project does not exist", "notice");
                return;
            }

            string projectSeq = lookUpEdit1.EditValue.ToString();
            string categorySeq = gridView1.GetFocusedRowCellValue("CATE_SEQ").ToString();
            string categoryName = gridView1.GetFocusedRowCellDisplayText("CATE_NM").ToString();

            DialogResult dr = XtraMessageBox.Show($"Are you sure you want to remove the [{categoryName}] classification?", "notice", MessageBoxButtons.YesNo);
            if (dr == DialogResult.Yes)
            {
                SampleInfoModel model = new SampleInfoModel();
                model.deleteCategory(projectSeq, categorySeq);
                loadCategoryList();
            }
        }

        private void simpleButton_Close_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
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