namespace PayrollManagement
{
    /// <summary>
    /// Lớp nhân viên hợp đồng trọn gói
    /// </summary>
    public class Contractor : Employee
    {
        private double contractValue;

        public Contractor(string id, string name, double contractValue)
            : base(id, name)
        {
            this.contractValue = contractValue;
        }

        public override double CalculateGrossSalary()
        {
            // Giá trị hợp đồng trọn gói
            return this.contractValue;
        }

        public override double CalculateTax()
        {
            // Không khấu trừ thuế tại nguồn
            return 0.0;
        }
    }
}