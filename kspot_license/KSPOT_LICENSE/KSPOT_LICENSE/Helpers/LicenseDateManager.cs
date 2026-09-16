using DevExpress.XtraCharts.Design;
using DevExpress.XtraEditors;
using DevExpress.XtraVerticalGrid.Native;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSPOT_LICENSE.Helpers
{
    internal static class LicenseDateManager
    {
        private static ComboBoxEdit _comboBoxEdit;
        private static DateEdit _startDateEdit, _endDateEdit;
        internal static void SetDateComboBox(ComboBoxEdit dateBox, LookUpEdit prodBox, DateEdit startDateEdit, DateEdit endDateEdit)
        {
            // 기간 ComboBox 변수 설정
            _comboBoxEdit = dateBox;
            _startDateEdit = startDateEdit;
            _endDateEdit = endDateEdit;

            // 기간 ComboBox 설정
            dateBox.Properties.Items.AddRange(new object[]
            {
                "1년",
                "2년",
                "3년",
                "2주",
                "1개월",
            });
            dateBox.SelectedIndex = -1;
            dateBox.Properties.NullText = "기간";

            // 이벤트 설정
            prodBox.EditValueChanged += LookUpEdit_EditValueChanged;
            dateBox.SelectedIndexChanged += ComboBoxEdit_SelectedIndexChanged;
        }

        private static void LookUpEdit_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit box = sender as LookUpEdit;
            var selectedText = box.Text;
            if (string.IsNullOrEmpty(selectedText) == false)
            {
                if (selectedText.Contains("1년"))
                    _comboBoxEdit.EditValue = "1년";
                else if (selectedText.Contains("2년"))
                    _comboBoxEdit.EditValue = "2년";
                else if (selectedText.Contains("3년"))
                    _comboBoxEdit.EditValue = "3년";
                else if (selectedText.Contains("2주"))
                    _comboBoxEdit.EditValue = "2주";
            }
        }

        private static void ComboBoxEdit_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBoxEdit box = sender as ComboBoxEdit;

            // 기간 선택시
            if (box.EditValue != null)
            {
                // startDateEdit 초기화
                if (_startDateEdit.EditValue == null)
                    _startDateEdit.EditValue = DateTime.Now;

                int index = box.SelectedIndex;
                switch (index)
                {
                    case 0:
                        _endDateEdit.DateTime = _startDateEdit.DateTime.AddYears(1).AddDays(-1);
                        break;
                    case 1:
                        _endDateEdit.DateTime = _startDateEdit.DateTime.AddYears(2).AddDays(-1);
                        break;
                    case 2:
                        _endDateEdit.DateTime = _startDateEdit.DateTime.AddYears(3).AddDays(-1);
                        break;
                    case 3:
                        _endDateEdit.DateTime = _startDateEdit.DateTime.AddDays(14);
                        break;
                    case 4:
                        _endDateEdit.DateTime = _startDateEdit.DateTime.AddMonths(1);
                        break;
                }
            }
        }
    }
}
