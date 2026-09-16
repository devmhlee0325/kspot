using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using System;
using System.Windows.Forms;
using System.Drawing;
using KSPOT.Helpers;

namespace KSPOT.Views.Concrete
{
    public partial class DiagramMenuBar : XtraUserControl
    {   
        public BarButtonItem BtnBack
        {
            get { return barButtonItem3; }
            set { barButtonItem3 = value; }
        }
        public BarButtonItem BtnForward
        {
            get { return barButtonItem4; }
            set { barButtonItem4 = value; }
        }
        public BarButtonItem BtnScroll
        {
            get { return barButtonItem5; }
            set { barButtonItem5 = value; }
        }
        public BarButtonItem BtnSave
        {
            get { return barButtonItem9; }
            set { barButtonItem9 = value; }
        }
        public BarSubItem BtnSaves
        {
            get { return barSubItem1; }
            set { barSubItem1 = value; }
        }

        public BarEditItem TransparencyBar
        {
            get { return barEditItem3; }
            set { barEditItem3 = value; }
        }
        public BarCheckItem InputPointBar
        {
            get { return barCheckItem2; }
            set { barCheckItem2 = value; }
        }
        public BarCheckItem BtnAngleFix
        {
            get { return barCheckItem3; }
            set { barCheckItem3 = value; }
        }
        public BarButtonItem BtnAreaSelect
        {
            get { return barButtonItem12; }
            set { barButtonItem12 = value; }
        }
        internal DiagramMenuBar()
        {
            InitializeComponent();

            Setup();

            // Bar Manager Design 설정
            Helpers.UI.BarHelper.initBarManager(barManager1);

            // 폰트 적용
            barButtonItem2.ItemAppearance.SetFont(Helpers.FontManager.customBarFont());
            barButtonItem3.ItemAppearance.SetFont(Helpers.FontManager.customBarFont());
            barButtonItem4.ItemAppearance.SetFont(Helpers.FontManager.customBarFont());
            barButtonItem5.ItemAppearance.SetFont(Helpers.FontManager.customBarFont());
            barButtonItem6.ItemAppearance.SetFont(Helpers.FontManager.customBarFont());
            barButtonItem7.ItemAppearance.SetFont(Helpers.FontManager.customBarFont());
            barButtonItem8.ItemAppearance.SetFont(Helpers.FontManager.customBarFont());
            barButtonItem9.ItemAppearance.SetFont(Helpers.FontManager.customBarFont());
            barButtonItem10.ItemAppearance.SetFont(Helpers.FontManager.customBarFont());
            barButtonItem11.ItemAppearance.SetFont(Helpers.FontManager.customBarFont());
            barButtonItem12.ItemAppearance.SetFont(Helpers.FontManager.customBarFont());
            barSubItem1.ItemAppearance.SetFont(Helpers.FontManager.customBarFont());
            barCheckItem2.ItemAppearance.SetFont(Helpers.FontManager.customBarFont());
            barCheckItem3.ItemAppearance.SetFont(Helpers.FontManager.customBarFont());
        }

        private void Setup()
        {
            btnBack.Enabled = false;
            btnForward.Enabled = false;
            btnScrollMouse.Enabled = false;

            barButtonItem3.Enabled = false;
            barButtonItem4.Enabled = false;
            barButtonItem5.Enabled = false;

            TransparencyBar.Visibility = BarItemVisibility.Never;
            TransparencyBar.EditValue = 10;

            panelControl2.Visible = barCheckItem2.Checked;
            barCheckItem2.ItemClick += (sender, e) =>
            {
                // parent 설정
                panelControl2.Parent = Program.MAIN_FORM;

                // barCheckItem을 클릭한 위치의 스크린 좌표 가져오기
                var link = e.Link;
                if (link != null)
                {
                    // 현재 커서의 화면 좌표
                    var screenPoint = Cursor.Position;

                    // screenPoint를 최상단 ParentForm 기준 좌표로 변환
                    var parentFormPoint = this.TopLevelControl.PointToClient(screenPoint);

                    // panel2의 위치를 최상단 폼 기준으로 설정
                    panelControl2.Location = parentFormPoint;
                    panelControl2.BringToFront();
                }
            };
        }

        public event EventHandler BtnHomeClick;
        public event EventHandler BtnBackClick;
        public event EventHandler BtnForwardClick;
        public event EventHandler BtnScrollMouseClick;
        public event EventHandler BtnZoomClick;
        public event EventHandler BtnPointClick;
        public event EventHandler BtnRulerClick;
        public event EventHandler BtnAreaSelectClick;
        public event EventHandler BtnSaveClick;
        public event EventHandler BtnSaveVideoClick;
        public event EventHandler ColorTransChanged;
        public delegate void InputDrawPoint(double xPoint, double yPoint);
        public event InputDrawPoint sndInputDrawPoint;

        private void btnHome_Click(object sender, EventArgs e)
        {
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.DiagramMenuBar.ToInteger(), $"Clicked reset image");
            if (BtnHomeClick != null)
                BtnHomeClick(sender, e);

            //ZoomBtnEnabledUpdate();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.DiagramMenuBar.ToInteger(), $"Clicked back image");
            if (BtnBackClick != null)
                BtnBackClick(sender, e);

            //ZoomBtnEnabledUpdate();
        }

        private void btnForward_Click(object sender, EventArgs e)
        {
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.DiagramMenuBar.ToInteger(), $"Clicked forward image");
            if (BtnForwardClick != null)
                BtnForwardClick(sender, e);

            //ZoomBtnEnabledUpdate();
        }

        private void btnScrollMouse_Click(object sender, EventArgs e)
        {
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.DiagramMenuBar.ToInteger(), $"Clicked scroll");
            if (BtnScrollMouseClick != null)
                BtnScrollMouseClick(sender, e);
        }

        private void btnZoom_Click(object sender, EventArgs e)
        {
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.DiagramMenuBar.ToInteger(), $"Clicked zoom");
            if (BtnZoomClick != null)
                BtnZoomClick(sender, e);

            //ZoomBtnEnabledUpdate();
        }

        private void btnPoint_Click(object sender, EventArgs e)
        {
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.DiagramMenuBar.ToInteger(), $"Clicked point");
            if (BtnPointClick != null)
                BtnPointClick(sender, e);
        }

        private void btnRuler_Click(object sender, EventArgs e)
        {
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.DiagramMenuBar.ToInteger(), $"Clicked ruler");
            if (BtnRulerClick != null)
                BtnRulerClick(sender, e);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.DiagramMenuBar.ToInteger(), $"Clicked save");
            if (BtnSaveClick != null)
                BtnSaveClick(sender, e);
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.DiagramMenuBar.ToInteger(), $"Clicked reset image");
            if (BtnHomeClick != null)
                BtnHomeClick(sender, e);
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.DiagramMenuBar.ToInteger(), $"Clicked back image");
            if (BtnBackClick != null)
                BtnBackClick(sender, e);
        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.DiagramMenuBar.ToInteger(), $"Clicked forward image");
            if (BtnForwardClick != null)
                BtnForwardClick(sender, e);
        }

        private void barButtonItem5_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.DiagramMenuBar.ToInteger(), $"Clicked move");
            if (BtnScrollMouseClick != null)
                BtnScrollMouseClick(sender, e);
        }

        private void barButtonItem6_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.DiagramMenuBar.ToInteger(), $"Clicked zoom");
            if (BtnZoomClick != null)
                BtnZoomClick(sender, e);
        }

        private void barButtonItem7_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.DiagramMenuBar.ToInteger(), $"Clicked point");
            if (BtnPointClick != null)
                BtnPointClick(sender, e);
        }

        private void barButtonItem8_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.DiagramMenuBar.ToInteger(), $"Clicked ruler");
            if (BtnRulerClick != null)
                BtnRulerClick(sender, e);
        }

        private void barButtonItem9_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.DiagramMenuBar.ToInteger(), $"Clicked save");
            if (BtnSaveClick != null)
                BtnSaveClick(sender, e);
        }

        private void barButtonItem10_ItemClick(object sender, ItemClickEventArgs e)
        {
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.DiagramMenuBar.ToInteger(), $"Clicked save chemical image");
            if (BtnSaveClick != null)
                BtnSaveClick(sender, e);
        }

        private void barButtonItem11_ItemClick(object sender, ItemClickEventArgs e)
        {
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.DiagramMenuBar.ToInteger(), $"Clicked save video image");
            if (BtnSaveVideoClick != null)
                BtnSaveVideoClick(sender, e);
        }

        private void barButtonItem12_ItemClick(object sender, ItemClickEventArgs e)
        {
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.DiagramMenuBar.ToInteger(), $"Clicked area select");
            if (BtnAreaSelectClick != null)
                BtnAreaSelectClick(sender, e);
        }

        private void barEditItem3_EditValueChanged(object sender, EventArgs e)
        {
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.DiagramMenuBar.ToInteger(), $"Selected transparency");
            if (ColorTransChanged != null)
                ColorTransChanged(sender, e);
        }

        private void barCheckItem2_CheckedChanged(object sender, ItemClickEventArgs e)
        {
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.DiagramMenuBar.ToInteger(), $"Clicked coordinate");
            panelControl2.Visible = barCheckItem2.Checked;
        }

        private void btnDrawPoint_Click(object sender, EventArgs e)
        {
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.DiagramMenuBar.ToInteger(), $"Input coordinate");
            if (sndInputDrawPoint != null)
            {
                Double xpoint; 
                Double ypoint;

                if (Double.TryParse(tbXPoint.Text, out xpoint) && Double.TryParse(tbYPoint.Text, out ypoint))
                    sndInputDrawPoint(xpoint, ypoint);
                else
                    XtraMessageBox.Show("Invalid input value", "notice");
            }
        }
        public delegate void FocusOnOffEvent(object sender, DevExpress.XtraBars.ItemClickEventArgs e);
        public event FocusOnOffEvent sndFocusOnOffEvent;

        private void barCheckItem3_CheckedChanged(object sender, ItemClickEventArgs e)
        {
            LogSingleton.Instance.Log(Helpers.LogLevel.Info, LogNumber.DiagramMenuBar.ToInteger(), $"Checked focus move");
            if (sndFocusOnOffEvent != null)
                sndFocusOnOffEvent(sender, e);
        }

        private void tbXPoint_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnDrawPoint_Click(sender, e);
            }
        }

        private void tbYPoint_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnDrawPoint_Click(sender, e);
            }
        }
    }
}
