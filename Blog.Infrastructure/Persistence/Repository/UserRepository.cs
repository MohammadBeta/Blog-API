using Blog.Domain.Entities;
using Blog.Domain.Interfaces.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Infrastructure.Persistence.Repository
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository(BlogDbContext context) : base(context)
        {
        }

        public async Task<User?> GetUserByEmail(string email)
        {
            return await Query().FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetUserByEmailOrUserName(string email, string userName)
        {
            return await Query().FirstOrDefaultAsync(u => u.Email == email || u.UserName == userName);
        }
    }
}
