using libCompEmp;

namespace CEConsole;

public class Menu
{
    private readonly Repository _repository;

    public Menu()
    {
        _repository = AppContextInitializer.CreateRepository();
    }

    public void Run()
    {
        bool running = true;

        while (running)
        {
            ViewUtils.PrintHeader("Менеджмент компаний и сотрудников");

            Console.WriteLine("1. Управление компаниями");
            Console.WriteLine("2. Управление сотрудниками");
            Console.WriteLine("3. Просмотр данных");
            Console.WriteLine("4. Очистка всех данных");
            Console.WriteLine("5. Выход");

            int choice = ConsoleInput.ReadInt("Выберите пункт: ");

            switch (choice)
            {
                case 1:
                    CompanyMenu();
                    break;
                case 2:
                    EmployeeMenu();
                    break;
                case 3:
                    ViewData();
                    break;
                case 4:
                    ClearData();
                    break;
                case 5:
                    running = false;
                    break;
                default:
                    ViewUtils.PrintError("Неверный пункт меню.");
                    break;
            }

            if (running)
            {
                Console.WriteLine();
                Console.WriteLine("Нажмите Enter, чтобы продолжить...");
                Console.ReadLine();
            }
        }
    }

    private void CompanyMenu()
    {
        bool back = false;

        while (!back)
        {
            ViewUtils.PrintHeader("Управление компаниями");

            Console.WriteLine("1. Добавить компанию");
            Console.WriteLine("2. Показать список компаний");
            Console.WriteLine("3. Обновить компанию");
            Console.WriteLine("4. Удалить компанию");
            Console.WriteLine("5. Назад");

            int choice = ConsoleInput.ReadInt("Выберите пункт: ");

            switch (choice)
            {
                case 1:
                    AddCompany();
                    break;
                case 2:
                    ShowCompanies();
                    break;
                case 3:
                    UpdateCompany();
                    break;
                case 4:
                    DeleteCompany();
                    break;
                case 5:
                    back = true;
                    break;
                default:
                    ViewUtils.PrintError("Неверный пункт меню.");
                    break;
            }

            if (!back)
            {
                Console.WriteLine();
                Console.WriteLine("Нажмите Enter, чтобы продолжить...");
                Console.ReadLine();
            }
        }
    }

    private void AddCompany()
    {
        string? name = ConsoleInput.ReadString("Введите название компании: ");

        if (string.IsNullOrWhiteSpace(name))
        {
            ViewUtils.PrintError("Название компании не может быть пустым.");
            return;
        }

        var company = _repository.AddCompany(name);

        if (company == null)
        {
            ViewUtils.PrintError("Не удалось добавить компанию.");
            return;
        }

        ViewUtils.PrintMessage($"Компания успешно добавлена. ID: {company.Id}");
    }

    private void ShowCompanies()
    {
        var companies = _repository.GetCompanies().ToList();

        if (companies.Count == 0)
        {
            ViewUtils.PrintMessage("Список компаний пуст.");
            return;
        }

        foreach (var company in companies)
        {
            ViewUtils.PrintCompanyInfo(company);
        }
    }

    private void UpdateCompany()
    {
        int id = ConsoleInput.ReadInt("Введите ID компании: ");

        if (id <= 0)
        {
            ViewUtils.PrintError("ID должен быть положительным числом.");
            return;
        }

        var company = _repository.GetCompany(id);

        if (company == null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            return;
        }

        string? name = ConsoleInput.ReadString("Введите новое название: ");

        if (string.IsNullOrWhiteSpace(name))
        {
            ViewUtils.PrintError("Название компании не может быть пустым.");
            return;
        }

        var updated = _repository.UpdateCompany(new Company(name, id));

        if (updated == null)
        {
            ViewUtils.PrintError("Не удалось обновить компанию.");
            return;
        }

        ViewUtils.PrintMessage("Компания успешно обновлена.");
    }

    private void DeleteCompany()
    {
        int id = ConsoleInput.ReadInt("Введите ID компании: ");

        if (id <= 0)
        {
            ViewUtils.PrintError("ID должен быть положительным числом.");
            return;
        }

        var company = _repository.GetCompany(id);

        if (company == null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            return;
        }

        if (!ConsoleInput.Confirm("Удалить компанию и всех её сотрудников? (y/n): "))
        {
            ViewUtils.PrintMessage("Удаление отменено.");
            return;
        }

        _repository.RemoveCompany(company);

        ViewUtils.PrintMessage("Компания успешно удалена.");
    }

    private void EmployeeMenu()
    {
        bool back = false;

        while (!back)
        {
            ViewUtils.PrintHeader("Управление сотрудниками");

            Console.WriteLine("1. Добавить сотрудника");
            Console.WriteLine("2. Показать список сотрудников");
            Console.WriteLine("3. Обновить сотрудника");
            Console.WriteLine("4. Удалить сотрудника");
            Console.WriteLine("5. Назад");

            int choice = ConsoleInput.ReadInt("Выберите пункт: ");

            switch (choice)
            {
                case 1:
                    AddEmployee();
                    break;
                case 2:
                    ShowEmployees();
                    break;
                case 3:
                    UpdateEmployee();
                    break;
                case 4:
                    DeleteEmployee();
                    break;
                case 5:
                    back = true;
                    break;
                default:
                    ViewUtils.PrintError("Неверный пункт меню.");
                    break;
            }

            if (!back)
            {
                Console.WriteLine();
                Console.WriteLine("Нажмите Enter, чтобы продолжить...");
                Console.ReadLine();
            }
        }
    }

    private void AddEmployee()
    {
        int companyId = ConsoleInput.ReadInt("Введите ID компании: ");

        if (companyId <= 0)
        {
            ViewUtils.PrintError("ID компании должен быть положительным числом.");
            return;
        }

        var company = _repository.GetCompany(companyId);

        if (company == null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            return;
        }

        string? name = ConsoleInput.ReadString("Введите имя сотрудника: ");

        if (string.IsNullOrWhiteSpace(name))
        {
            ViewUtils.PrintError("Имя сотрудника не может быть пустым.");
            return;
        }

        var employee = _repository.AddEmployee(name, company);

        if (employee == null)
        {
            ViewUtils.PrintError("Не удалось добавить сотрудника.");
            return;
        }

        ViewUtils.PrintMessage($"Сотрудник успешно добавлен. ID: {employee.Id}");
    }

    private void ShowEmployees()
    {
        int companyId = ConsoleInput.ReadInt("Введите ID компании: ");

        if (companyId <= 0)
        {
            ViewUtils.PrintError("ID компании должен быть положительным числом.");
            return;
        }

        var company = _repository.GetCompany(companyId);

        if (company == null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            return;
        }

        var employees = _repository.GetEmployees(company).ToList();

        if (employees.Count == 0)
        {
            ViewUtils.PrintMessage("В этой компании пока нет сотрудников.");
            return;
        }

        foreach (var employee in employees)
        {
            ViewUtils.PrintEmployeeInfo(employee);
        }
    }

    private void UpdateEmployee()
    {
        int companyId = ConsoleInput.ReadInt("Введите ID компании: ");

        if (companyId <= 0)
        {
            ViewUtils.PrintError("ID компании должен быть положительным числом.");
            return;
        }

        var company = _repository.GetCompany(companyId);

        if (company == null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            return;
        }

        int employeeId = ConsoleInput.ReadInt("Введите ID сотрудника: ");

        if (employeeId <= 0)
        {
            ViewUtils.PrintError("ID сотрудника должен быть положительным числом.");
            return;
        }

        var employee = _repository.GetEmployee(employeeId, companyId);

        if (employee == null)
        {
            ViewUtils.PrintError("Сотрудник не найден.");
            return;
        }

        string? name = ConsoleInput.ReadString("Введите новое имя сотрудника: ");

        if (string.IsNullOrWhiteSpace(name))
        {
            ViewUtils.PrintError("Имя сотрудника не может быть пустым.");
            return;
        }

        var updated = _repository.UpdateEmployee(
            new Employee(name, employeeId, companyId), company);

        if (updated == null)
        {
            ViewUtils.PrintError("Не удалось обновить сотрудника.");
            return;
        }

        ViewUtils.PrintMessage("Данные сотрудника успешно обновлены.");
    }

    private void DeleteEmployee()
    {
        int companyId = ConsoleInput.ReadInt("Введите ID компании: ");

        if (companyId <= 0)
        {
            ViewUtils.PrintError("ID компании должен быть положительным числом.");
            return;
        }

        var company = _repository.GetCompany(companyId);

        if (company == null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            return;
        }

        int employeeId = ConsoleInput.ReadInt("Введите ID сотрудника: ");

        if (employeeId <= 0)
        {
            ViewUtils.PrintError("ID сотрудника должен быть положительным числом.");
            return;
        }

        var employee = _repository.GetEmployee(employeeId, companyId);

        if (employee == null)
        {
            ViewUtils.PrintError("Сотрудник не найден.");
            return;
        }

        if (!ConsoleInput.Confirm("Удалить сотрудника? (y/n): "))
        {
            ViewUtils.PrintMessage("Удаление отменено.");
            return;
        }

        _repository.RemoveEmployee(employee, company);

        ViewUtils.PrintMessage("Сотрудник успешно удалён.");
    }

    private void ViewData()
    {
        ViewUtils.PrintHeader("Просмотр всех данных");

        var companies = _repository.GetCompanies().ToList();

        Console.WriteLine($"Количество компаний: {companies.Count}");
        ViewUtils.PrintSeparator();

        if (companies.Count == 0)
        {
            ViewUtils.PrintMessage("Данные отсутствуют.");
            return;
        }

        foreach (var company in companies)
        {
            ViewUtils.PrintCompanyInfo(company);

            var employees = _repository.GetEmployees(company).ToList();

            if (employees.Count == 0)
            {
                Console.WriteLine("  Сотрудников нет.");
            }
            else
            {
                foreach (var employee in employees)
                {
                    Console.Write("  ");
                    ViewUtils.PrintEmployeeInfo(employee);
                }
            }

            ViewUtils.PrintSeparator();
        }
    }

    private void ClearData()
    {
        if (!ConsoleInput.Confirm("Вы действительно хотите удалить все данные? (y/n): "))
        {
            ViewUtils.PrintMessage("Очистка отменена. Данные сохранены.");
            return;
        }

        _repository.Context.Companies.Clear();

        ViewUtils.PrintMessage("Все данные успешно удалены.");
    }
}