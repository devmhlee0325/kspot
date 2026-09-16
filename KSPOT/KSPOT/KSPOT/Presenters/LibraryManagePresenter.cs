using ExcelDataReader;
using KSPOT.Helpers;
using KSPOT.Models;
using KSPOT.Views.Abstract;
using KSPOT.Views.Concrete;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace KSPOT.Presenters
{
    class LibraryManagePresenter
    {
        private readonly ILibraryManageView _view;
        private LibraryManageModel _model;
        private LogSingleton _logger;
        private int _logNumber = LogNumber.LibraryManager.ToInteger();

        public LibraryManagePresenter(ILibraryManageView view)
        {
            _view = view;

            try
            {
                DevExpressHelper.Loading.Open();
                DevExpressHelper.Loading.Text("Open library");
                Setup();
                WireViewEvents();
            }
            catch (Exception ex) { _logger.Log(Helpers.LogLevel.Warning, _logNumber, ex); }
            finally { DevExpressHelper.Loading.Close(); }
        }

        #region Settings
        private void Setup()
        {
            InstanceSetting();
        }

        private void InstanceSetting()
        {
            _model = new LibraryManageModel();
            _logger = LogSingleton.Instance;
        }
        #endregion

        #region Events
        private void WireViewEvents()
        {
            // LibraryManage Event
            _view.LoadView += _view_LoadView;

            _view.MaterialSelectEvent += _view_MaterialSelectEvent;
            _view.SpectrumFileSelectEvent += _view_SpectrumFileSelectEvent;
            _view.MaterialAddEvent += _view_MaterialAddEvent;
            _view.MaterialEditEvent += _view_MaterialEditEvent;
            _view.MaterialRemoveEvent += _view_MaterialRemoveEvent;
            _view.FileAddEvent += _view_FileAddEvent;
            _view.FileEditEvent += _view_FileEditEvent;
            _view.FileRemoveEvent += _view_FileRemoveEvent;
        }

        private void _view_LoadView(object sender, EventArgs e)
        {
            loadMaterial();

            // gridview design
            Helpers.UI.GridManager.gridDesign(_view.spectrumCoordinateGridView);

        }

        private void _view_MaterialSelectEvent(object sender, EventArgs e)
        {
            // spectrum file listBox 출력
            loadSpectrumFile();
        }
        private void _view_SpectrumFileSelectEvent(object sender, EventArgs e)
        {
            // gridControl 좌표 출력
            loadSpectrumCoordinate();
        }

        private void _view_MaterialAddEvent(object sender, EventArgs e)
        {
            var view = new MaterialAddView(null);
            var rslt = view.ShowDialog();

            if(rslt == System.Windows.Forms.DialogResult.OK)
            {
                //listbox refresh
                loadMaterial();
                _logger.Log(Helpers.LogLevel.Info, _logNumber, "The material has been successfully added");
            }
        }

        private void _view_MaterialEditEvent(object sender, EventArgs e)
        {
            if(_view.materialImageListBox.SelectedIndex > 0)
            {
                string mCode = _view.materialImageListBox.SelectedValue.ToString();

                var view = new MaterialAddView(mCode);
                var rslt = view.ShowDialog();

                if (rslt == System.Windows.Forms.DialogResult.OK)
                {
                    //listbox refresh
                    loadMaterial();
                    _logger.Log(Helpers.LogLevel.Info, _logNumber, "The material has been successfully edited");
                }
            }
            else
                XtraMessageBox.Show("Select the material you want to edit.", "notice");

        }

        private void _view_MaterialRemoveEvent(object sender, EventArgs e)
        {
            if(_view.materialImageListBox.SelectedIndex > 0)
            {
                var msgRslt = XtraMessageBox.Show($"All information about '{_view.materialImageListBox.SelectedValue}' will be deleted, do you want to continue?", "notice", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if(msgRslt == DialogResult.Yes)
                {
                    _model.removeLibraryMaterial(_view.materialImageListBox.SelectedValue.ToString());
                    loadMaterial();
                    loadSpectrumFile();
                }
            }
            else
                XtraMessageBox.Show("Select the material you want to delete.", "notice");
        }

        private void _view_FileAddEvent(object sender, EventArgs e)
        {
            //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Csv file read and save start");
            if (_view.materialImageListBox.SelectedIndex < 1)
            {
                //XtraMessageBox.Show("Select the material to which you want to add the file.", "notice");
                //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), "Select the material to which you want to add the file.");
                _logger.Log(Helpers.LogLevel.Warning, _logNumber, "Select the material to which you want to add the file.");
                return;
            }

            using(OpenFileDialog openFileDialog = DialogManager.openCSVDialog())
            {
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    int cnt = 0;
                    foreach(string file in openFileDialog.FileNames)
                    {                        
                        //LIBRARY_SPECTRUM Table Save
                        var sptNum = _model.saveSptectrumFile(openFileDialog.SafeFileNames[cnt], _view.materialImageListBox.SelectedValue.ToString());
                        
                        var rslt = CsvFileRead(file, sptNum);

                        //LIBRARY_SPECTRUM_DATA Table Save
                        var saveRslt = _model.saveSptectrumFileData(rslt);

                        cnt++;
                    }


                    //파일 이동
                    loadSpectrumFile();

                    XtraMessageBox.Show("Spectrum file add success", "notice");
                    _logger.Log(Helpers.LogLevel.Info, _logNumber, "Csv file read and save success");
                }
            }
        }

        private void _view_FileEditEvent(object sender, EventArgs e)
        {
            if (_view.spectrumFileListBox.SelectedIndex >= 0)
            {
                string seq = _view.spectrumFileListBox.SelectedValue.ToString();

                var view = new SpectrumFileEditView(seq);
                var rslt = view.ShowDialog();

                if (rslt == System.Windows.Forms.DialogResult.OK)
                {
                    //listbox refresh
                    loadSpectrumFile();
                    _logger.Log(Helpers.LogLevel.Info, _logNumber, "Spectrum file edit success");
                }
            }
            else
                XtraMessageBox.Show("Select the spectrum file you want to edit.", "notice");
        }

        private void _view_FileRemoveEvent(object sender, EventArgs e)
        {
            if (_view.spectrumFileListBox.SelectedIndex >= 0)
            {
                var msgRslt = XtraMessageBox.Show($"All information about '{_view.spectrumFileListBox.Text}' will be deleted, do you want to continue?", "notice", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (msgRslt == DialogResult.Yes)
                {
                    _model.removeSpectrumFile(_view.spectrumFileListBox.SelectedValue.ToString());
                    loadSpectrumFile();
                }
            }
            else
                XtraMessageBox.Show("Select the spectrum file you want to delete.", "notice");
        }

        #endregion

        private DataTable CsvFileRead(string filePath, string sptSeq)
        {
            DataTable dt = new DataTable();

            try
            {
                using (var stream = File.Open(filePath, FileMode.Open, FileAccess.Read))
                {
                    ExcelReaderConfiguration conf = new ExcelReaderConfiguration();
                    // 한글 인코딩
                    conf.FallbackEncoding = Encoding.Default;

                    using (var reader = ExcelReaderFactory.CreateCsvReader(stream, conf))
                    {
                        var result = reader.AsDataSet(new ExcelDataSetConfiguration()
                        {
                            ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
                            {
                                EmptyColumnNamePrefix = "Column",
                                UseHeaderRow = false
                            }
                        });

                        //dt = result.Tables[0];

                        dt = result.Tables[0].Clone();
                        dt.Columns[0].ColumnName = "SPT_SEQ";
                        dt.Columns[1].ColumnName = "POS_X";
                        dt.Columns.Add("POS_Y", typeof(string));

                        for (int row = 0; row < result.Tables[0].Rows.Count; row++)
                        {
                            DataRow dr = dt.NewRow();
                            dr[0] = sptSeq;
                            dr[1] = result.Tables[0].Rows[row][0].ToString();
                            dr[2] = result.Tables[0].Rows[row][1].ToString();

                            dt.Rows.Add(dr);
                        }
                    }
                }
            }
            catch (FileNotFoundException ex)
            {                
                dt = null;
                _logger.Log(Helpers.LogLevel.Warning, _logNumber, $"Csv File Reader Fail", ex);
            }

            return dt;
        }

        private void loadMaterial()
        {
            // image list 초기화
            _view.materialImageListBox.Items.Clear();
            ImageList imageList = new ImageList();
            _view.materialImageListBox.ImageList = imageList;

            // 초기값(ALL) 입력
            System.Drawing.Bitmap initImage = new System.Drawing.Bitmap(16, 16);
            using (System.Drawing.Graphics gr = System.Drawing.Graphics.FromImage(initImage))
                gr.FillRectangle(new System.Drawing.SolidBrush(System.Drawing.Color.Transparent), new System.Drawing.Rectangle(0, 0, initImage.Width, initImage.Height));
            imageList.Images.Add(initImage);
            _view.materialImageListBox.Items.Add("ALL", 0);

            // 데이터 입력
            System.Data.DataTable dt_material = _model.loadLibraryMaterial();
            for (int row = 0; row < dt_material.Rows.Count; row++)
            {
                string hex = dt_material.Rows[row]["ATTR1"].ToString();
                System.Drawing.Color color = new ChartHelper().convertHexToRgb(hex);

                System.Drawing.Bitmap image = new System.Drawing.Bitmap(16, 16);
                using (System.Drawing.Graphics gr = System.Drawing.Graphics.FromImage(image))
                    gr.FillRectangle(new System.Drawing.SolidBrush(color), new System.Drawing.Rectangle(0, 0, image.Width, image.Height));
                imageList.Images.Add(image);
                _view.materialImageListBox.Items.Add(dt_material.Rows[row]["NAME"].ToString(), row + 1);
            }
        }

        private void loadSpectrumFile()
        {
            // 선택 된 물질명 확인
            string materialName = "";
            if (_view.materialImageListBox.ItemCount > 0)
                if (_view.materialImageListBox.SelectedIndex > 0)
                    materialName = _view.materialImageListBox.SelectedValue.ToString();

            System.Data.DataTable dt_spectrum = _model.loadSpectrumFile(materialName);
            _view.spectrumFileListBox.Items.Clear();
            _view.spectrumFileListBox.DisplayMember = "NAME";
            _view.spectrumFileListBox.ValueMember = "CODE";
            _view.spectrumFileListBox.DataSource = dt_spectrum;
        }

        private void loadSpectrumCoordinate()
        {
            // 예외처리
            if (_view.spectrumFileListBox.ItemCount == 0)
                return;

            // gridControl coordinate 출력
            string spectrumSeq = _view.spectrumFileListBox.SelectedValue.ToString();
            System.Data.DataTable dt_coordinate = _model.loadSpectrumCoordinate(spectrumSeq);
            _view.spectrumCoordinateGridControl.DataSource = dt_coordinate;

            // chartControl spectrum 출력
            showSpectrumChart(dt_coordinate);
        }

        private void showSpectrumChart(System.Data.DataTable spectrumData)
        {
            // 선택 된 물질명 확인
            string spectrumSeq = _view.spectrumFileListBox.SelectedValue.ToString();
            string materialName = _model.loadMaterialName(spectrumSeq);

            // spectrumChart 초기화
            _view.spectrumChartControl.Series.Clear();

            if (materialName != null)
            {
                // line chart
                DevExpress.XtraCharts.Series series = new ChartHelper().loadLibrarySeries(spectrumData, materialName);
                _view.spectrumChartControl.Series.Add(series);
            }

            // spectrum design
            new ChartHelper().setSpectrumDesign(_view.spectrumChartControl);
        }
    }
}
