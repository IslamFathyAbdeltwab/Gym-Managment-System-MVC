using GemManagment.DAL.Entites;
using GymManagment.DAL.Data.Contexts;
using GymManagment.DAL.Repositotys.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.DAL.Repositotys.Classes
{
    public class UnitOfWork(GymDbContext context) : IUnitOfWork
    {
        private  ISessionRepository sessionRepository;
        Dictionary<Type,object> Repos = new ();
        public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity<int>, new()
        {
            var entityType= typeof(TEntity);
            if (Repos.TryGetValue(entityType, out var repo))
            {
               return (IGenericRepository<TEntity>)repo;
            }
            var EntityObj = new GenaricRepository<TEntity>(context);
            Repos.Add(entityType, EntityObj);
            return EntityObj;
            
        }

        public ISessionRepository SessionRepository
         => sessionRepository ??= new SessionRepository(context);
        public int SaveChanges()
        {
          return context.SaveChanges();
        }
      

    }
}
