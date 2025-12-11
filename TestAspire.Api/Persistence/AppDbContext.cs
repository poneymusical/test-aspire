using Microsoft.EntityFrameworkCore;

namespace TestAspire.Api.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options);