using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

using DevExpress.XtraEditors;

namespace KSPOT.Helpers.License
{
    public static class ExecutionTimeChecker
    {
        private static SynchronizationContext _syncContext;
        private static Timer _timer;
        private static int _logNumber = LogNumber.Configuration.ToInteger();

        /// <summary>
        /// 타이머 설정 함수
        /// </summary>
        /// <param name="startDelay">타이머 시작 지연 시간</param>
        /// <param name="interval">타이머 실행 주기</param>
        public static void SetupTimer(TimeSpan startDelay, TimeSpan interval)
        {
            // 매개변수 검증
            if (startDelay < TimeSpan.Zero || interval <= TimeSpan.Zero)
            {
                LogSingleton.Instance.Log(LogLevel.Warning, _logNumber, "Start delay and interval must be non-negative and greater than zero");
                throw new ArgumentException("Start delay and interval must be non-negative and greater than zero.");
            }

            // syncContext 초기화 검증
            _syncContext = SynchronizationContext.Current;
            if (_syncContext == null)
            {
                LogSingleton.Instance.Log(LogLevel.Warning, _logNumber, "SetupTimer must be called from the UI thread");
                throw new InvalidOperationException("SetupTimer must be called from the UI thread.");
            }

            _timer = new Timer(_ =>
            {
                _syncContext?.Post(state => CheckRuntime(), null);
            }, null, startDelay, interval);
        }

        /// <summary>
        /// 타이머 해제 함수
        /// </summary>
        public static void DisposeTimer()
        {
            _timer?.Dispose();
            Console.WriteLine("Timer disposed.");
        }

        /// <summary>
        /// 실행 시간 체크 함수 (타이머 콜백)
        /// </summary>
        /// <param name="state">타이머 상태 객체</param>
        private static void CheckRuntime()
        {
            try
            {
                // 라이선스가 올바른지 검증
                var verificationItem = Helpers.License.LicenseManager.verificationLicenseFile();
                if (verificationItem.Item1 == false)
                {
                    // UI 스레드에서 실행되도록 보장
                    _syncContext?.Post(state =>
                    {
                        XtraMessageBox.Show(verificationItem.Item2, "notice"); // 라이선스 검증 실패
                        Configuration.CloseForm(); // 프로그램 종료 전 준비
                        Environment.Exit(0); // 프로그램 종료
                    }, null);
                }
            }
            catch (Exception ex)
            {
                //_logger.Log(_logNumber, System.Reflection.MethodBase.GetCurrentMethod(), $"Error in {nameof(CheckRuntime)}: {ex.Message}\n{ex.StackTrace}", LogLevel.Warning);
                LogSingleton.Instance.Log(LogLevel.Warning, _logNumber, $"Error in {nameof(CheckRuntime)}: {ex.Message}\n{ex.StackTrace}");
            }
        }
    }
}
