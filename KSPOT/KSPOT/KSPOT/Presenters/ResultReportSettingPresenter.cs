using KSPOT.Helpers.Database;
using KSPOT.Views.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DevExpress.XtraEditors;
using DevExpressHelper;
using DevExpress.XtraReports.UI;
using KSPOT.Models;

namespace KSPOT.Presenters
{
    class ResultReportSettingPresenter
    {
        private readonly IAnalysisDataView _parentView;
        private readonly IResultReportSettingView _view;

        public ResultReportSettingPresenter(IAnalysisDataView parentView, IResultReportSettingView view)
        {
            _parentView = parentView;
            _view = view;

            Setup();
            WireViewEvents();
        }
        #region Settings
        private void Setup()
        {
            setFileList();
            setSelectedItems();
            setIntervalSize();
            setSelectedTypes();
            setTitle();
        }

        private void setFileList()
        {
            //string sql = $" SELECT * FROM FILE WHERE DATA_SEQ = '{GlobalVariable.dataSeq}' AND DEL_YN = 'N'"
            //           + $" ORDER BY DATA_SEQ, FILE_SEQ";
            //var dt = SQLiteSingleton.Instance.LoadQuery(sql);
            //_view.fileListBox.DisplayMember = "FILE_NM";
            //_view.fileListBox.ValueMember = "FILE_SEQ";
            //_view.fileListBox.DataSource = dt;

            string sql = $" SELECT * FROM FILE WHERE DATA_SEQ='{GlobalVariable.dataSeq}' AND DEL_YN = 'N'"
                       + $" ORDER BY SORT_NO";
            System.Data.DataTable dt = (System.Data.DataTable)SQLiteSingleton.Instance.LoadQuery(sql);
            for (int row = 0; row < dt.Rows.Count; row++)
            {
                //_view.fileListBox.Items.Add(dt.Rows[row]["FILE_NM"], true);
                _view.fileListBox.Items.Add(dt.Rows[row]["FILE_SEQ"], dt.Rows[row]["FILE_NM"].ToString());
            }

            if (_view.isCheckedFiles == null)
                _view.fileListBox.CheckAll();
            else
            {
                for (int row = 0; row < _view.isCheckedFiles.Length; row++)
                {
                    _view.fileListBox.SetItemChecked(row, _view.isCheckedFiles[row]);
                }
            }
        }
        private void setSelectedItems()
        {
            if (_view.isSelectedItems != null)
            {
                _view.CheckEdit1.Checked = _view.isSelectedItems[0];
                _view.CheckEdit2.Checked = _view.isSelectedItems[1];
                _view.CheckEdit3.Checked = _view.isSelectedItems[2];
                _view.CheckEdit4.Checked = _view.isSelectedItems[3];
                _view.CheckEdit5.Checked = _view.isSelectedItems[4];
            }
        }
        private void setIntervalSize()
        {
            _view.IntervalSizeBox.Text = _view.intIntervalSize.ToString();
        }
        private void setSelectedTypes()
        {
            if (_view.isSelectedTypes != null)
            {
                _view.CheckEdit31.Checked = _view.isSelectedTypes[0];
                _view.CheckEdit32.Checked = _view.isSelectedTypes[1];
                _view.CheckEdit33.Checked = _view.isSelectedTypes[2];
            }
        }
        private void setTitle()
        {
            //_view.CoverTitle.Text = Properties.Settings.Default.REPORT_COVER_TITLE01;
            //_view.SubTitle01.Text = Properties.Settings.Default.REPORT_MAIN_TITLE01;
            //_view.SubTitle02.Text = Properties.Settings.Default.REPORT_MAIN_TITLE02;
            //_view.SubTitle03.Text = Properties.Settings.Default.REPORT_MAIN_TITLE03;
            //_view.SubTitle04.Text = Properties.Settings.Default.REPORT_MAIN_TITLE04;
            //_view.SubTitle05.Text = Properties.Settings.Default.REPORT_MAIN_TITLE05;
            //_view.SubTitle06.Text = Properties.Settings.Default.REPORT_MAIN_TITLE06;
            _view.CoverTitle.Text = new PreferenceModel().loadPreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.CoverTitle01, PreferenceModel.Report.CoverTitle01_Default.ToString());
            _view.SubTitle01.Text = new PreferenceModel().loadPreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.MainTitle01, PreferenceModel.Report.MainTitle01_Default.ToString());
            _view.SubTitle02.Text = new PreferenceModel().loadPreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.MainTitle02, PreferenceModel.Report.MainTitle02_Default.ToString());
            _view.SubTitle03.Text = new PreferenceModel().loadPreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.MainTitle03, PreferenceModel.Report.MainTitle03_Default.ToString());
            _view.SubTitle04.Text = new PreferenceModel().loadPreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.MainTitle04, PreferenceModel.Report.MainTitle04_Default.ToString());
            _view.SubTitle05.Text = new PreferenceModel().loadPreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.MainTitle05, PreferenceModel.Report.MainTitle05_Default.ToString());
            _view.SubTitle06.Text = new PreferenceModel().loadPreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.MainTitle06, PreferenceModel.Report.MainTitle06_Default.ToString());

        }
        #endregion

        #region Events
        private void WireViewEvents() 
        {
            _view.LoadView += _view_LoadView;
            _view.ShowReportClick += _view_ShowReportClick;
        }
        private void _view_LoadView(object sender, EventArgs e)
        {
            loadImage();
        }

        private void _view_ShowReportClick(object sender, EventArgs e)
        {
            if (_view.fileListBox.CheckedItems.Count > 0)
            {
                Models.SampleInfoModel model = new Models.SampleInfoModel();

                // select file
                bool[] isCheckedFiles = new bool[] { };
                for (int row = 0; row < _view.fileListBox.ItemCount; row++)
                {
                    Array.Resize(ref isCheckedFiles, isCheckedFiles.Length + 1);
                    isCheckedFiles[isCheckedFiles.Length - 1] = _view.fileListBox.GetItemChecked(row);
                    string fileSeq = _view.fileListBox.Items[row].Value.ToString();
                    model.updateFileSort(GlobalVariable.dataSeq, fileSeq, (row + 1));
                }
                _view.isCheckedFiles = isCheckedFiles;

                // select column item
                bool[] selectedItems = new bool[]
                {
                    _view.CheckEdit1.Checked,
                    _view.CheckEdit2.Checked,
                    _view.CheckEdit3.Checked,
                    _view.CheckEdit4.Checked,
                    _view.CheckEdit5.Checked
                };
                _view.isSelectedItems = selectedItems;

                // input interval size
                if (_view.IntervalSizeBox.Text.Trim().Length == 0) { _view.IntervalSizeBox.Text = Models.PreferenceModel.Report.IntervalSize_Default.ToString(); }
                int.TryParse(_view.IntervalSizeBox.Text.Trim(), out int intervalSize);
                if (intervalSize < 10) { XtraMessageBox.Show("Please input an interval size of at least 10.", "notice"); return; }
                _view.intIntervalSize = intervalSize;

                // select image type
                bool[] selectedTypes = new bool[] { _view.CheckEdit31.Checked, _view.CheckEdit32.Checked, _view.CheckEdit33.Checked };
                _view.isSelectedTypes = selectedTypes;

                // preparingReportImage (loading 포함)
                for (int row = 0; row < _view.isSelectedTypes.Length; row++)
                {
                    if (_view.isSelectedTypes[row] == true)
                    {
                        _parentView.preparingReportImage((ImageTypeSuffix)row, false);
                    }
                }

                //title 
                saveTitleSettings();

                // show report
                _view.showReport();
            }
            else
                XtraMessageBox.Show("You must select at least one file to preview.", "notice");
        }
        #endregion

        #region Business Logic
        private void loadImage()
        {
            //if (System.IO.File.Exists(imagePath) == false)
            //{
            //    pictureBox3.Image = null;
            //    return;
            //}

            //// 대체 코드: FromFile 이 아닌 Stream 에서 로드 후 사용할 것
            //using (System.IO.FileStream fs = new System.IO.FileStream(imagePath, System.IO.FileMode.Open, System.IO.FileAccess.Read, System.IO.FileShare.Read))
            //{
            //    Image image = Image.FromStream(fs);
            //    Bitmap bitmap = new Bitmap(image);
            //    pictureBox3.Image = bitmap;
            //}
        }

        private void saveTitleSettings()
        {
            //Properties.Settings.Default.REPORT_COVER_TITLE01 = _view.CoverTitle.Text;
            //Properties.Settings.Default.REPORT_MAIN_TITLE01 = _view.SubTitle01.Text;
            //Properties.Settings.Default.REPORT_MAIN_TITLE02 = _view.SubTitle02.Text;
            //Properties.Settings.Default.REPORT_MAIN_TITLE03 = _view.SubTitle03.Text;
            //Properties.Settings.Default.REPORT_MAIN_TITLE04 = _view.SubTitle04.Text;
            //Properties.Settings.Default.REPORT_MAIN_TITLE05 = _view.SubTitle05.Text;
            //Properties.Settings.Default.REPORT_MAIN_TITLE06 = _view.SubTitle06.Text;
            //Properties.Settings.Default.Save();
            new Models.PreferenceModel().savePreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.CoverTitle01, _view.CoverTitle.Text);
            new Models.PreferenceModel().savePreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.MainTitle01, _view.SubTitle01.Text);
            new Models.PreferenceModel().savePreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.MainTitle02, _view.SubTitle02.Text);
            new Models.PreferenceModel().savePreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.MainTitle03, _view.SubTitle03.Text);
            new Models.PreferenceModel().savePreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.MainTitle04, _view.SubTitle04.Text);
            new Models.PreferenceModel().savePreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.MainTitle05, _view.SubTitle05.Text);
            new Models.PreferenceModel().savePreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.MainTitle06, _view.SubTitle06.Text);
        }
        #endregion
    }
}
