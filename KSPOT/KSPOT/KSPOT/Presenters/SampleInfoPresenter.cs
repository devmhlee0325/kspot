using DevExpress.XtraGrid.Views.Grid;
using KSPOT.Helpers;
using KSPOT.Views.Abstract;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using KSPOT.Models;
using DevExpress.XtraEditors;
using KSPOT.Views.Concrete;

namespace KSPOT.Presenters
{
    class SampleInfoPresenter
    {
        private readonly ISampleInfoView _view;
        private SampleInfoModel _model;

        public SampleInfoPresenter(ISampleInfoView view)
        {
            _view = view;

            Setup();
            WireViewEvent();
        }

        #region Settings
        private void Setup()
        {
            // Form 설정
            _view.thisForm.Text = string.IsNullOrEmpty(_view.dataSeq) ? "New sample" : "Modify sample";

            _model = new SampleInfoModel();
            if(_view.dataSeq == null)
            {
                _view.dataSeq = _model.createDataSeq(_view.themeSeq);
                _view.btnDelete.Visible = false;
            }
            DelRowList = new List<DataRow>();
        }
        #endregion

        #region Events
        private void WireViewEvent()
        {
            _view.loadView += _view_loadView;
            _view.btnDeleteClick += _view_btnDeleteClick;
            _view.btnAddFileClick += _view_btnAddFileClick;
            _view.btnSaveClick += _view_btnSaveClick;
            _view.btnRemoveFileClick += _view_btnRemoveFileClick;
            //_view.initNewRowEvent += _view_initNewRowEvent;
            _view.setClassificationClick += _view_setClassificationClick;
        }

        private void _view_loadView(object sender, EventArgs e)
        {
            initializeControl();
            LoadDataSettingInfo();
        }

        private void _view_btnDeleteClick(object sender, EventArgs e)
        {
            // 이 샘플와 관련된 모든 데이터가 삭제됩니다 계속하시겠습니까?
            DialogResult dr = XtraMessageBox.Show("All data related to this sample will be deleted.\nDo you want to continue?", "notice", MessageBoxButtons.YesNo);
            if (dr == DialogResult.No)
                return;

            // delete project, particle
            _model.deleteData(_view.dataSeq);

            // delete folder
            Helpers.DialogManager.deleteDirectory(GlobalVariable.ENVI_DIR, _view.dataSeq);
            Helpers.DialogManager.deleteDirectory(GlobalVariable.REPORT_DIR, _view.dataSeq);

            _view.thisForm.DialogResult = DialogResult.OK;
        }

        private void _view_btnAddFileClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            GridView view = _view.dataSettingGridView;
            string[] arrEnvi = DialogManager.loadDialogEnviHeaderPaths();
            if (arrEnvi == null)
                return;

            int gridCount = _view.dataSettingGridView.RowCount;
            int maxFileCount = Helpers.License.LicenseAuthManager.loadMaxFileCount();
            foreach (var item in arrEnvi)
            {
                if (++gridCount > maxFileCount)
                {
                    XtraMessageBox.Show($"You have exceeded the maximum limit for additional files. You can add up to a maximum of {maxFileCount} files.", "notice");
                    return;
                }

                string enviPath = System.IO.Path.GetDirectoryName(item);
                string enviName = System.IO.Path.GetFileNameWithoutExtension(item);
                _view.dataSettingGridView.AddNewRow();
                view.SetRowCellValue(view.FocusedRowHandle, view.Columns[0], $"{view.RowCount}");
                view.SetRowCellValue(view.FocusedRowHandle, view.Columns[1], enviPath);
                view.SetRowCellValue(view.FocusedRowHandle, view.Columns[2], enviName);
            }
        }

        private void _view_btnSaveClick(object sender, EventArgs e)
        {
            GridView view = _view.dataSettingGridView;
            string[] arr_data = { _view.themeSeq.ToString(), _view.dataSeq, _view.tbSampleName.Text, _view.tbObjective.Text, _view.tbSampleRemark.Text, _view.cbClassification.EditValue.ToString() };

            // 등록 가능한 총 파일 개수 확인
            int dataCount = (view.DataSource as DataView).Count;
            if (Helpers.License.LicenseAuthManager.isEnableAddFiles(dataCount) == false)
            {
                // 트라이얼 버전에서는 누적 최대 n개까지 추가할 수 있습니다. 지정된 횟수를 초과하였습니다
                //XtraMessageBox.Show($"Trial version allows up to a cumulative maximum of {TRIAL_MAX_FILE_COUNT} files. The specified limit has been exceeded", "notice");
                return;
            }

            // validation title
            if (_model.isDuplicateTitle(arr_data[0], arr_data[1], arr_data[2]) == true)
            {
                // 중복된 샘플 이름이 있습니다.
                XtraMessageBox.Show("A duplicate sample name exists", "notice");
                return;
            }

            // save sample
            if (_model.saveDataInfo(arr_data) == false)
            {
                XtraMessageBox.Show("Check the required information.", "notice");
                return;
            }

            //ClearList 삭제
            if (DelRowList.Count > 0)
            {
                foreach (var row in DelRowList)
                {
                    _model.deleteFile(_view.dataSeq, row.ItemArray[1].ToString());
                }
            }

            // 데이터 저장
            DataView dv = view.DataSource as DataView;
            for (int row = 0; row < dv.Count; row++)
            {
                var fileDir = dv[row]["FILE_DIR"].ToString();
                var fileNm = dv[row]["FILE_NM"].ToString();
                _model.saveFileInfo(_view.dataSeq, (row + 1), fileDir, fileNm);
            }
            _view.thisForm.DialogResult = DialogResult.OK;
        }

        List<DataRow> DelRowList;
        private void _view_btnRemoveFileClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            GridView view = _view.dataSettingGridView;

            var delRow = view.GetDataRow(view.FocusedRowHandle);

            // DataTable에 새 행을 추가하여 복사본 생성
            if (delRow != null)
            {
                var result = XtraMessageBox.Show($"Are you sure you want to delete line 'No.{delRow.ItemArray[1]}'? ", "", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if(result == DialogResult.Yes)
                {
                    DataTable table = delRow.Table.Clone(); // 구조가 동일한 빈 DataTable 생성
                    DataRow newRow = table.NewRow();
                    newRow.ItemArray = delRow.ItemArray; // 복사

                    DelRowList.Add(newRow); // 복사본 추가

                    _view.dataSettingGridView.DeleteRow(view.FocusedRowHandle);
                }

            }
        }
        private void _view_setClassificationClick(object sender, EventArgs e)
        {
            DialogResult dr = new CategorySettingForm(_view.themeSeq).ShowDialog();
            if (dr == DialogResult.OK)
            {
                // lookupedit 다시 로드
                initializeControl();
            }
        }
        #endregion

        private void initializeControl()
        {
            // gridview design
            Helpers.UI.GridManager.gridSimpleDesign(_view.dataSettingGridView);

            // lookupedit
            // 데이터 로드
            var dt_itemClass = _model.loadClassificationList(_view.themeSeq);

            // 예외처리
            if (dt_itemClass.Rows.Count == 0)
                return;

            // 데이터 바인딩
            _view.cbClassification.Properties.DataSource = dt_itemClass;
            _view.cbClassification.Properties.ValueMember = "CD";
            _view.cbClassification.Properties.DisplayMember = "CD_DESC_EN";

            // 디자인 설정
            _view.cbClassification.Properties.PopulateColumns();
            _view.cbClassification.Properties.ShowHeader = false;
            _view.cbClassification.Properties.Columns[0].Visible = false;

            // 초기값 설정
            if (dt_itemClass.Rows.Count > 0)
                _view.cbClassification.ItemIndex = 0;
        }

        private void LoadDataSettingInfo()
        {
            // load project data
            DataTable dt_prj = _model.loadDataInfo(_view.themeSeq, _view.dataSeq);
            if (dt_prj.Rows.Count > 0)
            {
                _view.tbSampleName.Text = dt_prj.Rows[0]["DATA_NM"].ToString();
                _view.tbObjective.Text = dt_prj.Rows[0]["DATA_OBJ"].ToString();
                _view.tbSampleRemark.Text = dt_prj.Rows[0]["DATA_RMK"].ToString();

                // Classification
                _view.cbClassification.EditValue = dt_prj.Rows[0]["CATE_SEQ"];
            }
            else
            {
                _view.tbSampleName.Text = _model.loadDefaultTitle(_view.themeSeq.ToString());
            }

            // load file data
            DataTable dt_fl = _model.loadFileList(_view.dataSeq);
            _view.dataSettingGrid.DataSource = dt_fl;
        }
    }
}
