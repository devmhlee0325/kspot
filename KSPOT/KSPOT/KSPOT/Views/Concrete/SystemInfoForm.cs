using DevExpress.XtraEditors;
using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KSPOT.Views.Concrete
{
    public partial class SystemInfoForm : DevExpress.XtraEditors.XtraForm
    {
        public SystemInfoForm()
        {
            InitializeComponent();
        }

        private void SystemInfoForm_Load(object sender, EventArgs e)
        {
            memoEdit1.Text = $".NET Runtime Version: {Environment.Version}{Environment.NewLine}"
                           //+ $"OpenCvSharp Version{Environment.NewLine}{FilterOpenCVInfo()}{Environment.NewLine}"
                           + $"{Cv2.GetBuildInformation().Replace("\n", Environment.NewLine)}";
        }

        static string FilterOpenCVInfo()
        {
            string buildInfo = Cv2.GetBuildInformation();
            string[] lines = buildInfo.Split('\n');
            string[] keywords =
            {
                "OpenCV version",     // OpenCV 버전
                "Build type",         // Debug / Release 여부
                "Baseline",        // 기본 CPU 명령어 지원
                "Dispatched code generation", // 실행 시 최적화되는 CPU 명령어
                "OpenCV modules",  // OpenCV 활성화 모듈
                "Parallel framework", // 병렬 처리 방식
                "OpenCL",         // OpenCL 활성화 여부
                "CUDA",           // CUDA 활성화 여부
                "CXX Compiler"    // C++ 컴파일러 정보
            };

            string result = "";
            foreach (string line in lines)
            {
                foreach (string keyword in keywords)
                {
                    if (line.Contains(keyword))
                    {
                        result += $" > {line.Trim()}{Environment.NewLine}";
                        break;
                    }
                }
            }

            return result;
        }

        private void SystemInfoForm_Shown(object sender, EventArgs e)
        {
            // memo edit 모든 블록 선택 해제
            memoEdit1.SelectionStart = 0;
            memoEdit1.SelectionLength = 0;
        }
    }
}