using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Header;

namespace KSPOT_LICENSE.Helpers
{
    /// <summary>
    /// LookUpEdit Helper
    /// </summary>
    public class LookUpEditHelper
    {
        /// <summary>
        /// LookUpEdit 빈 텍스트만 설정
        /// </summary>
        /// <param name="box">LookUpEdit Control</param>
        /// <param name="nullText">빈 텍스트</param>
        public LookUpEditHelper(LookUpEdit box, string nullText)
        {
            // 빈 텍스트 설정
            box.Properties.NullText = nullText;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="box">LookUpEdit Control</param>
        /// <param name="dt">DataTable 데이터</param>
        /// <param name="code">Value data</param>
        /// <param name="name">Display data</param>
        /// <param name="nullText">빈 텍스트</param>
        public LookUpEditHelper(LookUpEdit box, DataTable dt, string code, string name, string nullText, string[] columnCaptions)
        {
            // 빈 텍스트 설정
            box.Properties.NullText = nullText;

            // 데이터 바인딩
            box.Properties.DataSource = dt;
            box.Properties.ValueMember = code;
            box.Properties.DisplayMember = name;
            box.Properties.PopulateColumns();

            int columnIdx = 0;
            foreach (var item in columnCaptions)
            {
                if (string.IsNullOrEmpty(item) == true)
                    box.Properties.Columns[columnIdx].Visible = false;
                else
                    box.Properties.Columns[columnIdx].Caption = item;
                columnIdx++;
            }

            // 이벤트 설정
            box.Properties.BeforePopup += BoxListWidthEvent;
        }

        private void BoxListWidthEvent(object sender, EventArgs e)
        {
            LookUpEdit box = sender as LookUpEdit;

            // 예외처리
            if (box == null || box.Properties.DataSource == null)
                return;

            // 기본 너비 설정
            int maxWidth = box.Width;

            // 데이터 형식이 DataTable 의 경우
            if (box.Properties.DataSource is DataTable table)
            {
                foreach (DataRow row in table.Rows)
                {
                    int rowWidth = 0;

                    // 모든 컬럼의 텍스트 길이를 계산하여 합산
                    foreach (DataColumn column in table.Columns)
                    {
                        if (!table.Columns.Contains("Visible") || (row["Visible"] is bool isVisible && isVisible))
                            continue;

                        var itemText = row[column]?.ToString() ?? string.Empty;
                        var textSize = TextRenderer.MeasureText(itemText, box.Properties.Appearance.Font ?? System.Windows.Forms.Control.DefaultFont);
                        rowWidth += textSize.Width;
                    }

                    // 가장 넓은 행의 너비 찾기
                    maxWidth = Math.Max(maxWidth, rowWidth);
                }
            }
            else if (box.Properties.DataSource is IEnumerable<string> items)
            {
                foreach (var item in items)
                {
                    if (item != null)
                    {
                        var textSize = TextRenderer.MeasureText(item, box.Properties.Appearance.Font ?? System.Windows.Forms.Control.DefaultFont);
                        maxWidth = Math.Max(maxWidth, textSize.Width);
                    }
                }
            }

            // 드롭다운 너비 설정
            box.Properties.PopupFormSize = new Size(maxWidth + SystemInformation.VerticalScrollBarWidth, box.Properties.PopupFormSize.Height);
        }
    }
}
