namespace KSPOT.Views.Concrete
{
    partial class AdminUtilitiesForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminUtilitiesForm));
            this.simpleButton_OpenLogFolder = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButton_ResetDatabase = new DevExpress.XtraEditors.SimpleButton();
            this.tablePanel1 = new DevExpress.Utils.Layout.TablePanel();
            ((System.ComponentModel.ISupportInitialize)(this.tablePanel1)).BeginInit();
            this.tablePanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // simpleButton_OpenLogFolder
            // 
            this.simpleButton_OpenLogFolder.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.TopCenter;
            this.simpleButton_OpenLogFolder.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("simpleButton1.ImageOptions.SvgImage")));
            this.simpleButton_OpenLogFolder.Location = new System.Drawing.Point(3, 3);
            this.simpleButton_OpenLogFolder.Name = "simpleButton_OpenLogFolder";
            this.simpleButton_OpenLogFolder.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.simpleButton_OpenLogFolder.Size = new System.Drawing.Size(120, 75);
            this.simpleButton_OpenLogFolder.TabIndex = 0;
            this.simpleButton_OpenLogFolder.Text = "Open Log Folder";
            this.simpleButton_OpenLogFolder.Click += new System.EventHandler(this.simpleButton_OpenLogFolder_Click);
            // 
            // simpleButton_ResetDatabase
            // 
            this.simpleButton_ResetDatabase.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.TopCenter;
            this.simpleButton_ResetDatabase.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("simpleButton2.ImageOptions.SvgImage")));
            this.simpleButton_ResetDatabase.Location = new System.Drawing.Point(129, 3);
            this.simpleButton_ResetDatabase.Name = "simpleButton_ResetDatabase";
            this.simpleButton_ResetDatabase.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.simpleButton_ResetDatabase.Size = new System.Drawing.Size(120, 75);
            this.simpleButton_ResetDatabase.TabIndex = 1;
            this.simpleButton_ResetDatabase.Text = "Reset Databse";
            this.simpleButton_ResetDatabase.Click += new System.EventHandler(this.simpleButton_ResetDatabase_Click);
            // 
            // tablePanel1
            // 
            this.tablePanel1.Columns.AddRange(new DevExpress.Utils.Layout.TablePanelColumn[] {
            new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 50F),
            new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 50F)});
            this.tablePanel1.Controls.Add(this.simpleButton_OpenLogFolder);
            this.tablePanel1.Controls.Add(this.simpleButton_ResetDatabase);
            this.tablePanel1.Location = new System.Drawing.Point(44, 30);
            this.tablePanel1.Name = "tablePanel1";
            this.tablePanel1.Rows.AddRange(new DevExpress.Utils.Layout.TablePanelRow[] {
            new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 50F)});
            this.tablePanel1.Size = new System.Drawing.Size(252, 81);
            this.tablePanel1.TabIndex = 2;
            // 
            // AdminUtilitiesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(340, 145);
            this.Controls.Add(this.tablePanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.IconOptions.ShowIcon = false;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AdminUtilitiesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Maintenance Tools";
            this.Load += new System.EventHandler(this.AdminUtilitiesForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tablePanel1)).EndInit();
            this.tablePanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton simpleButton_OpenLogFolder;
        private DevExpress.XtraEditors.SimpleButton simpleButton_ResetDatabase;
        private DevExpress.Utils.Layout.TablePanel tablePanel1;
    }
}