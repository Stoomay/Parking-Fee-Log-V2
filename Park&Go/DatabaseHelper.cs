using System.Windows.Forms;
using ParkingLib;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Globalization;
using System.IO;

namespace Park_Go
{
    public class DatabaseHelper
    {
        private readonly string databasePath =
            Path.Combine(Application.StartupPath, "ParkingDB.db");

        private string connectionString
        {
            get
            {
                return "Data Source=" + databasePath +
                       ";Version=3;";
            }
        }

        public DatabaseHelper()
        {
            EnsureDatabase();
        }

        public SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }

        private void EnsureDatabase()
        {
            if (!File.Exists(databasePath))
            {
                SQLiteConnection.CreateFile(databasePath);
            }

            using (SQLiteConnection connection = GetConnection())
            {
                connection.Open();

                string query = @"
                    CREATE TABLE IF NOT EXISTS Parking
                    (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        PlateNo TEXT,
                        VehicleType TEXT,
                        TimeIn TEXT NOT NULL,
                        TimeOut TEXT,
                        Hours INTEGER,
                        Fee REAL,
                        Status TEXT NOT NULL DEFAULT 'On Hold'
                    );
                ";

                using (SQLiteCommand command =
                    new SQLiteCommand(query, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        public bool TestConnection()
        {
            try
            {
                using (SQLiteConnection connection = GetConnection())
                {
                    connection.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        public void EnsureStatusColumn()
        {
            using (SQLiteConnection connection = GetConnection())
            {
                connection.Open();

                string query = @"
                    UPDATE Parking
                    SET Status = CASE
                        WHEN TimeOut IS NULL THEN 'On Hold'
                        ELSE 'Completed'
                    END;
                ";

                using (SQLiteCommand command =
                    new SQLiteCommand(query, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        public List<ParkingRecord> GetAllParkingRecords()
        {
            List<ParkingRecord> parkingRecords =
                new List<ParkingRecord>();

            using (SQLiteConnection connection = GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT PlateNo, VehicleType, TimeIn,
                           TimeOut, Hours, Fee, Status
                    FROM Parking
                    ORDER BY Id DESC;
                ";

                using (SQLiteCommand command =
                    new SQLiteCommand(query, connection))
                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ParkingRecord record = new ParkingRecord();

                        record.PlateNo = reader["PlateNo"].ToString().Trim();
                        record.Vehicle = reader["VehicleType"].ToString().Trim();

                        record.TimeIn = DateTime.Parse(
                            reader["TimeIn"].ToString(),
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.RoundtripKind);

                        record.TimeOut = reader["TimeOut"] == DBNull.Value
                            ? (DateTime?)null
                            : DateTime.Parse(
                                reader["TimeOut"].ToString(),
                                CultureInfo.InvariantCulture,
                                DateTimeStyles.RoundtripKind);

                        record.Hours = reader["Hours"] == DBNull.Value
                            ? (int?)null
                            : Convert.ToInt32(reader["Hours"]);

                        record.Fee = reader["Fee"] == DBNull.Value
                            ? (double?)null
                            : Convert.ToDouble(reader["Fee"]);

                        record.Status = reader["Status"].ToString();

                        parkingRecords.Add(record);
                    }
                }
            }

            return parkingRecords;
        }

        public void AddParkingRecord(ParkingRecord record)
        {
            using (SQLiteConnection connection = GetConnection())
            {
                connection.Open();

                string query = @"
                    INSERT INTO Parking
                    (PlateNo, VehicleType, TimeIn, TimeOut,
                     Hours, Fee, Status)
                    VALUES
                    (@PlateNo, @VehicleType, @TimeIn, @TimeOut,
                     @Hours, @Fee, @Status);
                ";

                using (SQLiteCommand command =
                    new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@PlateNo", record.PlateNo);

                    command.Parameters.AddWithValue(
                        "@VehicleType", record.Vehicle);

                    command.Parameters.AddWithValue(
                        "@TimeIn", record.TimeIn.ToString(
                            "o", CultureInfo.InvariantCulture));

                    command.Parameters.AddWithValue(
                        "@TimeOut",
                        record.TimeOut.HasValue
                            ? (object)record.TimeOut.Value.ToString(
                                "o", CultureInfo.InvariantCulture)
                            : DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@Hours",
                        record.Hours.HasValue
                            ? (object)record.Hours.Value
                            : DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@Fee",
                        record.Fee.HasValue
                            ? (object)record.Fee.Value
                            : DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@Status", record.Status);

                    command.ExecuteNonQuery();
                }
            }
        }

        public void DeleteParkingRecord(string plateNo, DateTime timeIn)
        {
            using (SQLiteConnection connection = GetConnection())
            {
                connection.Open();

                string query = @"
                    DELETE FROM Parking
                    WHERE PlateNo = @PlateNo
                      AND TimeIn = @TimeIn;
                ";

                using (SQLiteCommand command =
                    new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@PlateNo", plateNo);

                    command.Parameters.AddWithValue(
                        "@TimeIn", timeIn.ToString(
                            "o", CultureInfo.InvariantCulture));

                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        throw new Exception(
                            "The parking record could not be found in the database.");
                    }
                }
            }
        }

        public void UpdateParkingRecord(ParkingRecord record)
        {
            using (SQLiteConnection connection = GetConnection())
            {
                connection.Open();

                string query = @"
                    UPDATE Parking
                    SET TimeOut = @TimeOut,
                        Hours = @Hours,
                        Fee = @Fee,
                        Status = @Status
                    WHERE PlateNo = @PlateNo
                      AND TimeIn = @TimeIn;
                ";

                using (SQLiteCommand command =
                    new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@TimeOut",
                        record.TimeOut.HasValue
                            ? (object)record.TimeOut.Value.ToString(
                                "o", CultureInfo.InvariantCulture)
                            : DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@Hours",
                        record.Hours.HasValue
                            ? (object)record.Hours.Value
                            : DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@Fee",
                        record.Fee.HasValue
                            ? (object)record.Fee.Value
                            : DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@Status", record.Status);

                    command.Parameters.AddWithValue(
                        "@PlateNo", record.PlateNo);

                    command.Parameters.AddWithValue(
                        "@TimeIn", record.TimeIn.ToString(
                            "o", CultureInfo.InvariantCulture));

                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        throw new Exception(
                            "The parking record could not be found in the database.");
                    }
                }
            }
        }
    }
}
