
using ParkingLib;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Park_Go
{
    public partial class UpdateForm : Form
    {
        private FormShadow shadow;
        private Point mouseOffset;
        public DateTime UpdatedTimeOut { get; set; }
        private DateTime originalTimeIn;
        private string originalVehicle;

        private void UpdateFeePreview()
        {
            // Check if all fields contain actual values.
            if (string.IsNullOrWhiteSpace(tbMonthOut.Text) ||
                string.IsNullOrWhiteSpace(tbDayOut.Text) ||
                string.IsNullOrWhiteSpace(tbYearOut.Text) ||
                string.IsNullOrWhiteSpace(tbHourOut.Text) ||
                string.IsNullOrWhiteSpace(tbMinuteOut.Text) ||
                tbMonthOut.Text == "MM" ||
                tbDayOut.Text == "DD" ||
                tbYearOut.Text == "YYYY" ||
                tbHourOut.Text == "HH" ||
                tbMinuteOut.Text == "MM" ||
                cbPeriodOut.SelectedIndex == -1)
            {
                Output.Text = "Complete the date and time to preview fee.";
                return;
            }

            try
            {
                int month = int.Parse(tbMonthOut.Text);
                int day = int.Parse(tbDayOut.Text);
                int year = int.Parse(tbYearOut.Text);

                int hour = int.Parse(tbHourOut.Text);
                int minute = int.Parse(tbMinuteOut.Text);

                // Validate the time values.
                if (hour < 1 || hour > 12 || minute < 0 || minute > 59)
                {
                    Output.Text = "Please enter a valid time.";
                    return;
                }

                // Convert 12-hour time to 24-hour time.
                string period = cbPeriodOut.Text;

                if (period == "PM" && hour != 12)
                    hour += 12;
                else if (period == "AM" && hour == 12)
                    hour = 0;

                // Construct the Time-Out date and time.
                DateTime previewTimeOut = new DateTime(
                    year, month, day, hour, minute, 0
                );

                // Make sure Time-Out is later than Time-In.
                ParkingCalculator calculator = new ParkingCalculator();

                calculator.ValidateTime(originalTimeIn, previewTimeOut);

                // Calculate parking hours and fee.
                int hours = calculator.CalculateHours(
                    originalTimeIn,
                    previewTimeOut
                );

                double fee = calculator.CalculateFee(hours, originalVehicle);

                // Display the preview.
                Output.Text = "₱" + fee.ToString("0.00") +
                              " (" + hours + " parking hours)";
            }
            catch (InvalidTimeException)
            {
                Output.Text = "Time-Out must be later than Time-In.";
            }
            catch (Exception)
            {
                Output.Text = "Please enter a valid date and time.";
            }
        }
        private void SetupPlaceholder(TextBox textBox, string placeholder)
        {
            textBox.Tag = placeholder;
            textBox.Text = placeholder;
            textBox.ForeColor = Color.Black;

            textBox.Enter += (sender, e) =>
            {
                if (textBox.Text == textBox.Tag.ToString())
                {
                    textBox.Text = "";
                    textBox.ForeColor = Color.Black;
                }
            };

            textBox.Leave += (sender, e) =>
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    textBox.Text = textBox.Tag.ToString();
                    textBox.ForeColor = Color.Black;
                }
            };
        }
        private void NumbersOnly_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            if (!char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                return;
            }

            TextBox textBox = sender as TextBox;

            if (textBox == tbHourOut)
            {
                // Only allow hours from 1 to 12.
                string newValue = textBox.Text + e.KeyChar;

                if (int.TryParse(newValue, out int hour))
                {
                    if (hour < 1 || hour > 12 || newValue.Length > 2)
                        e.Handled = true;
                }
                else
                {
                    e.Handled = true;
                }
            }
            else if (textBox == tbMinuteOut)
            {
                // Only allow minutes from 00 to 59.
                string newValue = textBox.Text + e.KeyChar;

                if (int.TryParse(newValue, out int minute))
                {
                    if (minute < 0 || minute > 59 || newValue.Length > 2)
                        e.Handled = true;
                }
                else
                {
                    e.Handled = true;
                }
            }
        }
        private void CreateCloseButton()
        {
            Button btnClose = new Button();

            btnClose.Text = "×";
            btnClose.Size = new Size(32, 32);
            btnClose.Location = new Point(339, 8);

            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;

            btnClose.BackColor = Color.FromArgb(217, 217, 217);
            btnClose.ForeColor = Color.Black;

            btnClose.Font = new Font("Arial", 18);
            btnClose.Cursor = Cursors.Hand;

            btnClose.Click += (sender, e) => this.Close();

            this.Controls.Add(btnClose);
            btnClose.BringToFront();

            MakeRounded(btnClose, 8);
        }

        private void Form_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                mouseOffset = new Point(
                    Cursor.Position.X - this.Location.X,
                    Cursor.Position.Y - this.Location.Y
                );
            }
        }

        private void Form_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Location = new Point(
                    Cursor.Position.X - mouseOffset.X,
                    Cursor.Position.Y - mouseOffset.Y
                );
            }
        }

        private void MakeFormRounded(int radius)
        {
            if (this.Width <= 0 || this.Height <= 0)
                return;

            int d = radius * 2;

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(0, 0, d, d, 180, 90);
                path.AddArc(this.Width - d, 0, d, d, 270, 90);
                path.AddArc(this.Width - d, this.Height - d, d, d, 0, 90);
                path.AddArc(0, this.Height - d, d, d, 90, 90);

                path.CloseFigure();
                this.Region = new Region(path);
            }
        }

        private static void MakeRounded(Control c, int radius)
        {
            c.SizeChanged += (s, e) => ApplyRegion(c, radius);
            ApplyRegion(c, radius);
        }

        private static void ApplyRegion(Control c, int radius)
        {
            if (c.Width <= 0 || c.Height <= 0)
                return;

            int d = radius * 2;

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(0, 0, d, d, 180, 90);
                path.AddArc(c.Width - d, 0, d, d, 270, 90);
                path.AddArc(c.Width - d, c.Height - d, d, d, 0, 90);
                path.AddArc(0, c.Height - d, d, d, 90, 90);

                path.CloseFigure();
                c.Region = new Region(path);
            }
        }

        public void LoadRecord(string plateNo, DateTime timeIn, string vehicle)
        {
            tbPlateNo.Text = plateNo;
            originalTimeIn = timeIn;
            originalVehicle = vehicle;

            Output.Text = "Complete the date and time to preview fee.";

            UpdateFeePreview();
        }

        private void MoveToNextField(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                TextBox currentBox = sender as TextBox;

                if (currentBox != null)
                {
                    FormatDateTimeField(currentBox);
                    SelectNextControl(currentBox, true, true, true, true);
                }
            }
        }


        private void FormatDateTimeField(TextBox textBox)
        {
            if (textBox == tbYearOut)
            {
                if (textBox.Text.Length < 4)
                {
                    textBox.Text = "2026";
                }

                return;
            }

            if (textBox.Text.Length == 1 && textBox.MaxLength == 2)
            {
                textBox.Text = "0" + textBox.Text;
            }
        }


        private void DateTimeField_Leave(object sender, EventArgs e)
        {
            TextBox textBox = sender as TextBox;

            if (textBox != null)
            {
                // If the Year field is incomplete, automatically use 2026.
                if (textBox == tbYearOut && textBox.Text.Length < 4)
                {
                    textBox.Text = "2026";
                }
                else
                {
                    FormatDateTimeField(textBox);
                }
            }
        }

        private void DateTimeField_TextChanged(object sender, EventArgs e)
        {
            TextBox textBox = sender as TextBox;

            if (textBox != null &&
                textBox.Focused &&
                textBox.Text.Length == textBox.MaxLength)
            {
                SelectNextControl(textBox, true, true, true, true);
            }
        }


        public UpdateForm()
        {
            InitializeComponent();
            SetupPlaceholder(tbMonthOut, "MM");
            SetupPlaceholder(tbDayOut, "DD");
            SetupPlaceholder(tbYearOut, "YYYY");
            SetupPlaceholder(tbHourOut, "HH");
            SetupPlaceholder(tbMinuteOut, "MM");
            tbMonthOut.KeyPress += NumbersOnly_KeyPress;
            tbDayOut.KeyPress += NumbersOnly_KeyPress;
            tbYearOut.KeyPress += NumbersOnly_KeyPress;

            tbHourOut.KeyPress += NumbersOnly_KeyPress;
            tbMinuteOut.KeyPress += NumbersOnly_KeyPress;


            // Set the maximum number of digits for each field.
            tbMonthOut.MaxLength = 2;
            tbDayOut.MaxLength = 2;
            tbYearOut.MaxLength = 4;
            tbHourOut.MaxLength = 2;
            tbMinuteOut.MaxLength = 2;

            // Automatically move to the next field when the maximum
            // number of digits has been entered.
            tbMonthOut.TextChanged += DateTimeField_TextChanged;
            tbDayOut.TextChanged += DateTimeField_TextChanged;
            tbYearOut.TextChanged += DateTimeField_TextChanged;
            tbHourOut.TextChanged += DateTimeField_TextChanged;
            tbMinuteOut.TextChanged += DateTimeField_TextChanged;

            // Automatically update the parking fee preview.
            tbMonthOut.TextChanged += (s, e) => UpdateFeePreview();
            tbDayOut.TextChanged += (s, e) => UpdateFeePreview();
            tbYearOut.TextChanged += (s, e) => UpdateFeePreview();
            tbHourOut.TextChanged += (s, e) => UpdateFeePreview();
            tbMinuteOut.TextChanged += (s, e) => UpdateFeePreview();

            cbPeriodOut.SelectedIndexChanged += (s, e) => UpdateFeePreview();


            // Allow Enter to move to the next field.
            tbMonthOut.KeyDown += MoveToNextField;
            tbDayOut.KeyDown += MoveToNextField;
            tbYearOut.KeyDown += MoveToNextField;
            tbHourOut.KeyDown += MoveToNextField;
            tbMinuteOut.KeyDown += MoveToNextField;

            // Add leading zeros when leaving a field.
            tbMonthOut.Leave += DateTimeField_Leave;
            tbDayOut.Leave += DateTimeField_Leave;
            tbHourOut.Leave += DateTimeField_Leave;
            tbMinuteOut.Leave += DateTimeField_Leave;


            shadow = new FormShadow(this);

            this.Shown += (s, e) =>
            {
                shadow.ShowBehindTarget();
            };

            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterParent;

            CreateCloseButton();

            this.MouseDown += Form_MouseDown;
            this.MouseMove += Form_MouseMove;

            label1.MouseDown += Form_MouseDown;
            label1.MouseMove += Form_MouseMove;

            label2.MouseDown += Form_MouseDown;
            label2.MouseMove += Form_MouseMove;

            label3.MouseDown += Form_MouseDown;
            label3.MouseMove += Form_MouseMove;

            MakeRounded(pnlPlate, 12);
            MakeRounded(pnlTimeIn, 12);
            MakeRounded(pnlTimeOut, 12);
            MakeRounded(panelOutput, 12);
            MakeRounded(btnUpdate, 14);

            MakeFormRounded(25);
            this.Resize += (sender, e) => MakeFormRounded(20);
            cbPeriodOut.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Validate that all date and time fields are filled
            if (string.IsNullOrWhiteSpace(tbMonthOut.Text) ||
                string.IsNullOrWhiteSpace(tbDayOut.Text) ||
                string.IsNullOrWhiteSpace(tbYearOut.Text) ||
                string.IsNullOrWhiteSpace(tbHourOut.Text) ||
                string.IsNullOrWhiteSpace(tbMinuteOut.Text) ||
                tbMonthOut.Text == "MM" ||
                tbDayOut.Text == "DD" ||
                tbYearOut.Text == "YYYY" ||
                tbHourOut.Text == "HH" ||
                tbMinuteOut.Text == "MM" ||
                tbMonthOut.Text == tbMonthOut.Tag.ToString() ||
                tbDayOut.Text == tbDayOut.Tag.ToString() ||
                tbYearOut.Text == tbYearOut.Tag.ToString() ||
                tbHourOut.Text == tbHourOut.Tag.ToString() ||
                tbMinuteOut.Text == tbMinuteOut.Tag.ToString() ||
                cbPeriodOut.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please complete the Time-Out date and time.",
                    "Incomplete Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            try
            {
                int month = int.Parse(tbMonthOut.Text);
                int day = int.Parse(tbDayOut.Text);
                int year = int.Parse(tbYearOut.Text);

                int hour = int.Parse(tbHourOut.Text);
                int minute = int.Parse(tbMinuteOut.Text);

                if (hour < 1 || hour > 12 ||
                    minute < 0 || minute > 59)
                {
                    MessageBox.Show(
                        "Please enter a valid time.",
                        "Invalid Time",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                // Convert 12-hour time to 24-hour time
                string period = cbPeriodOut.Text;

                if (period == "PM" && hour != 12)
                    hour += 12;

                else if (period == "AM" && hour == 12)
                    hour = 0;

                // Create the Time-Out DateTime
                UpdatedTimeOut = new DateTime(
                    year,
                    month,
                    day,
                    hour,
                    minute,
                    0
                );

                // Display the values being compared
                MessageBox.Show(
                    "Time-In: " + originalTimeIn.ToString("MM/dd/yyyy hh:mm tt") +
                    "\nTime-Out: " + UpdatedTimeOut.ToString("MM/dd/yyyy hh:mm tt"),
                    "Validation Test"
                );

                // Validate Time-Out before closing the form
                ParkingCalculator calculator = new ParkingCalculator();
                calculator.ValidateTime(originalTimeIn, UpdatedTimeOut);

                // Close only if validation succeeds
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (InvalidTimeException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Invalid Time-Out",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Please enter a valid date and time.",
                    "Invalid Date or Time",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void UpdateForm_Load(object sender, EventArgs e)
        {
        }

        private void pnlPlate_Paint(object sender, PaintEventArgs e)
        {
        }

        private void UpdateForm_Shown(object sender, EventArgs e)
        {
            this.ActiveControl = null;
        }

        private void UpdateForm_Click(object sender, EventArgs e)
        {
            this.ActiveControl = null;
        }

        private void Output_Click(object sender, EventArgs e)
        {

        }
    }
}
