using System;

namespace PayrollManagement
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8; // Hỗ trợ gõ tiếng Việt có dấu

            PayrollManager manager = new PayrollManager(2); // Cố tình set mảng nhỏ để test hàm ExpandArray

            bool isRunning = true;
            while (isRunning)
            {
                Console.WriteLine("\n--- MENU QUẢN LÝ NHÂN SỰ ---");
                Console.WriteLine("1. Thêm nhân viên Full-time");
                Console.WriteLine("2. Thêm nhân viên Part-time");
                Console.WriteLine("3. Thêm nhân viên Hợp đồng (Contractor)");
                Console.WriteLine("4. Xuất báo cáo tổng hợp và Thoát");
                Console.Write("Chọn chức năng (1-4): ");

                string choice = Console.ReadLine();

                if (choice == "4")
                {
                    isRunning = false;
                    continue;
                }

                if (choice != "1" && choice != "2" && choice != "3")
                {
                    Console.WriteLine("Lựa chọn không hợp lệ, vui lòng thử lại.");
                    continue;
                }

                Console.Write("Nhập mã nhân viên: ");
                string id = Console.ReadLine();
                Console.Write("Nhập tên nhân viên: ");
                string name = Console.ReadLine();

                Employee emp = null;

                try
                {
                    switch (choice)
                    {
                        case "1":
                            Console.Write("Nhập lương cứng: ");
                            double baseSalary = double.Parse(Console.ReadLine());
                            Console.Write("Nhập số giờ OT: ");
                            double otHours = double.Parse(Console.ReadLine());
                            Console.Write("Nhập đơn giá giờ OT: ");
                            double hourlyRateFT = double.Parse(Console.ReadLine());

                            emp = new FullTimeEmployee(id, name, baseSalary, otHours, hourlyRateFT);
                            break;
                        case "2":
                            Console.Write("Nhập số giờ làm việc: ");
                            double workingHours = double.Parse(Console.ReadLine());
                            Console.Write("Nhập đơn giá giờ làm: ");
                            double hourlyRatePT = double.Parse(Console.ReadLine());

                            emp = new PartTimeEmployee(id, name, workingHours, hourlyRatePT);
                            break;
                        case "3":
                            Console.Write("Nhập giá trị hợp đồng trọn gói: ");
                            double contractValue = double.Parse(Console.ReadLine());

                            emp = new Contractor(id, name, contractValue);
                            break;
                    }

                    if (emp != null)
                    {
                        manager.AddEmployee(emp);
                        Console.WriteLine("=> Đã thêm nhân viên thành công!");
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("=> Lỗi: Dữ liệu lương/giờ làm phải là số! Vui lòng thao tác lại.");
                }
            }

            Console.WriteLine("\n");
            // Xuất báo cáo tổng hợp
            manager.PrintPayrollSummary();

            Console.WriteLine("\nNhấn phím Enter để thoát chương trình...");
            Console.ReadLine();
        }
    }
}