
using System.Drawing.Drawing2D;

namespace Park_Go
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.lblLogo = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlPlate = new System.Windows.Forms.Panel();
            this.tbPlateNo = new System.Windows.Forms.TextBox();
            this.pnlVehicle = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.flowLayoutPanel2 = new System.Windows.Forms.FlowLayoutPanel();
            this.cbVehicle = new System.Windows.Forms.ComboBox();
            this.pnlTimeIn = new System.Windows.Forms.Panel();
            this.tbMinuteIn = new System.Windows.Forms.TextBox();
            this.cbPerionIn = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTimeIn = new System.Windows.Forms.Label();
            this.tbHourIn = new System.Windows.Forms.TextBox();
            this.lblColonIn = new System.Windows.Forms.Label();
            this.pnlTimeOut = new System.Windows.Forms.Panel();
            this.lblTimeInDate = new System.Windows.Forms.Label();
            this.tbMonthIn = new System.Windows.Forms.TextBox();
            this.lblDateSlash1 = new System.Windows.Forms.Label();
            this.tbDayIn = new System.Windows.Forms.TextBox();
            this.lblDateSlash2 = new System.Windows.Forms.Label();
            this.tbYearIn = new System.Windows.Forms.TextBox();
            this.panelOutput = new System.Windows.Forms.Panel();
            this.Output = new System.Windows.Forms.Label();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.pnlSearch = new System.Windows.Forms.Panel();
            this.tbSearch = new System.Windows.Forms.TextBox();
            this.pnlGrid = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.colPlate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVehicle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHours = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFee = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTimeIn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTimeOut = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnPrntReceipt = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.panel6 = new System.Windows.Forms.Panel();
            this.panel10 = new System.Windows.Forms.Panel();
            this.panel11 = new System.Windows.Forms.Panel();
            this.panel13 = new System.Windows.Forms.Panel();
            this.panel14 = new System.Windows.Forms.Panel();
            this.pnlPlate.SuspendLayout();
            this.pnlVehicle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel4.SuspendLayout();
            this.pnlTimeIn.SuspendLayout();
            this.pnlTimeOut.SuspendLayout();
            this.panelOutput.SuspendLayout();
            this.pnlSearch.SuspendLayout();
            this.pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblLogo
            // 
            this.lblLogo.AutoSize = true;
            this.lblLogo.BackColor = System.Drawing.Color.Transparent;
            this.lblLogo.Font = new System.Drawing.Font("Georgia", 34F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.Black;
            this.lblLogo.Location = new System.Drawing.Point(80, 24);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(238, 53);
            this.lblLogo.TabIndex = 20;
            this.lblLogo.Text = "Park&Go";
            this.lblLogo.UseMnemonic = false;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Georgia", 13F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.Black;
            this.lblSubtitle.Location = new System.Drawing.Point(120, 84);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(139, 21);
            this.lblSubtitle.TabIndex = 21;
            this.lblSubtitle.Text = "Parking Fee Log";
            this.lblSubtitle.UseMnemonic = false;
            // 
            // pnlPlate
            // 
            this.pnlPlate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.pnlPlate.Controls.Add(this.tbPlateNo);
            this.pnlPlate.Location = new System.Drawing.Point(76, 171);
            this.pnlPlate.Name = "pnlPlate";
            this.pnlPlate.Size = new System.Drawing.Size(451, 55);
            this.pnlPlate.TabIndex = 22;
            // 
            // tbPlateNo
            // 
            this.tbPlateNo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.tbPlateNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbPlateNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.tbPlateNo.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.tbPlateNo.ForeColor = System.Drawing.Color.Black;
            this.tbPlateNo.Location = new System.Drawing.Point(26, 12);
            this.tbPlateNo.MaxLength = 12;
            this.tbPlateNo.Name = "tbPlateNo";
            this.tbPlateNo.Size = new System.Drawing.Size(400, 29);
            this.tbPlateNo.TabIndex = 0;
            this.tbPlateNo.Tag = "PLATE NO.";
            this.tbPlateNo.Text = "PLATE NO.";
            this.tbPlateNo.Enter += new System.EventHandler(this.TextBox_Enter);
            this.tbPlateNo.Leave += new System.EventHandler(this.TextBox_Leave);
            // 
            // pnlVehicle
            // 
            this.pnlVehicle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.pnlVehicle.Controls.Add(this.pictureBox1);
            this.pnlVehicle.Controls.Add(this.panel4);
            this.pnlVehicle.Controls.Add(this.panel3);
            this.pnlVehicle.Controls.Add(this.flowLayoutPanel2);
            this.pnlVehicle.Controls.Add(this.cbVehicle);
            this.pnlVehicle.Location = new System.Drawing.Point(75, 261);
            this.pnlVehicle.Name = "pnlVehicle";
            this.pnlVehicle.Size = new System.Drawing.Size(451, 55);
            this.pnlVehicle.TabIndex = 23;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(400, 14);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(39, 38);
            this.pictureBox1.TabIndex = 31;
            this.pictureBox1.TabStop = false;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.panel5);
            this.panel4.Location = new System.Drawing.Point(9, 6);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(21, 42);
            this.panel4.TabIndex = 30;
            // 
            // panel5
            // 
            this.panel5.Location = new System.Drawing.Point(13, 35);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(385, 11);
            this.panel5.TabIndex = 29;
            // 
            // panel3
            // 
            this.panel3.Location = new System.Drawing.Point(26, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(413, 16);
            this.panel3.TabIndex = 29;
            // 
            // flowLayoutPanel2
            // 
            this.flowLayoutPanel2.Location = new System.Drawing.Point(433, 6);
            this.flowLayoutPanel2.Name = "flowLayoutPanel2";
            this.flowLayoutPanel2.Size = new System.Drawing.Size(52, 46);
            this.flowLayoutPanel2.TabIndex = 1;
            // 
            // cbVehicle
            // 
            this.cbVehicle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.cbVehicle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbVehicle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbVehicle.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.cbVehicle.ForeColor = System.Drawing.Color.Black;
            this.cbVehicle.FormattingEnabled = true;
            this.cbVehicle.Items.AddRange(new object[] {
            "Motorcycle",
            "Car",
            "Van",
            "Truck"});
            this.cbVehicle.Location = new System.Drawing.Point(26, 10);
            this.cbVehicle.Name = "cbVehicle";
            this.cbVehicle.Size = new System.Drawing.Size(425, 38);
            this.cbVehicle.TabIndex = 1;
            // 
            // pnlTimeIn
            // 
            this.pnlTimeIn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.pnlTimeIn.Controls.Add(this.tbMinuteIn);
            this.pnlTimeIn.Controls.Add(this.cbPerionIn);
            this.pnlTimeIn.Controls.Add(this.panel1);
            this.pnlTimeIn.Controls.Add(this.lblTimeIn);
            this.pnlTimeIn.Controls.Add(this.tbHourIn);
            this.pnlTimeIn.Controls.Add(this.lblColonIn);
            this.pnlTimeIn.Location = new System.Drawing.Point(77, 357);
            this.pnlTimeIn.Name = "pnlTimeIn";
            this.pnlTimeIn.Size = new System.Drawing.Size(451, 55);
            this.pnlTimeIn.TabIndex = 24;
            // 
            // tbMinuteIn
            // 
            this.tbMinuteIn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.tbMinuteIn.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbMinuteIn.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.tbMinuteIn.ForeColor = System.Drawing.Color.Black;
            this.tbMinuteIn.Location = new System.Drawing.Point(154, 12);
            this.tbMinuteIn.MaxLength = 2;
            this.tbMinuteIn.Name = "tbMinuteIn";
            this.tbMinuteIn.Size = new System.Drawing.Size(38, 29);
            this.tbMinuteIn.TabIndex = 7;
            this.tbMinuteIn.Text = "00";
            this.tbMinuteIn.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // cbPerionIn
            // 
            this.cbPerionIn.AutoSize = true;
            this.cbPerionIn.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.cbPerionIn.Location = new System.Drawing.Point(198, 15);
            this.cbPerionIn.Name = "cbPerionIn";
            this.cbPerionIn.Size = new System.Drawing.Size(41, 25);
            this.cbPerionIn.TabIndex = 5;
            this.cbPerionIn.Text = "AM";
            this.cbPerionIn.Click += new System.EventHandler(this.label1_Click);
            // 
            // panel1
            // 
            this.panel1.Location = new System.Drawing.Point(508, 95);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(27, 39);
            this.panel1.TabIndex = 4;
            // 
            // lblTimeIn
            // 
            this.lblTimeIn.AutoSize = true;
            this.lblTimeIn.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblTimeIn.ForeColor = System.Drawing.Color.Black;
            this.lblTimeIn.Location = new System.Drawing.Point(20, 15);
            this.lblTimeIn.Name = "lblTimeIn";
            this.lblTimeIn.Size = new System.Drawing.Size(77, 25);
            this.lblTimeIn.TabIndex = 0;
            this.lblTimeIn.Text = "Time-In";
            // 
            // tbHourIn
            // 
            this.tbHourIn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.tbHourIn.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbHourIn.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.tbHourIn.ForeColor = System.Drawing.Color.Black;
            this.tbHourIn.Location = new System.Drawing.Point(102, 12);
            this.tbHourIn.MaxLength = 2;
            this.tbHourIn.Name = "tbHourIn";
            this.tbHourIn.Size = new System.Drawing.Size(38, 29);
            this.tbHourIn.TabIndex = 1;
            this.tbHourIn.Text = "12";
            this.tbHourIn.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblColonIn
            // 
            this.lblColonIn.AutoSize = true;
            this.lblColonIn.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.lblColonIn.ForeColor = System.Drawing.Color.Black;
            this.lblColonIn.Location = new System.Drawing.Point(139, 11);
            this.lblColonIn.Name = "lblColonIn";
            this.lblColonIn.Size = new System.Drawing.Size(18, 30);
            this.lblColonIn.TabIndex = 2;
            this.lblColonIn.Text = ":";
            // 
            // pnlTimeOut
            // 
            this.pnlTimeOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.pnlTimeOut.Controls.Add(this.lblTimeInDate);
            this.pnlTimeOut.Controls.Add(this.tbMonthIn);
            this.pnlTimeOut.Controls.Add(this.lblDateSlash1);
            this.pnlTimeOut.Controls.Add(this.tbDayIn);
            this.pnlTimeOut.Controls.Add(this.lblDateSlash2);
            this.pnlTimeOut.Controls.Add(this.tbYearIn);
            this.pnlTimeOut.Location = new System.Drawing.Point(76, 442);
            this.pnlTimeOut.Name = "pnlTimeOut";
            this.pnlTimeOut.Size = new System.Drawing.Size(451, 55);
            this.pnlTimeOut.TabIndex = 25;
            // 
            // lblTimeInDate
            // 
            this.lblTimeInDate.AutoSize = true;
            this.lblTimeInDate.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblTimeInDate.ForeColor = System.Drawing.Color.Black;
            this.lblTimeInDate.Location = new System.Drawing.Point(20, 15);
            this.lblTimeInDate.Name = "lblTimeInDate";
            this.lblTimeInDate.Size = new System.Drawing.Size(121, 25);
            this.lblTimeInDate.TabIndex = 0;
            this.lblTimeInDate.Text = "Time-In Date";
            // 
            // tbMonthIn
            // 
            this.tbMonthIn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.tbMonthIn.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbMonthIn.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.tbMonthIn.ForeColor = System.Drawing.Color.Black;
            this.tbMonthIn.Location = new System.Drawing.Point(145, 12);
            this.tbMonthIn.MaxLength = 2;
            this.tbMonthIn.Name = "tbMonthIn";
            this.tbMonthIn.Size = new System.Drawing.Size(38, 29);
            this.tbMonthIn.TabIndex = 4;
            this.tbMonthIn.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblDateSlash1
            // 
            this.lblDateSlash1.AutoSize = true;
            this.lblDateSlash1.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.lblDateSlash1.ForeColor = System.Drawing.Color.Black;
            this.lblDateSlash1.Location = new System.Drawing.Point(184, 10);
            this.lblDateSlash1.Name = "lblDateSlash1";
            this.lblDateSlash1.Size = new System.Drawing.Size(22, 30);
            this.lblDateSlash1.TabIndex = 5;
            this.lblDateSlash1.Text = "/";
            // 
            // tbDayIn
            // 
            this.tbDayIn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.tbDayIn.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbDayIn.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.tbDayIn.ForeColor = System.Drawing.Color.Black;
            this.tbDayIn.Location = new System.Drawing.Point(204, 12);
            this.tbDayIn.MaxLength = 2;
            this.tbDayIn.Name = "tbDayIn";
            this.tbDayIn.Size = new System.Drawing.Size(38, 29);
            this.tbDayIn.TabIndex = 5;
            this.tbDayIn.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblDateSlash2
            // 
            this.lblDateSlash2.AutoSize = true;
            this.lblDateSlash2.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.lblDateSlash2.ForeColor = System.Drawing.Color.Black;
            this.lblDateSlash2.Location = new System.Drawing.Point(243, 10);
            this.lblDateSlash2.Name = "lblDateSlash2";
            this.lblDateSlash2.Size = new System.Drawing.Size(22, 30);
            this.lblDateSlash2.TabIndex = 6;
            this.lblDateSlash2.Text = "/";
            // 
            // tbYearIn
            // 
            this.tbYearIn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.tbYearIn.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbYearIn.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.tbYearIn.ForeColor = System.Drawing.Color.Black;
            this.tbYearIn.Location = new System.Drawing.Point(263, 12);
            this.tbYearIn.MaxLength = 4;
            this.tbYearIn.Name = "tbYearIn";
            this.tbYearIn.Size = new System.Drawing.Size(58, 29);
            this.tbYearIn.TabIndex = 6;
            this.tbYearIn.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // panelOutput
            // 
            this.panelOutput.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(181)))), ((int)(((byte)(181)))));
            this.panelOutput.Controls.Add(this.Output);
            this.panelOutput.Location = new System.Drawing.Point(236, 677);
            this.panelOutput.Name = "panelOutput";
            this.panelOutput.Size = new System.Drawing.Size(194, 79);
            this.panelOutput.TabIndex = 26;
            this.panelOutput.Visible = false;
            // 
            // Output
            // 
            this.Output.BackColor = System.Drawing.Color.Transparent;
            this.Output.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Output.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.Output.ForeColor = System.Drawing.Color.Black;
            this.Output.Location = new System.Drawing.Point(0, 0);
            this.Output.Name = "Output";
            this.Output.Size = new System.Drawing.Size(194, 79);
            this.Output.TabIndex = 0;
            this.Output.Text = "  0 hours \r\nFee: ₱0.00";
            this.Output.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.Output.UseMnemonic = false;
            this.Output.Visible = false;
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(151)))), ((int)(((byte)(184)))));
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 18F);
            this.btnClear.ForeColor = System.Drawing.Color.Black;
            this.btnClear.Location = new System.Drawing.Point(285, 550);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(114, 79);
            this.btnClear.TabIndex = 7;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(122)))), ((int)(((byte)(0)))));
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 18F);
            this.btnAdd.ForeColor = System.Drawing.Color.Black;
            this.btnAdd.Location = new System.Drawing.Point(415, 550);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(114, 79);
            this.btnAdd.TabIndex = 8;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // pnlSearch
            // 
            this.pnlSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.pnlSearch.Controls.Add(this.tbSearch);
            this.pnlSearch.Location = new System.Drawing.Point(819, 103);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Size = new System.Drawing.Size(346, 56);
            this.pnlSearch.TabIndex = 27;
            // 
            // tbSearch
            // 
            this.tbSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.tbSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbSearch.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.tbSearch.ForeColor = System.Drawing.Color.Black;
            this.tbSearch.Location = new System.Drawing.Point(12, 13);
            this.tbSearch.Name = "tbSearch";
            this.tbSearch.Size = new System.Drawing.Size(322, 29);
            this.tbSearch.TabIndex = 9;
            this.tbSearch.Tag = "Search by Plate No.";
            this.tbSearch.Text = "Search by Plate No.";
            this.tbSearch.TextChanged += new System.EventHandler(this.tbSearch_TextChanged);
            this.tbSearch.Enter += new System.EventHandler(this.TextBox_Enter);
            this.tbSearch.Leave += new System.EventHandler(this.TextBox_Leave);
            // 
            // pnlGrid
            // 
            this.pnlGrid.BackColor = System.Drawing.Color.White;
            this.pnlGrid.Controls.Add(this.dataGridView1);
            this.pnlGrid.Location = new System.Drawing.Point(633, 166);
            this.pnlGrid.Name = "pnlGrid";
            this.pnlGrid.Size = new System.Drawing.Size(532, 461);
            this.pnlGrid.TabIndex = 28;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeColumns = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 11F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dataGridView1.ColumnHeadersHeight = 84;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPlate,
            this.colVehicle,
            this.colHours,
            this.colFee,
            this.colStatus,
            this.colTimeIn,
            this.colTimeOut});
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 11F);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle6;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowTemplate.Height = 40;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(532, 461);
            this.dataGridView1.TabIndex = 10;
            // 
            // colPlate
            // 
            this.colPlate.FillWeight = 30.45685F;
            this.colPlate.HeaderText = "Plate No.";
            this.colPlate.Name = "colPlate";
            this.colPlate.ReadOnly = true;
            this.colPlate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colVehicle
            // 
            this.colVehicle.FillWeight = 30.45685F;
            this.colVehicle.HeaderText = "Vehicle";
            this.colVehicle.Name = "colVehicle";
            this.colVehicle.ReadOnly = true;
            this.colVehicle.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colHours
            // 
            this.colHours.FillWeight = 30.45685F;
            this.colHours.HeaderText = "Hour/s";
            this.colHours.Name = "colHours";
            this.colHours.ReadOnly = true;
            this.colHours.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colFee
            // 
            this.colFee.FillWeight = 30.45685F;
            this.colFee.HeaderText = "Fee";
            this.colFee.Name = "colFee";
            this.colFee.ReadOnly = true;
            this.colFee.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colStatus
            // 
            this.colStatus.FillWeight = 30.45685F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            this.colStatus.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colTimeIn
            // 
            this.colTimeIn.HeaderText = "Time-In";
            this.colTimeIn.Name = "colTimeIn";
            this.colTimeIn.ReadOnly = true;
            this.colTimeIn.Visible = false;
            // 
            // colTimeOut
            // 
            this.colTimeOut.HeaderText = "Time-Out";
            this.colTimeOut.Name = "colTimeOut";
            this.colTimeOut.ReadOnly = true;
            this.colTimeOut.Visible = false;
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(24)))), ((int)(((byte)(24)))));
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 18F);
            this.btnDelete.ForeColor = System.Drawing.Color.Black;
            this.btnDelete.Location = new System.Drawing.Point(1206, 166);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(126, 79);
            this.btnDelete.TabIndex = 11;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(119)))), ((int)(((byte)(34)))));
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 18F);
            this.btnUpdate.ForeColor = System.Drawing.Color.Black;
            this.btnUpdate.Location = new System.Drawing.Point(1206, 264);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(126, 76);
            this.btnUpdate.TabIndex = 12;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(1067, 633);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(98, 29);
            this.button1.TabIndex = 13;
            this.button1.Text = "Temp Button";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Visible = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(53)))), ((int)(((byte)(53)))));
            this.btnExport.FlatAppearance.BorderSize = 0;
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 18F);
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Location = new System.Drawing.Point(1206, 360);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(126, 78);
            this.btnExport.TabIndex = 14;
            this.btnExport.Text = "Export";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // btnPrntReceipt
            // 
            this.btnPrntReceipt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(53)))), ((int)(((byte)(53)))));
            this.btnPrntReceipt.FlatAppearance.BorderSize = 0;
            this.btnPrntReceipt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrntReceipt.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.btnPrntReceipt.ForeColor = System.Drawing.Color.White;
            this.btnPrntReceipt.Location = new System.Drawing.Point(1206, 460);
            this.btnPrntReceipt.Name = "btnPrntReceipt";
            this.btnPrntReceipt.Size = new System.Drawing.Size(126, 78);
            this.btnPrntReceipt.TabIndex = 15;
            this.btnPrntReceipt.Text = "Print Receipt";
            this.btnPrntReceipt.UseVisualStyleBackColor = false;
            this.btnPrntReceipt.Click += new System.EventHandler(this.btnCheckOut_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.flowLayoutPanel1);
            this.panel2.Location = new System.Drawing.Point(415, 67);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(67, 78);
            this.panel2.TabIndex = 5;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Location = new System.Drawing.Point(3, 18);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(200, 100);
            this.flowLayoutPanel1.TabIndex = 0;
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.panel6.Location = new System.Drawing.Point(100, 302);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(414, 14);
            this.panel6.TabIndex = 29;
            // 
            // panel10
            // 
            this.panel10.Location = new System.Drawing.Point(7, 31);
            this.panel10.Name = "panel10";
            this.panel10.Size = new System.Drawing.Size(40, 12);
            this.panel10.TabIndex = 30;
            // 
            // panel11
            // 
            this.panel11.Location = new System.Drawing.Point(7, 28);
            this.panel11.Name = "panel11";
            this.panel11.Size = new System.Drawing.Size(90, 12);
            this.panel11.TabIndex = 30;
            // 
            // panel13
            // 
            this.panel13.Location = new System.Drawing.Point(7, 28);
            this.panel13.Name = "panel13";
            this.panel13.Size = new System.Drawing.Size(90, 12);
            this.panel13.TabIndex = 30;
            // 
            // panel14
            // 
            this.panel14.Location = new System.Drawing.Point(7, 31);
            this.panel14.Name = "panel14";
            this.panel14.Size = new System.Drawing.Size(40, 12);
            this.panel14.TabIndex = 30;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.ClientSize = new System.Drawing.Size(1366, 768);
            this.Controls.Add(this.panel6);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.btnPrntReceipt);
            this.Controls.Add(this.lblLogo);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.pnlPlate);
            this.Controls.Add(this.pnlVehicle);
            this.Controls.Add(this.pnlTimeIn);
            this.Controls.Add(this.pnlTimeOut);
            this.Controls.Add(this.panelOutput);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.pnlSearch);
            this.Controls.Add(this.pnlGrid);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.button1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Park&Go - Parking Fee Log";
            this.Shown += new System.EventHandler(this.Form1_Shown);
            this.Click += new System.EventHandler(this.Form1_Click_1);
            this.pnlPlate.ResumeLayout(false);
            this.pnlPlate.PerformLayout();
            this.pnlVehicle.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel4.ResumeLayout(false);
            this.pnlTimeIn.ResumeLayout(false);
            this.pnlTimeIn.PerformLayout();
            this.pnlTimeOut.ResumeLayout(false);
            this.pnlTimeOut.PerformLayout();
            this.panelOutput.ResumeLayout(false);
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolTip toolTip1;

        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblSubtitle;

        private System.Windows.Forms.Panel pnlPlate;
        private System.Windows.Forms.Panel pnlVehicle;
        private System.Windows.Forms.TextBox tbPlateNo;

        private System.Windows.Forms.ComboBox cbVehicle;

        private System.Windows.Forms.Panel pnlTimeIn;
        private System.Windows.Forms.Label lblTimeIn;
        private System.Windows.Forms.TextBox tbHourIn;
        private System.Windows.Forms.Label lblColonIn;
        private System.Windows.Forms.Panel pnlTimeOut;
        private System.Windows.Forms.Label lblTimeInDate;
        private System.Windows.Forms.TextBox tbMonthIn;
        private System.Windows.Forms.Label lblDateSlash1;
        private System.Windows.Forms.TextBox tbDayIn;
        private System.Windows.Forms.Label lblDateSlash2;
        private System.Windows.Forms.TextBox tbYearIn;

        private System.Windows.Forms.Panel panelOutput;
        private System.Windows.Forms.Label Output;

        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnAdd;

        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.TextBox tbSearch;

        private System.Windows.Forms.Panel pnlGrid;
        private System.Windows.Forms.DataGridView dataGridView1;

        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnUpdate;

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnPrntReceipt;

        private System.Windows.Forms.DataGridViewTextBoxColumn colPlate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVehicle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHours;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFee;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTimeIn;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTimeOut;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panel10;
        private System.Windows.Forms.Panel panel13;
        private System.Windows.Forms.Panel panel14;
        private System.Windows.Forms.Panel panel11;
        private System.Windows.Forms.Label cbPerionIn;
        private System.Windows.Forms.TextBox tbMinuteIn;
    }
}
