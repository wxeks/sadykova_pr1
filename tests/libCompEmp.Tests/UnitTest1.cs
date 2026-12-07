namespace libCompEmp.Tests;

public class CompanyTests
{
    [Fact]
    public void AddCompany_WithoutFactory_ReturnsNull()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);

        var result = repository.AddCompany("Test");

        Assert.Null(result);
    }

    [Fact]
    public void AddCompany_WithFactory_AddsCompany()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);

        var result = repository.AddCompany("Test");

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Single(context.Companies);
    }

    [Fact]
    public void AddSeveralCompanies_AssignsIds()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);

        repository.AddCompany("First");
        repository.AddCompany("Second");
        repository.AddCompany("Third");

        Assert.Equal(3, context.Companies.Count);
        Assert.Equal(new[] { 1, 2, 3 }, context.Companies.Select(c => c.Id));
    }

    [Fact]
    public void GetCompanies_ReturnsAllCompanies()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);

        repository.AddCompany("First");
        repository.AddCompany("Second");

        var result = repository.GetCompanies();

        Assert.Equal(2, result.Count());
    }

    [Fact]
    public void GetCompany_ReturnsCompanyById()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);

        repository.AddCompany("Test");

        var result = repository.GetCompany(1);

        Assert.NotNull(result);
        Assert.Equal("Test", result.Name);
    }

    [Fact]
    public void GetCompany_InvalidId_ReturnsNull()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);

        var result = repository.GetCompany(-1);

        Assert.Null(result);
    }

    [Fact]
    public void UpdateCompany_ChangesName()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);

        repository.AddCompany("Old name");
        var company = new Company("New name", 1);

        var result = repository.UpdateCompany(company);

        Assert.NotNull(result);
        Assert.Equal("New name", result.Name);
        Assert.Equal(1, result.Id);
    }

    [Fact]
    public void RemoveCompany_DeletesCompany()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);

        var company = repository.AddCompany("Test");

        repository.RemoveCompany(company!);

        Assert.Empty(context.Companies);
        Assert.Null(repository.GetCompany(1));
    }

    [Fact]
    public void RemoveCompany_RemovesEmployeesAndTheirCompanyReferences()
    {
        var context = new ApplicationContext();
        var repository = new Repository(context);
        var factory = new CEFactory(repository);
        repository.FactoryRegistration(factory);

        var company = repository.AddCompany("Test");

        var employee1 = repository.AddEmployee("First", company!);
        var employee2 = repository.AddEmployee("Second", company!);

        repository.RemoveCompany(company!);

        Assert.Null(repository.GetCompany(company.Id));
        Assert.Null(repository.GetEmployee(employee1!.Id, company.Id));
        Assert.Null(repository.GetEmployee(employee2!.Id, company.Id));
        Assert.Null(employee1.Company);
        Assert.Null(employee2.Company);
    }
}