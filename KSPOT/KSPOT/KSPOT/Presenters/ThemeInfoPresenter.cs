using KSPOT.Models;
using KSPOT.Views.Abstract;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace KSPOT.Presenters
{
    class ThemeInfoPresenter
    {
        private readonly IThemeInfoView _view;
        private ThemeInfoModel _model;

        public ThemeInfoPresenter(IThemeInfoView view)
        {
            _view = view;

            Setup();
            WireViewEvents();
        }

        #region Settings
        private void Setup()
        {
            _view.thisForm.Text = string.IsNullOrEmpty(_view.ProjectId) ? "New project" : "Modify project";

            InstanceSet();
        }

        private void InstanceSet()
        {
            _model = new ThemeInfoModel();
            //dt_ItemDetail = _model.loadItemClassDetailList();
        }
        #endregion

        #region Events
        private void WireViewEvents()
        {
            _view.LoadView += _view_LoadView;
            _view.BtnSaveClick += _view_BtnSaveClick;
            //_view.ItemClassBox.EditValueChanged += ItemClassBox_EditValueChanged;
        }

        private void _view_LoadView(object sender, EventArgs e)
        {
            //SetItemClassBox();
            LoadProjectInfo();
        }

        private void _view_BtnSaveClick(object sender, EventArgs e)
        {
            var projId = _view.ProjectId;
            var projName = _view.ProjectName.Text;
            var projObj = _view.ProjectObj.Text;
            var projRemark = _view.ProjectRemark.Text;

            // validation title
            if (_model.isDuplicateTitle(projId, projName) == true)
            {
                // 중복된 프로젝트 이름이 있습니다.
                XtraMessageBox.Show("A duplicate project name exists", "notice");
                return;
            }

            if (_model.ProjectInfoSave(projId, projName, projObj, projRemark) == false)
            {
                XtraMessageBox.Show("Check the required information.", "notice");
                return;
            }
            _view.thisForm.DialogResult = DialogResult.OK;
        }
        #endregion

        private void LoadProjectInfo()
        {
            if (_view.ProjectId == null)
            {
                //PROJ_SEQ 마지막 SEQ + 1
                var dt = _model.InitProjectId();
                if (dt != null && dt.Rows.Count > 0)
                    _view.ProjectId = dt.Rows[0]["NEW_SEQ"].ToString();

                // Default Project Name 지정
                _view.ProjectName.Text = _model.loadDefaultTitle();
            }
            else
            {
                var dt = _model.loadProjectInfo(_view.ProjectId);
                if (dt != null && dt.Rows.Count > 0)
                {
                    _view.ProjectName.Text = dt.Rows[0]["PROJ_NM"].ToString();
                    _view.ProjectObj.EditValue = dt.Rows[0]["PROJ_OBJ"].ToString();
                    _view.ProjectRemark.Text = dt.Rows[0]["PROJ_RMK"].ToString();

                    //var itemClass = dt.Rows[0]["ITEM_CLS_CM"].ToString();
                    //if (itemClass.Length > 0)
                    //{
                    //    // Item Class 지정
                    //    _view.ItemClassBox.EditValue = itemClass.Substring(0, 1);

                    //    // Item Class Detail 지정
                    //    if (_view.ItemDetailBox.Properties.DataSource != null)
                    //        if ((_view.ItemDetailBox.Properties.DataSource as DataTable).Rows.Count > 0)
                    //            _view.ItemDetailBox.EditValue = itemClass;
                    //}
                }
            }
            //var rowHandle = _view.ItemClassBox.ItemIndex;
            //tableRowVisible(rowHandle);
        }
        /*
        //private void ItemClassBox_EditValueChanged(object sender, EventArgs e)
        //{
        //    LookUpEdit box = sender as LookUpEdit;

        //    SetItemDetailBox();
        //    tableRowVisible(box.ItemIndex);
        //}
        private DataTable dt_ItemDetail = null;
        private void SetItemClassBox()
        {
            // 데이터 로드
            var dt_itemClass = _model.loadItemClassList();

            // 예외처리
            if (dt_itemClass.Rows.Count == 0)
                return;

            // 데이터 바인딩
            _view.ItemClassBox.Properties.DataSource = dt_itemClass;
            _view.ItemClassBox.Properties.ValueMember = "CD";
            _view.ItemClassBox.Properties.DisplayMember = "CD_DESC_EN";
            
            // 디자인 설정
            _view.ItemClassBox.Properties.PopulateColumns();
            _view.ItemClassBox.Properties.ShowHeader = false;
            _view.ItemClassBox.Properties.Columns[0].Visible = false;

            // 초기값 설정
            if (dt_itemClass.Rows.Count > 0)
                _view.ItemClassBox.ItemIndex = 0;
            //_view.ItemClassBox.EditValue = dt_itemClass.Rows[0]["CD"].ToString();

            _view.ItemDetailBox.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
        }
        private void SetItemDetailBox()
        {
            // 데이터 로드
            string itemCode = _view.ItemClassBox.EditValue.ToString();
            var itemRow = dt_ItemDetail.Select($"ATTR1='{itemCode}'");

            // 예외처리
            if (itemRow.Count() == 0)
            {
                _view.ItemDetailBox.Properties.DataSource = null;
                _view.ItemDetailBox.EditValue = null;
                return;
            }

            // 데이터 로드
            DataTable items = itemRow.CopyToDataTable();

            // 데이터 바인딩
            _view.ItemDetailBox.Properties.DataSource = items;
            _view.ItemDetailBox.Properties.ValueMember = "CD";
            _view.ItemDetailBox.Properties.DisplayMember = "CD_DESC_KO";
            _view.ItemDetailBox.Properties.NullText = "Please select an item classification";

            // 디자인 설정
            _view.ItemDetailBox.Properties.PopulateColumns();
            _view.ItemDetailBox.Properties.ShowHeader = false;
            _view.ItemDetailBox.Properties.Columns[0].Visible = false;
            _view.ItemDetailBox.Properties.Columns[2].Visible = false;

            // 초기값 설정
            if (items.Rows.Count > 0)
                _view.ItemDetailBox.EditValue = null;
        }

        private void tableRowVisible(int rowHandle)
        {
            if (rowHandle == 0)
            {
                _view.tablePanel.Rows[0].Height = 35;
                _view.tablePanel.Rows[1].Height = 35;
                _view.tablePanel.Rows[2].Height = 35;
                _view.tablePanel.Rows[3].Height = 0;
                _view.tablePanel.Rows[4].Height = 35;
                _view.tablePanel.Height = 35 * 4;
            }
            else
            {
                _view.tablePanel.Rows[0].Height = 35;
                _view.tablePanel.Rows[1].Height = 35;
                _view.tablePanel.Rows[2].Height = 35;
                _view.tablePanel.Rows[3].Height = 35;
                _view.tablePanel.Rows[4].Height = 35;
                _view.tablePanel.Height = 35 * 5;
            }
            
            _view.thisForm.Height -= _view.controlFlowPanel.Location.Y - (_view.tablePanel.Location.Y + _view.tablePanel.Height) - 3;
        }
        */
    }
}
