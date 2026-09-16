
namespace KSPOT_LICENSE.Views.Concrete
{
    partial class EmailView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EmailView));
            this.tablePanel1 = new DevExpress.Utils.Layout.TablePanel();
            this.Reference = new DevExpress.XtraEditors.TokenEdit();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.htmlContentControl1 = new DevExpress.XtraEditors.HtmlContentControl();
            this.Receiver = new DevExpress.XtraEditors.TokenEdit();
            this.Sender = new DevExpress.XtraEditors.TextEdit();
            this.Title = new DevExpress.XtraEditors.TextEdit();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.BtnSend = new DevExpress.XtraEditors.SimpleButton();
            this.BtnClose = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.tablePanel1)).BeginInit();
            this.tablePanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Reference.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.htmlContentControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Receiver.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Sender.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Title.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // tablePanel1
            // 
            this.tablePanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tablePanel1.Columns.AddRange(new DevExpress.Utils.Layout.TablePanelColumn[] {
            new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 5F),
            new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 55F)});
            this.tablePanel1.Controls.Add(this.Reference);
            this.tablePanel1.Controls.Add(this.labelControl4);
            this.tablePanel1.Controls.Add(this.htmlContentControl1);
            this.tablePanel1.Controls.Add(this.Receiver);
            this.tablePanel1.Controls.Add(this.Sender);
            this.tablePanel1.Controls.Add(this.Title);
            this.tablePanel1.Controls.Add(this.labelControl3);
            this.tablePanel1.Controls.Add(this.labelControl2);
            this.tablePanel1.Controls.Add(this.labelControl1);
            this.tablePanel1.Location = new System.Drawing.Point(12, 12);
            this.tablePanel1.Name = "tablePanel1";
            this.tablePanel1.Rows.AddRange(new DevExpress.Utils.Layout.TablePanelRow[] {
            new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 26F),
            new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 26F),
            new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 26F),
            new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 0F),
            new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 26F)});
            this.tablePanel1.Size = new System.Drawing.Size(760, 437);
            this.tablePanel1.TabIndex = 0;
            // 
            // Reference
            // 
            this.Reference.AllowDrop = true;
            this.tablePanel1.SetColumn(this.Reference, 1);
            this.Reference.Location = new System.Drawing.Point(0, 0);
            this.Reference.Name = "Reference";
            this.Reference.Properties.Separators.AddRange(new string[] {
            ","});
            this.Reference.Properties.ShowDropDown = false;
            this.tablePanel1.SetRow(this.Reference, 3);
            this.Reference.Size = new System.Drawing.Size(0, 22);
            this.Reference.TabIndex = 6;
            // 
            // labelControl4
            // 
            this.tablePanel1.SetColumn(this.labelControl4, 0);
            this.labelControl4.Location = new System.Drawing.Point(0, 0);
            this.labelControl4.Name = "labelControl4";
            this.tablePanel1.SetRow(this.labelControl4, 3);
            this.labelControl4.Size = new System.Drawing.Size(0, 0);
            this.labelControl4.TabIndex = 3;
            this.labelControl4.Text = "참조 :";
            // 
            // htmlContentControl1
            // 
            this.tablePanel1.SetColumn(this.htmlContentControl1, 0);
            this.tablePanel1.SetColumnSpan(this.htmlContentControl1, 2);
            this.htmlContentControl1.Cursor = System.Windows.Forms.Cursors.Default;
            this.htmlContentControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            // 
            // 
            // 
            this.htmlContentControl1.HtmlTemplate.Template = resources.GetString("htmlContentControl1.HtmlTemplate.Template");
            this.htmlContentControl1.Location = new System.Drawing.Point(3, 81);
            this.htmlContentControl1.Name = "htmlContentControl1";
            this.tablePanel1.SetRow(this.htmlContentControl1, 4);
            this.htmlContentControl1.Size = new System.Drawing.Size(754, 353);
            this.htmlContentControl1.TabIndex = 6;
            // 
            // Receiver
            // 
            this.Receiver.AllowDrop = true;
            this.tablePanel1.SetColumn(this.Receiver, 1);
            this.Receiver.Location = new System.Drawing.Point(66, 55);
            this.Receiver.Name = "Receiver";
            this.Receiver.Properties.Separators.AddRange(new string[] {
            ","});
            this.Receiver.Properties.ShowDropDown = false;
            this.tablePanel1.SetRow(this.Receiver, 2);
            this.Receiver.Size = new System.Drawing.Size(691, 22);
            this.Receiver.TabIndex = 5;
            // 
            // Sender
            // 
            this.tablePanel1.SetColumn(this.Sender, 1);
            this.Sender.EditValue = "cheminet@cheminet.kr";
            this.Sender.Location = new System.Drawing.Point(66, 29);
            this.Sender.Name = "Sender";
            this.tablePanel1.SetRow(this.Sender, 1);
            this.Sender.Size = new System.Drawing.Size(691, 22);
            this.Sender.TabIndex = 4;
            // 
            // Title
            // 
            this.tablePanel1.SetColumn(this.Title, 1);
            this.Title.Location = new System.Drawing.Point(66, 3);
            this.Title.Name = "Title";
            this.tablePanel1.SetRow(this.Title, 0);
            this.Title.Size = new System.Drawing.Size(691, 22);
            this.Title.TabIndex = 3;
            // 
            // labelControl3
            // 
            this.tablePanel1.SetColumn(this.labelControl3, 0);
            this.labelControl3.Location = new System.Drawing.Point(3, 57);
            this.labelControl3.Name = "labelControl3";
            this.tablePanel1.SetRow(this.labelControl3, 2);
            this.labelControl3.Size = new System.Drawing.Size(57, 15);
            this.labelControl3.TabIndex = 2;
            this.labelControl3.Text = "받는 사람 :";
            // 
            // labelControl2
            // 
            this.tablePanel1.SetColumn(this.labelControl2, 0);
            this.labelControl2.Location = new System.Drawing.Point(3, 32);
            this.labelControl2.Name = "labelControl2";
            this.tablePanel1.SetRow(this.labelControl2, 1);
            this.labelControl2.Size = new System.Drawing.Size(57, 15);
            this.labelControl2.TabIndex = 1;
            this.labelControl2.Text = "보낸 사람 :";
            // 
            // labelControl1
            // 
            this.tablePanel1.SetColumn(this.labelControl1, 0);
            this.labelControl1.Location = new System.Drawing.Point(3, 6);
            this.labelControl1.Name = "labelControl1";
            this.tablePanel1.SetRow(this.labelControl1, 0);
            this.labelControl1.Size = new System.Drawing.Size(30, 15);
            this.labelControl1.TabIndex = 0;
            this.labelControl1.Text = "제목 :";
            // 
            // BtnSend
            // 
            this.BtnSend.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.BtnSend.Location = new System.Drawing.Point(620, 456);
            this.BtnSend.Name = "BtnSend";
            this.BtnSend.Size = new System.Drawing.Size(75, 23);
            this.BtnSend.TabIndex = 1;
            this.BtnSend.Text = "전송";
            this.BtnSend.Click += new System.EventHandler(this.BtnSend_Click);
            // 
            // BtnClose
            // 
            this.BtnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.BtnClose.Location = new System.Drawing.Point(697, 456);
            this.BtnClose.Name = "BtnClose";
            this.BtnClose.Size = new System.Drawing.Size(75, 23);
            this.BtnClose.TabIndex = 2;
            this.BtnClose.Text = "취소";
            this.BtnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // EmailView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 491);
            this.Controls.Add(this.BtnClose);
            this.Controls.Add(this.BtnSend);
            this.Controls.Add(this.tablePanel1);
            this.IconOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("EmailView.IconOptions.SvgImage")));
            this.Name = "EmailView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "메일 전송";
            ((System.ComponentModel.ISupportInitialize)(this.tablePanel1)).EndInit();
            this.tablePanel1.ResumeLayout(false);
            this.tablePanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Reference.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.htmlContentControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Receiver.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Sender.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Title.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.Utils.Layout.TablePanel tablePanel1;
        private DevExpress.XtraEditors.TokenEdit Receiver;
        private DevExpress.XtraEditors.TextEdit Sender;
        private DevExpress.XtraEditors.TextEdit Title;
        private DevExpress.XtraEditors.HtmlContentControl htmlContentControl1;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.SimpleButton BtnSend;
        private DevExpress.XtraEditors.SimpleButton BtnClose;
        private DevExpress.XtraEditors.TokenEdit Reference;
        private DevExpress.XtraEditors.LabelControl labelControl4;
    }
}