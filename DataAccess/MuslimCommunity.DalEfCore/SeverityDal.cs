using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using Rule.Dal;
using Rule.DalEfCore.Configuration;

namespace Rule.DalEfCore
{
    public class SeverityDal : ISeverityDal
    {
       

        private readonly SecurityDBContext db;
       

        public SeverityDal(SecurityDBContext context)
        {
            db = context;
        }
        public List<SeverityDto> Fetch()
        {
            var result = from r in db.Severity
                        
                         select new SeverityDto
                         {
                             Id = r.Id,
                             Name = r.Name,
                             Code = r.Code,
                             Description = r.Description,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Active = r.Active,

                         };
            
            return result.ToList();
        }
        public List<SeverityDto> FetchActive()
        {
            var result = from r in db.Severity
                         where r.Active == 1
                         select new SeverityDto
                         {
                             Id = r.Id,
                             Name = r.Name,
                             Code = r.Code,
                             Description = r.Description,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Active = r.Active,

                         };

            return result.ToList();
        }

        public SeverityDto Fetch(int id)
        {
            var result = (from r in db.Severity
                          where r.Id == id
                          select new SeverityDto
                          {
                              Id = r.Id,
                              Name = r.Name,
                              Code = r.Code,
                              Description = r.Description,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt,
                              Active = r.Active,



                          }).FirstOrDefault();
            if (result == null)
                throw new DataNotFoundException("Severity");
            return result;
        }

        public List<SeverityDto> FetchForName(string Name)
        {
            var result = from r in db.Severity
                         where r.Name.Contains(Name)
                         select new SeverityDto
                         {
                             Id = r.Id,
                             Name = r.Name,
                             Code = r.Code,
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
            var result = (from r in db.Severity
                          where r.Id == Id
                          select r.Id).Count() > 0;
            return result;
        }

        public void Insert(SeverityDto item)
        {
            var newItem = new Severity
            {
                Name = item.Name,
                Code = item.Code,
                Description = item.Description,
                Created_by = item.Created_by,
                Created_dt = item.Created_dt,
                Updated_by = item.Updated_by,
                Updated_dt = item.Updated_dt,
                Active = item.Active,
            };

            db.Severity.Add(newItem);
            db.SaveChanges();
            item.Id = newItem.Id;
            //item.LastChanged = newItem.LastChanged;
        }

        public void Update(SeverityDto item)
        {
            var data = (from r in db.Severity
                        where r.Id == item.Id
                        select r).FirstOrDefault();
            if (data == null)
                throw new DataNotFoundException("Severity");
            // if (!data.LastChanged.Matches(item.LastChanged))
            // throw new ConcurrencyException("TableRights");
            //  data.Id=item.Id
            data.Name = item.Name;
            data.Code = item.Code;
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
            var data = (from r in db.Severity
                        where r.Id == id
                        select r).FirstOrDefault();
            if (data != null)
            {
                data.Active = 0;
                db.SaveChanges();
            }
        }
    }

    
}