using Xunit;

namespace libCompEmp.Tests;

public class EmployeeTests
{
    [Fact]
    public void AddEmployee_WithoutFactory_ReturnsNull()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var company = new Company("Test", 1);
        repository.AddCompanies(new List<Company> { company });

        var result = repository.AddEmployee("Employee", company);

        Assert.Null(result);
    }

    [Fact]
    public void AddEmployee_WithFactory_AddsEmployee()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);

        var company = repository.AddCompany("Test");
        var result = repository.AddEmployee("Employee", company!);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal(company.Id, result.CompanyId);
        Assert.Single(company.Employees);
    }

    [Fact]
    public void AddEmployee_ByCompanyId_AddsEmployee()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);

        var company = repository.AddCompany("Test");
        var result = repository.AddEmployee("Employee", company!.Id);

        Assert.NotNull(result);
        Assert.Equal(company.Id, result.CompanyId);
    }

    [Fact]
    public void AddSeveralEmployees_AssignsIds()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);

        var company = repository.AddCompany("Test");

        repository.AddEmployee("First", company!);
        repository.AddEmployee("Second", company!);

        Assert.Equal(2, company.Employees.Count);
        Assert.Equal(new[] { 1, 2 }, company.Employees.Select(e => e.Id));
    }

    [Fact]
    public void GetEmployees_ReturnsAllEmployees()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);

        var company = repository.AddCompany("Test");

        repository.AddEmployee("First", company!);
        repository.AddEmployee("Second", company!);

        var result = repository.GetEmployees(company!);

        Assert.Equal(2, result.Count());
    }

    [Fact]
    public void GetEmployee_ReturnsEmployeeById()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);

        var company = repository.AddCompany("Test");
        var employee = repository.AddEmployee("Employee", company!);

        var result = repository.GetEmployee(employee!.Id, company!.Id);

        Assert.NotNull(result);
        Assert.Equal("Employee", result.Name);
    }

    [Fact]
    public void GetEmployee_InvalidId_ReturnsNull()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);

        var result = repository.GetEmployee(-1, -1);

        Assert.Null(result);
    }

    [Fact]
    public void UpdateEmployee_ChangesName()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);

        var company = repository.AddCompany("Test");
        var employee = repository.AddEmployee("Old name", company!);
        var updatedEmployee = new Employee("New name", employee!.Id, company!);

        var result = repository.UpdateEmployee(updatedEmployee, company!);

        Assert.NotNull(result);
        Assert.Equal("New name", result.Name);
    }

    [Fact]
    public void RemoveEmployee_DeletesEmployee()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);

        var company = repository.AddCompany("Test");
        var employee = repository.AddEmployee("Employee", company!);

        repository.RemoveEmployee(employee!, company!);

        Assert.Empty(company!.Employees);
        Assert.Null(repository.GetEmployee(employee.Id, company.Id));
        Assert.Null(employee.Company);
    }
}