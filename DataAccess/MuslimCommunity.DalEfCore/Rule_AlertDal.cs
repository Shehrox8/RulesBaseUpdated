using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using System.Threading;
using Rule.Dal;
using Rule.DalEfCore.Configuration;

namespace Rule.DalEfCore
{
    public class Rule_AlertDal : IRule_AlertDal
    {
        /*  private static readonly List<Rule_AlertData> Rule_Alert = new List<Rule_AlertData>
            {
              new Rule_AlertData { Rule_Alertname = "manager", Password = "manager", Roles = new string[] { "ProjectManager" }},
              new Rule_AlertData { Rule_Alertname = "admin", Password = "admin", Roles = new string[] { "Administrator" }}
            };
          */

        private readonly SecurityDBContext db;
       

        public Rule_AlertDal(SecurityDBContext context)
        {
            db = context;
        }
        public List<Rule_AlertDto> Fetch()
        {
            var result = from r in db.Rule_Alert
                         where r.Active == 1
                         select new Rule_AlertDto
                         {
                             Id = r.Id,
                             Receiver_id = r.Receiver_id,
                             Receiver_Type = r.Receiver_Type,
                             Rule_id = r.Rule_id, 
                             Severity = r.Severity,
                             Active = r.Active, 
                             Deleted = r.Deleted,
                             Read_Receipt = r.Read_Receipt,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Action_About = r.Action_About,
                             UserName = r.UserName,
                             Done = r.Done

                         };
            return result.ToList();
        }


        public Rule_AlertDto Fetch(int id)
        {
            var result = (from r in db.Rule_Alert
                          where r.Id == id && r.Active == 1
                          select new Rule_AlertDto
                          {
                              Id = r.Id,
                              Receiver_id = r.Receiver_id,
                              Receiver_Type = r.Receiver_Type,
                              Rule_id = r.Rule_id,
                              Severity = r.Severity,
                              Active = r.Active,
                              Deleted = r.Deleted,
                              Read_Receipt = r.Read_Receipt,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt,
                              Action_About = r.Action_About,
                              UserName = r.UserName,
                              Done = r.Done


                          }).FirstOrDefault();
            if (result == null)
                throw new DataNotFoundException("Rule_Alert");
            return result;
        }

        public List<Rule_AlertDto> FetchForRule(int Rule_id)
        {
            var result = from r in db.Rule_Alert
                         where r.Rule_id == Rule_id && r.Active == 1
                         select new Rule_AlertDto
                         {
                             Id = r.Id,
                             Receiver_id = r.Receiver_id,
                             Receiver_Type = r.Receiver_Type,
                             Rule_id = r.Rule_id,
                             Severity = r.Severity,
                             Active = r.Active,
                             Deleted = r.Deleted,
                             Read_Receipt = r.Read_Receipt,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Action_About = r.Action_About,
                             UserName = r.UserName,
                             Done = r.Done


                         };
            return result.ToList();
        }

        public List<Rule_AlertDto> FetchForCareTeam(int Receiver_id)
        {
            var result = from r in db.Rule_Alert
                         join rule in db.Rules on r.Rule_id equals rule.Id
                         where r.Receiver_id == Receiver_id && r.Active == 1
                         select new Rule_AlertDto
                         {
                             Id = r.Id,
                             Receiver_id = r.Receiver_id,
                             Receiver_Type = r.Receiver_Type,
                             Rule_id = r.Rule_id,
                             Severity = r.Severity,
                             Active = r.Active,
                             Deleted = r.Deleted,
                             Read_Receipt = r.Read_Receipt,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Action_About = r.Action_About,
                             Done = r.Done,

                             UserName = r.UserName,
                             Rule_Title = rule.Title,
                         };
            return result.ToList();
        }
        public List<Rule_AlertDto> FetchForCareTeamRuleId(int Rule_id, int Receiver_id)
        {
            var result = from r in db.Rule_Alert
                         where r.Receiver_id == Receiver_id && r.Rule_id == Rule_id && r.Active == 1
                         select new Rule_AlertDto
                         {
                             Id = r.Id,
                             Receiver_id = r.Receiver_id,
                             Receiver_Type = r.Receiver_Type,
                             Rule_id = r.Rule_id,
                             Severity = r.Severity,
                             Active = r.Active,
                             Deleted = r.Deleted,
                             Read_Receipt = r.Read_Receipt,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Action_About = r.Action_About,
                             UserName = r.UserName,
                             Done = r.Done

                         };
            return result.ToList();
        }
        public bool Exists(int Id)
        {
            var result = (from r in db.Rule_Alert
                          where r.Id == Id
                          select r.Id).Count() > 0;
            return result;
        }

        public void Insert(Rule_AlertDto item)
        {
            var newItem = new Rule_Alert
            {
                Receiver_id = item.Receiver_id,
                Receiver_Type = item.Receiver_Type,
                Rule_id = item.Rule_id,
                Severity=item.Severity,
                Active = item.Active,
                Deleted = item.Deleted,
                Read_Receipt=item.Read_Receipt,
                Created_by = item.Created_by,
                Created_dt = item.Created_dt,
                Updated_by = item.Updated_by,
                Updated_dt = item.Updated_dt,
                Action_About = item.Action_About,
                UserName = item.UserName,
                Done= item.Done
            };

            db.Rule_Alert.Add(newItem);
            db.SaveChanges();
            item.Id = newItem.Id;
            //item.LastChanged = newItem.LastChanged;
        }

        public void Update(Rule_AlertDto item)
        {
            var data = (from r in db.Rule_Alert
                        where r.Id == item.Id
                        select r).FirstOrDefault();
            if (data == null)
                throw new DataNotFoundException("Rule_Alert");
            // if (!data.LastChanged.Matches(item.LastChanged))
            // throw new ConcurrencyException("TableRights");
            //  data.Id=item.Id
            data.Receiver_id = item.Receiver_id;
            data.Receiver_Type = item.Receiver_Type;
            data.Rule_id = item.Rule_id;
            data.Severity = item.Severity;
            data.Active = item.Active;
            data.Deleted = item.Deleted;
            data.Read_Receipt = item.Read_Receipt;
            data.Created_by = item.Created_by;
            data.Created_dt = item.Created_dt;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;
            data.Action_About = item.Action_About;
            data.UserName = item.UserName;
            data.Done = item.Done;
            var count = db.SaveChanges();
        }

        public void Delete(int id)
        {
            var data = (from r in db.Rule_Alert
                        where r.Id == id
                        select r).FirstOrDefault();
            if (data != null)
            {
                db.Rule_Alert.Remove(data);
                db.SaveChanges();
            }
        }
    }

    
}