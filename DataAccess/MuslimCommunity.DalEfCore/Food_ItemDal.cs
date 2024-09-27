using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection.Emit;
using Rule.Dal;
using Rule.DalEfCore.Configuration;

namespace Rule.DalEfCore
{
    public class Food_ItemDal : IFood_ItemDal
    {
        /*  private static readonly List<Food_ItemData> Food_Item = new List<Food_ItemData>
            {
              new Food_ItemData { Food_Itemname = "manager", Password = "manager", Roles = new string[] { "ProjectManager" }},
              new Food_ItemData { Food_Itemname = "admin", Password = "admin", Roles = new string[] { "Administrator" }}
            };
          */

        private readonly SecurityDBContext db;


        public Food_ItemDal(SecurityDBContext context)
        {
            db = context;
        }
        public List<Food_ItemDto> Fetch()
        {
            var result = from r in db.Food_Item
                         where r.Active == true
                         select new Food_ItemDto
                         {
                             Id = r.Id,
                             Name = r.Name,
                             Description = r.Description,
                             Standard_Quantity = r.Standard_Quantity,
                             Standard_Unit = r.Standard_Unit,
                             User_Friendly_Quantity = r.User_Friendly_Quantity,
                             User_Friendly_Unit = r.User_Friendly_Unit,
                             Active = r.Active,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Standard_Unit_Id = r.Standard_Unit_Id,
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
                             SugarsUnitId  = r.SugarsUnitId,
                             TotalFat = r.TotalFat,
                             TotalFatUnitId = r.TotalFatUnitId,
                             TransFat = r.TransFat,
                             TransFatUnitId = r.TransFatUnitId,
                             VitaminCUnitId = r.VitaminCUnitId,
                             
                         };

            return result.ToList();
        }
        public List<Food_ItemDto> FetchPaginated(int pageSize, int currentPage, ref int totalCount)
        {
            int StartIndex = (currentPage - 1) * pageSize;
            var result = from r in db.Food_Item
                         where r.Active == true
                         select new Food_ItemDto
                         {
                             Id = r.Id,
                             Name = r.Name,
                             Description = r.Description,
                             Standard_Quantity = r.Standard_Quantity,
                             Standard_Unit = r.Standard_Unit,
                             User_Friendly_Quantity = r.User_Friendly_Quantity,
                             User_Friendly_Unit = r.User_Friendly_Unit,
                             Active = r.Active,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Standard_Unit_Id = r.Standard_Unit_Id,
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
            totalCount = result.Count();
            return result.Skip(StartIndex).Take(pageSize).ToList();
        }

        public Food_ItemDto Fetch(int id)
        {
            var result = (from r in db.Food_Item
                          where r.Id == id
                          select new Food_ItemDto
                          {
                              Id = r.Id,
                              Name = r.Name,
                              Description = r.Description,
                              Standard_Quantity = r.Standard_Quantity,
                              Standard_Unit = r.Standard_Unit,
                              User_Friendly_Quantity = r.User_Friendly_Quantity,
                              User_Friendly_Unit = r.User_Friendly_Unit,
                              Active = r.Active,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt,
                              Standard_Unit_Id = r.Standard_Unit_Id,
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
                throw new DataNotFoundException("Food_Item");
            return result;
        }

        public Food_ItemDto FetchCalories(int id)
        {
            var result = (from r in db.Food_Item
                          where r.Id == id
                          select new Food_ItemDto
                          {
                              Id = r.Id,
                              Name = r.Name,
                              Description = r.Description,
                              Standard_Quantity = r.Standard_Quantity,
                              Standard_Unit = r.Standard_Unit,
                              User_Friendly_Quantity = r.User_Friendly_Quantity,
                              User_Friendly_Unit = r.User_Friendly_Unit,
                              Active = r.Active,
                              Created_by = r.Created_by,
                              Created_dt = r.Created_dt,
                              Updated_by = r.Updated_by,
                              Updated_dt = r.Updated_dt,
                              Standard_Unit_Id = r.Standard_Unit_Id,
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
                throw new DataNotFoundException("Food_Item");
            return result;
        }

        public List<Food_ItemDto> FetchForName(string Name)
        {
            var result = from r in db.Food_Item
                         where r.Name.Contains(Name)
                         select new Food_ItemDto
                         {
                             Id = r.Id,
                             Name = r.Name,
                             Description = r.Description,
                             Standard_Quantity = r.Standard_Quantity,
                             Standard_Unit = r.Standard_Unit,
                             User_Friendly_Quantity = r.User_Friendly_Quantity,
                             User_Friendly_Unit = r.User_Friendly_Unit,
                             Active = r.Active,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Standard_Unit_Id = r.Standard_Unit_Id,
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

        public List<Food_ItemDto> FetchForNamePaginated(string Name, int pageSize, int currentPage, ref int totalCount)
        {
            int StartIndex = (currentPage - 1) * pageSize;
            var result = from r in db.Food_Item
                         where r.Name.Contains(Name)
                         select new Food_ItemDto
                         {
                             Id = r.Id,
                             Name = r.Name,
                             Description = r.Description,
                             Standard_Quantity = r.Standard_Quantity,
                             Standard_Unit = r.Standard_Unit,
                             User_Friendly_Quantity = r.User_Friendly_Quantity,
                             User_Friendly_Unit = r.User_Friendly_Unit,
                             Active = r.Active,
                             Created_by = r.Created_by,
                             Created_dt = r.Created_dt,
                             Updated_by = r.Updated_by,
                             Updated_dt = r.Updated_dt,
                             Standard_Unit_Id = r.Standard_Unit_Id,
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
            totalCount = result.Count();
            return result.Skip(StartIndex).Take(pageSize).ToList();
        }

        public bool Exists(int Id)
        {
            var result = (from r in db.Food_Item
                          where r.Id == Id
                          select r.Id).Count() > 0;
            return result;
        }

        public void Insert(Food_ItemDto item)
        {
            var newItem = new Food_Item
            {
                Id = item.Id,
                Name = item.Name,
                Description = item.Description,
                Standard_Quantity = item.Standard_Quantity,
                Standard_Unit = item.Standard_Unit,
                User_Friendly_Quantity = item.User_Friendly_Quantity,
                User_Friendly_Unit = item.User_Friendly_Unit,
                Active = item.Active,
                Created_by = item.Created_by,
                Created_dt = item.Created_dt,
                Updated_by = item.Updated_by,
                Updated_dt = item.Updated_dt,
                Standard_Unit_Id = item.Standard_Unit_Id,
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

            db.Food_Item.Add(newItem);
            db.SaveChanges();
            item.Id = newItem.Id;
            //item.LastChanged = newItem.LastChanged;
        }

        public void Update(Food_ItemDto item)
        {
            var data = (from r in db.Food_Item
                        where r.Id == item.Id
                        select r).FirstOrDefault();
            if (data == null)
                throw new DataNotFoundException("Food_Item");
            
            data.Name = item.Name;
            data.Description = item.Description;
            data.Standard_Quantity = item.Standard_Quantity;
            data.Standard_Unit = item.Standard_Unit;
            data.User_Friendly_Quantity = item.User_Friendly_Quantity;
            data.User_Friendly_Unit = item.User_Friendly_Unit;
            data.Active = item.Active;
            data.Created_by = item.Created_by;
            data.Created_dt = item.Created_dt;
            data.Updated_by = item.Updated_by;
            data.Updated_dt = item.Updated_dt;
            data.Standard_Unit_Id = item.Standard_Unit_Id;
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
            var data = (from r in db.Food_Item
                        where r.Id == id
                        select r).FirstOrDefault();
            if (data != null)
            {
                db.Food_Item.Remove(data);
                db.SaveChanges();
            }
        }

        public static Expression<Func<Food_Item, bool>> CheckCriteria(Csla.Core.MobileList<string> objCriteria)
        {
            if (objCriteria != null && objCriteria.Count >= 1)
            {
                // Parse criteria from objCriteria
                string name = objCriteria[0];
                string description = objCriteria[1];

                var outer = PredicateBuilder.True<Food_Item>();

                if (!string.IsNullOrEmpty(name))
                    outer = outer.And(p => p.Name.ToLower().Contains(name.ToLower()));

                if (!string.IsNullOrEmpty(name))
                    outer = outer.And(p => p.Description.ToLower().Contains(description.ToLower()));


                return outer;
            }
            else
            {
                return null;
            }
        }
    }
}