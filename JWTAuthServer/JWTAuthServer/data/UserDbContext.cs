using JWTAuthServer.models.entities;
using Microsoft.EntityFrameworkCore;

namespace JWTAuthServer.data;

public class UserDbContext(DbContextOptions<UserDbContext> options) : DbContext(options) {
    public DbSet<User> Users { get; set; }
}