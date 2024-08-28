using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using Rule.Dal;
using Rule.DalEfCore.Configuration;

namespace Rule.DalEfCore
{
    public class ModulesDal : IModulesDal
    {
        /*  private static readonly List<ModulesData> Modules = new List<ModulesData>
            {
              new ModulesData { ModulesTable_Name = "manager", Password = "manager", Roles = new string[] { "ProjectManager" }},
              new ModulesData { ModulesTable_Name = "admin", Password = "admin", Roles = new string[] { "Administrator" }}
            };
          */

        private readonly SecurityDBContext db;
       

        public ModulesDal(SecurityDBContext context)
        {
            db = context;
        }
        public List<ModulesDto> Fetch()
        {
            var result = from r in db.Modules
                        
                         select new ModulesDto
                         {
                             Id = r.Id,
                             Database_Name = r.Database_Name,
                             Schema_Name = r.Schema_Name,
                             Table_Name = r.Table_Name,
                             Table_User_Friendly_Name = r.Table_User_Friendly_Name,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt

                         };
            
            return result.ToList();
        }


        public ModulesDto Fetch(int id)
        {
            var result = (from r in db.Modules
                          where r.Id == id
                          select new ModulesDto
                          {
                              Id = r.Id,
                              Database_Name = r.Database_Name,
                              Schema_Name = r.Schema_Name,
                              Table_Name = r.Table_Name,
                              Table_User_Friendly_Name = r.Table_User_Friendly_Name,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt



                          }).FirstOrDefault();
            if (result == null)
                throw new DataNotFoundException("Modules");
            return result;
        }

        public List<ModulesDto> FetchForName(string Table_Name)
        {
            var result = from r in db.Modules
                         where r.Table_Name.Contains(Table_Name)
                         select new ModulesDto
                         {
                             Id = r.Id,
                             Database_Name = r.Database_Name,
                             Schema_Name = r.Schema_Name,
                             Table_Name = r.Table_Name,
                             Table_User_Friendly_Name = r.Table_User_Friendly_Name,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt


                         };
            return result.ToList();
        }



        public bool Exists(int Id)
        {
            var result = (from r in db.Modules
                          where r.Id == Id
                          select r.Id).Count() > 0;
            return result;
        }

        public void Insert(ModulesDto item)
        {
            var newItem = new Modules
            {
                Database_Name = item.Database_Name,
                Schema_Name = item.Schema_Name, 
                Table_Name = item.Table_Name,
                Table_User_Friendly_Name = item.Table_User_Friendly_Name,
                Created_by = item.Created_by,
                Created_dt = item.Created_dt,
                Updated_by = item.Updated_by,
                Updated_dt = item.Updated_dt,
            };

            db.Modules.Add(newItem);
            db.SaveChanges();
            item.Id = newItem.Id;
            //item.LastChanged = newItem.LastChanged;
        }

        public void Update(ModulesDto item)
        {
            var data = (from r in db.Modules
                        where r.Id == item.Id
                        select r).FirstOrDefault();
            if (data == null)
                throw new DataNotFoundException("Modules");
            // if (!data.LastChanged.Matches(item.LastChanged))
            // throw new ConcurrencyException("TableRights");
            //  data.Id=item.Id
            data.Database_Name = item.Database_Name;
            data.Schema_Name = item.Schema_Name;
            data.Table_Name = item.Table_Name;
            data.Table_User_Friendly_Name = item.Table_User_Friendly_Name;
            data.Created_by = item.Created_by;
            data.Created_dt = item.Created_dt;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;

            var count = db.SaveChanges();
        }

        public void Delete(int id)
        {
            var data = (from r in db.Modules
                        where r.Id == id
                        select r).FirstOrDefault();
            if (data != null)
            {
                db.Modules.Remove(data);
                db.SaveChanges();
            }
        }
    }

    public class ModulesData
    {
        public int Id { get; set; }
        public string ModulesTable_Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string? FullTable_Name { get; set; }
        public string? PublicEmail { get; set; }
        public string? Bio { get; set; }
        public string? LinkdInProfileURL { get; set; }
        public string? TwitterModulesTable_Name { get; set; }
        public string? Company { get; set; }
        public string? Location { get; set; }

        public string? Entered_By { get; set; }
        public string? Modified_By { get; set; }
        public int? Default_Role_Id { get; set; }
        public string Invitation_Code { get; set; }
        //public int? org_id { get; set; }
        //public int? masjid_id { get; set; }
        public string? First_Table_Name { get; set; }
        public string? Middle_Table_Name { get; set; }
        public string? Last_Table_Name { get; set; }
        public string? Phone { get; set; }
        public string? Street_No { get; set; }
        public string? StreetTable_Name { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? ZipCode { get; set; }
        public string? DOB { get; set; }
        public string? HomePhone { get; set; }
        public string? WorkPhone { get; set; }
        public string? StreetAddress { get; set; }
        public string? AptNo { get; set; }
        public string? FacebookProfile { get; set; }
        public string? About { get; set; }
        public int IsForwardAllowed { get; set; }
        public int GroupRequest { get; set; }
        public int AllowGroupJoin { get; set; }
        public string? ModulesToken { get; set; }
        public string? ImageLink { get; set; }
        public string[]? Roles { get; set; }
    }
}