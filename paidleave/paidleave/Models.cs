using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace paidleave
{
    public enum Role
    {
        Employee,
        CEO
    }

    public enum RequestStatus
    {
        Pending,
        Approved,
        Rejected
    }

    public class User
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public Role UserRole { get; set; }
        public int VacationDaysRemaining { get; set; } = 20;
    }

    public class LeaveRequest
    {
        public int Id { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Reason { get; set; } = string.Empty;
        public RequestStatus Status { get; set; } = RequestStatus.Pending;
    }

    public class AppData
    {
        public List<User> Users { get; set; } = new List<User>();
        public List<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();
    }

    public static class Database
    {
        private static readonly string FilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "leave_data.json");

        public static List<User> Users { get; set; } = new List<User>();
        public static List<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();
        public static User? CurrentUser { get; set; }

        static Database()
        {
            LoadData();
        }

        public static void SaveData()
        {
            try
            {
                var data = new AppData
                {
                    Users = Users,
                    LeaveRequests = LeaveRequests
                };

                var options = new JsonSerializerOptions { WriteIndented = true };
                string jsonString = JsonSerializer.Serialize(data, options);
                File.WriteAllText(FilePath, jsonString);
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error saving data: {ex.Message}", "Save Error", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
            }
        }

        public static void LoadData()
        {
            if (File.Exists(FilePath))
            {
                try
                {
                    string jsonString = File.ReadAllText(FilePath);
                    var data = JsonSerializer.Deserialize<AppData>(jsonString);

                    if (data != null)
                    {
                        Users = data.Users;
                        LeaveRequests = data.LeaveRequests;
                    }
                }
                catch
                {
                    // If file is corrupted, fall back to defaults
                    InitializeDefaults();
                }
            }
            else
            {
                InitializeDefaults();
            }
        }

        private static void InitializeDefaults()
        {
            Users = new List<User>
            {
                new User { Username = "employee", Password = "123", UserRole = Role.Employee, VacationDaysRemaining = 18 },
                new User { Username = "ceo", Password = "123", UserRole = Role.CEO, VacationDaysRemaining = 25 }
            };

            LeaveRequests = new List<LeaveRequest>
            {
                new LeaveRequest { Id = 1, EmployeeName = "employee", StartDate = DateTime.Today.AddDays(5), EndDate = DateTime.Today.AddDays(7), Reason = "Family trip", Status = RequestStatus.Pending }
            };

            SaveData();
        }
    }
}