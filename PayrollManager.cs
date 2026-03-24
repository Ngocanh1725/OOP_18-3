using System;

namespace PayrollManagement
{
    /// <summary>
    /// Lớp quản lý trả lương, thực hiện quản lý danh sách và in báo cáo.
    /// Tự xây dựng logic mảng động thay vì dùng cấu trúc dữ liệu có sẵn của C#.
    /// </summary>
    public class PayrollManager
    {
        private Employee[] employees;
        private int employeeCount;

        public PayrollManager(int initialCapacity = 10)
        {
            this.employees = new Employee[initialCapacity];
            this.employeeCount = 0;
        }

        public void AddEmployee(Employee emp)
        {
            // Tự động mở rộng mảng nếu vượt quá kích thước hiện tại (Tránh dùng List<T>)
            if (this.employeeCount >= this.employees.Length)
            {
                ExpandArray();
            }

            this.employees[this.employeeCount] = emp;
            this.employeeCount++;
        }

        private void ExpandArray()
        {
            int newCapacity = this.employees.Length * 2;
            Employee[] newArray = new Employee[newCapacity];

            for (int i = 0; i < this.employeeCount; i++)
            {
                newArray[i] = this.employees[i];
            }

            this.employees = newArray;
        }

        public void PrintPayrollSummary()
        {
            Console.WriteLine(new string('-', 85));
            Console.WriteLine(string.Format("{0,-25} | {1,-25} | {2,-25}", "Tên nhân viên", "Lương thực nhận (Net)", "Tổng chi phí Cty (Gross)"));
            Console.WriteLine(new string('-', 85));

            double totalCompanyCost = 0;

            for (int i = 0; i < this.employeeCount; i++)
            {
                Employee emp = this.employees[i];
                double netSalary = emp.CalculateNetSalary();
                double grossSalary = emp.CalculateGrossSalary();

                totalCompanyCost += grossSalary;

                Console.WriteLine(string.Format("{0,-25} | {1,-25:#,##0.00} | {2,-25:#,##0.00}",
                    emp.GetName(),
                    netSalary,
                    grossSalary));
            }

            Console.WriteLine(new string('-', 85));
            Console.WriteLine(string.Format("TỔNG CHI PHÍ TOÀN CÔNG TY: {0:#,##0.00}", totalCompanyCost));
            Console.WriteLine(new string('-', 85));
        }
    }
}