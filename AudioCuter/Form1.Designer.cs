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

            this.SuspendLayout();

            // 
            // btnSelect
            // 
            this.btnSelect.Location = new System.Drawing.Point(620, 18);
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.Size = new System.Drawing.Size(120, 32);
            this.btnSelect.TabIndex = 0;
            this.btnSelect.Text = "選擇音檔";
            this.btnSelect.UseVisualStyleBackColor = true;
            this.btnSelect.Click +=
                new System.EventHandler(this.btnSelect_Click);

            // 
            // txtFile
            // 
            this.txtFile.Location = new System.Drawing.Point(20, 22);
            this.txtFile.Name = "txtFile";
            this.txtFile.ReadOnly = true;
            this.txtFile.Size = new System.Drawing.Size(580, 25);
            this.txtFile.TabIndex = 1;

            // 
            // lblDurationTitle
            // 
            this.lblDurationTitle.AutoSize = true;
            this.lblDurationTitle.Location = new System.Drawing.Point(20, 70);
            this.lblDurationTitle.Name = "lblDurationTitle";
            this.lblDurationTitle.Size = new System.Drawing.Size(67, 15);
            this.lblDurationTitle.TabIndex = 2;
            this.lblDurationTitle.Text = "音檔長度:";

            // 
            // lblDuration
            // 
            this.lblDuration.AutoSize = true;
            this.lblDuration.Location = new System.Drawing.Point(100, 70);
            this.lblDuration.Name = "lblDuration";
            this.lblDuration.Size = new System.Drawing.Size(67, 15);
            this.lblDuration.TabIndex = 3;
            this.lblDuration.Text = "00:00:00";

            // 
            // lblSizeTitle
            // 
            this.lblSizeTitle.AutoSize = true;
            this.lblSizeTitle.Location = new System.Drawing.Point(250, 70);
            this.lblSizeTitle.Name = "lblSizeTitle";
            this.lblSizeTitle.Size = new System.Drawing.Size(67, 15);
            this.lblSizeTitle.TabIndex = 4;
            this.lblSizeTitle.Text = "檔案大小:";

            // 
            // lblSize
            // 
            this.lblSize.AutoSize = true;
            this.lblSize.Location = new System.Drawing.Point(330, 70);
            this.lblSize.Name = "lblSize";
            this.lblSize.Size = new System.Drawing.Size(52, 15);
            this.lblSize.TabIndex = 5;
            this.lblSize.Text = "0.00 MB";

            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(20, 105);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(720, 28);
            this.progressBar1.TabIndex = 6;

            // 
            // txtLog
            // 
            this.txtLog.Location = new System.Drawing.Point(20, 150);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ScrollBars =
                System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(720, 320);
            this.txtLog.TabIndex = 7;

            // 
            // Form1
            // 
            this.AutoScaleDimensions =
                new System.Drawing.SizeF(8F, 15F);

            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Font;

            this.ClientSize =
                new System.Drawing.Size(760, 500);

            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.lblSize);
            this.Controls.Add(this.lblSizeTitle);
            this.Controls.Add(this.lblDuration);
            this.Controls.Add(this.lblDurationTitle);
            this.Controls.Add(this.txtFile);
            this.Controls.Add(this.btnSelect);

            this.Name = "Form1";
            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterScreen;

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
    }
}

