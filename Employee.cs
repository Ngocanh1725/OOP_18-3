namespace PayrollManagement
{
    /// <summary>
    /// Lớp trừu tượng định nghĩa cấu trúc cơ bản của một nhân viên.
    /// </summary>
    public abstract class Employee
    {
        // Tính đóng gói: Thuộc tính được bảo vệ, chỉ lớp con mới có quyền truy cập trực tiếp
        protected string id;
        protected string name;

        public Employee(string id, string name)
        {
            this.id = id;
            this.name = name;
        }

        public string GetName()
        {
            return this.name;
        }

        // Tính đa hình: Các lớp con buộc phải tự định nghĩa logic tính toán

        /// <summary>
        /// Tính tổng lương (Chi phí công ty phải trả)
        /// </summary>
        public abstract double CalculateGrossSalary();

        /// <summary>
        /// Tính thuế thu nhập
        /// </summary>
        public abstract double CalculateTax();

        /// <summary>
        /// Lương thực nhận = Tổng lương - Thuế
        /// </summary>
        public double CalculateNetSalary()
        {
            return CalculateGrossSalary() - CalculateTax();
        }
    }
}