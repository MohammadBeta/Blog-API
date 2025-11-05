using Blog.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Domain.Entities
{
    public class Post : BaseEntity
    {
        public string Title { get; set; } = null!;

        public string Content { get; set; } = null!;

        public string? PostImageUrl { get; set; }

        public Guid UserId { get; set; }

        public ICollection<Tag> Tags { get; set; } = new List<Tag>();
        public User User { get; set; } = null!;
    }
}
