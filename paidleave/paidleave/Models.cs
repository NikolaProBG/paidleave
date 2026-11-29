using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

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

        // Паролата не се пази в открит вид. Записват се само солта и хешът (PBKDF2).
        public string PasswordSalt { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;

        // Старо поле от предишната версия, в която паролата се пазеше като текст.
        // Чете се само за да се мигрират стари файлове с данни и никога не се записва обратно.
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Password { get; set; }

        public Role UserRole { get; set; }
        public int VacationDaysRemaining { get; set; } = 20;

        // Задава нова парола: генерира случайна сол и пази само хеша.
        public void SetPassword(string password)
        {
            PasswordSalt = PasswordHasher.NewSalt();
            PasswordHash = PasswordHasher.Hash(password, PasswordSalt);
            Password = null;
        }

        // Проверява въведена парола срещу записания хеш.
        public bool CheckPassword(string password)
        {
            return PasswordHasher.Verify(password, PasswordSalt, PasswordHash);
        }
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
                        MigratePlainTextPasswords();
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

        // Файлове от предишната версия съдържат паролите като текст.
        // При първото зареждане ги заменяме с хеш и презаписваме файла.
        private static void MigratePlainTextPasswords()
        {
            bool changed = false;

            foreach (var user in Users)
            {
                if (!string.IsNullOrEmpty(user.Password))
                {
                    user.SetPassword(user.Password);
                    changed = true;
                }
            }

            if (changed)
            {
                SaveData();
            }
        }

        private static void InitializeDefaults()
        {
            // Демо акаунти. Паролата "123" е само за демонстрация и се записва като хеш.
            var employee = new User { Username = "employee", UserRole = Role.Employee, VacationDaysRemaining = 18 };
            employee.SetPassword("123");

            var ceo = new User { Username = "ceo", UserRole = Role.CEO, VacationDaysRemaining = 25 };
            ceo.SetPassword("123");

            Users = new List<User> { employee, ceo };

            LeaveRequests = new List<LeaveRequest>
            {
                new LeaveRequest { Id = 1, EmployeeName = "employee", StartDate = DateTime.Today.AddDays(5), EndDate = DateTime.Today.AddDays(7), Reason = "Family trip", Status = RequestStatus.Pending }
            };

            SaveData();
        }
    }
}