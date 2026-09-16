
namespace KSPOT.Views.Concrete
{
    partial class AnalysisDataHistoryForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AnalysisDataHistoryForm));
            this.gridControl1 = new DevExpress.XtraGrid.GridControl();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.barManager1 = new DevExpress.XtraBars.BarManager(this.components);
            this.bar2 = new DevExpress.XtraBars.Bar();
            this.bar3 = new DevExpress.XtraBars.Bar();
            this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
            this.tablePanel1 = new DevExpress.Utils.Layout.TablePanel();
            this.tablePanel3 = new DevExpress.Utils.Layout.TablePanel();
            this.TitleFlowPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.Btn_Undo = new DevExpress.XtraEditors.SimpleButton();
            this.tablePanel2 = new DevExpress.Utils.Layout.TablePanel();
            this.labelControl20 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl19 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl18 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl17 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl16 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl15 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl14 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl13 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl12 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl11 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl10 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl9 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl8 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl7 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl6 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl5 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tablePanel1)).BeginInit();
            this.tablePanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tablePanel3)).BeginInit();
            this.tablePanel3.SuspendLayout();
            this.TitleFlowPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tablePanel2)).BeginInit();
            this.tablePanel2.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // gridControl1
            // 
            this.tablePanel1.SetColumn(this.gridControl1, 0);
            this.gridControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl1.Location = new System.Drawing.Point(3, 38);
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.Name = "gridControl1";
            this.tablePanel1.SetRow(this.gridControl1, 1);
            this.gridControl1.Size = new System.Drawing.Size(544, 491);
            this.gridControl1.TabIndex = 0;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // gridView1
            // 
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.Name = "gridView1";
            // 
            // barManager1
            // 
            this.barManager1.Bars.AddRange(new DevExpress.XtraBars.Bar[] {
            this.bar2,
            this.bar3});
            this.barManager1.DockControls.Add(this.barDockControlTop);
            this.barManager1.DockControls.Add(this.barDockControlBottom);
            this.barManager1.DockControls.Add(this.barDockControlLeft);
            this.barManager1.DockControls.Add(this.barDockControlRight);
            this.barManager1.Form = this;
            this.barManager1.MainMenu = this.bar2;
            this.barManager1.StatusBar = this.bar3;
            // 
            // bar2
            // 
            this.bar2.BarName = "Main menu";
            this.bar2.DockCol = 0;
            this.bar2.DockRow = 0;
            this.bar2.DockStyle = DevExpress.XtraBars.BarDockStyle.Top;
            this.bar2.OptionsBar.MultiLine = true;
            this.bar2.OptionsBar.UseWholeRow = true;
            this.bar2.Text = "Main menu";
            this.bar2.Visible = false;
            // 
            // bar3
            // 
            this.bar3.BarName = "Status bar";
            this.bar3.CanDockStyle = DevExpress.XtraBars.BarCanDockStyle.Bottom;
            this.bar3.DockCol = 0;
            this.bar3.DockRow = 0;
            this.bar3.DockStyle = DevExpress.XtraBars.BarDockStyle.Bottom;
            this.bar3.OptionsBar.AllowQuickCustomization = false;
            this.bar3.OptionsBar.DrawDragBorder = false;
            this.bar3.OptionsBar.UseWholeRow = true;
            this.bar3.Text = "Status bar";
            // 
            // barDockControlTop
            // 
            this.barDockControlTop.CausesValidation = false;
            this.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.barDockControlTop.Location = new System.Drawing.Point(0, 0);
            this.barDockControlTop.Manager = this.barManager1;
            this.barDockControlTop.Size = new System.Drawing.Size(850, 20);
            // 
            // barDockControlBottom
            // 
            this.barDockControlBottom.CausesValidation = false;
            this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.barDockControlBottom.Location = new System.Drawing.Point(0, 552);
            this.barDockControlBottom.Manager = this.barManager1;
            this.barDockControlBottom.Size = new System.Drawing.Size(850, 18);
            // 
            // barDockControlLeft
            // 
            this.barDockControlLeft.CausesValidation = false;
            this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.barDockControlLeft.Location = new System.Drawing.Point(0, 20);
            this.barDockControlLeft.Manager = this.barManager1;
            this.barDockControlLeft.Size = new System.Drawing.Size(0, 532);
            // 
            // barDockControlRight
            // 
            this.barDockControlRight.CausesValidation = false;
            this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.barDockControlRight.Location = new System.Drawing.Point(850, 20);
            this.barDockControlRight.Manager = this.barManager1;
            this.barDockControlRight.Size = new System.Drawing.Size(0, 532);
            // 
            // tablePanel1
            // 
            this.tablePanel1.Columns.AddRange(new DevExpress.Utils.Layout.TablePanelColumn[] {
            new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 50F),
            new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 300F)});
            this.tablePanel1.Controls.Add(this.tablePanel3);
            this.tablePanel1.Controls.Add(this.tablePanel2);
            this.tablePanel1.Controls.Add(this.flowLayoutPanel1);
            this.tablePanel1.Controls.Add(this.gridControl1);
            this.tablePanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tablePanel1.Location = new System.Drawing.Point(0, 20);
            this.tablePanel1.Name = "tablePanel1";
            this.tablePanel1.Rows.AddRange(new DevExpress.Utils.Layout.TablePanelRow[] {
            new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 35F),
            new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 50F)});
            this.tablePanel1.Size = new System.Drawing.Size(850, 532);
            this.tablePanel1.TabIndex = 5;
            // 
            // tablePanel3
            // 
            this.tablePanel1.SetColumn(this.tablePanel3, 0);
            this.tablePanel3.Columns.AddRange(new DevExpress.Utils.Layout.TablePanelColumn[] {
            new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 50F),
            new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 80F)});
            this.tablePanel3.Controls.Add(this.Btn_Undo);
            this.tablePanel3.Controls.Add(this.TitleFlowPanel1);
            this.tablePanel3.Location = new System.Drawing.Point(0, 0);
            this.tablePanel3.Margin = new System.Windows.Forms.Padding(0);
            this.tablePanel3.Name = "tablePanel3";
            this.tablePanel1.SetRow(this.tablePanel3, 0);
            this.tablePanel3.Rows.AddRange(new DevExpress.Utils.Layout.TablePanelRow[] {
            new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 50F)});
            this.tablePanel3.Size = new System.Drawing.Size(550, 35);
            this.tablePanel3.TabIndex = 29;
            // 
            // TitleFlowPanel1
            // 
            this.tablePanel3.SetColumn(this.TitleFlowPanel1, 0);
            this.TitleFlowPanel1.Controls.Add(this.labelControl1);
            this.TitleFlowPanel1.Location = new System.Drawing.Point(3, 3);
            this.TitleFlowPanel1.Name = "TitleFlowPanel1";
            this.tablePanel3.SetRow(this.TitleFlowPanel1, 0);
            this.TitleFlowPanel1.Size = new System.Drawing.Size(464, 29);
            this.TitleFlowPanel1.TabIndex = 27;
            // 
            // labelControl1
            // 
            this.labelControl1.Location = new System.Drawing.Point(3, 9);
            this.labelControl1.Margin = new System.Windows.Forms.Padding(3, 9, 3, 0);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Padding = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.labelControl1.Size = new System.Drawing.Size(41, 15);
            this.labelControl1.TabIndex = 2;
            this.labelControl1.Text = "History";
            // 
            // Btn_Undo
            // 
            this.tablePanel3.SetColumn(this.Btn_Undo, 1);
            this.Btn_Undo.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.Btn_Undo.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter;
            this.Btn_Undo.ImageOptions.SvgImageSize = new System.Drawing.Size(20, 20);
            this.Btn_Undo.Location = new System.Drawing.Point(473, 5);
            this.Btn_Undo.Margin = new System.Windows.Forms.Padding(3, 5, 3, 0);
            this.Btn_Undo.Name = "Btn_Undo";
            this.tablePanel3.SetRow(this.Btn_Undo, 0);
            this.Btn_Undo.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.Btn_Undo.Size = new System.Drawing.Size(74, 30);
            this.Btn_Undo.TabIndex = 44;
            this.Btn_Undo.Text = "Undo";
            this.Btn_Undo.Click += new System.EventHandler(this.Btn_Undo_Click);
            // 
            // tablePanel2
            // 
            this.tablePanel1.SetColumn(this.tablePanel2, 1);
            this.tablePanel2.Columns.AddRange(new DevExpress.Utils.Layout.TablePanelColumn[] {
            new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 100F),
            new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 50F)});
            this.tablePanel2.Controls.Add(this.labelControl20);
            this.tablePanel2.Controls.Add(this.labelControl19);
            this.tablePanel2.Controls.Add(this.labelControl18);
            this.tablePanel2.Controls.Add(this.labelControl17);
            this.tablePanel2.Controls.Add(this.labelControl16);
            this.tablePanel2.Controls.Add(this.labelControl15);
            this.tablePanel2.Controls.Add(this.labelControl14);
            this.tablePanel2.Controls.Add(this.labelControl13);
            this.tablePanel2.Controls.Add(this.labelControl12);
            this.tablePanel2.Controls.Add(this.labelControl11);
            this.tablePanel2.Controls.Add(this.labelControl10);
            this.tablePanel2.Controls.Add(this.labelControl9);
            this.tablePanel2.Controls.Add(this.labelControl8);
            this.tablePanel2.Controls.Add(this.labelControl7);
            this.tablePanel2.Controls.Add(this.labelControl6);
            this.tablePanel2.Controls.Add(this.labelControl5);
            this.tablePanel2.Controls.Add(this.labelControl4);
            this.tablePanel2.Controls.Add(this.labelControl3);
            this.tablePanel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.tablePanel2.Location = new System.Drawing.Point(553, 38);
            this.tablePanel2.Name = "tablePanel2";
            this.tablePanel1.SetRow(this.tablePanel2, 1);
            this.tablePanel2.Rows.AddRange(new DevExpress.Utils.Layout.TablePanelRow[] {
            new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 35F),
            new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 35F),
            new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 35F),
            new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 35F),
            new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 35F),
            new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 35F),
            new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 35F),
            new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 35F),
            new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 35F)});
            this.tablePanel2.Size = new System.Drawing.Size(294, 315);
            this.tablePanel2.TabIndex = 28;
            // 
            // labelControl20
            // 
            this.labelControl20.Appearance.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl20.Appearance.Options.UseFont = true;
            this.tablePanel2.SetColumn(this.labelControl20, 1);
            this.labelControl20.Dock = System.Windows.Forms.DockStyle.Right;
            this.labelControl20.Location = new System.Drawing.Point(258, 283);
            this.labelControl20.Margin = new System.Windows.Forms.Padding(3, 3, 10, 3);
            this.labelControl20.Name = "labelControl20";
            this.tablePanel2.SetRow(this.labelControl20, 8);
            this.labelControl20.Size = new System.Drawing.Size(26, 29);
            this.labelControl20.TabIndex = 30;
            this.labelControl20.Text = "value";
            // 
            // labelControl19
            // 
            this.labelControl19.Appearance.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl19.Appearance.Options.UseFont = true;
            this.tablePanel2.SetColumn(this.labelControl19, 1);
            this.labelControl19.Dock = System.Windows.Forms.DockStyle.Right;
            this.labelControl19.Location = new System.Drawing.Point(258, 248);
            this.labelControl19.Margin = new System.Windows.Forms.Padding(3, 3, 10, 3);
            this.labelControl19.Name = "labelControl19";
            this.tablePanel2.SetRow(this.labelControl19, 7);
            this.labelControl19.Size = new System.Drawing.Size(26, 29);
            this.labelControl19.TabIndex = 30;
            this.labelControl19.Text = "value";
            // 
            // labelControl18
            // 
            this.labelControl18.Appearance.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl18.Appearance.Options.UseFont = true;
            this.tablePanel2.SetColumn(this.labelControl18, 1);
            this.labelControl18.Dock = System.Windows.Forms.DockStyle.Right;
            this.labelControl18.Location = new System.Drawing.Point(258, 213);
            this.labelControl18.Margin = new System.Windows.Forms.Padding(3, 3, 10, 3);
            this.labelControl18.Name = "labelControl18";
            this.tablePanel2.SetRow(this.labelControl18, 6);
            this.labelControl18.Size = new System.Drawing.Size(26, 29);
            this.labelControl18.TabIndex = 30;
            this.labelControl18.Text = "value";
            // 
            // labelControl17
            // 
            this.labelControl17.Appearance.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl17.Appearance.Options.UseFont = true;
            this.tablePanel2.SetColumn(this.labelControl17, 1);
            this.labelControl17.Dock = System.Windows.Forms.DockStyle.Right;
            this.labelControl17.Location = new System.Drawing.Point(258, 178);
            this.labelControl17.Margin = new System.Windows.Forms.Padding(3, 3, 10, 3);
            this.labelControl17.Name = "labelControl17";
            this.tablePanel2.SetRow(this.labelControl17, 5);
            this.labelControl17.Size = new System.Drawing.Size(26, 29);
            this.labelControl17.TabIndex = 30;
            this.labelControl17.Text = "value";
            // 
            // labelControl16
            // 
            this.labelControl16.Appearance.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl16.Appearance.Options.UseFont = true;
            this.tablePanel2.SetColumn(this.labelControl16, 1);
            this.labelControl16.Dock = System.Windows.Forms.DockStyle.Right;
            this.labelControl16.Location = new System.Drawing.Point(258, 143);
            this.labelControl16.Margin = new System.Windows.Forms.Padding(3, 3, 10, 3);
            this.labelControl16.Name = "labelControl16";
            this.tablePanel2.SetRow(this.labelControl16, 4);
            this.labelControl16.Size = new System.Drawing.Size(26, 29);
            this.labelControl16.TabIndex = 30;
            this.labelControl16.Text = "value";
            // 
            // labelControl15
            // 
            this.labelControl15.Appearance.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl15.Appearance.Options.UseFont = true;
            this.tablePanel2.SetColumn(this.labelControl15, 1);
            this.labelControl15.Dock = System.Windows.Forms.DockStyle.Right;
            this.labelControl15.Location = new System.Drawing.Point(258, 108);
            this.labelControl15.Margin = new System.Windows.Forms.Padding(3, 3, 10, 3);
            this.labelControl15.Name = "labelControl15";
            this.tablePanel2.SetRow(this.labelControl15, 3);
            this.labelControl15.Size = new System.Drawing.Size(26, 29);
            this.labelControl15.TabIndex = 30;
            this.labelControl15.Text = "value";
            // 
            // labelControl14
            // 
            this.labelControl14.Appearance.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl14.Appearance.Options.UseFont = true;
            this.tablePanel2.SetColumn(this.labelControl14, 1);
            this.labelControl14.Dock = System.Windows.Forms.DockStyle.Right;
            this.labelControl14.Location = new System.Drawing.Point(258, 73);
            this.labelControl14.Margin = new System.Windows.Forms.Padding(3, 3, 10, 3);
            this.labelControl14.Name = "labelControl14";
            this.tablePanel2.SetRow(this.labelControl14, 2);
            this.labelControl14.Size = new System.Drawing.Size(26, 29);
            this.labelControl14.TabIndex = 30;
            this.labelControl14.Text = "value";
            // 
            // labelControl13
            // 
            this.labelControl13.Appearance.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl13.Appearance.Options.UseFont = true;
            this.tablePanel2.SetColumn(this.labelControl13, 1);
            this.labelControl13.Dock = System.Windows.Forms.DockStyle.Right;
            this.labelControl13.Location = new System.Drawing.Point(258, 38);
            this.labelControl13.Margin = new System.Windows.Forms.Padding(3, 3, 10, 3);
            this.labelControl13.Name = "labelControl13";
            this.tablePanel2.SetRow(this.labelControl13, 1);
            this.labelControl13.Size = new System.Drawing.Size(26, 29);
            this.labelControl13.TabIndex = 30;
            this.labelControl13.Text = "value";
            // 
            // labelControl12
            // 
            this.labelControl12.Appearance.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl12.Appearance.Options.UseFont = true;
            this.tablePanel2.SetColumn(this.labelControl12, 1);
            this.labelControl12.Dock = System.Windows.Forms.DockStyle.Right;
            this.labelControl12.Location = new System.Drawing.Point(258, 3);
            this.labelControl12.Margin = new System.Windows.Forms.Padding(3, 3, 10, 3);
            this.labelControl12.Name = "labelControl12";
            this.tablePanel2.SetRow(this.labelControl12, 0);
            this.labelControl12.Size = new System.Drawing.Size(26, 29);
            this.labelControl12.TabIndex = 30;
            this.labelControl12.Text = "value";
            // 
            // labelControl11
            // 
            this.labelControl11.Appearance.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl11.Appearance.Options.UseFont = true;
            this.tablePanel2.SetColumn(this.labelControl11, 0);
            this.labelControl11.Location = new System.Drawing.Point(5, 290);
            this.labelControl11.Margin = new System.Windows.Forms.Padding(5, 3, 3, 3);
            this.labelControl11.Name = "labelControl11";
            this.tablePanel2.SetRow(this.labelControl11, 8);
            this.labelControl11.Size = new System.Drawing.Size(36, 15);
            this.labelControl11.TabIndex = 31;
            this.labelControl11.Text = "Shape";
            // 
            // labelControl10
            // 
            this.labelControl10.Appearance.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl10.Appearance.Options.UseFont = true;
            this.tablePanel2.SetColumn(this.labelControl10, 0);
            this.labelControl10.Location = new System.Drawing.Point(5, 255);
            this.labelControl10.Margin = new System.Windows.Forms.Padding(5, 3, 3, 3);
            this.labelControl10.Name = "labelControl10";
            this.tablePanel2.SetRow(this.labelControl10, 7);
            this.labelControl10.Size = new System.Drawing.Size(78, 15);
            this.labelControl10.TabIndex = 31;
            this.labelControl10.Text = "Avg. match(%)";
            // 
            // labelControl9
            // 
            this.labelControl9.Appearance.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl9.Appearance.Options.UseFont = true;
            this.tablePanel2.SetColumn(this.labelControl9, 0);
            this.labelControl9.Location = new System.Drawing.Point(5, 220);
            this.labelControl9.Margin = new System.Windows.Forms.Padding(5, 3, 3, 3);
            this.labelControl9.Name = "labelControl9";
            this.tablePanel2.SetRow(this.labelControl9, 6);
            this.labelControl9.Size = new System.Drawing.Size(78, 15);
            this.labelControl9.TabIndex = 31;
            this.labelControl9.Text = "Min. match(%)";
            // 
            // labelControl8
            // 
            this.labelControl8.Appearance.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl8.Appearance.Options.UseFont = true;
            this.tablePanel2.SetColumn(this.labelControl8, 0);
            this.labelControl8.Location = new System.Drawing.Point(5, 185);
            this.labelControl8.Margin = new System.Windows.Forms.Padding(5, 3, 3, 3);
            this.labelControl8.Name = "labelControl8";
            this.tablePanel2.SetRow(this.labelControl8, 5);
            this.labelControl8.Size = new System.Drawing.Size(80, 15);
            this.labelControl8.TabIndex = 30;
            this.labelControl8.Text = "Max. match(%)";
            // 
            // labelControl7
            // 
            this.labelControl7.Appearance.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl7.Appearance.Options.UseFont = true;
            this.tablePanel2.SetColumn(this.labelControl7, 0);
            this.labelControl7.Location = new System.Drawing.Point(5, 150);
            this.labelControl7.Margin = new System.Windows.Forms.Padding(5, 3, 3, 3);
            this.labelControl7.Name = "labelControl7";
            this.tablePanel2.SetRow(this.labelControl7, 4);
            this.labelControl7.Size = new System.Drawing.Size(51, 15);
            this.labelControl7.TabIndex = 30;
            this.labelControl7.Text = "Width(㎛)";
            // 
            // labelControl6
            // 
            this.labelControl6.Appearance.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl6.Appearance.Options.UseFont = true;
            this.tablePanel2.SetColumn(this.labelControl6, 0);
            this.labelControl6.Location = new System.Drawing.Point(5, 115);
            this.labelControl6.Margin = new System.Windows.Forms.Padding(5, 3, 3, 3);
            this.labelControl6.Name = "labelControl6";
            this.tablePanel2.SetRow(this.labelControl6, 3);
            this.labelControl6.Size = new System.Drawing.Size(58, 15);
            this.labelControl6.TabIndex = 30;
            this.labelControl6.Text = "Length(㎛)";
            // 
            // labelControl5
            // 
            this.labelControl5.Appearance.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl5.Appearance.Options.UseFont = true;
            this.tablePanel2.SetColumn(this.labelControl5, 0);
            this.labelControl5.Location = new System.Drawing.Point(5, 80);
            this.labelControl5.Margin = new System.Windows.Forms.Padding(5, 3, 3, 3);
            this.labelControl5.Name = "labelControl5";
            this.tablePanel2.SetRow(this.labelControl5, 2);
            this.labelControl5.Size = new System.Drawing.Size(52, 15);
            this.labelControl5.TabIndex = 30;
            this.labelControl5.Text = "Area(㎛²) ";
            // 
            // labelControl4
            // 
            this.labelControl4.Appearance.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl4.Appearance.Options.UseFont = true;
            this.tablePanel2.SetColumn(this.labelControl4, 0);
            this.labelControl4.Location = new System.Drawing.Point(5, 45);
            this.labelControl4.Margin = new System.Windows.Forms.Padding(5, 3, 3, 3);
            this.labelControl4.Name = "labelControl4";
            this.tablePanel2.SetRow(this.labelControl4, 1);
            this.labelControl4.Size = new System.Drawing.Size(43, 15);
            this.labelControl4.TabIndex = 30;
            this.labelControl4.Text = "Size(px)";
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl3.Appearance.Options.UseFont = true;
            this.tablePanel2.SetColumn(this.labelControl3, 0);
            this.labelControl3.Location = new System.Drawing.Point(5, 10);
            this.labelControl3.Margin = new System.Windows.Forms.Padding(5, 3, 3, 3);
            this.labelControl3.Name = "labelControl3";
            this.tablePanel2.SetRow(this.labelControl3, 0);
            this.labelControl3.Size = new System.Drawing.Size(47, 15);
            this.labelControl3.TabIndex = 29;
            this.labelControl3.Text = "Location";
            // 
            // flowLayoutPanel1
            // 
            this.tablePanel1.SetColumn(this.flowLayoutPanel1, 1);
            this.flowLayoutPanel1.Controls.Add(this.labelControl2);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(553, 3);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.tablePanel1.SetRow(this.flowLayoutPanel1, 0);
            this.flowLayoutPanel1.Size = new System.Drawing.Size(294, 29);
            this.flowLayoutPanel1.TabIndex = 27;
            // 
            // labelControl2
            // 
            this.labelControl2.Location = new System.Drawing.Point(3, 9);
            this.labelControl2.Margin = new System.Windows.Forms.Padding(3, 9, 3, 0);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Padding = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.labelControl2.Size = new System.Drawing.Size(84, 15);
            this.labelControl2.TabIndex = 2;
            this.labelControl2.Text = "Particle details";
            // 
            // AnalysisDataHistoryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(850, 570);
            this.Controls.Add(this.tablePanel1);
            this.Controls.Add(this.barDockControlLeft);
            this.Controls.Add(this.barDockControlRight);
            this.Controls.Add(this.barDockControlBottom);
            this.Controls.Add(this.barDockControlTop);
            this.IconOptions.ShowIcon = false;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(850, 600);
            this.Name = "AnalysisDataHistoryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Edit history";
            this.Load += new System.EventHandler(this.AnalysisDataHistoryForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tablePanel1)).EndInit();
            this.tablePanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.tablePanel3)).EndInit();
            this.tablePanel3.ResumeLayout(false);
            this.TitleFlowPanel1.ResumeLayout(false);
            this.TitleFlowPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tablePanel2)).EndInit();
            this.tablePanel2.ResumeLayout(false);
            this.tablePanel2.PerformLayout();
            this.flowLayoutPanel1.ResumeLayout(false);
            this.flowLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraBars.BarManager barManager1;
        private DevExpress.XtraBars.Bar bar2;
        private DevExpress.XtraBars.Bar bar3;
        private DevExpress.XtraBars.BarDockControl barDockControlTop;
        private DevExpress.XtraBars.BarDockControl barDockControlBottom;
        private DevExpress.XtraBars.BarDockControl barDockControlLeft;
        private DevExpress.XtraBars.BarDockControl barDockControlRight;
        private DevExpress.Utils.Layout.TablePanel tablePanel1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private System.Windows.Forms.FlowLayoutPanel TitleFlowPanel1;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.Utils.Layout.TablePanel tablePanel2;
        private DevExpress.XtraEditors.LabelControl labelControl11;
        private DevExpress.XtraEditors.LabelControl labelControl10;
        private DevExpress.XtraEditors.LabelControl labelControl9;
        private DevExpress.XtraEditors.LabelControl labelControl8;
        private DevExpress.XtraEditors.LabelControl labelControl7;
        private DevExpress.XtraEditors.LabelControl labelControl6;
        private DevExpress.XtraEditors.LabelControl labelControl5;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LabelControl labelControl20;
        private DevExpress.XtraEditors.LabelControl labelControl19;
        private DevExpress.XtraEditors.LabelControl labelControl18;
        private DevExpress.XtraEditors.LabelControl labelControl17;
        private DevExpress.XtraEditors.LabelControl labelControl16;
        private DevExpress.XtraEditors.LabelControl labelControl15;
        private DevExpress.XtraEditors.LabelControl labelControl14;
        private DevExpress.XtraEditors.LabelControl labelControl13;
        private DevExpress.XtraEditors.LabelControl labelControl12;
        private DevExpress.Utils.Layout.TablePanel tablePanel3;
        private DevExpress.XtraEditors.SimpleButton Btn_Undo;
    }
}