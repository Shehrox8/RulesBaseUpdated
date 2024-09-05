using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using Rule.Dal;
using Rule.DalEfCore.Configuration;

namespace Rule.DalEfCore
{
    public class Nutrition_FactsDal : INutrition_FactsDal
    {
        /*  private static readonly List<Nutrition_FactsData> Nutrition_Facts = new List<Nutrition_FactsData>
            {
              new Nutrition_FactsData { Nutrition_Factsname = "manager", Password = "manager", Roles = new string[] { "ProjectManager" }},
              new Nutrition_FactsData { Nutrition_Factsname = "admin", Password = "admin", Roles = new string[] { "Administrator" }}
            };
          */

        private readonly SecurityDBContext db;
       

        public Nutrition_FactsDal(SecurityDBContext context)
        {
            db = context;
        }
        public List<Nutrition_FactsDto> Fetch()
        {
            var result = from r in db.Nutrition_Facts
                        
                         select new Nutrition_FactsDto
                         {
                             Id = r.Id,
                             Food_id = r.Food_id,
                             Carbs = r.Carbs,
                             Calcium = r.Calcium,
                             Cholesterol = r.Cholesterol,
                             Dietary_Fiber = r.Dietary_Fiber,
                             Saturated_Fat = r.Saturated_Fat,
                             Polyunsaturated_Fat = r.Polyunsaturated_Fat,
                             Monounsaturated_Fat = r.Monounsaturated_Fat,
                             Trans_Fat = r.Trans_Fat,
                             Total_Fat = r.Total_Fat,
                             Iron = r.Iron,
                             Potassium = r.Potassium,
                             Protein = r.Protein,
                             Sugars = r.Sugars,
                             Sodium = r.Sodium,
                             VitaminA = r.VitaminA,
                             VitaminC = r.VitaminC,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt

                         };
            
            return result.ToList();
        }


        public Nutrition_FactsDto Fetch(int id)
        {
            var result = (from r in db.Nutrition_Facts
                          where r.Id == id
                          select new Nutrition_FactsDto
                          {
                              Id = r.Id,
                              Food_id = r.Food_id,
                              Carbs = r.Carbs,
                              Calcium = r.Calcium,
                              Cholesterol = r.Cholesterol,
                              Dietary_Fiber = r.Dietary_Fiber,
                              Saturated_Fat = r.Saturated_Fat,
                              Polyunsaturated_Fat = r.Polyunsaturated_Fat,
                              Monounsaturated_Fat = r.Monounsaturated_Fat,
                              Trans_Fat = r.Trans_Fat,
                              Total_Fat = r.Total_Fat,
                              Iron = r.Iron,
                              Potassium = r.Potassium,
                              Protein = r.Protein,
                              Sugars = r.Sugars,
                              Sodium = r.Sodium,
                              VitaminA = r.VitaminA,
                              VitaminC = r.VitaminC,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt



                          }).FirstOrDefault();
            if (result == null)
                throw new DataNotFoundException("Nutrition_Facts");
            return result;
        }

        public List<Nutrition_FactsDto> FetchForFood(int Food_id)
        {
            var result = from r in db.Nutrition_Facts
                         where r.Food_id == Food_id
                         select new Nutrition_FactsDto
                         {
                             Id = r.Id,
                             Food_id = r.Food_id,
                             Carbs = r.Carbs,
                             Calcium = r.Calcium,
                             Cholesterol = r.Cholesterol,
                             Dietary_Fiber = r.Dietary_Fiber,
                             Saturated_Fat = r.Saturated_Fat,
                             Polyunsaturated_Fat = r.Polyunsaturated_Fat,
                             Monounsaturated_Fat = r.Monounsaturated_Fat,
                             Trans_Fat = r.Trans_Fat,
                             Total_Fat = r.Total_Fat,
                             Iron = r.Iron,
                             Potassium = r.Potassium,
                             Protein = r.Protein,
                             Sugars = r.Sugars,
                             Sodium = r.Sodium,
                             VitaminA = r.VitaminA,
                             VitaminC = r.VitaminC,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt


                         };
            return result.ToList();
        }

        public bool Exists(int Id)
        {
            var result = (from r in db.Nutrition_Facts
                          where r.Id == Id
                          select r.Id).Count() > 0;
            return result;
        }

        public void Insert(Nutrition_FactsDto item)
        {
            var newItem = new Nutrition_Facts
            {
                Food_id = item.Food_id,
                Carbs = item.Carbs,
                Calcium = item.Calcium,
                Cholesterol = item.Cholesterol,
                Dietary_Fiber = item.Dietary_Fiber,
                Saturated_Fat = item.Saturated_Fat,
                Polyunsaturated_Fat = item.Polyunsaturated_Fat,
                Monounsaturated_Fat = item.Monounsaturated_Fat,
                Trans_Fat = item.Trans_Fat,
                Total_Fat = item.Total_Fat,
                Iron = item.Iron,
                Potassium = item.Potassium,
                Protein = item.Protein,
                Sugars = item.Sugars,
                Sodium = item.Sodium,
                VitaminA = item.VitaminA,
                VitaminC = item.VitaminC,
                Created_by = item.Created_by,
                Created_dt = item.Created_dt,
                Updated_by = item.Updated_by,
                Updated_dt = item.Updated_dt,
            };

            db.Nutrition_Facts.Add(newItem);
            db.SaveChanges();
            item.Id = newItem.Id;
            //item.LastChanged = newItem.LastChanged;
        }

        public void Update(Nutrition_FactsDto item)
        {
            var data = (from r in db.Nutrition_Facts
                        where r.Id == item.Id
                        select r).FirstOrDefault();
            if (data == null)
                throw new DataNotFoundException("Nutrition_Facts");
            // if (!data.LastChanged.Matches(item.LastChanged))
            // throw new ConcurrencyException("TableRights");
            //  data.Id=item.Id
            data.Food_id = item.Food_id;
            data.Carbs = item.Carbs;
            data.Calcium = item.Calcium;
            data.Cholesterol = item.Cholesterol;
            data.Dietary_Fiber = item.Dietary_Fiber;
            data.Saturated_Fat = item.Saturated_Fat;
            data.Polyunsaturated_Fat = item.Polyunsaturated_Fat;
            data.Monounsaturated_Fat = item.Monounsaturated_Fat;
            data.Trans_Fat = item.Trans_Fat;
            data.Total_Fat = item.Total_Fat;
            data.Iron = item.Iron;
            data.Potassium = item.Potassium;
            data.Protein = item.Protein;
            data.Sugars = item.Sugars;
            data.Sodium = item.Sodium;
            data.VitaminA = item.VitaminA;
            data.VitaminC = item.VitaminC;
            data.Created_by = item.Created_by;
            data.Created_dt = item.Created_dt;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;

            var count = db.SaveChanges();
        }

        public void Delete(int id)
        {
            var data = (from r in db.Nutrition_Facts
                        where r.Id == id
                        select r).FirstOrDefault();
            if (data != null)
            {
                db.Nutrition_Facts.Remove(data);
                db.SaveChanges();
            }
        }
    }

    public class Nutrition_FactsData
    {
        public int Id { get; set; }
        public string Nutrition_Factsname { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string? FullName { get; set; }
        public string? PublicEmail { get; set; }
        public string? Bio { get; set; }
        public string? LinkdInProfileURL { get; set; }
        public string? TwitterNutrition_FactsName { get; set; }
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
        public string? Nutrition_FactsToken { get; set; }
        public string? ImageLink { get; set; }
        public string[]? Roles { get; set; }
    }
}