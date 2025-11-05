using Blog.Domain.Interfaces.Repository;
using Blog.Domain.Interfaces.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Infrastructure.Persistence.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        public IUserRepository Users { get; private set; }

        public IPostRepository Posts { get; private set; }

        public ITagRepository Tags { get; private set; }

        private readonly BlogDbContext _context;
        public UnitOfWork(IUserRepository userRepository, IPostRepository postRepository, ITagRepository tagRepository, BlogDbContext context)
        {
            this.Users = userRepository;
            this.Posts = postRepository;
            this.Tags = tagRepository;
            _context = context;
        }

        public void Dispose()
        {
            _context.Dispose();
        }

        public async Task<int> SaveChangesAsync()
        {
           return await _context.SaveChangesAsync();
        }
    }
}
