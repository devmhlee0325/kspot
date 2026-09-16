
namespace KSPOT.Views.Concrete
{
    partial class AllSampleHistogramView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AllSampleHistogramView));
            this.dockManager1 = new DevExpress.XtraBars.Docking.DockManager(this.components);
            this.dockPanel1 = new DevExpress.XtraBars.Docking.DockPanel();
            this.dockPanel1_Container = new DevExpress.XtraBars.Docking.ControlContainer();
            this.ClassListBox = new DevExpress.XtraEditors.ListBoxControl();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.TitleFlowPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.MaterialImageBox = new DevExpress.XtraEditors.ImageListBoxControl();
            this.dockPanel2 = new DevExpress.XtraBars.Docking.DockPanel();
            this.dockPanel2_Container = new DevExpress.XtraBars.Docking.ControlContainer();
            this.HistogramChart = new DevExpress.XtraCharts.ChartControl();
            this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
            this.barManager2 = new DevExpress.XtraBars.BarManager(this.components);
            this.bar21 = new DevExpress.XtraBars.Bar();
            this.btnSaveImage = new DevExpress.XtraBars.BarButtonItem();
            this.bar22 = new DevExpress.XtraBars.Bar();
            this.SizeRange = new DevExpress.XtraBars.BarEditItem();
            this.repositoryItemSpinEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit();
            this.barAndDockingController1 = new DevExpress.XtraBars.BarAndDockingController(this.components);
            this.barDockControl2 = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
            ((System.ComponentModel.ISupportInitialize)(this.dockManager1)).BeginInit();
            this.dockPanel1.SuspendLayout();
            this.dockPanel1_Container.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ClassListBox)).BeginInit();
            this.flowLayoutPanel1.SuspendLayout();
            this.TitleFlowPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MaterialImageBox)).BeginInit();
            this.dockPanel2.SuspendLayout();
            this.dockPanel2_Container.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.HistogramChart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSpinEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.barAndDockingController1)).BeginInit();
            this.SuspendLayout();
            // 
            // dockManager1
            // 
            this.dockManager1.DockingOptions.ShowCaptionImage = true;
            this.dockManager1.Form = this;
            this.dockManager1.RootPanels.AddRange(new DevExpress.XtraBars.Docking.DockPanel[] {
            this.dockPanel1,
            this.dockPanel2});
            this.dockManager1.TopZIndexControls.AddRange(new string[] {
            "DevExpress.XtraBars.BarDockControl",
            "DevExpress.XtraBars.StandaloneBarDockControl",
            "System.Windows.Forms.MenuStrip",
            "System.Windows.Forms.StatusStrip",
            "System.Windows.Forms.StatusBar",
            "DevExpress.XtraBars.Ribbon.RibbonStatusBar",
            "DevExpress.XtraBars.Ribbon.RibbonControl",
            "DevExpress.XtraBars.Navigation.OfficeNavigationBar",
            "DevExpress.XtraBars.Navigation.TileNavPane",
            "DevExpress.XtraBars.TabFormControl",
            "DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormControl",
            "DevExpress.XtraBars.ToolbarForm.ToolbarFormControl"});
            // 
            // dockPanel1
            // 
            this.dockPanel1.Controls.Add(this.dockPanel1_Container);
            this.dockPanel1.Dock = DevExpress.XtraBars.Docking.DockingStyle.Left;
            this.dockPanel1.ID = new System.Guid("2582ac0a-ccf9-4109-a242-cd6a80dc6c52");
            this.dockPanel1.Location = new System.Drawing.Point(0, 0);
            this.dockPanel1.Name = "dockPanel1";
            this.dockPanel1.Options.ShowCloseButton = false;
            this.dockPanel1.OriginalSize = new System.Drawing.Size(270, 200);
            this.dockPanel1.Size = new System.Drawing.Size(270, 670);
            this.dockPanel1.Text = "Analyzed materials of samples";
            // 
            // dockPanel1_Container
            // 
            this.dockPanel1_Container.Controls.Add(this.ClassListBox);
            this.dockPanel1_Container.Controls.Add(this.flowLayoutPanel1);
            this.dockPanel1_Container.Controls.Add(this.TitleFlowPanel1);
            this.dockPanel1_Container.Controls.Add(this.MaterialImageBox);
            this.dockPanel1_Container.Location = new System.Drawing.Point(3, 30);
            this.dockPanel1_Container.Name = "dockPanel1_Container";
            this.dockPanel1_Container.Size = new System.Drawing.Size(263, 637);
            this.dockPanel1_Container.TabIndex = 0;
            // 
            // ClassListBox
            // 
            this.ClassListBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ClassListBox.HorizontalScrollbar = true;
            this.ClassListBox.Location = new System.Drawing.Point(3, 32);
            this.ClassListBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ClassListBox.Name = "ClassListBox";
            this.ClassListBox.Size = new System.Drawing.Size(257, 116);
            this.ClassListBox.TabIndex = 9;
            this.ClassListBox.SelectedValueChanged += new System.EventHandler(this.ClassListBox_SelectedValueChanged);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.labelControl2);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(3, 6);
            this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(257, 22);
            this.flowLayoutPanel1.TabIndex = 9;
            // 
            // labelControl2
            // 
            this.labelControl2.Location = new System.Drawing.Point(3, 2);
            this.labelControl2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(108, 15);
            this.labelControl2.TabIndex = 7;
            this.labelControl2.Text = "List of classification";
            // 
            // TitleFlowPanel1
            // 
            this.TitleFlowPanel1.Controls.Add(this.labelControl1);
            this.TitleFlowPanel1.Location = new System.Drawing.Point(3, 150);
            this.TitleFlowPanel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.TitleFlowPanel1.Name = "TitleFlowPanel1";
            this.TitleFlowPanel1.Size = new System.Drawing.Size(257, 22);
            this.TitleFlowPanel1.TabIndex = 8;
            // 
            // labelControl1
            // 
            this.labelControl1.Location = new System.Drawing.Point(3, 2);
            this.labelControl1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(88, 15);
            this.labelControl1.TabIndex = 7;
            this.labelControl1.Text = "List of materials";
            // 
            // MaterialImageBox
            // 
            this.MaterialImageBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.MaterialImageBox.Location = new System.Drawing.Point(3, 175);
            this.MaterialImageBox.Name = "MaterialImageBox";
            this.MaterialImageBox.Size = new System.Drawing.Size(258, 459);
            this.MaterialImageBox.TabIndex = 10;
            this.MaterialImageBox.SelectedValueChanged += new System.EventHandler(this.MaterialImageBox_SelectedValueChanged);
            // 
            // dockPanel2
            // 
            this.dockPanel2.Controls.Add(this.dockPanel2_Container);
            this.dockPanel2.Dock = DevExpress.XtraBars.Docking.DockingStyle.Fill;
            this.dockPanel2.ID = new System.Guid("d3d311b5-d8a0-4de5-b97e-e497e68c4f84");
            this.dockPanel2.Location = new System.Drawing.Point(270, 0);
            this.dockPanel2.Name = "dockPanel2";
            this.dockPanel2.Options.ShowCloseButton = false;
            this.dockPanel2.OriginalSize = new System.Drawing.Size(809, 200);
            this.dockPanel2.Size = new System.Drawing.Size(830, 670);
            this.dockPanel2.Text = "Histogram and distribution";
            // 
            // dockPanel2_Container
            // 
            this.dockPanel2_Container.Controls.Add(this.HistogramChart);
            this.dockPanel2_Container.Controls.Add(this.barDockControlLeft);
            this.dockPanel2_Container.Controls.Add(this.barDockControlRight);
            this.dockPanel2_Container.Controls.Add(this.barDockControlBottom);
            this.dockPanel2_Container.Controls.Add(this.barDockControl2);
            this.dockPanel2_Container.Location = new System.Drawing.Point(3, 30);
            this.dockPanel2_Container.Name = "dockPanel2_Container";
            this.dockPanel2_Container.Size = new System.Drawing.Size(824, 637);
            this.dockPanel2_Container.TabIndex = 0;
            // 
            // HistogramChart
            // 
            this.HistogramChart.AnimationStartMode = DevExpress.XtraCharts.ChartAnimationMode.OnDataChanged;
            this.HistogramChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.HistogramChart.Location = new System.Drawing.Point(0, 35);
            this.HistogramChart.Name = "HistogramChart";
            this.HistogramChart.SeriesSerializable = new DevExpress.XtraCharts.Series[0];
            this.HistogramChart.Size = new System.Drawing.Size(824, 602);
            this.HistogramChart.TabIndex = 4;
            // 
            // barDockControlLeft
            // 
            this.barDockControlLeft.CausesValidation = false;
            this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.barDockControlLeft.Location = new System.Drawing.Point(0, 35);
            this.barDockControlLeft.Manager = this.barManager2;
            this.barDockControlLeft.Size = new System.Drawing.Size(0, 602);
            // 
            // barManager2
            // 
            this.barManager2.AllowCustomization = false;
            this.barManager2.AllowMoveBarOnToolbar = false;
            this.barManager2.AllowQuickCustomization = false;
            this.barManager2.AllowShowToolbarsPopup = false;
            this.barManager2.Bars.AddRange(new DevExpress.XtraBars.Bar[] {
            this.bar21,
            this.bar22});
            this.barManager2.Controller = this.barAndDockingController1;
            this.barManager2.DockControls.Add(this.barDockControl2);
            this.barManager2.DockControls.Add(this.barDockControlBottom);
            this.barManager2.DockControls.Add(this.barDockControlLeft);
            this.barManager2.DockControls.Add(this.barDockControlRight);
            this.barManager2.Form = this.dockPanel2;
            this.barManager2.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.btnSaveImage,
            this.SizeRange});
            this.barManager2.MaxItemId = 7;
            this.barManager2.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemSpinEdit1});
            // 
            // bar21
            // 
            this.bar21.BarName = "Tools";
            this.bar21.DockCol = 0;
            this.bar21.DockRow = 0;
            this.bar21.DockStyle = DevExpress.XtraBars.BarDockStyle.Top;
            this.bar21.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.btnSaveImage)});
            this.bar21.OptionsBar.DrawBorder = false;
            this.bar21.Text = "Tools";
            // 
            // btnSaveImage
            // 
            this.btnSaveImage.Caption = "Save";
            this.btnSaveImage.Hint = "Save histogram image.";
            this.btnSaveImage.Id = 0;
            this.btnSaveImage.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("btnSaveImage.ImageOptions.SvgImage")));
            this.btnSaveImage.Name = "btnSaveImage";
            this.btnSaveImage.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.btnSaveImage.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.barButtonItem5_ItemClick);
            // 
            // bar22
            // 
            this.bar22.BarName = "Custom 3";
            this.bar22.DockCol = 1;
            this.bar22.DockRow = 0;
            this.bar22.DockStyle = DevExpress.XtraBars.BarDockStyle.Top;
            this.bar22.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.SizeRange)});
            this.bar22.OptionsBar.DrawBorder = false;
            this.bar22.Text = "Custom 3";
            // 
            // SizeRange
            // 
            this.SizeRange.Caption = "binwidth (㎛)";
            this.SizeRange.Edit = this.repositoryItemSpinEdit1;
            this.SizeRange.EditValue = 50;
            this.SizeRange.Id = 6;
            this.SizeRange.Name = "SizeRange";
            this.SizeRange.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.SizeRange.Size = new System.Drawing.Size(150, 0);
            this.SizeRange.EditValueChanged += new System.EventHandler(this.SizeRange_EditValueChanged);
            // 
            // repositoryItemSpinEdit1
            // 
            this.repositoryItemSpinEdit1.AutoHeight = false;
            this.repositoryItemSpinEdit1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemSpinEdit1.Name = "repositoryItemSpinEdit1";
            // 
            // barAndDockingController1
            // 
            this.barAndDockingController1.LookAndFeel.SkinMaskColor = System.Drawing.Color.FromArgb(((int)(((byte)(69)))), ((int)(((byte)(93)))), ((int)(((byte)(122)))));
            this.barAndDockingController1.LookAndFeel.SkinName = "DevExpress Dark Style";
            this.barAndDockingController1.LookAndFeel.UseDefaultLookAndFeel = false;
            this.barAndDockingController1.PropertiesBar.AllowLinkLighting = false;
            this.barAndDockingController1.PropertiesBar.BarItemVertIndent = 4;
            // 
            // barDockControl2
            // 
            this.barDockControl2.CausesValidation = false;
            this.barDockControl2.Dock = System.Windows.Forms.DockStyle.Top;
            this.barDockControl2.Location = new System.Drawing.Point(0, 0);
            this.barDockControl2.Manager = this.barManager2;
            this.barDockControl2.Size = new System.Drawing.Size(824, 35);
            // 
            // barDockControlBottom
            // 
            this.barDockControlBottom.CausesValidation = false;
            this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.barDockControlBottom.Location = new System.Drawing.Point(0, 637);
            this.barDockControlBottom.Manager = this.barManager2;
            this.barDockControlBottom.Size = new System.Drawing.Size(824, 0);
            // 
            // barDockControlRight
            // 
            this.barDockControlRight.CausesValidation = false;
            this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.barDockControlRight.Location = new System.Drawing.Point(824, 35);
            this.barDockControlRight.Manager = this.barManager2;
            this.barDockControlRight.Size = new System.Drawing.Size(0, 602);
            // 
            // AllSampleHistogramView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 670);
            this.Controls.Add(this.dockPanel2);
            this.Controls.Add(this.dockPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.IconOptions.ShowIcon = false;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AllSampleHistogramView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "All of sample histogram";
            this.Load += new System.EventHandler(this.AllSampleHistogramView_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dockManager1)).EndInit();
            this.dockPanel1.ResumeLayout(false);
            this.dockPanel1_Container.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ClassListBox)).EndInit();
            this.flowLayoutPanel1.ResumeLayout(false);
            this.flowLayoutPanel1.PerformLayout();
            this.TitleFlowPanel1.ResumeLayout(false);
            this.TitleFlowPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MaterialImageBox)).EndInit();
            this.dockPanel2.ResumeLayout(false);
            this.dockPanel2_Container.ResumeLayout(false);
            this.dockPanel2_Container.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.HistogramChart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSpinEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.barAndDockingController1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraBars.Docking.DockManager dockManager1;
        private DevExpress.XtraBars.Docking.DockPanel dockPanel2;
        private DevExpress.XtraBars.Docking.ControlContainer dockPanel2_Container;
        private DevExpress.XtraBars.Docking.DockPanel dockPanel1;
        private DevExpress.XtraBars.Docking.ControlContainer dockPanel1_Container;
        private DevExpress.XtraEditors.ImageListBoxControl MaterialImageBox;
        private DevExpress.XtraBars.BarManager barManager2;
        private DevExpress.XtraBars.Bar bar21;
        private DevExpress.XtraBars.BarButtonItem btnSaveImage;
        private DevExpress.XtraBars.Bar bar22;
        private DevExpress.XtraBars.BarDockControl barDockControl2;
        private DevExpress.XtraCharts.ChartControl HistogramChart;
        private System.Windows.Forms.FlowLayoutPanel TitleFlowPanel1;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.ListBoxControl ClassListBox;
        private DevExpress.XtraBars.BarAndDockingController barAndDockingController1;
        private DevExpress.XtraBars.BarDockControl barDockControlLeft;
        private DevExpress.XtraBars.BarEditItem SizeRange;
        private DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit repositoryItemSpinEdit1;
        private DevExpress.XtraBars.BarDockControl barDockControlBottom;
        private DevExpress.XtraBars.BarDockControl barDockControlRight;
    }
}