using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using DevExpress.XtraEditors;
using KSPOT.Views.Concrete;
using System.Windows.Forms;
using System.Drawing;
using DevExpress.XtraPrinting.Preview;
using DevExpress.XtraPrinting;

namespace KSPOT.Helpers.License
{
    class LicenseAuthManager
    {
        // LIMIT
        public const int MAX_FILE_COUNT = 10; // 샘플 1개당 최대 파일 개수

        // Lite Version
        public const int LITE_FILE_COUNT = 4; // 샘플 1개당 최대 파일 개수(Lite)

        // Trial Version
        public const int TRIAL_PROJECT_COUNT = 1; // 프로젝트 최대 개수(Trial)
        public const int TRIAL_SAMPLE_COUNT = 10; // 샘플 최대 개수(Trial)
        public const int TRIAL_FILE_COUNT = 10; // 샘플 1개당 최대 파일 개수(Trial)
        public const int TRIAL_MAX_FILE_COUNT = 100; // 누적 파일 개수(Trial)

        // 정식버전 사용가능 문구
        public const string STR_FULL_VERSION = "Available in the full version";

        public static bool isFullVersion()
        {
            // Trial version
            if (GlobalVariable.licenseType.Equals(LicenseType.Trial) == true)
                return false;

            // Lite version
            if (GlobalVariable.licenseType.Equals(LicenseType.Lite) == true)
                return false;

            // 기본값
            return true;
        }
        public static bool isPaidVersion()
        {
            // Trial version
            if (GlobalVariable.licenseType.Equals(LicenseType.Trial) == true)
                return false;

            // 기본값
            return true;
        }

        public static string loadMaterialAuth()
        {
            // Trial version
            if (GlobalVariable.licenseType.Equals(LicenseType.Trial) == true)
                return "L001;L002;L003;L009";

            // Lite version
            if (GlobalVariable.licenseType.Equals(LicenseType.Lite) == true)
                return "L001;L002;L003;L009";

            return "L001;L002";
        }

        #region Lite(교육용) 설정 (Trial 포함)
        public static int loadMaxFileCount()
        {
            // Trial version
            if (GlobalVariable.licenseType.Equals(LicenseType.Trial) == true)
                return TRIAL_FILE_COUNT;

            // Lite version
            if (GlobalVariable.licenseType.Equals(LicenseType.Lite) == true)
                return LITE_FILE_COUNT;

            // 기본값
            return MAX_FILE_COUNT;
        }

        public static void showReportPreview(ResultReportPreview view)
        {
            // 평가판 버전 실행
            if (GlobalVariable.licenseType.Equals(LicenseType.Trial) == true)
            {
                // 워터마크 표기
                view.documentViewer1.PrintingSystem.Watermark.Font = new System.Drawing.Font("Verdana", 48F);
                view.documentViewer1.PrintingSystem.Watermark.Text = "TRIAL VERSION";
                view.documentViewer1.PrintingSystem.Watermark.TextTransparency = 100;
                view.documentViewer1.PrintingSystem.Watermark.ShowBehind = false;

                // 복사 방지
                view.documentViewer1.PrintingSystem.SetCommandVisibility(PrintingSystemCommand.Copy, CommandVisibility.None);

                // 프린트 설정 숨김
                view.hideExportFileMenu();
                view.hideWatermarkMenu();
                view.hideOptionMenu();
            }

            if (GlobalVariable.licenseType.Equals(LicenseType.Lite) == true)
            {
                // 프린트 설정 숨김
                view.hideExportFileMenu();
            }
        }
        #endregion
        #region Trial(평가판) 설정
        public static void displayTrialLabel(PanelControl mainPanel)
        {
            // 평가판 버전 실행
            if (GlobalVariable.licenseType.Equals(LicenseType.Trial) == true)
            {
                KSPOTHelper.License.LicenseFileStruct licenseInfo = KSPOTHelper.License.LicenseFileHelper.LoadLicenseExecute(GlobalVariable.LICENSE_PATH);
                DateTime expiredDate = Convert.ToDateTime(licenseInfo.expire_dt.ToShortDateString());

                System.Globalization.CultureInfo culture = new System.Globalization.CultureInfo("en-US");
                string alertText = $"This program is a trial version" + Environment.NewLine
                                 + $"It is available for use until {expiredDate.ToString("MMM", culture)} {expiredDate.Day}, {expiredDate.Year}";

                System.Windows.Forms.Label expiredLabel = new System.Windows.Forms.Label();
                expiredLabel.Text = alertText; // 알림 텍스트 설정
                expiredLabel.ForeColor = System.Drawing.Color.White; // 알림 텍스트 색상 설정
                expiredLabel.BackColor = System.Drawing.Color.FromArgb(128, System.Drawing.Color.Black); // 알림 배경 색상 및 투명도 설정
                expiredLabel.AutoSize = true; // 자동 크기 조정 설정
                expiredLabel.Padding = new System.Windows.Forms.Padding(10); // 내부 여백 설정
                expiredLabel.Margin = new System.Windows.Forms.Padding(10); // 외부 여백 설정
                expiredLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight; // 텍스트 정렬 설정

                // 앵커를 사용하여 폼의 오른쪽 아래에 텍스트 표시
                expiredLabel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;

                // MainPanel의 Controls 컬렉션에 추가
                mainPanel.Controls.Add(expiredLabel);

                // 알림을 화면 오른쪽 아래에 표시
                expiredLabel.Location = new System.Drawing.Point(mainPanel.Width - expiredLabel.Width - 10,
                                                      mainPanel.Height - expiredLabel.Height - 10);

                // 알림을 항상 최상위로 표시하도록 설정
                expiredLabel.BringToFront();
            }
        }

        public static bool isEnableAddProject(int dataCount)
        {
            if (GlobalVariable.licenseType.Equals(LicenseType.Trial) == true)
            {
                if (dataCount > TRIAL_PROJECT_COUNT - 1)
                {
                    // Trial 버전에서는 프로젝트를 n개만 등록 가능합니다
                    XtraMessageBox.Show($"In the trial version, the number of registered projects is limited to {TRIAL_PROJECT_COUNT}.", "notice");
                    return false;
                }
            }
            return true;
        }
        public static bool isEnableAddSample(int dataCount)
        {
            if (GlobalVariable.licenseType.Equals(LicenseType.Trial) == true)
            {
                if (dataCount > TRIAL_SAMPLE_COUNT - 1)
                {
                    // Trial 버전에서는 샘플을 n개만 등록 가능합니다
                    XtraMessageBox.Show($"In the trial version, the number of registered samples is limited to {TRIAL_SAMPLE_COUNT}.", "notice");
                    return false;
                }
            }
            return true;
        }
        public static bool isEnableAddFiles(int fileCount)
        {
            if (GlobalVariable.licenseType.Equals(LicenseType.Trial) == true)
            {
                int fileUploadCount = Properties.Settings.Default.FILE_UPLOAD_COUNT;
                if (fileUploadCount < TRIAL_MAX_FILE_COUNT)
                {
                    Properties.Settings.Default.FILE_UPLOAD_COUNT += fileCount;
                    Properties.Settings.Default.Save();
                    return true;
                }

                // 트라이얼 버전에서는 누적 최대 n개까지 추가할 수 있습니다. 지정된 횟수를 초과하였습니다
                XtraMessageBox.Show($"Trial version allows up to a cumulative maximum of {TRIAL_MAX_FILE_COUNT} files. The specified limit has been exceeded", "notice");
                return false;
            }
            return true;
        }
        #endregion

    }
}
