
namespace KSPOT.Views.Concrete
{
    partial class CategoryEditForm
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
            this.tablePanel1 = new DevExpress.Utils.Layout.TablePanel();
            this.textEdit3 = new DevExpress.XtraEditors.TextEdit();
            this.flowLayoutPanel4 = new System.Windows.Forms.FlowLayoutPanel();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.flowLayoutPanel3 = new System.Windows.Forms.FlowLayoutPanel();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.labelControl8 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl7 = new DevExpress.XtraEditors.LabelControl();
            this.lookUpEdit1 = new DevExpress.XtraEditors.LookUpEdit();
            this.textEdit2 = new DevExpress.XtraEditors.TextEdit();
            this.flowLayoutPanel2 = new System.Windows.Forms.FlowLayoutPanel();
            this.simpleButton_closeForm = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButton_Save = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.tablePanel1)).BeginInit();
            this.tablePanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textEdit3.Properties)).BeginInit();
            this.flowLayoutPanel4.SuspendLayout();
            this.flowLayoutPanel3.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEdit1.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEdit2.Properties)).BeginInit();
            this.flowLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tablePanel1
            // 
            this.tablePanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tablePanel1.Columns.AddRange(new DevExpress.Utils.Layout.TablePanelColumn[] {
            new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 100F),
            new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 100F)});
            this.tablePanel1.Controls.Add(this.textEdit3);
            this.tablePanel1.Controls.Add(this.flowLayoutPanel4);
            this.tablePanel1.Controls.Add(this.flowLayoutPanel3);
            this.tablePanel1.Controls.Add(this.flowLayoutPanel1);
            this.tablePanel1.Controls.Add(this.lookUpEdit1);
            this.tablePanel1.Controls.Add(this.textEdit2);
            this.tablePanel1.Location = new System.Drawing.Point(12, 12);
            this.tablePanel1.Name = "tablePanel1";
            this.tablePanel1.Rows.AddRange(new DevExpress.Utils.Layout.TablePanelRow[] {
            new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 35F),
            new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 35F),
            new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 35F)});
            this.tablePanel1.Size = new System.Drawing.Size(326, 105);
            this.tablePanel1.TabIndex = 34;
            // 
            // textEdit3
            // 
            this.tablePanel1.SetColumn(this.textEdit3, 1);
            this.textEdit3.Location = new System.Drawing.Point(103, 76);
            this.textEdit3.Name = "textEdit3";
            this.textEdit3.Properties.MaxLength = 50;
            this.tablePanel1.SetRow(this.textEdit3, 2);
            this.textEdit3.Size = new System.Drawing.Size(220, 22);
            this.textEdit3.TabIndex = 3;
            // 
            // flowLayoutPanel4
            // 
            this.tablePanel1.SetColumn(this.flowLayoutPanel4, 0);
            this.flowLayoutPanel4.Controls.Add(this.labelControl1);
            this.flowLayoutPanel4.Location = new System.Drawing.Point(3, 75);
            this.flowLayoutPanel4.Name = "flowLayoutPanel4";
            this.tablePanel1.SetRow(this.flowLayoutPanel4, 2);
            this.flowLayoutPanel4.Size = new System.Drawing.Size(94, 25);
            this.flowLayoutPanel4.TabIndex = 45;
            // 
            // labelControl1
            // 
            this.labelControl1.Location = new System.Drawing.Point(3, 3);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(63, 15);
            this.labelControl1.TabIndex = 32;
            this.labelControl1.Text = "Description";
            // 
            // flowLayoutPanel3
            // 
            this.tablePanel1.SetColumn(this.flowLayoutPanel3, 0);
            this.flowLayoutPanel3.Controls.Add(this.labelControl2);
            this.flowLayoutPanel3.Controls.Add(this.labelControl3);
            this.flowLayoutPanel3.Location = new System.Drawing.Point(3, 40);
            this.flowLayoutPanel3.Name = "flowLayoutPanel3";
            this.tablePanel1.SetRow(this.flowLayoutPanel3, 1);
            this.flowLayoutPanel3.Size = new System.Drawing.Size(94, 25);
            this.flowLayoutPanel3.TabIndex = 44;
            // 
            // labelControl2
            // 
            this.labelControl2.Location = new System.Drawing.Point(3, 3);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(75, 15);
            this.labelControl2.TabIndex = 32;
            this.labelControl2.Text = "Classification";
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl3.Appearance.ForeColor = System.Drawing.Color.Red;
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Appearance.Options.UseForeColor = true;
            this.labelControl3.Location = new System.Drawing.Point(82, 1);
            this.labelControl3.Margin = new System.Windows.Forms.Padding(1);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(6, 19);
            this.labelControl3.TabIndex = 43;
            this.labelControl3.Text = "*";
            this.labelControl3.ToolTip = "Required Inputs";
            // 
            // flowLayoutPanel1
            // 
            this.tablePanel1.SetColumn(this.flowLayoutPanel1, 0);
            this.flowLayoutPanel1.Controls.Add(this.labelControl8);
            this.flowLayoutPanel1.Controls.Add(this.labelControl7);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(3, 5);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.tablePanel1.SetRow(this.flowLayoutPanel1, 0);
            this.flowLayoutPanel1.Size = new System.Drawing.Size(94, 25);
            this.flowLayoutPanel1.TabIndex = 43;
            // 
            // labelControl8
            // 
            this.labelControl8.Location = new System.Drawing.Point(3, 3);
            this.labelControl8.Name = "labelControl8";
            this.labelControl8.Size = new System.Drawing.Size(73, 15);
            this.labelControl8.TabIndex = 32;
            this.labelControl8.Text = "Project name";
            // 
            // labelControl7
            // 
            this.labelControl7.Appearance.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl7.Appearance.ForeColor = System.Drawing.Color.Red;
            this.labelControl7.Appearance.Options.UseFont = true;
            this.labelControl7.Appearance.Options.UseForeColor = true;
            this.labelControl7.Location = new System.Drawing.Point(80, 1);
            this.labelControl7.Margin = new System.Windows.Forms.Padding(1);
            this.labelControl7.Name = "labelControl7";
            this.labelControl7.Size = new System.Drawing.Size(6, 19);
            this.labelControl7.TabIndex = 43;
            this.labelControl7.Text = "*";
            this.labelControl7.ToolTip = "Required Inputs";
            // 
            // lookUpEdit1
            // 
            this.tablePanel1.SetColumn(this.lookUpEdit1, 1);
            this.lookUpEdit1.Location = new System.Drawing.Point(103, 6);
            this.lookUpEdit1.Name = "lookUpEdit1";
            this.lookUpEdit1.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.tablePanel1.SetRow(this.lookUpEdit1, 0);
            this.lookUpEdit1.Size = new System.Drawing.Size(220, 22);
            this.lookUpEdit1.TabIndex = 1;
            // 
            // textEdit2
            // 
            this.tablePanel1.SetColumn(this.textEdit2, 1);
            this.textEdit2.Location = new System.Drawing.Point(103, 41);
            this.textEdit2.Name = "textEdit2";
            this.textEdit2.Properties.MaxLength = 50;
            this.tablePanel1.SetRow(this.textEdit2, 1);
            this.textEdit2.Size = new System.Drawing.Size(220, 22);
            this.textEdit2.TabIndex = 2;
            this.textEdit2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textEdit2_KeyPress);
            // 
            // flowLayoutPanel2
            // 
            this.flowLayoutPanel2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayoutPanel2.Controls.Add(this.simpleButton_closeForm);
            this.flowLayoutPanel2.Controls.Add(this.simpleButton_Save);
            this.flowLayoutPanel2.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flowLayoutPanel2.Location = new System.Drawing.Point(131, 122);
            this.flowLayoutPanel2.Name = "flowLayoutPanel2";
            this.flowLayoutPanel2.Size = new System.Drawing.Size(207, 31);
            this.flowLayoutPanel2.TabIndex = 35;
            // 
            // simpleButton_closeForm
            // 
            this.simpleButton_closeForm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.simpleButton_closeForm.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter;
            this.simpleButton_closeForm.ImageOptions.ImageToTextIndent = 5;
            this.simpleButton_closeForm.Location = new System.Drawing.Point(129, 3);
            this.simpleButton_closeForm.Name = "simpleButton_closeForm";
            this.simpleButton_closeForm.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.simpleButton_closeForm.Size = new System.Drawing.Size(75, 25);
            this.simpleButton_closeForm.TabIndex = 10;
            this.simpleButton_closeForm.TabStop = false;
            this.simpleButton_closeForm.Text = "Close";
            this.simpleButton_closeForm.Click += new System.EventHandler(this.simpleButton_closeForm_Click);
            // 
            // simpleButton_Save
            // 
            this.simpleButton_Save.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.simpleButton_Save.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter;
            this.simpleButton_Save.ImageOptions.ImageToTextIndent = 8;
            this.simpleButton_Save.Location = new System.Drawing.Point(48, 3);
            this.simpleButton_Save.Name = "simpleButton_Save";
            this.simpleButton_Save.ShowFocusRectangle = DevExpress.Utils.DefaultBoolean.False;
            this.simpleButton_Save.Size = new System.Drawing.Size(75, 25);
            this.simpleButton_Save.TabIndex = 9;
            this.simpleButton_Save.TabStop = false;
            this.simpleButton_Save.Text = "Save";
            this.simpleButton_Save.Click += new System.EventHandler(this.simpleButton_Save_Click);
            // 
            // CategoryEditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(350, 165);
            this.Controls.Add(this.flowLayoutPanel2);
            this.Controls.Add(this.tablePanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.IconOptions.ShowIcon = false;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CategoryEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Edit classification";
            this.Load += new System.EventHandler(this.CategoryEditForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tablePanel1)).EndInit();
            this.tablePanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.textEdit3.Properties)).EndInit();
            this.flowLayoutPanel4.ResumeLayout(false);
            this.flowLayoutPanel4.PerformLayout();
            this.flowLayoutPanel3.ResumeLayout(false);
            this.flowLayoutPanel3.PerformLayout();
            this.flowLayoutPanel1.ResumeLayout(false);
            this.flowLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEdit1.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEdit2.Properties)).EndInit();
            this.flowLayoutPanel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private DevExpress.Utils.Layout.TablePanel tablePanel1;
        private DevExpress.XtraEditors.TextEdit textEdit2;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2;
        private DevExpress.XtraEditors.SimpleButton simpleButton_closeForm;
        private DevExpress.XtraEditors.SimpleButton simpleButton_Save;
        private DevExpress.XtraEditors.LookUpEdit lookUpEdit1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private DevExpress.XtraEditors.LabelControl labelControl8;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel3;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.TextEdit textEdit3;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel4;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LabelControl labelControl7;
    }
}