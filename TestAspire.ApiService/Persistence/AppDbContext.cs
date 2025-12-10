using Microsoft.EntityFrameworkCore;

namespace TestAspire.ApiService.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options);