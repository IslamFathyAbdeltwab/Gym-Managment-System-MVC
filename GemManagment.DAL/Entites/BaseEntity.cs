using System;
using System.Collections.Generic;
using System.Text;

namespace GemManagment.DAL.Entites
{
    public class BaseEntity<T>
    {
        public T Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
