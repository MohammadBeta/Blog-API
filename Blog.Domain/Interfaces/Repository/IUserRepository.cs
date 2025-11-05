using Blog.Domain.Entities;
using Blog.Domain.Interfaces.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Domain.Interfaces.Repository
{
    public interface IUserRepository : IBaseRepostiry<User>
    {
        Task<User?> GetUserByEmail(string email);
        Task<User?> GetUserByEmailOrUserName(string email, string userName);
    }
}
