namespace libCompEmp;

public class Repository : IRepository
{
    private CEFactory? _factory;

    public ApplicationContext Context { get; }

    public Repository(ApplicationContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        Context = context;
    }

    public void FactoryRegistration(CEFactory factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        _factory = factory;
    }

    public Company? AddCompany(string companyName)
    {
        if (_factory == null)
            return null;

        try
        {
            return _factory.CreateCompany(companyName);
        }
        catch (ArgumentException)
        {
            return null;
        }
    }

    public int AddCompanies(List<Company> companieslist)
    {
        ArgumentNullException.ThrowIfNull(companieslist);

        Context.Companies.Clear();

        foreach (var company in companieslist)
            Context.Companies.Add(company);

        return Context.Companies.Count;
    }

    public Company? UpdateCompany(Company company)
    {
        ArgumentNullException.ThrowIfNull(company);

        var existing = GetCompany(company.Id);

        if (existing == null)
            return null;

        if (string.IsNullOrWhiteSpace(company.Name))
            throw new ArgumentException("Name cannot be null or empty.");

        existing.Name = company.Name;
        return existing;
    }

    public void RemoveCompany(Company company)
    {
        ArgumentNullException.ThrowIfNull(company);

        var existing = GetCompany(company.Id);

        if (existing == null)
            return;

        foreach (var employee in existing.Employees)
            employee.Company = null;

        existing.Employees.Clear();
        Context.Companies.Remove(existing);
    }

    public IEnumerable<Company> GetCompanies()
    {
        return Context.Companies.ToList();
    }

    public Company? GetCompany(int id)
    {
        if (id <= 0)
            return null;

        return Context.Companies.FirstOrDefault(c => c.Id == id);
    }

    public Employee? AddEmployee(string employeeName, Company company)
    {
        if (_factory == null)
            return null;

        try
        {
            return _factory.CreateEmployee(employeeName, company);
        }
        catch (ArgumentException)
        {
            return null;
        }
    }

    public Employee? AddEmployee(string employeeName, int companyId)
    {
        if (_factory == null)
            return null;

        try
        {
            return _factory.CreateEmployee(employeeName, companyId);
        }
        catch (ArgumentException)
        {
            return null;
        }
    }

    public int AddEmployees(List<Employee> emplist, Company company)
    {
        ArgumentNullException.ThrowIfNull(emplist);
        ArgumentNullException.ThrowIfNull(company);

        var existing = GetCompany(company.Id);

        if (existing == null)
            return 0;

        existing.Employees.Clear();

        foreach (var employee in emplist)
        {
            employee.Company = existing;
            employee.CompanyId = existing.Id;
            existing.Employees.Add(employee);
        }

        return existing.Employees.Count;
    }

    public Employee? UpdateEmployee(Employee employee, Company company)
    {
        ArgumentNullException.ThrowIfNull(employee);
        ArgumentNullException.ThrowIfNull(company);

        var existingCompany = GetCompany(company.Id);

        if (existingCompany == null)
            return null;

        var existingEmployee = existingCompany.Employees
            .FirstOrDefault(e => e.Id == employee.Id);

        if (existingEmployee == null)
            return null;

        if (string.IsNullOrWhiteSpace(employee.Name))
            throw new ArgumentException("Name cannot be null or empty.");

        existingEmployee.Name = employee.Name;
        return existingEmployee;
    }

    public void RemoveEmployee(Employee employee, Company company)
    {
        ArgumentNullException.ThrowIfNull(employee);
        ArgumentNullException.ThrowIfNull(company);

        var existingCompany = GetCompany(company.Id);

        if (existingCompany == null)
            return;

        var existingEmployee = existingCompany.Employees
            .FirstOrDefault(e => e.Id == employee.Id);

        if (existingEmployee == null)
            return;

        existingEmployee.Company = null;
        existingCompany.Employees.Remove(existingEmployee);
    }

    public IEnumerable<Employee> GetEmployees(Company company)
    {
        if (company == null)
            return Enumerable.Empty<Employee>();

        var existing = GetCompany(company.Id);

        if (existing == null)
            return Enumerable.Empty<Employee>();

        return existing.Employees.ToList();
    }

    public Employee? GetEmployee(int employeeId, int companyId)
    {
        if (employeeId <= 0 || companyId <= 0)
            return null;

        var company = GetCompany(companyId);

        if (company == null)
            return null;

        return company.Employees.FirstOrDefault(e => e.Id == employeeId);
    }
}