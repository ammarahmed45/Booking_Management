using BookIt.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookIt.Domain.Entities
{
    public class Category :BaseEntity
    {
        public string Name { get; set; }= string.Empty;
        public string? Description { get; set; }
        public  bool IsActive { get; set; } = true;
        public ICollection<Resource> Resources { get; set; } = new List<Resource>();
    }
}
