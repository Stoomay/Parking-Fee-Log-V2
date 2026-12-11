
using ParkingLib;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;

namespace Park_Go
{
    public partial class Form1 : Form
    {
        DateTime timeIn;
        DateTime timeOut;

        ParkingCalculator parkingcalculator = new ParkingCalculator();
        List<ParkingRecord> records = new List<ParkingRecord>();

        private System.Windows.Forms.Timer timeInTimer =
            new System.Windows.Forms.Timer();

        FeeCalculatorDelegate feeCalculator;
        HoursCalculatorDelegate hoursCalculator;
        TimeValidatorDelegate timeValidator;

        private ParkingRecord contextMenuRecord;
        DatabaseHelper db = new DatabaseHelper();

        private bool IsValidPlateNumber(string plateNo, string vehicle)
        {
            string plate = Regex.Replace(
                plateNo.Trim().ToUpper(),
                @"[\s-]",
                ""
            );

            string[] carPatterns =
            {
                @"^[A-Z]{3}\d{2,4}$",
                @"^[A-Z]{2}[V-Z]\d{4}$",
                @"^[A-Z]T[XYZ]\d{4,5}$"
            };

            string[] motorcyclePatterns =
            {
                @"^\d{3}[A-Z]{3}$",
                @"^\d{3}[A-Z]{2}$",
                @"^[A-Z]\d{3}[A-Z]{2}$",
                @"^[A-Z]{2}\d{3}[A-Z]$",
                @"^\d[A-Z]{3}\d{2}$",
                @"^[A-Z]\d{4}[A-Z]$",
                @"^[A-Z]\d[A-Z]\d{3}$",
                @"^[A-Z]\d{2}[A-Z]\d{2}$",
                @"^[A-Z]{2}\d{5}$",
                @"^[A-Z]\d{3}[V-Z][A-Z]$",
                @"^[A-Z]\d{3}T[XYZ]$"
            };

            string[] selectedPatterns;

            if (vehicle == "Car" || vehicle == "Van")
            {
                selectedPatterns = carPatterns;
            }
            else if (vehicle == "Motorcycle")
            {
                selectedPatterns = motorcyclePatterns;
            }
            else
            {
                return false;
            }

            foreach (string pattern in selectedPatterns)
            {
                if (Regex.IsMatch(plate, pattern))
                {
                    return true;
                }
            }

            return false;
        }

        private void SetupVehicleComboBox()
        {
            cbVehicle.DropDownStyle = ComboBoxStyle.DropDownList;
            cbVehicle.Items.Clear();

            cbVehicle.Items.Add("Select Vehicle");
            cbVehicle.Items.Add("Car");
            cbVehicle.Items.Add("Motorcycle");
            cbVehicle.Items.Add("Van");

            cbVehicle.SelectedIndex = 0;

            cbVehicle.DropDown += cbVehicle_DropDown;
            cbVehicle.DropDownClosed += cbVehicle_DropDownClosed;
        }

        private void cbVehicle_DropDown(object sender, EventArgs e)
        {
            if (cbVehicle.Items.Count > 0 &&
                cbVehicle.Items[0].ToString() == "Select Vehicle")
            {
                int previousIndex = cbVehicle.SelectedIndex;

                cbVehicle.Items.RemoveAt(0);

                if (previousIndex == 0)
                {
                    cbVehicle.SelectedIndex = -1;
                }
                else if (previousIndex > 0)
                {
                    cbVehicle.SelectedIndex = previousIndex - 1;
                }
            }
        }

        private void cbVehicle_DropDownClosed(object sender, EventArgs e)
        {
            if (cbVehicle.SelectedIndex == -1)
            {
                cbVehicle.Items.Insert(0, "Select Vehicle");
                cbVehicle.SelectedIndex = 0;
            }
        }

        private void ResetVehicleComboBox()
        {
            if (cbVehicle.Items.Count == 0 ||
                cbVehicle.Items[0].ToString() != "Select Vehicle")
            {
                cbVehicle.Items.Insert(0, "Select Vehicle");
            }

            cbVehicle.SelectedIndex = 0;
        }

        private void SetupGridContextMenu()
        {
            ContextMenuStrip contextMenu = new ContextMenuStrip();

            ToolStripMenuItem detailsItem =
                new ToolStripMenuItem("Details");

            detailsItem.Click += (sender, e) =>
            {
                if (contextMenuRecord == null)
                    return;

                MessageBox.Show(
                    "Plate Number: " + contextMenuRecord.PlateNo +
                    "\nVehicle: " + contextMenuRecord.Vehicle +
                    "\n\nTime-In Date: " +
                    contextMenuRecord.TimeIn.ToString("MMMM dd, yyyy") +
                    "\nTime-In Time: " +
                    contextMenuRecord.TimeIn.ToString("hh:mm tt") +
                    "\n\nStatus: " + contextMenuRecord.Status,
                    "Vehicle Details",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            };

            contextMenu.Items.Add(detailsItem);

            dataGridView1.MouseDown += (sender, e) =>
            {
                if (e.Button == MouseButtons.Right)
                {
                    DataGridView.HitTestInfo hit =
                        dataGridView1.HitTest(e.X, e.Y);

                    if (hit.RowIndex >= 0)
                    {
                        dataGridView1.ClearSelection();

                        dataGridView1.Rows[hit.RowIndex].Selected = true;

                        contextMenuRecord = null;

                        DataGridViewRow row =
                            dataGridView1.Rows[hit.RowIndex];

                        string plateNo =
                            row.Cells["colPlate"].Value.ToString();

                        DateTime selectedTimeIn =
                            Convert.ToDateTime(
                                row.Cells["colTimeIn"].Value
                            );

                        contextMenuRecord = records.Find(
                            r => r.PlateNo.Equals(
                                plateNo,
                                StringComparison.OrdinalIgnoreCase
                            )
                            && r.TimeIn == selectedTimeIn
                        );

                        contextMenu.Show(dataGridView1, e.Location);
                    }
                }
            };
        }

        private void ClearGridSelection()
        {
            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;
        }

        private void StartTimeInClock()
        {
            UpdateTimeInDisplay();

            DateTime now = DateTime.Now;

            timeInTimer.Interval =
                ((60 - now.Second) * 1000) - now.Millisecond;

            timeInTimer.Tick += (sender, e) =>
            {
                UpdateTimeInDisplay();
                timeInTimer.Interval = 60000;
            };

            timeInTimer.Start();
        }

        private void UpdateTimeInDisplay()
        {
            DateTime now = DateTime.Now;

            tbMonthIn.Text = now.ToString("MM");
            tbDayIn.Text = now.ToString("dd");
            tbYearIn.Text = now.ToString("yyyy");

            tbHourIn.Text = now.ToString("hh");
            tbMinuteIn.Text = now.ToString("mm");
            cbPerionIn.Text = now.ToString("tt");
        }

        private void ClearInput()
        {
            tbPlateNo.Text = tbPlateNo.Tag.ToString();

            UpdateTimeInDisplay();

            ResetVehicleComboBox();
        }

        private void SearchRecords()
        {
            string searchText = tbSearch.Text.Trim();

            if (searchText == tbSearch.Tag.ToString())
            {
                searchText = "";
            }

            List<ParkingRecord> searchResults = records.FindAll(
                record => record.PlateNo.IndexOf(
                    searchText,
                    StringComparison.OrdinalIgnoreCase
                ) >= 0
            );

            dataGridView1.Rows.Clear();

            foreach (ParkingRecord record in searchResults)
            {
                string hoursText = record.Hours.HasValue
                    ? record.Hours.Value + " hours"
                    : "Pending";

                string feeText = record.Fee.HasValue
                    ? "₱" + record.Fee.Value.ToString("0.00")
                    : "On Hold";

                int rowIndex = dataGridView1.Rows.Add();

                DataGridViewRow row = dataGridView1.Rows[rowIndex];

                row.Cells["colPlate"].Value = record.PlateNo;
                row.Cells["colVehicle"].Value = record.Vehicle;
                row.Cells["colHours"].Value = hoursText;
                row.Cells["colFee"].Value = feeText;
                row.Cells["colStatus"].Value = record.Status;

                row.Cells["colTimeIn"].Value = record.TimeIn;

                row.Cells["colTimeOut"].Value = record.TimeOut.HasValue
                    ? (object)record.TimeOut.Value
                    : null;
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
                path.AddArc(
                    c.Width - d,
                    c.Height - d,
                    d,
                    d,
                    0,
                    90
                );
                path.AddArc(0, c.Height - d, d, d, 90, 90);

                path.CloseFigure();
                c.Region = new Region(path);
            }
        }

        public Form1()
        {
            InitializeComponent();

            SetupGridContextMenu();

            this.MouseDown += (sender, e) => ClearGridSelection();
            panelOutput.MouseDown += (sender, e) => ClearGridSelection();

            // Make date and time fields read-only
            tbMonthIn.ReadOnly = true;
            tbDayIn.ReadOnly = true;
            tbYearIn.ReadOnly = true;
            tbHourIn.ReadOnly = true;
            tbMinuteIn.ReadOnly = true;

            // Start the live clock
            StartTimeInClock();

            // Stop the timer when the form closes
            this.FormClosed += (sender, e) =>
            {
                timeInTimer.Stop();
                timeInTimer.Dispose();
            };

            SetupVehicleComboBox();

            // Form size
            this.ClientSize = new Size(1366, 768);

            this.MinimumSize = new Size(
                807 + (this.Width - this.ClientSize.Width),
                403 + (this.Height - this.ClientSize.Height)
            );

            // Rounded panels
            MakeRounded(pnlPlate, 20);
            MakeRounded(pnlVehicle, 20);
            MakeRounded(pnlTimeIn, 20);
            MakeRounded(pnlTimeOut, 20);
            MakeRounded(panelOutput, 20);
            MakeRounded(pnlSearch, 20);
            MakeRounded(pnlGrid, 22);

            // Rounded buttons
            MakeRounded(btnClear, 22);
            MakeRounded(btnAdd, 22);
            MakeRounded(btnDelete, 22);
            MakeRounded(btnUpdate, 22);
            MakeRounded(btnExport, 22);
            MakeRounded(btnPrntReceipt, 22);

            // Input panels stay in their original positions
            pnlPlate.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            pnlVehicle.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            pnlTimeIn.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            pnlTimeOut.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            panelOutput.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // Input buttons
            btnClear.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // Grid panel
            pnlGrid.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            // Search panel
            pnlSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            // Action buttons
            btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnUpdate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPrntReceipt.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            // Sample button
            button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            // Initialize delegates
            feeCalculator = parkingcalculator.CalculateFee;
            hoursCalculator = parkingcalculator.CalculateHours;
            timeValidator = parkingcalculator.ValidateTime;

            // Database connection and loading
            try
            {
                if (db.TestConnection())
                {
                    db.EnsureStatusColumn();

                    records = db.GetAllParkingRecords();

                    SearchRecords();
                }
                else
                {
                    MessageBox.Show(
                        "Failed to connect to ParkingDB.",
                        "Database Connection",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Something went wrong while connecting to the database.\n\n"
                    + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void TextBox_Enter(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;

            if (tb.Text == tb.Tag.ToString())
            {
                tb.Text = "";
            }
        }

        private void TextBox_Leave(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;

            if (tb.Text == "")
            {
                tb.Text = tb.Tag.ToString();
            }
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            this.ActiveControl = null;
        }

        private void Form1_Click_1(object sender, EventArgs e)
        {
            this.ActiveControl = null;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate Plate Number
                if (string.IsNullOrWhiteSpace(tbPlateNo.Text) ||
                    tbPlateNo.Text == tbPlateNo.Tag.ToString())
                {
                    MessageBox.Show(
                        "Please enter a Plate Number.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    return;
                }

                string plateNo = tbPlateNo.Text.Trim().ToUpperInvariant();

                // Validate Vehicle
                if (cbVehicle.SelectedIndex == -1 ||
                    cbVehicle.Text == "Select Vehicle")
                {
                    MessageBox.Show(
                        "Please select a Vehicle.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    return;
                }

                string vehicle = cbVehicle.Text;

                // Validate Plate Number Format
                if (!IsValidPlateNumber(plateNo, vehicle))
                {
                    MessageBox.Show(
                        "Invalid Plate Number format for the selected vehicle.",
                        "Invalid Plate Number",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    tbPlateNo.Focus();
                    return;
                }

                // Check if this vehicle already has an active record
                List<ParkingRecord> activeRecords = records.FindAll(
                    record => record.PlateNo.Equals(
                        plateNo,
                        StringComparison.OrdinalIgnoreCase
                    ) && record.Status == "On Hold"
                );

                if (activeRecords.Count > 0)
                {
                    MessageBox.Show(
                        "This vehicle is already checked in!",
                        "Duplicate Check-In",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    return;
                }

                // Confirm Check-In
                DialogResult result = MessageBox.Show(
                    "Check in this vehicle?",
                    "Confirm Check-In",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information
                );

                if (result == DialogResult.Yes)
                {
                    timeIn = DateTime.Now;

                    ParkingRecord newRecord = new ParkingRecord();

                    newRecord.PlateNo = plateNo;
                    newRecord.Vehicle = vehicle;
                    newRecord.TimeIn = timeIn;
                    newRecord.TimeOut = null;
                    newRecord.Hours = null;
                    newRecord.Fee = null;
                    newRecord.Status = "On Hold";

                    // Save the record to SQL Server
                    db.AddParkingRecord(newRecord);

                    // Add to the in-memory list only after successful saving
                    records.Add(newRecord);

                    // Refresh the DataGridView
                    SearchRecords();

                    MessageBox.Show(
                        "Vehicle successfully checked in!",
                        "Check-In Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    dataGridView1.ClearSelection();
                    ClearInput();

                    Output.Text = "Waiting for check-out";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Something went wrong during check-in.\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record to delete.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete the selected record(s)?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                List<ParkingRecord> recordsToDelete =
                    new List<ParkingRecord>();

                foreach (DataGridViewRow row in dataGridView1.SelectedRows)
                {
                    if (!row.IsNewRow)
                    {
                        string plateNo =
                            row.Cells["colPlate"].Value.ToString();

                        DateTime selectedTimeIn = Convert.ToDateTime(
                            row.Cells["colTimeIn"].Value
                        );

                        ParkingRecord record = records.Find(
                            r => r.PlateNo.Equals(
                                plateNo,
                                StringComparison.OrdinalIgnoreCase
                            ) && r.TimeIn == selectedTimeIn
                        );

                        if (record != null)
                        {
                            recordsToDelete.Add(record);
                        }
                    }
                }

                try
                {
                    // Delete records from SQL Server first
                    foreach (ParkingRecord record in recordsToDelete)
                    {
                        db.DeleteParkingRecord(
                            record.PlateNo,
                            record.TimeIn
                        );
                    }

                    // Remove records from the in-memory list
                    foreach (ParkingRecord record in recordsToDelete)
                    {
                        records.Remove(record);
                    }

                    SearchRecords();

                    MessageBox.Show(
                        "Selected record(s) deleted successfully!",
                        "Delete Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "An error occurred while deleting the records.\n\n"
                        + ex.Message,
                        "Delete Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );

                    records = db.GetAllParkingRecords();
                    SearchRecords();
                }
            }
        }

        private void tbSearch_TextChanged(object sender, EventArgs e)
        {
            SearchRecords();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInput();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            // Get only completed records
            List<ParkingRecord> completedRecords = records.FindAll(
                record => record.Status == "Completed"
            );

            if (completedRecords.Count == 0)
            {
                MessageBox.Show(
                    "There are no completed records to export!",
                    "Export Logs",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            StringBuilder content = new StringBuilder();

            DateTime exportDate = DateTime.Now;

            content.AppendLine("========================================");
            content.AppendLine("          PARK&GO TRANSACTION LOG");
            content.AppendLine("========================================");
            content.AppendLine();
            content.AppendLine(
                "Export Date: " + exportDate.ToString("MMMM dd, yyyy")
            );
            content.AppendLine(
                "Export Time: " + exportDate.ToString("hh:mm tt")
            );
            content.AppendLine(
                "Total Records: " + completedRecords.Count
            );
            content.AppendLine();

            int transactionNumber = 1;

            foreach (ParkingRecord record in completedRecords)
            {
                content.AppendLine("========================================");
                content.AppendLine("TRANSACTION #" + transactionNumber);
                content.AppendLine("----------------------------------------");
                content.AppendLine("Plate Number : " + record.PlateNo);
                content.AppendLine("Vehicle Type : " + record.Vehicle);
                content.AppendLine(
                    "Hours        : " + record.Hours.Value + " hours"
                );
                content.AppendLine(
                    "Fee          : ₱" + record.Fee.Value.ToString("0.00")
                );
                content.AppendLine("Status       : " + record.Status);
                content.AppendLine();

                transactionNumber++;
            }

            content.AppendLine("========================================");
            content.AppendLine("             END OF LOG");
            content.AppendLine("========================================");

            btnExport.Enabled = false;

            Thread exportThread = new Thread(() =>
            {
                try
                {
                    string folderPath = Path.Combine(
                        Application.StartupPath,
                        "Parking Logs"
                    );

                    Directory.CreateDirectory(folderPath);

                    string date = exportDate.ToString("yyyy-MM-dd");
                    string fileName = "ParkingLog_" + date + ".txt";
                    string filePath = Path.Combine(folderPath, fileName);

                    int count = 2;

                    while (File.Exists(filePath))
                    {
                        fileName =
                            "ParkingLog_" + date + " (" + count + ").txt";

                        filePath = Path.Combine(folderPath, fileName);
                        count++;
                    }

                    File.WriteAllText(filePath, content.ToString());

                    BeginInvoke((Action)(() =>
                    {
                        btnExport.Enabled = true;

                        MessageBox.Show(
                            "Logs exported successfully!\n\nSaved as: "
                            + fileName,
                            "Export Successful",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                    }));
                }
                catch (Exception ex)
                {
                    BeginInvoke((Action)(() =>
                    {
                        btnExport.Enabled = true;

                        MessageBox.Show(
                            "Something went wrong while exporting the logs.\n\n"
                            + ex.Message,
                            "Export Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }));
                }
            });

            exportThread.IsBackground = true;
            exportThread.Start();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Make sure a record is selected
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select a record to time out.",
                    "Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            // Only allow one selected record
            if (dataGridView1.SelectedRows.Count > 1)
            {
                MessageBox.Show(
                    "Please select only one record.",
                    "Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            DataGridViewRow row = dataGridView1.SelectedRows[0];

            string plateNo = row.Cells["colPlate"].Value.ToString();

            DateTime selectedTimeIn = Convert.ToDateTime(
                row.Cells["colTimeIn"].Value
            );

            // Find the exact parking record
            ParkingRecord record = records.Find(
                r => r.PlateNo.Equals(
                    plateNo,
                    StringComparison.OrdinalIgnoreCase
                ) && r.TimeIn == selectedTimeIn
            );

            if (record == null)
            {
                MessageBox.Show("Record not found.");
                return;
            }

            // Make sure the vehicle is still checked in
            if (record.Status != "On Hold" || record.TimeOut != null)
            {
                MessageBox.Show(
                    "This vehicle has already been checked out.",
                    "Already Completed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            // Open the Time-Out form
            UpdateForm updateForm = new UpdateForm();

            updateForm.LoadRecord(
                record.PlateNo,
                record.TimeIn,
                record.Vehicle
            );

            if (updateForm.ShowDialog() == DialogResult.OK)
            {
                DateTime updatedTimeOut = updateForm.UpdatedTimeOut;

                try
                {
                    // Validate Time-Out against Time-In
                    timeValidator(record.TimeIn, updatedTimeOut);

                    // Calculate parking hours and fee
                    int hours = hoursCalculator(
                        record.TimeIn,
                        updatedTimeOut
                    );

                    double fee = feeCalculator(hours, record.Vehicle);

                    // Confirm the Time-Out
                    DialogResult result = MessageBox.Show(
                        "Complete the check-out for " + record.PlateNo +
                        "?\n\nParking Hours: " + hours +
                        "\nParking Fee: " + fee.ToString("C2"),
                        "Confirm Time-Out",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Information
                    );

                    if (result == DialogResult.Yes)
                    {
                        // Update the selected record
                        record.TimeOut = updatedTimeOut;
                        record.Hours = hours;
                        record.Fee = fee;
                        record.Status = "Completed";

                        // Save the changes to SQL Server
                        db.UpdateParkingRecord(record);

                        // Refresh the DataGridView
                        SearchRecords();
                        dataGridView1.ClearSelection();

                        MessageBox.Show(
                            "Vehicle successfully checked out!",
                            "Time-Out Successful",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                    }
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
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Something went wrong during check-out.\n\n"
                        + ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string[,] sampleData =
            {
                { "ABC 1234", "Car", "08:00", "11:00" },
                { "XYZ 5678", "Motorcycle", "09:00", "11:00" },
                { "DEF 9012", "Van", "07:00", "12:00" },
                { "GHI 3456", "Car", "10:00", "14:00" },
                { "JKL 7890", "Motorcycle", "08:00", "14:00" },
                { "MNO 1234", "Car", "07:30", "10:30" },
                { "PQR 5678", "Van", "08:00", "13:00" },
                { "STU 9012", "Motorcycle", "09:15", "12:15" },
                { "VWX 3456", "Car", "10:00", "15:30" },
                { "YZA 7890", "Van", "06:30", "11:30" },
                { "BCD 2468", "Motorcycle", "07:00", "09:00" },
                { "EFG 1357", "Car", "08:45", "12:45" },
                { "HIJ 8642", "Van", "09:00", "16:00" },
                { "KLM 9753", "Motorcycle", "10:30", "14:30" },
                { "NOP 1122", "Car", "06:00", "09:00" },
                { "QRS 3344", "Van", "07:15", "12:15" },
                { "TUV 5566", "Motorcycle", "08:30", "13:30" },
                { "WXY 7788", "Car", "11:00", "17:00" },
                { "ZAB 9900", "Van", "10:00", "14:00" },
                { "CDE 2233", "Motorcycle", "06:45", "10:45" },
                { "FGH 4455", "Car", "09:30", "16:30" },
                { "IJK 6677", "Van", "08:15", "15:15" },
                { "LMN 8899", "Motorcycle", "11:00", "16:00" },
                { "OPQ 1010", "Car", "07:00", "13:00" },
                { "RST 2020", "Van", "09:45", "17:45" },
                { "UVW 3141", "Car", "06:00", "09:30" },
                { "XYZ 2718", "Motorcycle", "07:15", "10:15" },
                { "ABC 1618", "Van", "08:00", "14:00" },
                { "DEF 1414", "Car", "09:30", "13:30" },
                { "GHI 1212", "Motorcycle", "10:00", "12:00" },
                { "JKL 3434", "Van", "06:45", "11:45" },
                { "MNP 5656", "Car", "07:30", "12:30" },
                { "QRS 7878", "Motorcycle", "08:15", "15:15" },
                { "TUV 9090", "Van", "09:00", "17:00" },
                { "WXY 1123", "Car", "10:30", "16:30" },
                { "ZAB 4456", "Motorcycle", "06:30", "09:30" },
                { "CDE 7789", "Van", "07:00", "13:00" },
                { "FGH 9901", "Car", "08:45", "11:45" },
                { "IJK 2234", "Motorcycle", "09:15", "14:15" },
                { "LMN 5567", "Van", "10:00", "15:00" },
                { "OPQ 8890", "Car", "06:15", "12:15" },
                { "RST 1357", "Motorcycle", "07:45", "11:45" },
                { "UVW 2468", "Van", "08:30", "16:30" },
                { "XYZ 3579", "Car", "09:00", "14:00" },
                { "ABC 4680", "Motorcycle", "10:15", "13:15" },
                { "DEF 5791", "Van", "06:00", "10:00" },
                { "GHI 6802", "Car", "07:15", "15:15" },
                { "JKL 7913", "Motorcycle", "08:00", "12:00" },
                { "MNP 8024", "Van", "09:30", "16:30" },
                { "QRS 9135", "Car", "10:45", "13:45" },
                { "TUV 0246", "Motorcycle", "06:30", "11:30" },
                { "WXY 1358", "Van", "07:30", "14:30" },
                { "ZAB 2469", "Car", "08:15", "17:15" },
                { "CDE 3570", "Motorcycle", "09:45", "12:45" },
                { "FGH 4681", "Van", "10:30", "17:30" },
                { "MNO 2468", "Car", "07:00", "10:00" },
                { "PQR 1357", "Motorcycle", "08:30", "12:00" },
                { "STU 8642", "Van", "06:00", "11:00" },
                { "VWX 9753", "Car", "09:00", "13:30" },
                { "YZA 1122", "Motorcycle", "10:00", "12:15" },
                { "BCD 3344", "Van", "07:30", "14:00" },
                { "EFG 5566", "Car", "11:00", "15:00" },
                { "HIJ 7788", "Motorcycle", "06:30", "09:00" },
                { "KLM 9900", "Car", "08:00", "16:00" },
                { "NOP 2233", "Van", "09:30", "14:30" },
                { "QRS 4455", "Motorcycle", "12:00", "15:00" },
                { "TUV 6677", "Car", "07:15", "11:45" },
                { "WXY 8899", "Van", "06:45", "12:15" },
                { "ZAB 1010", "Motorcycle", "13:00", "17:00" },
                { "CDE 2020", "Car", "10:30", "14:00" },
                { "FGH 3030", "Van", "08:15", "13:45" },
                { "IJK 4040", "Motorcycle", "09:45", "12:30" },
                { "LMN 5050", "Car", "06:00", "10:00" },
                { "OPQ 6060", "Van", "11:30", "16:30" },
                { "RST 7070", "Motorcycle", "07:45", "11:15" },
                { "UVW 8080", "Car", "12:30", "17:30" },
                { "XYZ 9090", "Van", "08:00", "15:00" },
                { "ABC 1212", "Motorcycle", "10:15", "13:45" },
                { "DEF 3434", "Car", "09:15", "12:45" },
                { "GHI 5656", "Van", "07:00", "13:00" },
                { "JKL 7878", "Motorcycle", "11:00", "14:30" },
                { "MNO 9091", "Car", "13:15", "17:45" },
                { "PQR 1123", "Van", "06:30", "10:30" },
                { "STU 4456", "Motorcycle", "08:45", "12:15" },
                { "VWX 7789", "Car", "07:30", "16:00" }
            };

            try
            {
                int addedRecords = 0;
                int skippedRecords = 0;

                for (int i = 0; i < sampleData.GetLength(0); i++)
                {
                    string plateNo = sampleData[i, 0];
                    string vehicle = sampleData[i, 1];
                    string timeInText = sampleData[i, 2];
                    string timeOutText = sampleData[i, 3];

                    // Check for duplicate plate numbers
                    List<ParkingRecord> duplicateRecords = records.FindAll(
                        record => record.PlateNo.Equals(
                            plateNo,
                            StringComparison.OrdinalIgnoreCase
                        )
                    );

                    if (duplicateRecords.Count > 0)
                    {
                        skippedRecords++;
                        continue;
                    }

                    // Set Time-In to today's date
                    DateTime sampleTimeIn = DateTime.Today.Add(
                        DateTime.ParseExact(
                            timeInText,
                            "HH:mm",
                            CultureInfo.InvariantCulture
                        ).TimeOfDay
                    );

                    // Every third record will be On Hold
                    bool isCompleted = (i % 3 != 0);

                    DateTime? sampleTimeOut = null;
                    int? hours = null;
                    double? fee = null;
                    string status = "On Hold";

                    if (isCompleted)
                    {
                        sampleTimeOut = DateTime.Today.Add(
                            DateTime.ParseExact(
                                timeOutText,
                                "HH:mm",
                                CultureInfo.InvariantCulture
                            ).TimeOfDay
                        );

                        hours = hoursCalculator(
                            sampleTimeIn,
                            sampleTimeOut.Value
                        );

                        fee = feeCalculator(hours.Value, vehicle);
                        status = "Completed";
                    }

                    ParkingRecord newRecord = new ParkingRecord();

                    newRecord.PlateNo = plateNo;
                    newRecord.Vehicle = vehicle;
                    newRecord.TimeIn = sampleTimeIn;
                    newRecord.TimeOut = sampleTimeOut;
                    newRecord.Hours = hours;
                    newRecord.Fee = fee;
                    newRecord.Status = status;

                    // Save to SQL Server
                    db.AddParkingRecord(newRecord);

                    // Add to the in-memory List
                    records.Add(newRecord);

                    addedRecords++;
                }

                SearchRecords();
                dataGridView1.ClearSelection();

                MessageBox.Show(
                    "Sample records loaded successfully!\n\n" +
                    "Records added: " + addedRecords +
                    "\nRecords skipped: " + skippedRecords,
                    "Park&Go",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                try
                {
                    records = db.GetAllParkingRecords();
                    SearchRecords();
                }
                catch (Exception reloadError)
                {
                    MessageBox.Show(
                        "Could not reload database records.\n\n" +
                        reloadError.Message,
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }

                MessageBox.Show(
                    "An error occurred while loading sample records.\n\n" +
                    ex.Message,
                    "Sample Data Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            // Make sure a record is selected
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select a vehicle to print its receipt.",
                    "Print Receipt",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            // Only allow one selected record
            if (dataGridView1.SelectedRows.Count > 1)
            {
                MessageBox.Show(
                    "Please select only one vehicle.",
                    "Print Receipt",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            DataGridViewRow row = dataGridView1.SelectedRows[0];

            string plateNo = row.Cells["colPlate"].Value.ToString();

            DateTime selectedTimeIn = Convert.ToDateTime(
                row.Cells["colTimeIn"].Value
            );

            // Find the exact selected parking record
            ParkingRecord record = records.Find(
                r => r.PlateNo.Equals(
                    plateNo,
                    StringComparison.OrdinalIgnoreCase
                ) &&
                r.TimeIn == selectedTimeIn &&
                r.Status == "Completed" &&
                r.TimeOut != null
            );

            if (record == null)
            {
                MessageBox.Show(
                    "This vehicle has not checked out yet. Please complete the Time-Out first.",
                    "Receipt Unavailable",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            // Generate receipt
            Form2 receipt = new Form2();

            receipt.LoadReceipt(
                record.PlateNo,
                record.Vehicle,
                record.TimeIn.ToString("MMM dd, yyyy hh:mm tt"),
                record.TimeOut.Value.ToString("MMM dd, yyyy hh:mm tt"),
                record.Hours ?? 0,
                record.Fee ?? 0
            );

            receipt.ShowDialog();
        }

        private void cbPeriodIn_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}
