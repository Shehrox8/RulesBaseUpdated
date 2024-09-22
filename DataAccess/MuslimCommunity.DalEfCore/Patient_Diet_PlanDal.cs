using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using System.Threading;
using Microsoft.EntityFrameworkCore;
using Rule.Dal;
using Rule.DalEfCore.Configuration;

namespace Rule.DalEfCore
{
    public class Patient_Diet_PlanDal : IPatient_Diet_PlanDal
    {
        /*  private static readonly List<Patient_Diet_PlanData> Patient_Diet_Plan = new List<Patient_Diet_PlanData>
            {
              new Patient_Diet_PlanData { Patient_Diet_Planname = "manager", Password = "manager", Roles = new string[] { "ProjectManager" }},
              new Patient_Diet_PlanData { Patient_Diet_Planname = "admin", Password = "admin", Roles = new string[] { "Administrator" }}
            };
          */

        private readonly SecurityDBContext db;
       

        public Patient_Diet_PlanDal(SecurityDBContext context)
        {
            db = context;
        }
        public List<Patient_Diet_PlanDto> Fetch()
        {
            var result = from r in db.Patient_Diet_Plan
                         select new Patient_Diet_PlanDto
                         {
                             Id = r.Id,
                             Patient_id = r.Patient_id,
                             Provider_id = r.Provider_id,
                             Diet_Plan_id = r.Diet_Plan_id,
                             Start_Date = r.Start_Date,
                             End_Date = r.End_Date,
                             Deleted = r.Deleted,
                             Active = r.Active, 
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,

                         };
            return result.ToList();
        }

        public async Task<int> InsertPatientDietPlanAsync(Patient_Diet_PlanDto dto)
        {
            // Define SQL command for executing the stored procedure
            var sql = @"EXEC [dbo].[InsertPatientDietPlan] 
                    @Provider_id = {0}, 
                    @Patient_id = {1}, 
                    @Diet_id = {2}, 
                    @Start_Date = {3}, 
                    @End_Date = {4}, 
                    @Active = {5}";

            // Execute the procedure using the parameters from the DTO
            await db.Database.ExecuteSqlRawAsync(sql,
                dto.Provider_id,
                dto.Patient_id,
                dto.Diet_Plan_id,
                dto.Start_Date,
                dto.End_Date,
                dto.Active);

            // You can return any necessary result, in this case, we assume a success
            return 1; // Change this as per your requirement
        }
        public Patient_Diet_PlanDto Fetch(int id)
        {
            var result = (from r in db.Patient_Diet_Plan
                          where r.Id == id
                          select new Patient_Diet_PlanDto
                          {
                              Id = r.Id,
                              Patient_id = r.Patient_id,
                              Provider_id = r.Provider_id,
                              Diet_Plan_id = r.Diet_Plan_id,
                              Start_Date = r.Start_Date,
                              End_Date = r.End_Date,
                              Deleted = r.Deleted,
                              Active = r.Active,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt,


                          }).FirstOrDefault();
            if (result == null)
                throw new DataNotFoundException("Patient_Diet_Plan");
            return result;
        }

        public Patient_Diet_PlanDto FetchForPatientEdit(int patient_id)
        {
            var result = (from r in db.Patient_Diet_Plan
                          join d in db.Diet_Plan on r.Diet_Plan_id equals d.Id
                          where r.Patient_id == patient_id && r.End_Date >= DateTime.Now
                          select new Patient_Diet_PlanDto
                          {
                              Id = r.Id,
                              Patient_id = r.Patient_id,
                              Provider_id = r.Provider_id,
                              Diet_Plan_id = r.Diet_Plan_id,
                              Diet_Name = d.Name,
                              Diet_Description = d.Description,
                              Start_Date = r.Start_Date,
                              End_Date = r.End_Date,
                              Deleted = r.Deleted,
                              Active = r.Active,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt,


                          }).FirstOrDefault();
            //if (result == null)
            //    throw new DataNotFoundException("Patient_Diet_Plan");
            return result;
        }

        public Patient_Diet_PlanDto FetchForPatientHistoricEdit(int patient_id)
        {
            var result = (from r in db.Patient_Diet_Plan
                          join d in db.Diet_Plan on r.Diet_Plan_id equals d.Id
                          where r.Patient_id == patient_id && r.End_Date < DateTime.Now
                          select new Patient_Diet_PlanDto
                          {
                              Id = r.Id,
                              Patient_id = r.Patient_id,
                              Provider_id = r.Provider_id,
                              Diet_Plan_id = r.Diet_Plan_id,
                              Diet_Name = d.Name,
                              Diet_Description = d.Description,
                              Start_Date = r.Start_Date,
                              End_Date = r.End_Date,
                              Deleted = r.Deleted,
                              Active = r.Active,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt,


                          }).FirstOrDefault();
            //if (result == null)
            //    throw new DataNotFoundException("Patient_Diet_Plan");
            return result;
        }

        public List<Patient_Diet_PlanDto> FetchForPatient(int Patient_id)
        {
            var result = from r in db.Patient_Diet_Plan
                         join d in db.Diet_Plan on r.Diet_Plan_id equals d.Id
                         where r.Patient_id == Patient_id
                         
                         select new Patient_Diet_PlanDto
                         {
                             Id = r.Id,
                             Patient_id = r.Patient_id,
                             Provider_id = r.Provider_id,
                             Diet_Plan_id = r.Diet_Plan_id,
                             Start_Date = r.Start_Date,
                             End_Date = r.End_Date,
                             Deleted = r.Deleted,
                             Active = r.Active,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Diet_Name = d.Name,
                             Diet_Description = d.Description,

                         };
            return result.ToList();
        }

        public List<Patient_Diet_PlanDto> FetchForProvider(int Provider_id)
        {
            var result = from r in db.Patient_Diet_Plan
                         where r.Provider_id == Provider_id
                         select new Patient_Diet_PlanDto
                         {
                             Id = r.Id,
                             Patient_id = r.Patient_id,
                             Provider_id = r.Provider_id,
                             Diet_Plan_id = r.Diet_Plan_id,
                             Start_Date = r.Start_Date,
                             End_Date = r.End_Date,
                             Deleted = r.Deleted,
                             Active = r.Active,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                         };
            return result.ToList();
        }
        public List<Patient_Diet_PlanDto> FetchForDietPlan(int Diet_Plan_id)
        {
            var result = from r in db.Patient_Diet_Plan
                         where r.Diet_Plan_id == Diet_Plan_id
                         select new Patient_Diet_PlanDto
                         {
                             Id = r.Id,
                             Patient_id = r.Patient_id,
                             Provider_id = r.Provider_id,
                             Diet_Plan_id = r.Diet_Plan_id,
                             Start_Date = r.Start_Date,
                             End_Date = r.End_Date,
                             Deleted = r.Deleted,
                             Active = r.Active,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                         };
            return result.ToList();
        }

        public List<Patient_Diet_PlanDto> FetchForPatientDietPlan(int Patient_id, int Diet_Plan_id)
        {
            var result = from r in db.Patient_Diet_Plan
                         where r.Patient_id == Patient_id && r.Diet_Plan_id == Diet_Plan_id
                         select new Patient_Diet_PlanDto
                         {
                             Id = r.Id,
                             Patient_id = r.Patient_id,
                             Provider_id = r.Provider_id,
                             Diet_Plan_id = r.Diet_Plan_id,
                             Start_Date = r.Start_Date,
                             End_Date = r.End_Date,
                             Deleted = r.Deleted,
                             Active = r.Active,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                         };
            return result.ToList();
        }
        public bool Exists(int Id)
        {
            var result = (from r in db.Patient_Diet_Plan
                          where r.Id == Id
                          select r.Id).Count() > 0;
            return result;
        }

        public void Insert(Patient_Diet_PlanDto item)
        {
            var newItem = new Patient_Diet_Plan
            {
                Patient_id = item.Patient_id,
                Provider_id = item.Provider_id,
                Diet_Plan_id = item.Diet_Plan_id,
                Start_Date = item.Start_Date,
                End_Date = item.End_Date,
                Deleted = item.Deleted,
                Active = item.Active,
                Created_by = item.Created_by,
                Created_dt = item.Created_dt,
                Updated_by = item.Updated_by,
                Updated_dt = item.Updated_dt,
            };

            db.Patient_Diet_Plan.Add(newItem);
            db.SaveChanges();
            item.Id = newItem.Id;
            //item.LastChanged = newItem.LastChanged;
        }

        public void Update(Patient_Diet_PlanDto item)
        {
            var data = (from r in db.Patient_Diet_Plan
                        where r.Id == item.Id
                        select r).FirstOrDefault();
            if (data == null)
                throw new DataNotFoundException("Patient_Diet_Plan");
            // if (!data.LastChanged.Matches(item.LastChanged))
            // throw new ConcurrencyException("TableRights");
            //  data.Id=item.Id
            data.Patient_id = item.Patient_id;
            data.Provider_id = item.Provider_id;
            data.Diet_Plan_id = item.Diet_Plan_id;
            data.Start_Date = item.Start_Date;
            data.End_Date = item.End_Date;
            data.Deleted = item.Deleted;
            data.Active = item.Active;
            data.Created_by = item.Created_by;
            data.Created_dt = item.Created_dt;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;
            var count = db.SaveChanges();
        }

        public void Delete(int id)
        {
            var data = (from r in db.Patient_Diet_Plan
                        where r.Id == id
                        select r).FirstOrDefault();
            if (data != null)
            {
                db.Patient_Diet_Plan.Remove(data);
                db.SaveChanges();
            }
        }
    }

    
}