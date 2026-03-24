namespace PayrollManagement
{
    /// <summary>
    /// Lớp nhân viên bán thời gian
    /// </summary>
    public class PartTimeEmployee : Employee
    {
        private double workingHours;
        private double hourlyRate;

        public PartTimeEmployee(string id, string name, double workingHours, double hourlyRate)
            : base(id, name)
        {
            this.workingHours = workingHours;
            this.hourlyRate = hourlyRate;
        }

        public override double CalculateGrossSalary()
        {
            // Số giờ làm việc * Đơn giá giờ
            return this.workingHours * this.hourlyRate;
        }

        public override double CalculateTax()
        {
            // Thuế thu nhập: 5% tổng lương
            return CalculateGrossSalary() * 0.05;
        }
    }
}