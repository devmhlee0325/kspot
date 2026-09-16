using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

namespace KSPOT.Helpers
{
    class ExecuteTimerHelper : IDisposable
    {
        private Stopwatch stopwatch;
        private string taskName;

        // 생성자: 측정할 작업의 이름을 입력받음
        public ExecuteTimerHelper(string taskName = "work name")
        {
            this.taskName = taskName;
            stopwatch = Stopwatch.StartNew(); // 타이머 시작
            Console.WriteLine($"{taskName} start...");
        }

        // IDisposable 구현: 측정이 끝났을 때 자동으로 실행 시간을 출력
        public void Dispose()
        {
            stopwatch.Stop(); // 타이머 중지
            Console.WriteLine($"{taskName} complete. 소요 시간: {stopwatch.ElapsedMilliseconds}ms");
            DevExpress.XtraEditors.XtraMessageBox.Show($"{taskName} 소요 시간: {stopwatch.ElapsedMilliseconds}ms");
        }
    }
}
