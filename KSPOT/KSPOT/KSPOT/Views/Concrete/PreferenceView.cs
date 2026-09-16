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
using KSPOT.Helpers;

namespace KSPOT.Views.Concrete
{
    public partial class PreferenceView : DevExpress.XtraEditors.XtraUserControl
    {
        private Models.PreferenceModel _model;
        internal bool isCloseReload = false;

        public PreferenceView()
        {
            InitializeComponent();

            _model = new Models.PreferenceModel();
        }

        private void PreferenceView_Load(object sender, EventArgs e)
        {

        }

        #region PanelControl Load
        public PanelControl showTheme()
        {
            return panelControl7;
        }
        public PanelControl showCurrentFolder()
        {
            return panelControl9;
        }
        public PanelControl showThreshold()
        {
            return panelControl1;
        }
        public PanelControl showMaterial()
        {
            return panelControl2;
        }
        public PanelControl showStandardSpectrum()
        {
            return panelControl3;
        }
        public PanelControl showReportLogo()
        {
            return panelControl4;
        }
        public PanelControl showImageResolution()
        {
            return panelControl5;
        }
        public PanelControl showPrintOption()
        {
            return panelControl6;
        }
        public PanelControl showCategory()
        {
            CategorySettingForm form = new CategorySettingForm();
            PanelControl categorySettingPanel = form.panelControl1;
            categorySettingPanel.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            return categorySettingPanel;
        }
        public PanelControl showReportContent()
        {
            return panelControl8;
        }
        public PanelControl showReportFile()
        {
            return panelControl10;
        }
        #endregion

        #region Analysis > Threshold
        private bool _isThresholdEventAttached = false; // 이벤트 중복 방지
        private void panelControl1_Layout(object sender, LayoutEventArgs e)
        {
            string thresholdAI = _model.loadPreferenceData(PreferenceModel.Analysis.Module, PreferenceModel.Analysis.Threshold_AI, PreferenceModel.Analysis.Threshold_AI_Default.ToString());
            string thresholdPS = _model.loadPreferenceData(PreferenceModel.Analysis.Module, PreferenceModel.Analysis.Threshold_PS, PreferenceModel.Analysis.Threshold_PS_Default.ToString());
            trackBarDesign(trackBarControl1, PreferenceModel.Analysis.Threshold_AI_Maximum, PreferenceModel.Analysis.Threshold_AI_Minimum, PreferenceModel.Analysis.Threshold_AI_DivideNumber, thresholdAI, labelControl4, textEdit2);
            trackBarDesign(trackBarControl2, PreferenceModel.Analysis.Threshold_PS_Maximum, PreferenceModel.Analysis.Threshold_PS_Minimum, PreferenceModel.Analysis.Threshold_PS_DivideNumber, thresholdPS, labelControl9, textEdit3);
            AddThresholdEventHandler(); // 이벤트 처리

            // LS 삭제
            //tablePanel2.Rows[2].Height = 0;
            //tablePanel2.Rows[3].Height = 0;
            //tablePanel2.Height = 80;
            tablePanel10.Visible = false;

            // 폰트 적용
            labelControl7.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
            labelControl8.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
        }
        private void trackBarDesign(TrackBarControl trackBar, double maximum, double minimum, int divideNum, string strValue, LabelControl label, TextEdit textBox)
        {
            trackBar.Properties.Maximum = (int)(maximum * divideNum);
            trackBar.Properties.Minimum = (int)(minimum * divideNum);
            trackBar.Value = (int)(Convert.ToDouble(strValue) * divideNum);
            trackBar.Properties.TickStyle = TickStyle.Both;
            //trackBar.Properties.TickFrequency = 5 * divideNum; // 간격 설정
            trackBar.Properties.TickFrequency = (trackBar.Properties.Maximum - trackBar.Properties.Minimum) / 10; // 간격 설정
            label.Text = (trackBar.Value / (double)divideNum).ToString();
            textBox.Text = (trackBar.Value / (double)divideNum).ToString();
        }
        private void AddThresholdEventHandler()
        {
            if (!_isThresholdEventAttached)
            {
                int divideNumAI = PreferenceModel.Analysis.Threshold_AI_DivideNumber;
                int divideNumPS = PreferenceModel.Analysis.Threshold_PS_DivideNumber;
                trackBarControl1.EditValueChanged += (sender, e) =>
                {
                    labelControl4.Text = (trackBarControl1.Value / (double)divideNumAI).ToString();
                    textEdit2.Text = (trackBarControl1.Value / (double)divideNumAI).ToString();
                };
                trackBarControl2.EditValueChanged += (sender, e) =>
                {
                    labelControl9.Text = (trackBarControl2.Value / (double)divideNumPS).ToString();
                    textEdit3.Text = (trackBarControl2.Value / (double)divideNumPS).ToString();
                };

                textEdit2.EditValueChanged += (sender, e) =>
                {
                    if (!textEdit2.Text.Equals(labelControl4.Text.Replace("(", "").Replace(")", "")))
                    {
                        trackBarControl1.EditValue = (Convert.ToDouble(textEdit2.EditValue) * (double)divideNumAI);
                    }
                };
                textEdit3.EditValueChanged += (sender, e) =>
                {
                    if (!textEdit3.Text.Equals(labelControl9.Text.Replace("(", "").Replace(")", "")))
                    {
                        trackBarControl2.EditValue = (Convert.ToDouble(textEdit3.EditValue) * (double)divideNumPS);
                    }
                };

                _isThresholdEventAttached = true;
            }
        }
        private void simpleButton_Apply1_Click(object sender, EventArgs e)
        {
            int divideNumAI = PreferenceModel.Analysis.Threshold_AI_DivideNumber;
            int divideNumPS = PreferenceModel.Analysis.Threshold_PS_DivideNumber;
            string thresholdAI = (trackBarControl1.Value / (double)divideNumAI).ToString();
            string thresholdPS = (trackBarControl2.Value / (double)divideNumPS).ToString();
            _model.savePreferenceData(PreferenceModel.Analysis.Module, PreferenceModel.Analysis.Threshold_AI, thresholdAI); // 설정 저장
            _model.savePreferenceData(PreferenceModel.Analysis.Module, PreferenceModel.Analysis.Threshold_PS, thresholdPS); // 설정 저장
            XtraMessageBox.Show("The default threshold value has been set.", "notice");
            isCloseReload = true;
        }
        #endregion
        #region Library > Materials
        private bool _isMaterialEventAttached = false; // 이벤트 중복 방지
        private void panelControl2_Layout(object sender, LayoutEventArgs e)
        {
            loadMaterial();
            AddMaterialEventHandler(imageListBoxControl1, imageListBoxControl1_SelectedIndexChanged);

            // 폰트 적용
            labelControl2.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
            labelControl12.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
            labelControl13.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
        }
        private void loadMaterial()
        {
            // image list 초기화
            imageListBoxControl1.Items.Clear();
            ImageList imageList = new ImageList();
            imageListBoxControl1.ImageList = imageList;

            // 데이터 입력
            LibraryManageModel model = new LibraryManageModel();
            System.Data.DataTable dt_material = model.loadLibraryMaterial();
            for (int row = 0; row < dt_material.Rows.Count; row++)
            {
                string hex = dt_material.Rows[row]["ATTR1"].ToString();
                System.Drawing.Color color = new ChartHelper().convertHexToRgb(hex);

                System.Drawing.Bitmap image = new System.Drawing.Bitmap(16, 16);
                using (System.Drawing.Graphics gr = System.Drawing.Graphics.FromImage(image))
                    gr.FillRectangle(new System.Drawing.SolidBrush(color), new System.Drawing.Rectangle(0, 0, image.Width, image.Height));
                imageList.Images.Add(image);
                imageListBoxControl1.Items.Add(dt_material.Rows[row]["NAME"].ToString(), row);
            }
        }
        private void AddMaterialEventHandler(ImageListBoxControl box, EventHandler handler)
        {
            if (!_isMaterialEventAttached)
            {
                box.SelectedIndexChanged += handler;
                _isMaterialEventAttached = true;
            }
        }
        private void imageListBoxControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            ImageListBoxControl box = sender as ImageListBoxControl;
            if (box.SelectedValue != null)
            {
                LibraryManageModel model = new LibraryManageModel();
                DataTable dt = model.loadMaterialInfo(box.SelectedValue.ToString());
                tb_CD.Text = dt.Rows[0]["CD_DESC_REP"].ToString();
                tb_DESC_EN.Text = dt.Rows[0]["CD_DESC_EN"].ToString();
                string hex = dt.Rows[0]["ATTR1"].ToString();
                colorPickEdit1.EditValue = new ChartHelper().convertHexToRgb(hex);
            }
        }
        private void simpleButton_AddMaterial_Click(object sender, EventArgs e)
        {
            var view = new MaterialAddView(null);
            var rslt = view.ShowDialog();
            if (rslt == System.Windows.Forms.DialogResult.OK)
            {
                //listbox refresh
                loadMaterial();
            }
        }
        private void simpleButton_Apply2_Click(object sender, EventArgs e)
        {
            LibraryManageModel model = new LibraryManageModel();
            var dtSort = model.loadMaterialSortNo(tb_CD.Text);
            string materialCode = tb_CD.Text;
            string materialName = tb_DESC_EN.Text;
            string hexCode = new ChartHelper().convertRgbToHex(colorPickEdit1.Color);
            int sortNo = int.Parse(dtSort.Rows[0].ItemArray[0].ToString());
            //model.saveMaterialInfo(materialCode, materialName, hexCode, sortNo);
            model.updateMaterialColor(materialCode, hexCode);
            loadMaterial();
            XtraMessageBox.Show("It has been set.", "notice");
            isCloseReload = true;
        }
        #endregion
        #region Library > Standard spectrum
        private void simpleButton_Library_Click(object sender, EventArgs e)
        {
            new LibraryView().ShowDialog();
        }
        #endregion
        #region Report > Logo
        private void panelControl4_Layout(object sender, LayoutEventArgs e)
        {
            loadLogo();

            pictureEdit1.Properties.ContextMenuStrip = new ContextMenuStrip(); // 마우스 우클릭 비활성화
            pictureEdit1.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Zoom;
        }
        private void simpleButton_Logo_Click(object sender, EventArgs e)
        {
            selectLogo();
            isCloseReload = true;
        }
        private void simpleButton_LogoClear_Click(object sender, EventArgs e)
        {
            clearLogo();
            isCloseReload = true;
        }
        private void loadLogo()
        {
            string imagePath = GlobalVariable.LOGO_PATH;
            if (System.IO.File.Exists(imagePath) == false) { pictureEdit1.Image = null; return; } // 예외처리
            using (System.IO.FileStream fs = new System.IO.FileStream(imagePath, System.IO.FileMode.Open, System.IO.FileAccess.Read, System.IO.FileShare.Read))
            {
                Image image = Image.FromStream(fs);
                Bitmap bitmap = new Bitmap(image);
                pictureEdit1.Image = bitmap;
            }
        }
        private void selectLogo()
        {
            string imagePath = GlobalVariable.LOGO_PATH;
            OpenFileDialog dialog = Helpers.DialogManager.openImageDialog(); // 이미지 선택
            if (dialog.ShowDialog() == DialogResult.OK) // 선택 완료 시 이미지 교체
            {
                // 특정 경로에 폴더가 있는 지 확인: 폴더가 없으면 생성
                Helpers.DialogManager.createDirectory(GlobalVariable.LOGO_DIR);

                // 파일 복사
                System.IO.File.Copy(dialog.FileName, imagePath, true);

                // 이미지 로드
                loadLogo();
            }
        }
        private void clearLogo()
        {
            string imagePath = GlobalVariable.LOGO_PATH;
            if (System.IO.File.Exists(imagePath) == true)
            {
                System.IO.File.Delete(imagePath);
                loadLogo();
            }
        }
        #endregion
        #region Report > File
        private void panelControl10_Layout(object sender, LayoutEventArgs e)
        {
            string valFileSelect = _model.loadPreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.ReportFile, PreferenceModel.Report.ReportFile_Default.ToString());
            bool isFileSelect = Convert.ToBoolean(valFileSelect);
            radioGroup1.SelectedIndex = isFileSelect == false ? 0 : 1;
        }
        private void radioGroup1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void simpleButton_Apply10_Click(object sender, EventArgs e)
        {
            bool isFileSelect = radioGroup1.SelectedIndex == 0 ? false : true;
            _model.savePreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.ReportFile, isFileSelect.ToString());
            XtraMessageBox.Show("The report file output method has been set.", "notice");
        }
        #endregion
        #region Report > Content
        private void panelControl8_Layout(object sender, LayoutEventArgs e)
        {
            string valMatch = _model.loadPreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.Match, PreferenceModel.Report.Match_Default.ToString());
            string valArea = _model.loadPreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.Area, PreferenceModel.Report.Area_Default.ToString());
            string valLength = _model.loadPreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.Length, PreferenceModel.Report.Length_Default.ToString());
            string valWidth = _model.loadPreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.Width, PreferenceModel.Report.Width_Default.ToString());
            string valShape = _model.loadPreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.Shape, PreferenceModel.Report.Shape_Default.ToString());
            bool isMatch = Convert.ToBoolean(valMatch);
            bool isArea = Convert.ToBoolean(valArea);
            bool isLength = Convert.ToBoolean(valLength);
            bool isWidth = Convert.ToBoolean(valWidth);
            bool isShape = Convert.ToBoolean(valShape);

            checkEdit1.Checked = isMatch;
            checkEdit2.Checked = isArea;
            checkEdit3.Checked = isLength;
            checkEdit4.Checked = isWidth;
            checkEdit5.Checked = isShape;

            string valIntervalSize = _model.loadPreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.IntervalSize, PreferenceModel.Report.IntervalSize_Default.ToString());
            int intIntervalSize = Convert.ToInt32(valIntervalSize);
            textEdit1.Text = intIntervalSize.ToString();

            // 폰트 적용
            labelControl81.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
            labelControl82.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
        }
        private void simpleButton_Apply8_Click(object sender, EventArgs e)
        {
            bool isMatch = checkEdit1.Checked;
            bool isArea = checkEdit2.Checked;
            bool isLength = checkEdit3.Checked;
            bool isWidth = checkEdit4.Checked;
            bool isShape = checkEdit5.Checked;

            _model.savePreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.Match, isMatch.ToString());
            _model.savePreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.Area, isArea.ToString());
            _model.savePreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.Length, isLength.ToString());
            _model.savePreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.Width, isWidth.ToString());
            _model.savePreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.Shape, isShape.ToString());

            if (textEdit1.Text.Trim().Length == 0) { textEdit1.Text = Models.PreferenceModel.Report.IntervalSize_Default.ToString(); }
            int.TryParse(textEdit1.Text.Trim(), out int intervalSize);
            if (intervalSize < 10) { XtraMessageBox.Show("Please input an interval size of at least 10.", "notice"); return; }
            _model.savePreferenceData(PreferenceModel.Report.Module, PreferenceModel.Report.IntervalSize, intervalSize.ToString());

            XtraMessageBox.Show("The default report content has been set.", "notice");
        }
        #endregion
        #region Report > Print Options
        private void simpleButton_Apply6_Click(object sender, EventArgs e)
        {
            XtraMessageBox.Show("Apply Print Options", "notice");
            isCloseReload = true;
        }
        #endregion
        #region Environment > Theme
        private bool _isThemeEventAttached = false; // 이벤트 중복 방지
        private void panelControl7_Layout(object sender, LayoutEventArgs e)
        {
            // ComboBoxEdit에 palette 항목 추가
            comboBoxEdit1.Properties.Items.Clear();
            comboBoxEdit1.Properties.Items.Add("K-SPOT Theme");
            foreach (var palette in DevExpress.LookAndFeel.SkinSvgPalette.Bezier.PaletteSet)
                comboBoxEdit1.Properties.Items.Add(palette.Key);
            comboBoxEdit1.SelectedItem = DevExpress.LookAndFeel.UserLookAndFeel.Default.ActiveSvgPaletteName;
            AddThemeEventHandler(comboBoxEdit1, comboBoxEdit1_SelectedIndexChanged); // 이벤트 처리

            // 폰트 적용
            labelControl16.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
        }
        private void AddThemeEventHandler(ComboBoxEdit box, EventHandler handler)
        {
            if (!_isThemeEventAttached)
            {
                box.SelectedIndexChanged += handler;
                _isThemeEventAttached = true;
            }
        }
        private void comboBoxEdit1_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBoxEdit skinEdit1 = sender as ComboBoxEdit;

            try
            {
                DevExpressHelper.Loading.Open();
                string selectedPalette = skinEdit1.SelectedItem.ToString(); // 선택된 팔레트 이름 가져오기
                DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle(DevExpress.LookAndFeel.UserLookAndFeel.Default.ActiveSkinName, selectedPalette); // 팔레트 변경
                _model.savePreferenceData(PreferenceModel.Environment.Module, PreferenceModel.Environment.Theme, selectedPalette); // 설정 저장
            }
            catch (Exception ex) { LogSingleton.Instance.Log(LogLevel.Warning, LogNumber.Preference.ToInteger(), ex); }
            finally { DevExpressHelper.Loading.Close(); }
        }
        #endregion
        #region Environment > Current folder
        private void panelControl9_Layout(object sender, LayoutEventArgs e)
        {
            string currentFolerPath = _model.loadPreferenceData(PreferenceModel.Environment.Module, PreferenceModel.Environment.CurrentFolder, PreferenceModel.Environment.CurrentFolder_Default);
            textEdit9.Text = System.IO.Path.Combine(currentFolerPath);

            // 폰트 적용
            labelControl1.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
        }

        private void simpleButton9_Click(object sender, EventArgs e)
        {
            string folderPath = Helpers.DialogManager.loadDialogFolderPath();
            if (folderPath.Length > 0)
            {
                textEdit9.Text = folderPath;
                _model.savePreferenceData(PreferenceModel.Environment.Module, PreferenceModel.Environment.CurrentFolder, folderPath);
                XtraMessageBox.Show("The current folder has been set.", "notice");
            }
        }
        #endregion
        #region Enviroment > Image Resolution
        private void panelControl5_Layout(object sender, LayoutEventArgs e)
        {
            string valResolution = new PreferenceModel().loadPreferenceData(PreferenceModel.MatImage.Module, PreferenceModel.MatImage.Resolution, PreferenceModel.MatImage.Resolution_High.ToString());
            if (valResolution.Equals(PreferenceModel.MatImage.Resolution_Original.ToString()))
                radioGroup2.SelectedIndex = 0;
            if (valResolution.Equals(PreferenceModel.MatImage.Resolution_High.ToString()))
                radioGroup2.SelectedIndex = 1;
            if (valResolution.Equals(PreferenceModel.MatImage.Resolution_Medium.ToString()))
                radioGroup2.SelectedIndex = 2;
            if (valResolution.Equals(PreferenceModel.MatImage.Resolution_Low.ToString()))
                radioGroup2.SelectedIndex = 3;
            if (valResolution.Equals(PreferenceModel.MatImage.Resolution_VeryLow.ToString()))
                radioGroup2.SelectedIndex = 4;

            // 폰트 적용
            labelControl3.Font = Helpers.FontManager.customFont(Helpers.ExtFontStyle.SemiBold);
        }
        private void simpleButton_Apply5_Click(object sender, EventArgs e)
        {
            //bool isFileSelect = radioGroup1.SelectedIndex == 0 ? false : true;
            string valResolution = string.Empty;

            if (radioGroup2.SelectedIndex == 0)
                valResolution = PreferenceModel.MatImage.Resolution_Original.ToString();
            if (radioGroup2.SelectedIndex == 1)
                valResolution = PreferenceModel.MatImage.Resolution_High.ToString();
            if (radioGroup2.SelectedIndex == 2)
                valResolution = PreferenceModel.MatImage.Resolution_Medium.ToString();
            if (radioGroup2.SelectedIndex == 3)
                valResolution = PreferenceModel.MatImage.Resolution_Low.ToString();
            if (radioGroup2.SelectedIndex == 4)
                valResolution = PreferenceModel.MatImage.Resolution_VeryLow.ToString();

            _model.savePreferenceData(PreferenceModel.MatImage.Module, PreferenceModel.MatImage.Resolution, valResolution);
            XtraMessageBox.Show("The video image resolution has been set.", "notice");
            isCloseReload = true;
        }
        #endregion

    }
}
