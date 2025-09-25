using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KirtasiyeMagazasi.Context;
using KirtasiyeMagazasi.Contracts;
using KirtasiyeMagazasi.Models;

namespace KirtasiyeMagazasi.Concretes
{
    public class GenericRepo<T> : IGenericRepo<T> where T : BaseEntity
    {


        private readonly AppDbContext _context;

        public GenericRepo(AppDbContext context)
        {
            _context = context;
        }

        public void Add(T entity)
        {
            _context.Add(entity);
        }

        public void Delete(int id)
        {
            _context.Remove(GetById(id));
        }

        public ICollection<T> GetAll(bool isActive = true)
        {
            if (isActive) { return _context.Set<T>().Where(x => x.Status == Enums.EntityStatus.Active).ToList(); }
            else
            {
                return _context.Set<T>().Where(x => x.Status == Enums.EntityStatus.Passive).ToList();
            }
        }

        public T GetById(int id)
        {
          return  _context.Set<T>().Find(id);
        }

        public bool Save()
        {
           return _context.SaveChanges() > 0 ? true : false;
        }

        public void SoftDelete(int id)
        {
             GetById(id).SetPassive();
            
        }

        public void UndoDelete(int id)
        {
           GetById(id).SetActive();
        }

        public void Update(T entity)
        {
            _context.Update(entity);
        }
    }
}
