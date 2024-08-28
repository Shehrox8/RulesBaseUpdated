using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using Rule.Dal;
using Rule.DalEfCore.Configuration;

namespace Rule.DalEfCore
{
    public class RulesDal : IRulesDal
    {
        /*  private static readonly List<RulesData> Rules = new List<RulesData>
            {
              new RulesData { Rulesname = "manager", Password = "manager", Roles = new string[] { "ProjectManager" }},
              new RulesData { Rulesname = "admin", Password = "admin", Roles = new string[] { "Administrator" }}
            };
          */

        private readonly SecurityDBContext db;
       

        public RulesDal(SecurityDBContext context)
        {
            db = context;
        }
        public List<RulesDto> Fetch()
        {
            var result = from r in db.Rules
                        
                         select new RulesDto
                         {
                             Id = r.Id,
                             Title = r.Title,
                             Description = r.Description,
                             //Module_name = r.Module_name,
                             //Operator = r.Operator,
                             //Compare_value_type = r.Compare_value_type,
                             //Compare_value = r.Compare_value,
                             //Target_user_type = r.Target_user_type,
                             //Field_name = r.Field_name,
                             Where_Clause = r.Where_Clause,
                             Sms = r.Sms,
                             Email = r.Email,
                             Active = r.Active,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Severity = r.Severity,

                         };
            
            return result.ToList();
        }


        public RulesDto Fetch(int id)
        {
            var result = (from r in db.Rules
                          where r.Id == id
                          select new RulesDto
                          {
                              Id = r.Id,
                              Title = r.Title,
                              Description = r.Description,
                              //Module_name = r.Module_name,
                              //Operator = r.Operator,
                              //Compare_value_type = r.Compare_value_type,
                              //Compare_value = r.Compare_value,
                              //Target_user_type = r.Target_user_type,
                              //Field_name = r.Field_name,
                              Where_Clause = r.Where_Clause,
                              Sms = r.Sms,
                              Email = r.Email,
                              Active = r.Active,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt,
                              Severity = r.Severity,



                          }).FirstOrDefault();
            if (result == null)
                throw new DataNotFoundException("Rules");
            return result;
        }

        //public List<RulesDto> FetchForModule_name(string Module_name)
        //{
        //    var result = from r in db.Rules
        //                 where r.Module_name.Contains(Module_name)
        //                 select new RulesDto
        //                 {
        //                     Id = r.Id,
        //                     Title = r.Title,
        //                     Description = r.Description,
        //                     //Module_name = r.Module_name,
        //                     //Operator = r.Operator,
        //                     //Compare_value_type = r.Compare_value_type,
        //                     //Compare_value = r.Compare_value,
        //                     //Target_user_type = r.Target_user_type,
        //                     //Field_name = r.Field_name,
        //                     Where_Clause = r.Where_Clause,
        //                     Sms = r.Sms,
        //                     Email = r.Email,
        //                     Active = r.Active,
        //                     Created_by = r.Created_by,
        //                     Created_dt = r.Created_dt,
        //                     Updated_by = r.Updated_by,
        //                     Updated_dt = r.Updated_dt


        //                 };
        //    return result.ToList();
        //}



        public bool Exists(int Id)
        {
            var result = (from r in db.Rules
                          where r.Id == Id
                          select r.Id).Count() > 0;
            return result;
        }

        public void Insert(RulesDto item)
        {
            var newItem = new Rules
            {
                Title = item.Title,
                Description = item.Description,
                //Module_name = item.Module_name,
                //Operator = item.Operator,
                //Compare_value = item.Compare_value,
                //Compare_value_type = item.Compare_value_type,
                //Target_user_type = item.Target_user_type,
                //Field_name = item.Field_name,
                Where_Clause = item.Where_Clause,
                Sms = item.Sms,
                Email = item.Email,
                Active = item.Active,
                Created_by = item.Created_by,
                Created_dt = item.Created_dt,
                Updated_by = item.Updated_by,
                Updated_dt = item.Updated_dt,
                Severity = item.Severity,
            };

            db.Rules.Add(newItem);
            db.SaveChanges();
            item.Id = newItem.Id;
            //item.LastChanged = newItem.LastChanged;
        }

        public void Update(RulesDto item)
        {
            var data = (from r in db.Rules
                        where r.Id == item.Id
                        select r).FirstOrDefault();
            if (data == null)
                throw new DataNotFoundException("Rules");
            // if (!data.LastChanged.Matches(item.LastChanged))
            // throw new ConcurrencyException("TableRights");
            //  data.Id=item.Id
            data.Title = item.Title;
            data.Description = item.Description;
            //data.Module_name = item.Module_name;
            //data.Operator = item.Operator;
            //data.Compare_value = item.Compare_value;
            //data.Compare_value_type = item.Compare_value_type;
            //data.Target_user_type = item.Target_user_type;
            //data.Field_name = item.Field_name;
            data.Where_Clause = item.Where_Clause;
            data.Sms = item.Sms;
            data.Email = item.Email;
            data.Active = item.Active;
            data.Created_by = item.Created_by;
            data.Created_dt = item.Created_dt;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;
            data.Severity = item.Severity;
            var count = db.SaveChanges();
        }

        public void Delete(int id)
        {
            var data = (from r in db.Rules
                        where r.Id == id
                        select r).FirstOrDefault();
            if (data != null)
            {
                db.Rules.Remove(data);
                db.SaveChanges();
            }
        }
    }

    public class RulesData
    {
        public int Id { get; set; }
        public string Rulesname { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string? FullName { get; set; }
        public string? PublicEmail { get; set; }
        public string? Bio { get; set; }
        public string? LinkdInProfileURL { get; set; }
        public string? TwitterRulesName { get; set; }
        public string? Company { get; set; }
        public string? Location { get; set; }

        public string? Entered_By { get; set; }
        public string? Modified_By { get; set; }
        public int? Default_Role_Id { get; set; }
        public string Invitation_Code { get; set; }
        //public int? org_id { get; set; }
        //public int? masjid_id { get; set; }
        public string? First_Name { get; set; }
        public string? Middle_Name { get; set; }
        public string? Last_Name { get; set; }
        public string? Phone { get; set; }
        public string? Street_No { get; set; }
        public string? StreetName { get; set; }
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
        public string? RulesToken { get; set; }
        public string? ImageLink { get; set; }
        public string[]? Roles { get; set; }
    }
}