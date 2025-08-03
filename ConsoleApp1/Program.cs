using System;
using System.Collections.Generic;



namespace TEST_WEEK2
{
    class Program
    {// Đọc số nguyên an toàn
        static int ReadIntSafely()
        {
            int result;
            string? input = Console.ReadLine();
            while (!int.TryParse(input, out result))
            {
                Console.Write("Giá trị không hợp lệ. Nhập lại: ");
                input = Console.ReadLine();
            }
            return result;
        }

        // Đọc chuỗi không được để trống
        static string ReadNonEmptyString()
        {
            string? input = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(input))
            {
                Console.Write("Không được để trống. Nhập lại: ");
                input = Console.ReadLine();
            }
            return input;
        }
        static void Main(string[] args)
        {
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            List<Doctor> doctors = new List<Doctor>();
            // Tạo bác sĩ
            Console.WriteLine("Nhập số lượng bác sĩ:");
            int SLBS = ReadIntSafely();
            for (int i = 0; i < SLBS; i++)
            {
                Console.WriteLine($"Nhập thông tin bác sĩ thứ {i + 1}:");
                Console.Write("Tên: ");
                string name = ReadNonEmptyString();
                Console.Write("Số điện thoại: ");
                string phoneNumber = ReadNonEmptyString();
                Console.Write("ID: ");
                string id = ReadNonEmptyString();
                Console.Write("Bệnh viện: ");
                string hospital = ReadNonEmptyString();
                Console.Write("Thâm niên (năm): ");
                int seniority = ReadIntSafely();
                Doctor doctor = new Doctor(name, phoneNumber, id, hospital, seniority);
                
                Console.WriteLine("Nhập số lượng bệnh nhân của bác sĩ này:");
                int SLBN = ReadIntSafely();
                for (int j = 0; j < SLBN; j++)
                {
                    Console.WriteLine($"Nhập thông tin bệnh nhân thứ {j + 1} của bác sĩ {name}:");
                    Console.Write("Tên: ");
                    string patientName = ReadNonEmptyString();
                    Console.Write("Số điện thoại: ");
                    string patientPhoneNumber = ReadNonEmptyString();
                    Console.Write("ID: ");
                    string patientId = ReadNonEmptyString();
                    Console.Write("Bệnh: ");
                    string disease = ReadNonEmptyString();
                    Console.Write("Địa chỉ: ");
                    string address = ReadNonEmptyString();
                    Console.Write("Người giám hộ: ");
                    string guardian = ReadNonEmptyString();
                    Patient patient = new Patient(patientName, patientPhoneNumber, patientId, disease, address, guardian);
                    doctor.AddPatient(patient);
                }
                doctors.Add(doctor);


            }
            // Hiển thị thông tin bác sĩ và bệnh nhân
            foreach (var doctor in doctors)
            {
                Display.ShowInfor(doctor);
            }
        }
    }

    public class User
    {
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public string ID { get; set; }
        public User(string name, string phonenumber, string id)
        {
            Name = name;
            PhoneNumber = phonenumber;
            ID = id;

        }
        //method lấy thông tin người dùng
        public virtual string GetInfo()
        {
            return $"Name: {Name}\nPhone: {PhoneNumber}\nID: {ID}";
        }



    }
    public class Doctor : User
    {
        public string Hospital { get; set; }
        public int Seniority { get; set; }
        public Doctor(string name, string phonenumber, string id, string hospital, int seniority
            ) : base(name, phonenumber, id)
        {
            Hospital = hospital;
            Seniority = seniority;

        }
        public List<Patient> patients { get; } = new List<Patient>();
        public void AddPatient(Patient patient)
        {
            patients.Add(patient);
        }
        //method lấy thông tin bệnh nhân mà bsi quản lý
        public string GetPatientInfo()
        {

            if (patients.Count == 0)
            {
                return "No patients assigned.";
            }
            var infor = new System.Text.StringBuilder();
            foreach (var p in patients)
            {
                infor.AppendLine($"\nName: {p.Name}, Phone: {p.PhoneNumber}, ID: {p.ID}, Disease: {p.Disease}, Address: {p.Address}, Guardian: {p.Guardian}\n");
            }
            return infor.ToString();
        }


    }
    public class Patient : User
    {
        public string Disease { get; set; }
        public string Address { get; set; }
        public string Guardian { get; set; }
        public Patient(string name, string phonenumber, string id, string disease, string address, string guardian) : base(name, phonenumber, id)
        {
            Disease = disease;
            Address = address;
            Guardian = guardian;
        }
        public override string GetInfo()
        {
            return base.GetInfo() + $"\nDisease: {Disease}\nAddress: {Address}\nGuardian: {Guardian}";
        }

    }
    public static class Display
    {
        public static void ShowInfor(Doctor doctor)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"====================\nDoctor Name: {doctor.Name}\n" +
                              $"Phone Number: {doctor.PhoneNumber}\n" +
                              $"ID: {doctor.ID}\n" +
                              $"Hospital: {doctor.Hospital}\n" +
                              $"Seniority: {doctor.Seniority}\n");
            Console.ResetColor();
            if (doctor.patients.Count > 0)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("Patients:");
                Console.ResetColor();
                foreach (var p in doctor.patients)
                {

                    Console.WriteLine(p.GetInfo());

                }
            }
            else
            {
                Console.WriteLine("Không có bệnh nhân nào");

            }
        }
    }
}


