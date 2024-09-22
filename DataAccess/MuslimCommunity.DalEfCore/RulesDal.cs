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
                         where r.Active == 1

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
                             Select_Clause = r.Select_Clause,
                             From_Clause = r.From_Clause,
                             Join_Clause = r.Join_Clause,
                             Severity_Id = r.Severity_Id,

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
                              Select_Clause = r.Select_Clause,
                              From_Clause = r.From_Clause,
                              Join_Clause = r.Join_Clause,
                              Severity_Id = r.Severity_Id,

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
                Select_Clause = item.Select_Clause,
                From_Clause = item.From_Clause,
                Join_Clause = item.Join_Clause,
                Severity_Id = item.Severity_Id,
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
            data.Select_Clause = item.Select_Clause;
            data.Join_Clause = item.Join_Clause;
            data.From_Clause = item.From_Clause;
            data.Severity_Id = item.Severity_Id;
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

}