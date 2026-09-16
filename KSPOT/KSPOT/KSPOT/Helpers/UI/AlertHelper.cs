using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraBars.Alerter;
using DevExpress.XtraRichEdit.Model;
using KSPOT;
using KSPOT.Helpers;

namespace DevExpressHelper
{
    /// <summary>
    /// 알림 메시지 Helper
    /// </summary>
    public class AlertHelper
    {
        /// <summary>
        /// 알림 메시지 컨트롤
        /// </summary>
        public static AlertControl alertManager { get; private set; }
        private static Form _form;
        private static AlertButton _logBtn;

        /// <summary>
        /// 알림 메시지 초기화
        /// </summary>
        /// <param name="form">상위 폼</param>
        public AlertHelper(Form form)
        {
            _form = form; // 상위 폼 초기화
            alertManager = new AlertControl();
            alertManager.FormShowingEffect = AlertFormShowingEffect.SlideVertical; // 출력 방식
            alertManager.AutoFormDelay = 5000; // 출력 시간(ms)
            alertManager.FormDisplaySpeed = AlertFormDisplaySpeed.Slow; // 속도 설정
            alertManager.FormLocation = AlertFormLocation.BottomRight; // 위치 설정
            alertManager.AllowHotTrack = false; // 밑줄 강조 표시여부(숨김)
            alertManager.ShowPinButton = true; // 핀 버튼 표시여부

            // 디자인 설정
            alertManager.LookAndFeel.UseDefaultLookAndFeel = false;
            alertManager.LookAndFeel.SkinName = "Office 2019 Black";
            alertManager.BeforeFormShow += (sender, e) => {
                e.AlertForm.OpacityLevel = 1; // 투명도 조절
                e.AlertForm.Width = 320; // 너비 조절
                e.AlertForm.Height = 100; // 높이 조절
            };

            // 로그파일 버튼 초기화
            _logBtn = new AlertButton(KSPOT.Properties.Resources.ExportFile_16x16);
            alertManager.Buttons.Add(_logBtn);
            alertManager.ButtonClick += (sender, e) => {
                System.Diagnostics.Process.Start("Notepad.exe", GlobalVariable.LOG_ERROR_PATH); // Notepad 실행
            };
        }

        /// <summary>
        /// 알림 메시지 출력
        /// </summary>
        /// <param name="title">제목</param>
        /// <param name="message">내용</param>
        /// <param name="alertImage">이미지</param>
        public static void ShowAlert(string title, string message, Image alertImage = null)
        {
            // 예외처리
            if (alertManager == null)
                return;

            // 이미지 초기화
            if (alertImage == null)
                alertImage = KSPOT.Properties.Resources.Security_Warning;

            // 이미지 처리
            if (alertImage != null)
                alertImage = (Image)(new Bitmap(alertImage, new Size(48, 48)));

            // 알림 메시지 출력
            _logBtn.Visible = false; // 버튼 표시여부
            alertManager.Show(_form, title, message, alertImage);
        }

        public static void ShowErrorLog(string logLevel, int logNumber, string message, string methodName)
        {
            // 예외처리
            if (alertManager == null)
                return;

            // 이미지 처리
            Image alertImage = KSPOT.Properties.Resources.Security_WarningCircled2;
            alertImage = (Image)(new Bitmap(alertImage, new Size(48, 48)));

            // 예외 메시지 내용을 알림에 동적으로 삽입
            string exceptionTitle = $"{logLevel} [Code {logNumber}]";
            string exceptionMessage = $"{message}\n{methodName}";

            // 알림 메시지 출력
            _logBtn.Visible = true; // 버튼 표시여부
            alertManager.Show(_form, exceptionTitle, exceptionMessage, methodName, alertImage);
        }
    }
}
