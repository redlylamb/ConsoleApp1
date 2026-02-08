namespace OOP_Fundamentals_Library
{
    public class PayrollSystem
    {
        //теперь принимает только Employee (или наследников)
        public void ProcessSalary(Employee employee)
        {
            //вызываем виртуальный метод, и объект сам решает что делать
            employee.ProcessPayroll();
        }

        //метод для расчёта бонуса сотруднику
        public decimal CalculateBonus(Employee employee, int years, bool hasCertification)
        {
            decimal bonus = 0;

            //менеджеры получают больше
            if (employee is Manager)
            {
                bonus = employee.Salary * 0.2m;
            }
            else
            {
                bonus = employee.Salary * 0.1m;
            }

            if (years > 5) bonus += 500;
            if (hasCertification) bonus += 300;

            return bonus;
        }
    }
}
