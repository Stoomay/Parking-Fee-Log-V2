
namespace Park_Go
{
    partial class UpdateForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.pnlPlate = new System.Windows.Forms.Panel();
            this.tbPlateNo = new System.Windows.Forms.TextBox();
            this.pnlTimeIn = new System.Windows.Forms.Panel();
            this.lblTimeOut = new System.Windows.Forms.Label();
            this.tbHourOut = new System.Windows.Forms.TextBox();
            this.lblColonOut = new System.Windows.Forms.Label();
            this.tbMinuteOut = new System.Windows.Forms.TextBox();
            this.cbPeriodOut = new System.Windows.Forms.ComboBox();
            this.pnlTimeOut = new System.Windows.Forms.Panel();
            this.lblTimeOutDate = new System.Windows.Forms.Label();
            this.tbMonthOut = new System.Windows.Forms.TextBox();
            this.lblSlash1 = new System.Windows.Forms.Label();
            this.tbDayOut = new System.Windows.Forms.TextBox();
            this.lblSlash2 = new System.Windows.Forms.Label();
            this.tbYearOut = new System.Windows.Forms.TextBox();
            this.panelOutput = new System.Windows.Forms.Panel();
            this.Output = new System.Windows.Forms.Label();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.pnlPlate.SuspendLayout();
            this.pnlTimeIn.SuspendLayout();
            this.pnlTimeOut.SuspendLayout();
            this.panelOutput.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Sylfaen", 9.75F);
            this.label2.Location = new System.Drawing.Point(31, 36);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 18);
            this.label2.TabIndex = 8;
            this.label2.Text = "Parking Fee Log";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Font = new System.Drawing.Font("Georgia", 21.75F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(150, 40);
            this.label1.TabIndex = 7;
            this.label1.Text = "Park&Go";
            this.label1.UseCompatibleTextRendering = true;
            this.label1.UseMnemonic = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Sylfaen", 20.25F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(108, 63);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(158, 70);
            this.label3.TabIndex = 13;
            this.label3.Text = "Parking Fee\r\n   Time-Out";
            // 
            // pnlPlate
            // 
            this.pnlPlate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.pnlPlate.Controls.Add(this.tbPlateNo);
            this.pnlPlate.Location = new System.Drawing.Point(105, 145);
            this.pnlPlate.Name = "pnlPlate";
            this.pnlPlate.Size = new System.Drawing.Size(161, 41);
            this.pnlPlate.TabIndex = 23;
            // 
            // tbPlateNo
            // 
            this.tbPlateNo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.tbPlateNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbPlateNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbPlateNo.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.tbPlateNo.ForeColor = System.Drawing.Color.Black;
            this.tbPlateNo.Location = new System.Drawing.Point(26, 6);
            this.tbPlateNo.MaxLength = 12;
            this.tbPlateNo.Multiline = true;
            this.tbPlateNo.Name = "tbPlateNo";
            this.tbPlateNo.ReadOnly = true;
            this.tbPlateNo.Size = new System.Drawing.Size(113, 32);
            this.tbPlateNo.TabIndex = 0;
            this.tbPlateNo.Tag = "PLATE NO.";
            this.tbPlateNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // pnlTimeIn
            // 
            this.pnlTimeIn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.pnlTimeIn.Controls.Add(this.lblTimeOut);
            this.pnlTimeIn.Controls.Add(this.tbHourOut);
            this.pnlTimeIn.Controls.Add(this.lblColonOut);
            this.pnlTimeIn.Controls.Add(this.tbMinuteOut);
            this.pnlTimeIn.Controls.Add(this.cbPeriodOut);
            this.pnlTimeIn.Location = new System.Drawing.Point(25, 200);
            this.pnlTimeIn.Name = "pnlTimeIn";
            this.pnlTimeIn.Size = new System.Drawing.Size(326, 48);
            this.pnlTimeIn.TabIndex = 24;
            // 
            // lblTimeOut
            // 
            this.lblTimeOut.AutoSize = true;
            this.lblTimeOut.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTimeOut.Location = new System.Drawing.Point(10, 14);
            this.lblTimeOut.Name = "lblTimeOut";
            this.lblTimeOut.Size = new System.Drawing.Size(68, 19);
            this.lblTimeOut.TabIndex = 0;
            this.lblTimeOut.Text = "Time-Out";
            // 
            // tbHourOut
            // 
            this.tbHourOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.tbHourOut.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbHourOut.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.tbHourOut.Location = new System.Drawing.Point(145, 12);
            this.tbHourOut.MaxLength = 2;
            this.tbHourOut.Name = "tbHourOut";
            this.tbHourOut.Size = new System.Drawing.Size(30, 24);
            this.tbHourOut.TabIndex = 3;
            this.tbHourOut.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblColonOut
            // 
            this.lblColonOut.AutoSize = true;
            this.lblColonOut.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.lblColonOut.Location = new System.Drawing.Point(176, 10);
            this.lblColonOut.Name = "lblColonOut";
            this.lblColonOut.Size = new System.Drawing.Size(16, 25);
            this.lblColonOut.TabIndex = 2;
            this.lblColonOut.Text = ":";
            // 
            // tbMinuteOut
            // 
            this.tbMinuteOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.tbMinuteOut.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbMinuteOut.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.tbMinuteOut.Location = new System.Drawing.Point(194, 12);
            this.tbMinuteOut.MaxLength = 2;
            this.tbMinuteOut.Name = "tbMinuteOut";
            this.tbMinuteOut.Size = new System.Drawing.Size(30, 24);
            this.tbMinuteOut.TabIndex = 4;
            this.tbMinuteOut.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // cbPeriodOut
            // 
            this.cbPeriodOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.cbPeriodOut.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPeriodOut.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cbPeriodOut.FormattingEnabled = true;
            this.cbPeriodOut.Items.AddRange(new object[] {
            "AM",
            "PM"});
            this.cbPeriodOut.Location = new System.Drawing.Point(236, 12);
            this.cbPeriodOut.Name = "cbPeriodOut";
            this.cbPeriodOut.Size = new System.Drawing.Size(55, 23);
            this.cbPeriodOut.TabIndex = 5;
            // 
            // pnlTimeOut
            // 
            this.pnlTimeOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.pnlTimeOut.Controls.Add(this.lblTimeOutDate);
            this.pnlTimeOut.Controls.Add(this.tbMonthOut);
            this.pnlTimeOut.Controls.Add(this.lblSlash1);
            this.pnlTimeOut.Controls.Add(this.tbDayOut);
            this.pnlTimeOut.Controls.Add(this.lblSlash2);
            this.pnlTimeOut.Controls.Add(this.tbYearOut);
            this.pnlTimeOut.Location = new System.Drawing.Point(25, 271);
            this.pnlTimeOut.Name = "pnlTimeOut";
            this.pnlTimeOut.Size = new System.Drawing.Size(326, 48);
            this.pnlTimeOut.TabIndex = 25;
            // 
            // lblTimeOutDate
            // 
            this.lblTimeOutDate.AutoSize = true;
            this.lblTimeOutDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTimeOutDate.Location = new System.Drawing.Point(10, 14);
            this.lblTimeOutDate.Name = "lblTimeOutDate";
            this.lblTimeOutDate.Size = new System.Drawing.Size(101, 19);
            this.lblTimeOutDate.TabIndex = 0;
            this.lblTimeOutDate.Text = "Time-Out Date";
            // 
            // tbMonthOut
            // 
            this.tbMonthOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.tbMonthOut.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbMonthOut.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.tbMonthOut.Location = new System.Drawing.Point(145, 12);
            this.tbMonthOut.MaxLength = 2;
            this.tbMonthOut.Name = "tbMonthOut";
            this.tbMonthOut.Size = new System.Drawing.Size(30, 24);
            this.tbMonthOut.TabIndex = 0;
            this.tbMonthOut.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblSlash1
            // 
            this.lblSlash1.AutoSize = true;
            this.lblSlash1.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.lblSlash1.Location = new System.Drawing.Point(176, 10);
            this.lblSlash1.Name = "lblSlash1";
            this.lblSlash1.Size = new System.Drawing.Size(19, 25);
            this.lblSlash1.TabIndex = 2;
            this.lblSlash1.Text = "/";
            // 
            // tbDayOut
            // 
            this.tbDayOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.tbDayOut.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbDayOut.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.tbDayOut.Location = new System.Drawing.Point(194, 12);
            this.tbDayOut.MaxLength = 2;
            this.tbDayOut.Name = "tbDayOut";
            this.tbDayOut.Size = new System.Drawing.Size(30, 24);
            this.tbDayOut.TabIndex = 1;
            this.tbDayOut.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblSlash2
            // 
            this.lblSlash2.AutoSize = true;
            this.lblSlash2.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.lblSlash2.Location = new System.Drawing.Point(225, 10);
            this.lblSlash2.Name = "lblSlash2";
            this.lblSlash2.Size = new System.Drawing.Size(19, 25);
            this.lblSlash2.TabIndex = 4;
            this.lblSlash2.Text = "/";
            // 
            // tbYearOut
            // 
            this.tbYearOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.tbYearOut.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbYearOut.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.tbYearOut.Location = new System.Drawing.Point(243, 12);
            this.tbYearOut.MaxLength = 4;
            this.tbYearOut.Name = "tbYearOut";
            this.tbYearOut.Size = new System.Drawing.Size(55, 24);
            this.tbYearOut.TabIndex = 2;
            this.tbYearOut.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // panelOutput
            // 
            this.panelOutput.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.panelOutput.Controls.Add(this.Output);
            this.panelOutput.Location = new System.Drawing.Point(25, 347);
            this.panelOutput.Name = "panelOutput";
            this.panelOutput.Size = new System.Drawing.Size(176, 53);
            this.panelOutput.TabIndex = 27;
            // 
            // Output
            // 
            this.Output.AutoSize = true;
            this.Output.BackColor = System.Drawing.Color.Transparent;
            this.Output.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.Output.ForeColor = System.Drawing.Color.Black;
            this.Output.Location = new System.Drawing.Point(12, 8);
            this.Output.Name = "Output";
            this.Output.Size = new System.Drawing.Size(144, 19);
            this.Output.TabIndex = 0;
            this.Output.Text = "Ready for check-out";
            this.Output.Click += new System.EventHandler(this.Output_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(119)))), ((int)(((byte)(34)))));
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 18F);
            this.btnUpdate.ForeColor = System.Drawing.Color.Black;
            this.btnUpdate.Location = new System.Drawing.Point(225, 348);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(126, 52);
            this.btnUpdate.TabIndex = 6;
            this.btnUpdate.Text = "Time-Out";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // UpdateForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.ClientSize = new System.Drawing.Size(379, 424);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.panelOutput);
            this.Controls.Add(this.pnlTimeOut);
            this.Controls.Add(this.pnlTimeIn);
            this.Controls.Add(this.pnlPlate);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "UpdateForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Park&Go - Time-Out";
            this.Load += new System.EventHandler(this.UpdateForm_Load);
            this.Shown += new System.EventHandler(this.UpdateForm_Shown);
            this.Click += new System.EventHandler(this.UpdateForm_Click);
            this.pnlPlate.ResumeLayout(false);
            this.pnlPlate.PerformLayout();
            this.pnlTimeIn.ResumeLayout(false);
            this.pnlTimeIn.PerformLayout();
            this.pnlTimeOut.ResumeLayout(false);
            this.pnlTimeOut.PerformLayout();
            this.panelOutput.ResumeLayout(false);
            this.panelOutput.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;

        private System.Windows.Forms.Panel pnlPlate;
        private System.Windows.Forms.Panel pnlTimeIn;
        private System.Windows.Forms.Panel pnlTimeOut;
        private System.Windows.Forms.Panel panelOutput;

        private System.Windows.Forms.TextBox tbPlateNo;

        private System.Windows.Forms.Label lblTimeOut;
        private System.Windows.Forms.TextBox tbHourOut;
        private System.Windows.Forms.Label lblColonOut;
        private System.Windows.Forms.TextBox tbMinuteOut;
        private System.Windows.Forms.ComboBox cbPeriodOut;

        private System.Windows.Forms.Label lblTimeOutDate;
        private System.Windows.Forms.TextBox tbMonthOut;
        private System.Windows.Forms.Label lblSlash1;
        private System.Windows.Forms.TextBox tbDayOut;
        private System.Windows.Forms.Label lblSlash2;
        private System.Windows.Forms.TextBox tbYearOut;

        private System.Windows.Forms.Label Output;
        private System.Windows.Forms.Button btnUpdate;
    }
}
