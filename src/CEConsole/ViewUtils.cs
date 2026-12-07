using libCompEmp;

namespace CEConsole;

public static class ViewUtils
{
    public static void PrintHeader(string title)
    {
        Console.Clear();
        Console.WriteLine("---------------------------------------");
        Console.WriteLine(title);
        Console.WriteLine("---------------------------------------");
    }

    public static void PrintCompanyInfo(Company company)
    {
        Console.WriteLine($"ID: {company.Id}, Компания: {company.Name}, Сотрудников: {company.Employees.Count}");
    }

    public static void PrintEmployeeInfo(Employee employee)
    {
        Console.WriteLine($"ID сотрудника: {employee.Id}, Имя: {employee.Name}, ID компании: {employee.CompanyId}");
    }

    public static void PrintSeparator()
    {
        Console.WriteLine("---------------------------------------");
    }

    public static void PrintMessage(string message)
    {
        Console.WriteLine(message);
    }

    public static void PrintError(string message)
    {
        Console.WriteLine("Ошибка: " + message);
    }
}