namespace AudioCuter
{
    partial class Form1
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        private void InitializeComponent()
        {
            this.btnSelect = new System.Windows.Forms.Button();
            this.txtFile = new System.Windows.Forms.TextBox();
            this.lblDurationTitle = new System.Windows.Forms.Label();
            this.lblDuration = new System.Windows.Forms.Label();
            this.lblSizeTitle = new System.Windows.Forms.Label();
            this.lblSize = new System.Windows.Forms.Label();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.btnDirOpen = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnSelect
            // 
            this.btnSelect.Location = new System.Drawing.Point(465, 14);
            this.btnSelect.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.Size = new System.Drawing.Size(90, 26);
            this.btnSelect.TabIndex = 0;
            this.btnSelect.Text = "選擇音檔";
            this.btnSelect.UseVisualStyleBackColor = true;
            this.btnSelect.Click += new System.EventHandler(this.btnSelect_Click);
            // 
            // txtFile
            // 
            this.txtFile.Location = new System.Drawing.Point(15, 18);
            this.txtFile.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtFile.Name = "txtFile";
            this.txtFile.ReadOnly = true;
            this.txtFile.Size = new System.Drawing.Size(436, 22);
            this.txtFile.TabIndex = 1;
            // 
            // lblDurationTitle
            // 
            this.lblDurationTitle.AutoSize = true;
            this.lblDurationTitle.Location = new System.Drawing.Point(15, 56);
            this.lblDurationTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDurationTitle.Name = "lblDurationTitle";
            this.lblDurationTitle.Size = new System.Drawing.Size(56, 12);
            this.lblDurationTitle.TabIndex = 2;
            this.lblDurationTitle.Text = "音檔長度:";
            // 
            // lblDuration
            // 
            this.lblDuration.AutoSize = true;
            this.lblDuration.Location = new System.Drawing.Point(75, 56);
            this.lblDuration.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDuration.Name = "lblDuration";
            this.lblDuration.Size = new System.Drawing.Size(47, 12);
            this.lblDuration.TabIndex = 3;
            this.lblDuration.Text = "00:00:00";
            // 
            // lblSizeTitle
            // 
            this.lblSizeTitle.AutoSize = true;
            this.lblSizeTitle.Location = new System.Drawing.Point(188, 56);
            this.lblSizeTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSizeTitle.Name = "lblSizeTitle";
            this.lblSizeTitle.Size = new System.Drawing.Size(56, 12);
            this.lblSizeTitle.TabIndex = 4;
            this.lblSizeTitle.Text = "檔案大小:";
            // 
            // lblSize
            // 
            this.lblSize.AutoSize = true;
            this.lblSize.Location = new System.Drawing.Point(248, 56);
            this.lblSize.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSize.Name = "lblSize";
            this.lblSize.Size = new System.Drawing.Size(47, 12);
            this.lblSize.TabIndex = 5;
            this.lblSize.Text = "0.00 MB";
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(15, 84);
            this.progressBar1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(540, 22);
            this.progressBar1.TabIndex = 6;
            // 
            // txtLog
            // 
            this.txtLog.Location = new System.Drawing.Point(15, 120);
            this.txtLog.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(541, 257);
            this.txtLog.TabIndex = 7;
            // 
            // btnDirOpen
            // 
            this.btnDirOpen.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnDirOpen.Location = new System.Drawing.Point(465, 49);
            this.btnDirOpen.Margin = new System.Windows.Forms.Padding(2);
            this.btnDirOpen.Name = "btnDirOpen";
            this.btnDirOpen.Size = new System.Drawing.Size(90, 26);
            this.btnDirOpen.TabIndex = 8;
            this.btnDirOpen.Text = "開啟資料夾";
            this.btnDirOpen.UseVisualStyleBackColor = true;
            this.btnDirOpen.Click += new System.EventHandler(this.btnDirOpen_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(570, 400);
            this.Controls.Add(this.btnDirOpen);
            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.lblSize);
            this.Controls.Add(this.lblSizeTitle);
            this.Controls.Add(this.lblDuration);
            this.Controls.Add(this.lblDurationTitle);
            this.Controls.Add(this.txtFile);
            this.Controls.Add(this.btnSelect);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "音檔自動切割工具";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSelect;
        private System.Windows.Forms.TextBox txtFile;
        private System.Windows.Forms.Label lblDurationTitle;
        private System.Windows.Forms.Label lblDuration;
        private System.Windows.Forms.Label lblSizeTitle;
        private System.Windows.Forms.Label lblSize;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.Button btnDirOpen;
    }
}

