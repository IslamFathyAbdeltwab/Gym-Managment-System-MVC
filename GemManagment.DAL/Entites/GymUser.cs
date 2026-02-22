using GemManagment.DAL.Entites;
using GymManagment.DAL.Entites.Enums;
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace GymManagment.DAL.Entites
{
    public class GymUser: BaseEntity<int>
    {
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;

        public string Phone { get; set; } = null!;
        public DateOnly DateOfBirth { get; set; }

        public Gender Gender { get; set; }
        public Address Address { get; set; }
    }
    public class Address
    {
        public string City { get; set; } = null!;

        public string Street { get; set; } = null!;

        public int BulidingNumber { get; set; }
    }
}
