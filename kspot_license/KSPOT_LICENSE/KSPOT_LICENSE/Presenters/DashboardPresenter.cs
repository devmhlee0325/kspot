using DevExpress.XtraCharts;
using DevExpress.XtraScheduler;
using KSPOT_LICENSE.Models;
using KSPOT_LICENSE.Views.Abstract;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSPOT_LICENSE.Presenters
{
    class DashboardPresenter
    {
        private readonly IDashboardView _view;
        private DashboardModel _model;

        public DashboardPresenter(IDashboardView view)
        {
            _view = view;

            Setup();
            WireViewEvents();
        }

        #region Settings
        private void Setup()
        {
            _model = new DashboardModel();
        }        
        #endregion

        #region Events
        private void WireViewEvents()
        {
            _view.LoadView += _view_LoadView;
        }

        private void _view_LoadView(object sender, EventArgs e)
        {
            InitUseClientChart();
            InitProdByLicenseBarChart();
            LicenseDataSet();
            CustomerDataSet();
            SchedulerDataSet();
        }
        #endregion

        private void LicenseDataSet()
        {
            var dt = LicenseModel.loadLicenseList("");

            if (dt != null && dt.Rows.Count > 0)
            {                
                string licenseCnt = dt.Rows.Count.ToString();
                int activeCount = dt.AsEnumerable().Count(row => row.Field<string>("is_active") == "활성화");

                _view.lb01.Text = licenseCnt;
                _view.lb02.Text = activeCount.ToString();


                //_view.schedulerControl.DataStorage.Resources.DataSource = dt;
                //_view.schedulerControl.DataStorage.Appointments.Mappings.Start = "active_dt";
                //_view.schedulerControl.DataStorage.Appointments.Mappings.End = "expire_dt";
                //_view.schedulerControl.DataStorage.Appointments.Mappings.ResourceId = "lic_key";
                //_view.schedulerControl.DataStorage.Appointments.CustomFieldMappings.Add(
                //                    new AppointmentCustomFieldMapping("MyNote", "CustomField1"));
            }
        }

        private void CustomerDataSet()
        {
            //var dt = CustomerModel.loadCustomerList();
            DataTable dt = ClientModel.loadClientList();

            if (dt != null && dt.Rows.Count > 0)
            {
                _view.lb03.Text = dt.Rows.Count.ToString();
                //var customerCnt = dt.AsEnumerable().GroupBy(x => x.Field<string>("user_dept_nm"));

                //if(customerCnt != null)
                //{
                //    _view.lb03.Text = customerCnt.Count().ToString();
                //}
            }
            else
                _view.lb03.Text = "0";
        }

        private void SchedulerDataSet()
        {
            DataTable dt = LicenseModel.loadLicenseList("");

            if (dt != null && dt.Rows.Count > 0)
            {
                _view.schedulerControl.DataStorage.BeginUpdate();

                for (int row = 0; row < dt.Rows.Count; row++)
                {
                    //string subject = 
                    DateTime activeDate = DateTime.Parse(dt.Rows[row]["active_dt"].ToString());
                    DateTime expireeDate = DateTime.Parse(dt.Rows[row]["expire_dt"].ToString());
                    string subject = $"{dt.Rows[row]["client_nm"]} ({dt.Rows[row]["prod_num"]})"; 
                    string description = dt.Rows[row]["remark"].ToString();

                    Appointment app1 = _view.schedulerControl.DataStorage.CreateAppointment(AppointmentType.Normal);
                    app1.Start = activeDate;
                    app1.End = activeDate;
                    app1.Subject = subject;
                    app1.AllDay = true;
                    app1.LabelKey = 2;
                    app1.Description = description;

                    Appointment app2 = _view.schedulerControl.DataStorage.CreateAppointment(AppointmentType.Normal);
                    app2.Start = expireeDate;
                    app2.End = expireeDate;
                    app2.Subject = subject;
                    app2.AllDay = true;
                    app2.LabelKey = 1;
                    app2.Description = description;

                    _view.schedulerControl.DataStorage.Appointments.Add(app1);
                    _view.schedulerControl.DataStorage.Appointments.Add(app2);
                }

                _view.schedulerControl.DataStorage.EndUpdate();
            }
        }

        private void InitUseClientChart()
        {
            var chartControl = _view.curUsePieChart;

            var chartData = _model.loadCurUseUserData();
            if(chartData != null && chartData.Rows.Count > 0)
            {
                chartControl.Series.Clear(); // series 초기화
                chartControl.DataSource = chartData;
                Series series1 = new Series("사용자", ViewType.Doughnut);
                series1.ArgumentDataMember = "assoc_nm";
                series1.ValueDataMembers.AddRange(new string[] { "count" });
                series1.LegendTextPattern = "{A}";
                series1.Label.TextPattern = "{A}: {V}";
                //series1.Label.Font = FontManager.customFont(9);
                chartControl.Series.Add(series1);                

                // chart title: 입자 사이즈 별 검출 물질 빈도
                setChartTitle(chartControl, "산학연별 사용 현황");

                // Legend
                setChartLegend(chartControl);
            }
        }
        private void setChartTitle(ChartControl chart, string title, int fontSize = 12)
        {
            // 제목
            chart.Titles.Clear();
            chart.Titles.Add(new ChartTitle()
            {
                Text = title, // 타이틀 입력
                Alignment = StringAlignment.Center,
                Dock = ChartTitleDockStyle.Top,
                Font = new Font("Arial", 12, FontStyle.Bold)//FontManager.customFont(fontSize, ExtFontStyle.ExtraBold)
            });

            chart.PaletteName = "Slipstream";//GlobalVariable.defaultChartPalette; // default palette
        }

        private void setChartLegend(ChartControl chart)
        {
            // 범례
            Legend legend = chart.Legend;
            legend.AlignmentHorizontal = LegendAlignmentHorizontal.Right; // 수평으로 우측에 정렬합니다.
            legend.AlignmentVertical = LegendAlignmentVertical.Top; // 수직으로 상단에 정렬합니다.
            legend.Margins.All = 8; // 여백 설정
            legend.Padding.All = 8; // 내부 여백 설정
            legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
        }

        private void InitProdByLicenseBarChart()
        {
            var chartControl = _view.barChart;

            var chartData = _model.loadBarChartData();
            if (chartData != null && chartData.Rows.Count > 0)
            {
                chartControl.Series.Clear(); // series 초기화
                chartControl.DataSource = chartData;

                chartControl.SeriesTemplate.ChangeView(ViewType.StackedBar);
                chartControl.SeriesTemplate.SeriesDataMember = "prod_type";
                chartControl.SeriesTemplate.SetDataMembers("lic_type", "count");

                chartControl.Titles.Add(new ChartTitle { Text = "라이선스타입별 제품타입", Font = new Font("Arial", 12, FontStyle.Bold) });
                chartControl.PaletteName = "Slipstream";//GlobalVariable.defaultChartPalette; // default palette
                ((XYDiagram)chartControl.Diagram).Rotated = true;
            }
        }
    }
}
