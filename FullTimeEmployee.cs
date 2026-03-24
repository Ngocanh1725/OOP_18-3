namespace PayrollManagement
{
    /// <summary>
    /// Lớp nhân viên chính thức
    /// </summary>
    public class FullTimeEmployee : Employee
    {
        private double baseSalary;
        private double otHours;
        private double hourlyRate;

        public FullTimeEmployee(string id, string name, double baseSalary, double otHours, double hourlyRate)
            : base(id, name)
        {
            this.baseSalary = baseSalary;
            this.otHours = otHours;
            this.hourlyRate = hourlyRate;
        }

        public override double CalculateGrossSalary()
        {
            // Lương cứng + (Giờ OT * Đơn giá giờ * 1.5)
            return this.baseSalary + (this.otHours * this.hourlyRate * 1.5);
        }

        public override double CalculateTax()
        {
            // Thuế thu nhập: 10% tổng lương
            return CalculateGrossSalary() * 0.10;
        }
    }
}