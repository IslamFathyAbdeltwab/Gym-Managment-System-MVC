using GemManagment.DAL.Entites;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.DAL.Entites
{
    public class Category:BaseEntity<int>
    {
        public string Name { get; set; } = null!;
        public ICollection<Session> Sessions { get; set; }
    }
}
