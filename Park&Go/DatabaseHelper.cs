using ParkingLib;
using System.Data;
using System;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace Park_Go
{
    public class DatabaseHelper
    {

        public List<ParkingRecord> GetAllParkingRecords()
        {
            List<ParkingRecord> parkingRecords = new List<ParkingRecord>();

            using (SqlConnection connection = GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT PlateNo, VehicleType, TimeIn,
                   TimeOut, Hours, Fee, Status
            FROM dbo.Parking
            ORDER BY Id DESC;
        ";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ParkingRecord record = new ParkingRecord();

                        record.PlateNo = reader["PlateNo"].ToString().Trim();
                        record.Vehicle = reader["VehicleType"].ToString().Trim();
                        record.TimeIn = Convert.ToDateTime(reader["TimeIn"]);

                        record.TimeOut = reader["TimeOut"] == DBNull.Value
                            ? (DateTime?)null
                            : Convert.ToDateTime(reader["TimeOut"]);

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

        private readonly string connectionString =
            @"Data Source=(LocalDB)\MSSQLLocalDB;
              AttachDbFilename=C:\Users\Stoomay\Documents\GitHub Projects\Parking-Fee-Log - Backup before Guna\Park&Go\ParkingDB.mdf;
              Integrated Security=True;
              Connect Timeout=30;";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public bool TestConnection()
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
        public void DeleteParkingRecord(string plateNo, DateTime timeIn)
        {
            using (SqlConnection connection = GetConnection())
            {
                connection.Open();

                string query = @"
            DELETE FROM dbo.Parking
            WHERE PlateNo = @PlateNo
              AND TimeIn = @TimeIn;
        ";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@PlateNo", SqlDbType.NVarChar, 30)
                        .Value = plateNo;

                    command.Parameters.Add("@TimeIn", SqlDbType.DateTime2)
                        .Value = timeIn;

                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        throw new Exception(
                            "The parking record could not be found in the database."
                        );
                    }
                }
            }
        }
        public void EnsureStatusColumn()
        {
            using (SqlConnection connection = GetConnection())
            {
                connection.Open();

                // Step 1: Check whether Status exists.
                string checkQuery = @"
            IF COL_LENGTH('dbo.Parking', 'Status') IS NULL
            BEGIN
                ALTER TABLE dbo.Parking
                ADD Status NVARCHAR(20) NOT NULL
                    CONSTRAINT DF_Parking_Status DEFAULT 'On Hold';
            END;
        ";

                using (SqlCommand command = new SqlCommand(checkQuery, connection))
                {
                    command.ExecuteNonQuery();
                }

                // Step 2: Update existing records.
                string updateQuery = @"
            UPDATE dbo.Parking
            SET Status = CASE
                WHEN TimeOut IS NULL THEN 'On Hold'
                ELSE 'Completed'
            END;
        ";

                using (SqlCommand command = new SqlCommand(updateQuery, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }
        public void AddParkingRecord(ParkingRecord record)
        {
            using (SqlConnection connection = GetConnection())
            {
                connection.Open();

                string query = @"
            INSERT INTO dbo.Parking
            (PlateNo, VehicleType, TimeIn, TimeOut, Hours, Fee, Status)
            VALUES
            (@PlateNo, @VehicleType, @TimeIn, @TimeOut, @Hours, @Fee, @Status);
        ";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@PlateNo", SqlDbType.NVarChar, 30)
                        .Value = record.PlateNo;

                    command.Parameters.Add("@VehicleType", SqlDbType.NVarChar, 30)
                        .Value = record.Vehicle;

                    command.Parameters.Add("@TimeIn", SqlDbType.DateTime2)
                        .Value = record.TimeIn;

                    command.Parameters.Add("@TimeOut", SqlDbType.DateTime2)
                        .Value = record.TimeOut.HasValue
                            ? (object)record.TimeOut.Value
                            : DBNull.Value;

                    command.Parameters.Add("@Hours", SqlDbType.Int)
                        .Value = record.Hours.HasValue
                            ? (object)record.Hours.Value
                            : DBNull.Value;

                    SqlParameter feeParameter =
                        command.Parameters.Add("@Fee", SqlDbType.Decimal);

                    feeParameter.Precision = 10;
                    feeParameter.Scale = 2;
                    feeParameter.Value = record.Fee.HasValue
                        ? (object)Convert.ToDecimal(record.Fee.Value)
                        : DBNull.Value;

                    command.Parameters.Add("@Status", SqlDbType.NVarChar, 20)
                        .Value = record.Status;

                    command.ExecuteNonQuery();
                }
            }
        }
        public void UpdateParkingRecord(ParkingRecord record)
        {
            using (SqlConnection connection = GetConnection())
            {
                connection.Open();

                string query = @"
            UPDATE dbo.Parking
            SET TimeOut = @TimeOut,
                Hours = @Hours,
                Fee = @Fee,
                Status = @Status
            WHERE PlateNo = @PlateNo
              AND TimeIn = @TimeIn;
        ";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@TimeOut", SqlDbType.DateTime2)
                        .Value = record.TimeOut.HasValue
                            ? (object)record.TimeOut.Value
                            : DBNull.Value;

                    command.Parameters.Add("@Hours", SqlDbType.Int)
                        .Value = record.Hours.HasValue
                            ? (object)record.Hours.Value
                            : DBNull.Value;

                    SqlParameter feeParameter =
                        command.Parameters.Add("@Fee", SqlDbType.Decimal);

                    feeParameter.Precision = 10;
                    feeParameter.Scale = 2;
                    feeParameter.Value = record.Fee.HasValue
                        ? (object)Convert.ToDecimal(record.Fee.Value)
                        : DBNull.Value;

                    command.Parameters.Add("@Status", SqlDbType.NVarChar, 20)
                        .Value = record.Status;

                    command.Parameters.Add("@PlateNo", SqlDbType.NVarChar, 30)
                        .Value = record.PlateNo;

                    command.Parameters.Add("@TimeIn", SqlDbType.DateTime2)
                        .Value = record.TimeIn;

                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        throw new Exception("The parking record could not be found in the database.");
                    }
                }
            }
        }
    }
}
