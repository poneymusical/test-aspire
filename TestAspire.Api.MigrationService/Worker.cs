using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using TestAspire.Api.Domain;
using TestAspire.Api.Persistence;

namespace TestAspire.Api.MigrationService;

public class Worker(
    IServiceProvider serviceProvider,
    IHostApplicationLifetime hostApplicationLifetime,
    IHostEnvironment environment)
    : BackgroundService
{
    public const string ActivitySourceName = "Migrations";
    private static readonly ActivitySource ActivitySource = new(ActivitySourceName);

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        using var activity = ActivitySource.StartActivity("Migrating database", ActivityKind.Client);
        try
        {
            using var scope = serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            await RunMigrationAsync(dbContext, ct);
            await SeedDataAsync(dbContext, ct);
        }
        catch (Exception ex)
        {
            activity?.AddException(ex);
            throw;
        }

        hostApplicationLifetime.StopApplication();
    }

    private static async Task RunMigrationAsync(AppDbContext dbContext, CancellationToken ct)
    {
        var strategy = dbContext.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () => { await dbContext.Database.MigrateAsync(ct); });
    }
    
    private async Task SeedDataAsync(AppDbContext dbContext, CancellationToken ct)
    {
        var strategy = dbContext.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await dbContext.Database.BeginTransactionAsync(ct);

            await SeedDepartmentsAsync(dbContext, ct);
            await SeedPersonsAsync(dbContext, ct);
            
            await dbContext.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        });
    }

    private readonly List<Department> _departments = [];
    private readonly List<Person> _persons = [];

    private async Task SeedDepartmentsAsync(AppDbContext dbContext, CancellationToken ct)
    {
        if (!environment.IsDevelopment())
            return;

        if (await dbContext.Set<Department>().AnyAsync(ct))
            _departments.AddRange(await dbContext.Set<Department>().ToListAsync(ct));
        else
        {
            _departments.Add(new Department("Development"));
            _departments.Add(new Department("Infrastructure"));
            _departments.Add(new Department("Human Resources"));
            await dbContext.Set<Department>().AddRangeAsync(_departments, ct);    
        }
    }
    
    private async Task SeedPersonsAsync(AppDbContext dbContext, CancellationToken ct)
    {
        if (!environment.IsDevelopment())
            return;

        if (await dbContext.Set<Person>().AnyAsync(ct))
            _persons.AddRange(await dbContext.Set<Person>().ToListAsync(ct));
        else
        {
            var person1 = new Person("John", "Doe", DateOnly.FromDateTime(new DateTime(1967, 03, 10)));
            person1.JoinDepartment(_departments[0]);
            person1.JoinDepartment(_departments[1]);
            person1.LeaveDepartment(_departments[1]);
            _persons.Add(person1);

            var person2 = new Person("Guillaume", "Dujardin", DateOnly.FromDateTime(new DateTime(1988, 10, 11)));
            person2.JoinDepartment(_departments[1]);
            person2.JoinDepartment(_departments[2]);
            person2.LeaveDepartment(_departments[2]);
            _persons.Add(person2);
            await dbContext.Set<Person>().AddRangeAsync(_persons, ct);
        }
    }
}
