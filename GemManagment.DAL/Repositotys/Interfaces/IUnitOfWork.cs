using GemManagment.DAL.Entites;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.DAL.Repositotys.Interfaces
{
    public interface IUnitOfWork 
    {
        IGenericRepository<TEntity> GetRepository<TEntity>()where TEntity :BaseEntity<int>,new();
        ISessionRepository SessionRepository { get; }
        public int SaveChanges();
    }
}
