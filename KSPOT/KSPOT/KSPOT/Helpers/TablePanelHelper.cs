using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using DevExpress.Utils.Layout;
using DevExpress.Utils.Drawing;

namespace KSPOT.Helpers
{
    class TablePanelHelper
    {
        public void TablePanelBorder_Paint(object sender, PaintEventArgs e)
        {
            TablePanel panel = (TablePanel)sender;
            TablePanelObjectInfoArgs viewInfo = panel.GetViewInfo();

            using (GraphicsCache cache = new GraphicsCache(e.Graphics))
            {
                //Pen gridPen = cache.GetPen(SystemColors.ControlDark, 1);
                Pen gridPen = cache.GetPen(SkinHelper.getSkinColor(SkinColorType.Brush_Major), 1);
                cache.DrawRectangle(gridPen, viewInfo.DisplayRect);
                DrawHorzGridLines(cache, viewInfo.Layout.Grid, gridPen);
                DrawVertGridLines(cache, viewInfo.Layout.Grid, gridPen);
            }

            // 기본 색상 설정
            panel.BackColor = SkinHelper.getSkinColor(SkinColorType.Paint_High);
            panel.ForeColor = SkinHelper.getSkinColor(SkinColorType.Brush_High);
        }
        private void DrawHorzGridLines(GraphicsCache cache, TablePanelGrid grid, Pen gridPen)
        {
            TablePanelHorzGridLine[] horzLines = grid.HorzLines;
            for (int n = 0; n < horzLines.Length; n++)
            {
                cache.DrawLine(gridPen, horzLines[n].Start, horzLines[n].End);
            }
        }
        private void DrawVertGridLines(GraphicsCache cache, TablePanelGrid grid, Pen gridPen)
        {
            TablePanelVertGridLine[] vertLines = grid.VertLines;
            for (int n = 0; n < vertLines.Length; n++)
            {
                cache.DrawLine(gridPen, vertLines[n].Start, vertLines[n].End);
            }
        }
    }
}
