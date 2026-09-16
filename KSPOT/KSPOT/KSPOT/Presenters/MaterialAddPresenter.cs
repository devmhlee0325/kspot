using KSPOT.Helpers;
using KSPOT.Helpers.Database;
using KSPOT.Views.Abstract;
using System;
using System.Data;
using System.Windows.Forms;
using KSPOT.Models;
using DevExpress.XtraEditors;

namespace KSPOT.Presenters
{
    class MaterialAddPresenter
    {
        private readonly IMaterialAddView _view;
        private LibraryManageModel _model;
        private SQLiteSingleton conn;
        private LogSingleton _logger;
        private int _logNumber = LogNumber.LibraryManager.ToInteger();

        public MaterialAddPresenter(IMaterialAddView view)
        {
            _view = view;

            Setup();
            WireViewEvents();
        }

        private void Setup()
        {
            conn = SQLiteSingleton.Instance;
            _logger = LogSingleton.Instance;
            _model = new LibraryManageModel();

            if (_view.materialCode != null)
            {
                //기존 material 정보 load
                MaterialInfoSet();
                _view.tbDescCode.Enabled = false;
                _view.btnOK.Text = "Edit";
            }
        }

        private void MaterialInfoSet()
        {
            var table = _model.loadMaterialInfo(_view.materialCode);
            if (table != null && table.Rows.Count > 0)
            {
                _view.tbDescCode.Text = table.Rows[0]["CD_DESC_REP"].ToString();
                _view.tbDescEng.Text = table.Rows[0]["CD_DESC_EN"].ToString();
                string hex = table.Rows[0]["ATTR1"].ToString();
                _view.colorBoxEdit.EditValue = new ChartHelper().convertHexToRgb(hex);
            }
        }

        private void WireViewEvents()
        {
            if (_view.materialCode != null)
                _view.btnAddClick += _view_btnEditClick;
            else
                _view.btnAddClick += _view_btnAddClick;
        }

        private void _view_btnAddClick(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Metarial Add Button Click");
            if (ValidationCheck())
                return;

            //SortNumber Inquiry
            var sortNum = _model.loadMaterialSortNo();
            if(sortNum != null && sortNum.Rows.Count > 0)
            {
                string strCode = _view.tbDescCode.Text;
                string strEng = _view.tbDescEng.Text;
                int sortNo = int.Parse(sortNum.Rows[0].ItemArray[0].ToString());
                string hexCode = new ChartHelper().convertRgbToHex(_view.colorBoxEdit.Color);

                // material 정보 저장
                //_model.saveMaterialInfo(strCode, strEng, hexCode, sortNo);
                _model.updateMaterialColor(strCode, hexCode);

                //Directory 생성
                new LibraryManager().CreateDir(strCode);

                // 알림: 성공적으로 추가 되었습니다
                XtraMessageBox.Show("It has been successfully added.", "notice");
                //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Metarial Add Success");
            }
        }

        private void _view_btnEditClick(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Metarial Edit Button Click");
            if (ValidationCheck())
                return;

            //code_master
            string cdQuery = $"UPDATE CODE_MASTER SET "
                           + $" CD_DESC_KO='', "
                           + $" CD_DESC_EN='{_view.tbDescEng.Text}', "
                           + $" ATTR1='{new ChartHelper().convertRgbToHex(_view.colorBoxEdit.Color)}', "
                           + $" LAST_UPDT_DT=datetime('now','localtime'), LAST_UPDT_USR='{GlobalVariable.programUser}'"
                           + $"WHERE MODULE='MTRL_CLS' AND CD='{_view.tbDescCode.Text}' ";
            conn.UpdateQuery(cdQuery);

            // 알림: 성공적으로 수정 되었습니다
            XtraMessageBox.Show("It has been successfully modified.", "notice");
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Metarial Edit Success");
        }

        private bool ValidationCheck()
        {
            bool reutrunval = false;

            try
            {
                if (_view.tbDescCode.Text.Replace(" ", "") == "")
                {
                    string msg = "'Material Code' must be entered.";
                    XtraMessageBox.Show(msg, "notice");
                    reutrunval = true;
                }
            }
            catch(Exception ex)
            {
                _logger.Log(LogLevel.Warning, _logNumber, ex);
                reutrunval = true;
            }


            return reutrunval;
        }
    }
}
