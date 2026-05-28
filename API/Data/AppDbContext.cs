using API.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<AppUser> Users {get; set;}  //brenda kllapave te DbSet vendos entity, Users do te jete emri i tabeles ne db

}