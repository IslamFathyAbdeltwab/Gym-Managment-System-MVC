using GemManagment.DAL.Entites;
using GymManagment.DAL.Entites;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.DAL.Repositotys.Interfaces
{
    public interface IGenericRepository<TEntity> where TEntity : BaseEntity<int>
    {
        public TEntity Get(int id);
        public IEnumerable<TEntity> GetAll(Func<TEntity,bool> condition=null);
        public void Add(TEntity e);
        public void Update(TEntity e);

        public void Delete(int id);
        public int Count { get;}
    }
}
