using Microsoft.EntityFrameworkCore;
using TodoApi.Data.Configurations;
using TodoApi.Models;

namespace TodoApi.Data;

public sealed class TodoDbContext(DbContextOptions<TodoDbContext> options) : DbContext(options)
{
    public DbSet<Todo> Todos => Set<Todo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) => new TodoConfiguration().Configure(modelBuilder.Entity<Todo>());
}
