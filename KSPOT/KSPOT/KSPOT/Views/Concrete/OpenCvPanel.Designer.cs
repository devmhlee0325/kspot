
namespace KSPOT.Views.Concrete
{
    partial class OpenCvPanel
    {
        /// <summary> 
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // OpenCvPanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.Name = "OpenCvPanel";
            this.Size = new System.Drawing.Size(877, 594);
            this.Load += new System.EventHandler(this.XtraForm_OpenCv_Panel_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.Panel_Paint);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.OpenCvPanel_KeyDown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.OpenCvPanel_KeyUp);
            this.MouseClick += new System.Windows.Forms.MouseEventHandler(this.Panel_MouseClick);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Panel_MouseDown);
            this.MouseHover += new System.EventHandler(this.OpenCvPanel_MouseHover);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Panel_MouseMove);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Panel_MouseUp);
            this.Resize += new System.EventHandler(this.OpenCvPanel_Resize);
            this.ResumeLayout(false);

        }

        #endregion
    }
}
