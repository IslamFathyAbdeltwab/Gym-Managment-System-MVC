using GemManagment.DAL.Entites;
using GymManagment.DAL.Data.Contexts;
using GymManagment.DAL.Repositotys.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.DAL.Repositotys.Classes
{
    public class GenaricRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity<int>
    {
        private readonly GymDbContext context;

        public GenaricRepository(GymDbContext _context)
        {
            context = _context;
        }
        public int Count
        {
            get
            {
                return context.Set<TEntity>().Count();
            }
        }
        public void Add(TEntity e)=> context.Add(e);
           
        

        public void Delete(int id)
        {
            var entity = context.Set<TEntity>().Find(id);
            context.Remove(entity);
            
        }

        public TEntity Get(int id)
        {
            return context.Set<TEntity>().Find(id);
        }

        public IEnumerable<TEntity> GetAll(Func<TEntity, bool> condition = null)
        {
            if (condition is null)
            {

                return context.Set<TEntity>().AsNoTracking().ToList();
            }
            else
                return context.Set<TEntity>().AsNoTracking().Where(condition).ToList();
        }

        public void Update(TEntity e)=>  context.Set<TEntity>().Update(e);
           
        
    }
}
