using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Runtime.InteropServices;
using DevExpress.XtraEditors;

namespace KSPOT.Helpers
{
    class FindFigure
    {
        private static readonly Lazy<FindFigure> lazyInstance = new Lazy<FindFigure>(() => new FindFigure());

        public static FindFigure Instance
        {
            get { return lazyInstance.Value; }
        }

        public FindFigure()
        {

        }

        public int FindFigureMain(PanelControl panel, IntPtr figure, string figure_name = "Figure 1")
        {
            //int count50ms = 0;
            while (figure == IntPtr.Zero)
            {
                System.Threading.Thread.Sleep(100); // 0.1 sec
                figure = FindWindow(null, figure_name);
            }

            // Figure를 Panel에 적용
            SetPanelFigure(panel, figure);

            return 0;
        }
        public int FindFigureSub(PanelControl panel, IntPtr figure, string figure_name)
        {
            while (true)
            {
                System.Threading.Thread.Sleep(100); // 0.1 sec
                if (FindWindow(null, figure_name) != IntPtr.Zero)
                {
                    IntPtr figure_new = FindWindow(null, figure_name);
                    SendMessage(figure, 0x0010, 0, 0);
                    figure = IntPtr.Zero;
                    figure = figure_new;

                    // Figure를 Panel에 적용
                    SetPanelFigure(panel, figure);
                }
            }
        }
        public int FindFigureSub(PanelControl panel, IntPtr figure, string figure_name = "Figure", int figure_no = 1)
        {
            while (true)
            {
                System.Threading.Thread.Sleep(100); // 0.1 sec
                if (FindWindow(null, figure_name + " " + figure_no.ToString()) != IntPtr.Zero)
                {
                    IntPtr figure_new = FindWindow(null, figure_name + " " + figure_no.ToString());
                    SendMessage(figure, 0x0010, 0, 0);
                    figure = IntPtr.Zero;
                    figure = figure_new;

                    // Figure를 Panel에 적용
                    SetPanelFigure(panel, figure);
                    figure_no++;

                    // UI 반영오류(plot) 임시방편
                    //if (Program.MAIN_FORM.InvokeRequired)
                    //    Program.MAIN_FORM.Invoke((System.Windows.Forms.MethodInvoker)delegate {
                    //        if (Program.MAIN_FORM.Height > Program.FORM_HEIGHT) Program.MAIN_FORM.Height -= 1;
                    //        else Program.MAIN_FORM.Height += 1;
                    //    });
                    //else
                    //{
                    //    if (Program.MAIN_FORM.Height > Program.FORM_HEIGHT) Program.MAIN_FORM.Height -= 1;
                    //    else Program.MAIN_FORM.Height += 1;
                    //}
                }
            }
        }
        public void CloseFigure(IntPtr figure)
        {
            //SendMessage(figure, 0x0010, 0, 0);
            SendMessage(figure, 0xF060, 0, 0);
        }
        public void FocusFigure(IntPtr figure)
        {
            SetFocus(figure);
        }
        public delegate void UpdateUI();
        private void SetPanelFigure(PanelControl panel, IntPtr figure)
        {
            UpdateUI update = delegate
            {
                SetParent(figure, panel.Handle);
                var style = GetWindowLong(figure, GWL_STYLE);
                SetWindowLong(figure, GWL_STYLE, style & ~WS_CAPTION & ~WS_THICKFRAME);
                MoveWindow(figure, 0, 0, panel.Width, panel.Height, true);
            };
            panel.Invoke(update);
            System.Threading.Thread.Sleep(100);
            MoveWindow(figure, 0, 0, panel.Width, panel.Height, true);

            // TabIndex 강제변경(VisualPrintPresenter.cs 에서 이벤트 캐치)
            if (panel.InvokeRequired)
                panel.Invoke((System.Windows.Forms.MethodInvoker)delegate { panel.TabIndex = new Random().Next(100); });
        }
        #region Windows API
        [DllImport("user32.dll")]
        public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);
        [DllImport("user32.dll")]
        public static extern IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern int MoveWindow(IntPtr hWnd, int x, int y, int nWidth, int nHeight, bool BRePaint);

        const int GWL_STYLE = -16;
        const int WS_CAPTION = 0x00C00000;
        const int WS_THICKFRAME = 0x00040000;
        const int WS_SYSMENU = 0x00080000;
        [DllImport("user32")]
        private static extern int GetWindowLong(System.IntPtr hwnd, int nIndex);

        [DllImport("user32")]
        private static extern int SetWindowLong(System.IntPtr hwnd, int index, int newLong);
        [DllImport("user32")]
        private static extern int InvalidateRect(System.IntPtr hwnd, object rect, bool bErase);

        [DllImport("user32.dll", EntryPoint = "ShowWindow")]
        public static extern int ShowWindow(IntPtr hwnd, int nCmdShow);

        public const int WM_SYSCOMMAND = 0x0112;
        public const int SC_CLOSE = 0xF060;
        public const Int32 WM_COPYDATA = 0x004A;
        [DllImport("user32.dll", EntryPoint = "SendMessageW")]
        public static extern IntPtr SendMessageW(IntPtr hWnd, UInt32 Msg, IntPtr wParam, [MarshalAs(UnmanagedType.LPWStr)] string lParam);
        [DllImport("user32.dll")]
        public static extern IntPtr SendMessage(IntPtr hWnd, UInt32 Msg, Int32 wParam, Int32 lParam);
        [DllImport("user32.dll")]
        public static extern int SetForegroundWindow(IntPtr hWnd);
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        static extern IntPtr SetFocus(IntPtr hWnd);
        #endregion
    }
}
