using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace KSPOT.Helpers
{
    public class RotateLabel : Label
    {
        private float rotationAngle;

        public float RotationAngle
        {
            get { return rotationAngle; }
            set
            {
                rotationAngle = value;
                this.Invalidate(); // 값이 변경될 때마다 다시 그리기
            }
        }

        public RotateLabel()
        {
            this.rotationAngle = 0;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.TranslateTransform(this.Width / 2, this.Height / 2); // 중심점 이동
            e.Graphics.RotateTransform(this.rotationAngle); // 회전
            e.Graphics.TranslateTransform(-this.Width / 2, -this.Height / 2); // 중심점 이동

            // 텍스트 그리기
            e.Graphics.DrawString(this.Text, this.Font, new SolidBrush(this.ForeColor), new PointF(0, 0));
        }
    }
}
