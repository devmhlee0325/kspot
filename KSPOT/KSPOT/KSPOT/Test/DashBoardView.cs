using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraPivotGrid;
using KSPOT.Helpers.Database;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KSPOT.Test
{
    public partial class DashBoardView : XtraForm
    {
        private SQLiteSingleton instance;

        public DashBoardView()
        {
            InitializeComponent();

            Setup();
        }

        private void Setup()
        {
            instance = SQLiteSingleton.Instance;

            ProjectSet();
        }

        private void ProjectSet()
        {
            string sql = "SELECT DATA_SEQ, DATA_NM FROM DATA ORDER BY DATA_SEQ";
            var table = (DataTable)instance.LoadQuery(sql);

            foreach(DataRow row in table.Rows)
            {
                cbProject.Properties.Items.Add(row["DATA_NM"]);
            }

        }

        private void cbProject_SelectedIndexChanged(object sender, EventArgs e)
        {
            //particle data load
            string sql = $"SELECT ANLY_CLS_CM, CLS_NM, LENGTH FROM PARTICLE_RESULT WHERE DATA_SEQ = '{cbProject.SelectedIndex + 1}' ORDER BY CENT_X";
            var table = (DataTable)instance.LoadQuery(sql);

            if(table != null && table.Rows.Count > 0)
            {
                DataTable chartData = new DataTable();
                chartData.Columns.Add(new DataColumn("ANLY_CLS_CM"));
                chartData.Columns.Add(new DataColumn("CLS_NM"));
                chartData.Columns.Add(new DataColumn("RANGE"));
                chartData.Columns.Add("COUNT", typeof(Int32));
                chartData.Columns.Add("SORT", typeof(Int32));

                double min = Convert.ToInt32(table.AsEnumerable().Min(row => row["LENGTH"]));
                double max = Convert.ToInt32(table.AsEnumerable().Max(row => row["LENGTH"]));
                double unit = Convert.ToInt32(textEdit1.Text);

                var groups = table.AsEnumerable().GroupBy(row => new { ANLY_CLS_CM = row["ANLY_CLS_CM"], CLS_NM = row["CLS_NM"] });
                //int sortOrder = 0;
                foreach (var group in groups)
                {
                    for (double i = min; i <= max; i += unit)
                    {
                        double lowerBound = i;
                        double upperBound = i + unit;

                        int count = group.Count(row => (double)row["LENGTH"] >= lowerBound && (double)row["LENGTH"] < upperBound);
                        for (int cnt = 0; cnt < count; cnt++)
                        {
                            DataRow newRow = chartData.NewRow();
                            newRow["ANLY_CLS_CM"] = group.Key.ANLY_CLS_CM;
                            newRow["CLS_NM"] = group.Key.CLS_NM;
                            newRow["COUNT"] = 1;
                            newRow["RANGE"] = $"{lowerBound} ~ {upperBound}";
                            newRow["SORT"] = (int)lowerBound;
                            chartData.Rows.Add(newRow);
                        }
                    }
                }

                pivotGridControl1.DataSource = chartData;
                pivotGridControl1.Fields["SORT"].SortOrder = PivotSortOrder.Ascending;
                pivotGridControl1.BestFit();


                string pieSql = $"SELECT ANLY_CLS_CM, CLS_NM, COUNT(*) AS COUNT FROM PARTICLE_RESULT WHERE DATA_SEQ = '{cbProject.SelectedIndex + 1}' GROUP BY ANLY_CLS_CM, CLS_NM ";
                var pieChart = (DataTable)instance.LoadQuery(pieSql);

                chartControl2.DataSource = pieChart;
                
                chartControl2.SeriesDataMember = "ANLY_CLS_CM";
                chartControl2.SeriesTemplate.ArgumentDataMember = "CLS_NM";
                chartControl2.SeriesTemplate.ValueDataMembers.AddRange(new string[] { "COUNT" });
            }
        }

        private void chartControl2_BoundDataChanged(object sender, EventArgs e)
        {
            var dataSource = sender as ChartControl;

            if(dataSource.DataSource != null)
            {
                //var total = pivotGridControl1.OptionsChartDataSource.
            }
        }
    }
}
