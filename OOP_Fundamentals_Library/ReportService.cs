namespace OOP_Fundamentals_Library
{
    //если работник - обычный, то вызовется его рапорт, если менеджер - переопределится
    public class ReportService
    {
        //один метод для всех типов
        public static void GenerateReport(Employee employee)
        {
            employee.PrintReport();
        }
    }
}