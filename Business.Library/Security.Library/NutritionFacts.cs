//using System;
//using System.Linq;
//using System.Threading.Tasks;
//using Rule.Library;
//using Csla;
//using Csla.Core;
//using Microsoft.EntityFrameworkCore.Infrastructure;
//using Rule.Dal;
//using Rule.Library;

//namespace Rule.Library
//{
//    [Serializable()]
//    public class NutritionFacts : BusinessListBase<NutritionFacts, Nutrition_FactsEdit>
//    {
//        private readonly NutritionFactsEditCreator.Factory _NutritionFactsEditFactory;

//        public Nutrition_FactsEdit Assign(int FoodId)
//        {
//            var image = _NutritionFactsEditFactory.GetNutritionFactsEditCreator(FoodId).Result;
//            Add(image);
//            return image;
//        }

//        public async Task<Nutrition_FactsEdit> AssignAsync(int FoodId)
//        {
//            var imageCreator = await _NutritionFactsEditFactory.GetNutritionFactsEditCreatorAsync(FoodId);
//            var eventEdit = imageCreator.Result;
//            Add(eventEdit);
//            return eventEdit;
//        }

//        public void Remove(int FoodId)
//        {
//            var item = (from r in this
//                        where r.Food_id == FoodId
//                        select r).FirstOrDefault();
//            if (item != null)
//                Remove(item);
//        }

//        public bool Contains(int FoodId)
//        {
//            var item = (from r in this
//                        where r.Food_id == FoodId
//                        select r).Count();
//            return item > 0;
//        }

//        public string[] MobileUsers()
//        {
//            string[] temp = new string[Count];
//            /*var result = (from r in this
//                        where r.User_Id == userId
//                        select r).ToList();*/
//            int i = 0;
//            foreach (Nutrition_FactsEdit item in this)
//            {

//                temp[i++] = item.Food_Name;

//            }
//            return temp;
//        }

//        public bool ContainsDeleted(int FoodId)
//        {
//            var item = (from r in DeletedList
//                        where r.Food_id == FoodId
//                        select r).Count();
//            return item > 0;
//        }

//        [FetchChild]
//        private void Fetch(int FoodId, [Inject] INutrition_FactsDal dal, [Inject] IChildDataPortal<Nutrition_FactsEdit> childDataPortal)
//        {
//            var data = dal.FetchForFood(FoodId);
//            using (LoadListMode)
//            {
//                foreach (var item in data)
//                    Add(childDataPortal.FetchChild(item));
//                //Add(DataPortal.FetchChild<MasjidAdminEdit>(item));
//            }
//        }

       
//    }
//}