using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VertexCRM.Constants;
using VertexCRM.Data;
using VertexCRM.Entities;

namespace VertexCRM.Services;

public class DbInitializer
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IPasswordHasher<User> _passwordHasher;

    public DbInitializer(ApplicationDbContext dbContext, IPasswordHasher<User> passwordHasher)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
    }

    public async Task Seed()
    {
        var role = await _dbContext.Roles.FirstOrDefaultAsync(r => r.Name == "Super Admin");
        if (role == null)
        {
            role = new Role
            {
                Name = "Super Admin",
                Scope = RoleScope.Platform
            };
            await _dbContext.Roles.AddAsync(role);
            await _dbContext.SaveChangesAsync();

        }

        // Check and add Damith user if not exists
        var damithUser = await _dbContext.Users.FirstOrDefaultAsync(u => u.FirstName == "Damith" && u.LastName == "Dilanka");

        if (damithUser == null)
        {
            var user = new User
            {
                FirstName = "Damith",
                LastName = "Dilanka",
                Email = "damithdilanka1996@gmail.com",
                Status = UserStatus.Active,
                RoleId = role.Id
            };

            // Hash the password
            user.PasswordHash = _passwordHasher.HashPassword(
                user,
                "damith1234"
            );

            await _dbContext.Users.AddAsync(user);
            await _dbContext.SaveChangesAsync();
        }
    }
}