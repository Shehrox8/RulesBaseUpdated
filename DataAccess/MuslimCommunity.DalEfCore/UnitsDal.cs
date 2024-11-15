using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using Rule.Dal;
using Rule.DalEfCore.Configuration;

namespace Rule.DalEfCore
{
    public class UnitsDal : IUnitsDal
    {
     
        private readonly SecurityDBContext db;
       

        public UnitsDal(SecurityDBContext context)
        {
            db = context;
        }
        public List<UnitsDto> Fetch()
        {
            var result = from r in db.Units
                        
                         select new UnitsDto
                         {
                             Id = r.Id,
                             Name = r.Name,
                             Description = r.Description,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Active = r.Active,

                         };
            
            return result.ToList();
        }
        public List<UnitsDto> FetchActive()
        {
            var result = from r in db.Units
                         where r.Active == true
                         select new UnitsDto
                         {
                             Id = r.Id,
                             Name = r.Name,
                             Description = r.Description,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Active = r.Active,

                         };

            return result.ToList();
        }

        public UnitsDto Fetch(int id)
        {
            var result = (from r in db.Units
                          where r.Id == id
                          select new UnitsDto
                          {
                              Id = r.Id,
                              Name = r.Name,
                              Description = r.Description,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt,
                              Active = r.Active,



                          }).FirstOrDefault();
            if (result == null)
                throw new DataNotFoundException("Units");
            return result;
        }

        public List<UnitsDto> FetchForName(string Name)
        {
            var result = from r in db.Units
                         where r.Name.Contains(Name)
                         select new UnitsDto
                         {
                             Id = r.Id,
                             Name = r.Name,
                             Description = r.Description,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Active = r.Active,
                         };
            return result.ToList();
        }

        public bool Exists(int Id)
        {
            var result = (from r in db.Units
                          where r.Id == Id
                          select r.Id).Count() > 0;
            return result;
        }

        public void Insert(UnitsDto item)
        {
            var newItem = new Units
            {
                Name = item.Name,
                Description = item.Description,
                Created_by = item.Created_by,
                Created_dt = item.Created_dt,
                Updated_by = item.Updated_by,
                Updated_dt = item.Updated_dt,
                Active = item.Active,
            };

            db.Units.Add(newItem);
            db.SaveChanges();
            item.Id = newItem.Id;
        }

        public void Update(UnitsDto item)
        {
            var data = (from r in db.Units
                        where r.Id == item.Id
                        select r).FirstOrDefault();
            if (data == null)
                throw new DataNotFoundException("Units");
            data.Name = item.Name;
            data.Description = item.Description;
            data.Created_by = item.Created_by;
            data.Created_dt = item.Created_dt;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;
            data.Active = item.Active;
            var count = db.SaveChanges();
        }

        public void Delete(int id)
        {
            var data = (from r in db.Units
                        where r.Id == id
                        select r).FirstOrDefault();
            if (data != null)
            {
                data.Active = false;
                db.SaveChanges();
            }
        }
    }

    
}