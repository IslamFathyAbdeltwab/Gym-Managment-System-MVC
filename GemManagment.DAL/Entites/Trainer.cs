using GymManagment.DAL.Entites.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.DAL.Entites
{
    public class Trainer:GymUser
    {
        public Specialties Specialties { get; set; }
        public ICollection<Session> Sessions{ get; set; }

    }
}
