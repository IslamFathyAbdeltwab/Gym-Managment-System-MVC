using GymManagment.DAL.Data.Contexts;
using GymManagment.DAL.Entites;
using GymManagment.DAL.Repositotys.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.DAL.Repositotys.Classes
{
    internal class TrainerRepository(GymDbContext context) :GenaricRepository<Trainer>(context), ITrainerRepository
    {

    }
}
