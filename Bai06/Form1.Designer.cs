namespace Bai06
{
    partial class FormCopyFolder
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
            this.groupBoxCopỳolder = new System.Windows.Forms.GroupBox();
            this.groupBoxProgression = new System.Windows.Forms.GroupBox();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusProgressStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.progressBarProgression = new System.Windows.Forms.ProgressBar();
            this.labelSourcePath = new System.Windows.Forms.Label();
            this.labelDestinationPath = new System.Windows.Forms.Label();
            this.textBoxSourcePath = new System.Windows.Forms.TextBox();
            this.textBoxDestinationPath = new System.Windows.Forms.TextBox();
            this.buttonChooseSource = new System.Windows.Forms.Button();
            this.buttonChooseDestination = new System.Windows.Forms.Button();
            this.buttonProceed = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.groupBoxCopỳolder.SuspendLayout();
            this.groupBoxProgression.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxCopỳolder
            // 
            this.groupBoxCopỳolder.Controls.Add(this.buttonProceed);
            this.groupBoxCopỳolder.Controls.Add(this.buttonChooseDestination);
            this.groupBoxCopỳolder.Controls.Add(this.buttonChooseSource);
            this.groupBoxCopỳolder.Controls.Add(this.textBoxDestinationPath);
            this.groupBoxCopỳolder.Controls.Add(this.textBoxSourcePath);
            this.groupBoxCopỳolder.Controls.Add(this.labelDestinationPath);
            this.groupBoxCopỳolder.Controls.Add(this.labelSourcePath);
            this.groupBoxCopỳolder.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxCopỳolder.ForeColor = System.Drawing.Color.Blue;
            this.groupBoxCopỳolder.Location = new System.Drawing.Point(30, 35);
            this.groupBoxCopỳolder.Name = "groupBoxCopỳolder";
            this.groupBoxCopỳolder.Size = new System.Drawing.Size(719, 235);
            this.groupBoxCopỳolder.TabIndex = 0;
            this.groupBoxCopỳolder.TabStop = false;
            this.groupBoxCopỳolder.Text = "Sao chép tập tin";
            // 
            // groupBoxProgression
            // 
            this.groupBoxProgression.Controls.Add(this.progressBarProgression);
            this.groupBoxProgression.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxProgression.ForeColor = System.Drawing.Color.Blue;
            this.groupBoxProgression.Location = new System.Drawing.Point(30, 303);
            this.groupBoxProgression.Name = "groupBoxProgression";
            this.groupBoxProgression.Size = new System.Drawing.Size(719, 84);
            this.groupBoxProgression.TabIndex = 1;
            this.groupBoxProgression.TabStop = false;
            this.groupBoxProgression.Text = "Tiến trình sao chép";
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusProgressStatus});
            this.statusStrip1.Location = new System.Drawing.Point(0, 392);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(777, 22);
            this.statusStrip1.TabIndex = 2;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusProgressStatus
            // 
            this.toolStripStatusProgressStatus.Name = "toolStripStatusProgressStatus";
            this.toolStripStatusProgressStatus.Size = new System.Drawing.Size(88, 17);
            this.toolStripStatusProgressStatus.Text = "Đang sao chép:";
            // 
            // progressBarProgression
            // 
            this.progressBarProgression.Location = new System.Drawing.Point(38, 33);
            this.progressBarProgression.Name = "progressBarProgression";
            this.progressBarProgression.Size = new System.Drawing.Size(643, 23);
            this.progressBarProgression.TabIndex = 0;
            // 
            // labelSourcePath
            // 
            this.labelSourcePath.AutoSize = true;
            this.labelSourcePath.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSourcePath.ForeColor = System.Drawing.Color.Black;
            this.labelSourcePath.Location = new System.Drawing.Point(34, 48);
            this.labelSourcePath.Name = "labelSourcePath";
            this.labelSourcePath.Size = new System.Drawing.Size(198, 20);
            this.labelSourcePath.TabIndex = 0;
            this.labelSourcePath.Text = "Đường dẫn thư mục nguồn";
            // 
            // labelDestinationPath
            // 
            this.labelDestinationPath.AutoSize = true;
            this.labelDestinationPath.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDestinationPath.ForeColor = System.Drawing.Color.Black;
            this.labelDestinationPath.Location = new System.Drawing.Point(34, 112);
            this.labelDestinationPath.Name = "labelDestinationPath";
            this.labelDestinationPath.Size = new System.Drawing.Size(182, 20);
            this.labelDestinationPath.TabIndex = 1;
            this.labelDestinationPath.Text = "Đường dẫn thư mục đích";
            // 
            // textBoxSourcePath
            // 
            this.textBoxSourcePath.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxSourcePath.Location = new System.Drawing.Point(238, 45);
            this.textBoxSourcePath.Name = "textBoxSourcePath";
            this.textBoxSourcePath.Size = new System.Drawing.Size(379, 26);
            this.textBoxSourcePath.TabIndex = 2;
            // 
            // textBoxDestinationPath
            // 
            this.textBoxDestinationPath.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxDestinationPath.Location = new System.Drawing.Point(238, 109);
            this.textBoxDestinationPath.Name = "textBoxDestinationPath";
            this.textBoxDestinationPath.Size = new System.Drawing.Size(379, 26);
            this.textBoxDestinationPath.TabIndex = 3;
            // 
            // buttonChooseSource
            // 
            this.buttonChooseSource.Location = new System.Drawing.Point(638, 48);
            this.buttonChooseSource.Name = "buttonChooseSource";
            this.buttonChooseSource.Size = new System.Drawing.Size(43, 23);
            this.buttonChooseSource.TabIndex = 4;
            this.buttonChooseSource.Text = "...";
            this.buttonChooseSource.UseVisualStyleBackColor = true;
            this.buttonChooseSource.Click += new System.EventHandler(this.buttonChooseSource_Click);
            // 
            // buttonChooseDestination
            // 
            this.buttonChooseDestination.Location = new System.Drawing.Point(638, 112);
            this.buttonChooseDestination.Name = "buttonChooseDestination";
            this.buttonChooseDestination.Size = new System.Drawing.Size(43, 23);
            this.buttonChooseDestination.TabIndex = 5;
            this.buttonChooseDestination.Text = "...";
            this.buttonChooseDestination.UseVisualStyleBackColor = true;
            this.buttonChooseDestination.Click += new System.EventHandler(this.buttonChooseDestination_Click);
            // 
            // buttonProceed
            // 
            this.buttonProceed.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonProceed.ForeColor = System.Drawing.Color.Black;
            this.buttonProceed.Location = new System.Drawing.Point(238, 179);
            this.buttonProceed.Name = "buttonProceed";
            this.buttonProceed.Size = new System.Drawing.Size(170, 30);
            this.buttonProceed.TabIndex = 6;
            this.buttonProceed.Text = "Sao chép";
            this.buttonProceed.UseVisualStyleBackColor = true;
            this.buttonProceed.Click += new System.EventHandler(this.buttonProceed_Click);
            // 
            // FormCopyFolder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(777, 414);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.groupBoxProgression);
            this.Controls.Add(this.groupBoxCopỳolder);
            this.Name = "FormCopyFolder";
            this.Text = "Sao chép tập tin";
            this.groupBoxCopỳolder.ResumeLayout(false);
            this.groupBoxCopỳolder.PerformLayout();
            this.groupBoxProgression.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxCopỳolder;
        private System.Windows.Forms.Label labelDestinationPath;
        private System.Windows.Forms.Label labelSourcePath;
        private System.Windows.Forms.GroupBox groupBoxProgression;
        private System.Windows.Forms.ProgressBar progressBarProgression;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusProgressStatus;
        private System.Windows.Forms.Button buttonProceed;
        private System.Windows.Forms.Button buttonChooseDestination;
        private System.Windows.Forms.Button buttonChooseSource;
        private System.Windows.Forms.TextBox textBoxDestinationPath;
        private System.Windows.Forms.TextBox textBoxSourcePath;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}

