using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using Rule.Dal;
using Rule.DalEfCore.Configuration;

namespace Rule.DalEfCore
{
    public class Meal_FoodItemsDal : IMeal_FoodItemsDal
    {
        /*  private static readonly List<Meal_FoodItemsData> Meal_FoodItems = new List<Meal_FoodItemsData>
            {
              new Meal_FoodItemsData { Meal_FoodItemsname = "manager", Password = "manager", Roles = new string[] { "ProjectManager" }},
              new Meal_FoodItemsData { Meal_FoodItemsname = "admin", Password = "admin", Roles = new string[] { "Administrator" }}
            };
          */

        private readonly SecurityDBContext db;
       

        public Meal_FoodItemsDal(SecurityDBContext context)
        {
            db = context;
        }
        public List<Meal_FoodItemsDto> Fetch()
        {
            var result = from r in db.Meal_FoodItems
                        
                         select new Meal_FoodItemsDto
                         {
                             Id = r.Id,
                             Meal_id = r.Meal_id,
                             FoodItem_id = r.FoodItem_id,
                             Serving_Size = r.Serving_Size,
                             Serving_Unit = r.Serving_Unit,
                             Sequence_no = r.Sequence_no,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Serving_Unit_Id = r.Serving_Unit_Id,
                             Calcium = r.Calcium,
                             CalciumUnitId = r.CalciumUnitId,
                             Calories = r.Calories,
                             CaloriesUnitId = r.CaloriesUnitId,
                             Carbs = r.Carbs,
                             CarbUnitId = r.CarbUnitId,
                             Cholesterol = r.Cholesterol,
                             CholesterolUnitId = r.CholesterolUnitId,
                             VitaminC = r.VitaminC,
                             VitaminA = r.VitaminA,
                             VitaminAUnitId = r.VitaminAUnitId,
                             DietaryFiber = r.DietaryFiber,
                             DietaryFiberUnitId = r.DietaryFiberUnitId,
                             Iron = r.Iron,
                             IronUnitId = r.IronUnitId,
                             MonounsaturatedFatUnitId = r.MonounsaturatedFatUnitId,
                             MonounsaturatedFat = r.MonounsaturatedFat,
                             PolyunsaturatedFat = r.PolyunsaturatedFat,
                             PolyunsaturatedFatUnitId = r.PolyunsaturatedFatUnitId,
                             Potassium = r.Potassium,
                             PotassiumUnitId = r.PotassiumUnitId,
                             Protein = r.Protein,
                             ProteinUnitId = r.ProteinUnitId,
                             SaturatedFat = r.SaturatedFat,
                             SaturatedFatUnitId = r.SaturatedFatUnitId,
                             Sodium = r.Sodium,
                             SodiumUnitId = r.SodiumUnitId,
                             Sugars = r.Sugars,
                             SugarsUnitId = r.SugarsUnitId,
                             TotalFat = r.TotalFat,
                             TotalFatUnitId = r.TotalFatUnitId,
                             TransFat = r.TransFat,
                             TransFatUnitId = r.TransFatUnitId,
                             VitaminCUnitId = r.VitaminCUnitId,
                         };
            
            return result.ToList();
        }


        public Meal_FoodItemsDto Fetch(int id)
        {
            var result = (from r in db.Meal_FoodItems
                          where r.Id == id
                          select new Meal_FoodItemsDto
                          {
                              Id = r.Id,
                              Meal_id = r.Meal_id,
                              FoodItem_id = r.FoodItem_id,
                              Serving_Size = r.Serving_Size,
                              Serving_Unit = r.Serving_Unit,
                              Sequence_no = r.Sequence_no,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt,
                              Serving_Unit_Id = r.Serving_Unit_Id,
                              Calcium = r.Calcium,
                              CalciumUnitId = r.CalciumUnitId,
                              Calories = r.Calories,
                              CaloriesUnitId = r.CaloriesUnitId,
                              Carbs = r.Carbs,
                              CarbUnitId = r.CarbUnitId,
                              Cholesterol = r.Cholesterol,
                              CholesterolUnitId = r.CholesterolUnitId,
                              VitaminC = r.VitaminC,
                              VitaminA = r.VitaminA,
                              VitaminAUnitId = r.VitaminAUnitId,
                              DietaryFiber = r.DietaryFiber,
                              DietaryFiberUnitId = r.DietaryFiberUnitId,
                              Iron = r.Iron,
                              IronUnitId = r.IronUnitId,
                              MonounsaturatedFatUnitId = r.MonounsaturatedFatUnitId,
                              MonounsaturatedFat = r.MonounsaturatedFat,
                              PolyunsaturatedFat = r.PolyunsaturatedFat,
                              PolyunsaturatedFatUnitId = r.PolyunsaturatedFatUnitId,
                              Potassium = r.Potassium,
                              PotassiumUnitId = r.PotassiumUnitId,
                              Protein = r.Protein,
                              ProteinUnitId = r.ProteinUnitId,
                              SaturatedFat = r.SaturatedFat,
                              SaturatedFatUnitId = r.SaturatedFatUnitId,
                              Sodium = r.Sodium,
                              SodiumUnitId = r.SodiumUnitId,
                              Sugars = r.Sugars,
                              SugarsUnitId = r.SugarsUnitId,
                              TotalFat = r.TotalFat,
                              TotalFatUnitId = r.TotalFatUnitId,
                              TransFat = r.TransFat,
                              TransFatUnitId = r.TransFatUnitId,
                              VitaminCUnitId = r.VitaminCUnitId,
                          }).FirstOrDefault();
            if (result == null)
                throw new DataNotFoundException("Meal_FoodItems");
            return result;
        }

        public List<Meal_FoodItemsDto> FetchForMeal(int Meal_id)
        {
            var result = from r in db.Meal_FoodItems
                         join f in db.Food_Item on r.FoodItem_id equals f.Id
                         where r.Meal_id == Meal_id

                         select new Meal_FoodItemsDto
                         {
                             Id = r.Id,
                             Meal_id = r.Meal_id,
                             FoodItem_id = r.FoodItem_id,
                             Serving_Size = r.Serving_Size,
                             Serving_Unit = r.Serving_Unit,
                             Sequence_no = r.Sequence_no,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Serving_Unit_Id = r.Serving_Unit_Id,
                             Calcium = r.Calcium,
                             CalciumUnitId = r.CalciumUnitId,
                             Calories = r.Calories,
                             CaloriesUnitId = r.CaloriesUnitId,
                             Carbs = r.Carbs,
                             CarbUnitId = r.CarbUnitId,
                             Cholesterol = r.Cholesterol,
                             CholesterolUnitId = r.CholesterolUnitId,
                             VitaminC = r.VitaminC,
                             VitaminA = r.VitaminA,
                             VitaminAUnitId = r.VitaminAUnitId,
                             DietaryFiber = r.DietaryFiber,
                             DietaryFiberUnitId = r.DietaryFiberUnitId,
                             Iron = r.Iron,
                             IronUnitId = r.IronUnitId,
                             MonounsaturatedFatUnitId = r.MonounsaturatedFatUnitId,
                             MonounsaturatedFat = r.MonounsaturatedFat,
                             PolyunsaturatedFat = r.PolyunsaturatedFat,
                             PolyunsaturatedFatUnitId = r.PolyunsaturatedFatUnitId,
                             Potassium = r.Potassium,
                             PotassiumUnitId = r.PotassiumUnitId,
                             Protein = r.Protein,
                             ProteinUnitId = r.ProteinUnitId,
                             SaturatedFat = r.SaturatedFat,
                             SaturatedFatUnitId = r.SaturatedFatUnitId,
                             Sodium = r.Sodium,
                             SodiumUnitId = r.SodiumUnitId,
                             Sugars = r.Sugars,
                             SugarsUnitId = r.SugarsUnitId,
                             TotalFat = r.TotalFat,
                             TotalFatUnitId = r.TotalFatUnitId,
                             TransFat = r.TransFat,
                             TransFatUnitId = r.TransFatUnitId,
                             VitaminCUnitId = r.VitaminCUnitId,
                         };

            return result.ToList();
        }

        public List<Meal_FoodItemsDto> FetchForFood(int Food_id)
        {
            var result = from r in db.Meal_FoodItems
                         where r.FoodItem_id == Food_id

                         select new Meal_FoodItemsDto
                         {
                             Id = r.Id,
                             Meal_id = r.Meal_id,
                             FoodItem_id = r.FoodItem_id,
                             Serving_Size = r.Serving_Size,
                             Serving_Unit = r.Serving_Unit,
                             Sequence_no = r.Sequence_no,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Serving_Unit_Id = r.Serving_Unit_Id,
                             Calcium = r.Calcium,
                             CalciumUnitId = r.CalciumUnitId,
                             Calories = r.Calories,
                             CaloriesUnitId = r.CaloriesUnitId,
                             Carbs = r.Carbs,
                             CarbUnitId = r.CarbUnitId,
                             Cholesterol = r.Cholesterol,
                             CholesterolUnitId = r.CholesterolUnitId,
                             VitaminC = r.VitaminC,
                             VitaminA = r.VitaminA,
                             VitaminAUnitId = r.VitaminAUnitId,
                             DietaryFiber = r.DietaryFiber,
                             DietaryFiberUnitId = r.DietaryFiberUnitId,
                             Iron = r.Iron,
                             IronUnitId = r.IronUnitId,
                             MonounsaturatedFatUnitId = r.MonounsaturatedFatUnitId,
                             MonounsaturatedFat = r.MonounsaturatedFat,
                             PolyunsaturatedFat = r.PolyunsaturatedFat,
                             PolyunsaturatedFatUnitId = r.PolyunsaturatedFatUnitId,
                             Potassium = r.Potassium,
                             PotassiumUnitId = r.PotassiumUnitId,
                             Protein = r.Protein,
                             ProteinUnitId = r.ProteinUnitId,
                             SaturatedFat = r.SaturatedFat,
                             SaturatedFatUnitId = r.SaturatedFatUnitId,
                             Sodium = r.Sodium,
                             SodiumUnitId = r.SodiumUnitId,
                             Sugars = r.Sugars,
                             SugarsUnitId = r.SugarsUnitId,
                             TotalFat = r.TotalFat,
                             TotalFatUnitId = r.TotalFatUnitId,
                             TransFat = r.TransFat,
                             TransFatUnitId = r.TransFatUnitId,
                             VitaminCUnitId = r.VitaminCUnitId,
                         };

            return result.ToList();
        }

        public bool Exists(int Id)
        {
            var result = (from r in db.Meal_FoodItems
                          where r.Id == Id
                          select r.Id).Count() > 0;
            return result;
        }

        public void Insert(Meal_FoodItemsDto item)
        {
            var newItem = new Meal_FoodItems
            {
                Meal_id = item.Meal_id,
                FoodItem_id = item.FoodItem_id,
                Serving_Size = item.Serving_Size,
                Serving_Unit = item.Serving_Unit,
                Sequence_no = item.Sequence_no,
                Created_by = item.Created_by,
                Created_dt = item.Created_dt,
                Updated_by = item.Updated_by,
                Updated_dt = item.Updated_dt,
                Serving_Unit_Id=item.Serving_Unit_Id,
                Calcium = item.Calcium,
                CalciumUnitId = item.CalciumUnitId,
                Calories = item.Calories,
                CaloriesUnitId = item.CaloriesUnitId,
                Carbs = item.Carbs,
                CarbUnitId = item.CarbUnitId,
                Cholesterol = item.Cholesterol,
                CholesterolUnitId = item.CholesterolUnitId,
                VitaminC = item.VitaminC,
                VitaminA = item.VitaminA,
                VitaminAUnitId = item.VitaminAUnitId,
                DietaryFiber = item.DietaryFiber,
                DietaryFiberUnitId = item.DietaryFiberUnitId,
                Iron = item.Iron,
                IronUnitId = item.IronUnitId,
                MonounsaturatedFatUnitId = item.MonounsaturatedFatUnitId,
                MonounsaturatedFat = item.MonounsaturatedFat,
                PolyunsaturatedFat = item.PolyunsaturatedFat,
                PolyunsaturatedFatUnitId = item.PolyunsaturatedFatUnitId,
                Potassium = item.Potassium,
                PotassiumUnitId = item.PotassiumUnitId,
                Protein = item.Protein,
                ProteinUnitId = item.ProteinUnitId,
                SaturatedFat = item.SaturatedFat,
                SaturatedFatUnitId = item.SaturatedFatUnitId,
                Sodium = item.Sodium,
                SodiumUnitId = item.SodiumUnitId,
                Sugars = item.Sugars,
                SugarsUnitId = item.SugarsUnitId,
                TotalFat = item.TotalFat,
                TotalFatUnitId = item.TotalFatUnitId,
                TransFat = item.TransFat,
                TransFatUnitId = item.TransFatUnitId,
                VitaminCUnitId = item.VitaminCUnitId,
            };

            db.Meal_FoodItems.Add(newItem);
            db.SaveChanges();
            item.Id = newItem.Id;
            //item.LastChanged = newItem.LastChanged;
        }

        public void Update(Meal_FoodItemsDto item)
        {
            var data = (from r in db.Meal_FoodItems
                        where r.Id == item.Id
                        select r).FirstOrDefault();
            if (data == null)
                throw new DataNotFoundException("Meal_FoodItems");
            // if (!data.LastChanged.Matches(item.LastChanged))
            // throw new ConcurrencyException("TableRights");
            //  data.Id=item.Id
            data.Meal_id = item.Meal_id;
            data.FoodItem_id = item.FoodItem_id;
            data.Serving_Size = item.Serving_Size;
            data.Serving_Unit = item.Serving_Unit;
            data.Sequence_no = item.Sequence_no;
            data.Calories = item.Calories;
            data.Created_by = item.Created_by;
            data.Created_dt = item.Created_dt;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;
            data.Serving_Unit_Id = item.Serving_Unit_Id;
            data.Calcium = item.Calcium;
            data.CalciumUnitId = item.CalciumUnitId;
            data.Calories = item.Calories;
            data.CaloriesUnitId = item.CaloriesUnitId;
            data.Carbs = item.Carbs;
            data.CarbUnitId = item.CarbUnitId;
            data.Cholesterol = item.Cholesterol;
            data.CholesterolUnitId = item.CholesterolUnitId;
            data.VitaminC = item.VitaminC;
            data.VitaminA = item.VitaminA;
            data.VitaminAUnitId = item.VitaminAUnitId;
            data.DietaryFiber = item.DietaryFiber;
            data.DietaryFiberUnitId = item.DietaryFiberUnitId;
            data.Iron = item.Iron;
            data.IronUnitId = item.IronUnitId;
            data.MonounsaturatedFatUnitId = item.MonounsaturatedFatUnitId;
            data.MonounsaturatedFat = item.MonounsaturatedFat;
            data.PolyunsaturatedFat = item.PolyunsaturatedFat;
            data.PolyunsaturatedFatUnitId = item.PolyunsaturatedFatUnitId;
            data.Potassium = item.Potassium;
            data.PotassiumUnitId = item.PotassiumUnitId;
            data.Protein = item.Protein;
            data.ProteinUnitId = item.ProteinUnitId;
            data.SaturatedFat = item.SaturatedFat;
            data.SaturatedFatUnitId = item.SaturatedFatUnitId;
            data.Sodium = item.Sodium;
            data.SodiumUnitId = item.SodiumUnitId;
            data.Sugars = item.Sugars;
            data.SugarsUnitId = item.SugarsUnitId;
            data.TotalFat = item.TotalFat;
            data.TotalFatUnitId = item.TotalFatUnitId;
            data.TransFat = item.TransFat;
            data.TransFatUnitId = item.TransFatUnitId;
            data.VitaminCUnitId = item.VitaminCUnitId;
            var count = db.SaveChanges();
        }

        public void Delete(int id)
        {
            var data = (from r in db.Meal_FoodItems
                        where r.Id == id
                        select r).FirstOrDefault();
            if (data != null)
            {
                db.Meal_FoodItems.Remove(data);
                db.SaveChanges();
            }
        }
    }
}