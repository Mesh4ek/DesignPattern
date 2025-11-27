// In case you need some guidance: https://refactoring.guru/design-patterns/adapter
namespace DesignPattern.Adapter
{
    public class EmployeeAdapter : ITarget
    {
        private readonly BillingSystem thirdPartyBillingSystem = new();
        
        public void ProcessCompanySalary(string[,] employeesArray)
        {
            var employees = new List<Employee>();

            var rowCount = employeesArray.GetLength(0);

            for (int i = 0; i < rowCount; i++)
            {
                var id = int.Parse(employeesArray[i, 0]);
                var name = employeesArray[i, 1];
                var designation = employeesArray[i, 2];
                var salary = decimal.Parse(employeesArray[i, 3]);

                var employee = new Employee(id, name, designation, salary);
                employees.Add(employee);
            }

            Console.WriteLine("Adapter converted employee string array to List<Employee>.\n");

            thirdPartyBillingSystem.ProcessSalary(employees);
        }
    }
}