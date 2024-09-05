using System;
using System.Linq;
using System.ComponentModel.DataAnnotations;
using Csla;
using System.ComponentModel;
using System.Threading.Tasks;
using Security.BusinessLibrary.CslaBaseTypes;
using Newtonsoft.Json;

using Rule.Dal;
using Csla.DataPortalClient;

using Csla.Rules;
using Utility.Library;
using Rule.DalEfCore;

namespace Rule.Library
{
    [Serializable()]
    public class Meal_FoodItem : BusinessListBase<Meal_FoodItem, Meal_FoodItemsEdit>
    {
        private readonly Meal_Food_ITemEditCreator.Factory _Meal_FoodItemsEditFactory;

        public Meal_FoodItemsEdit Assign(int MealId)
        {
            var image = _Meal_FoodItemsEditFactory.GetMeal_Food_ItemEditCreator(MealId).Result;
            Add(image);
            return image;
        }

        public async Task<Meal_FoodItemsEdit> AssignAsync(int MealId)
        {
            var imageCreator = await _Meal_FoodItemsEditFactory.GetMeal_Food_itemEditCreatorAsync(MealId);
            var eventEdit = imageCreator.Result;
            Add(eventEdit);
            return eventEdit;
        }

        public void Remove(int MealId)
        {
            var item = (from r in this
                        where r.Meal_id == MealId
                        select r).FirstOrDefault();
            if (item != null)
                Remove(item);
        }

        public bool Contains(int MealId)
        {
            var item = (from r in this
                        where r.Meal_id == MealId
                        select r).Count();
            return item > 0;
        }

        public int[] MobileUsers()
        {
            int[] temp = new int[Count];
            /*var result = (from r in this
                        where r.User_Id == userId
                        select r).ToList();*/
            int i = 0;
            foreach (Meal_FoodItemsEdit item in this)
            {

                temp[i++] = item.Meal_id;

            }
            return temp;
        }

        public bool ContainsDeleted(int MealId)
        {
            var item = (from r in DeletedList
                        where r.Meal_id == MealId
                        select r).Count();
            return item > 0;
        }

        [FetchChild]
        private void Fetch(int MealId, [Inject] IMeal_FoodItemsDal dal, [Inject] IChildDataPortal<Meal_FoodItemsEdit> childDataPortal)
        {
            var data = dal.FetchForMeal(MealId);
            using (LoadListMode)
            {
                foreach (var item in data)
                    Add(childDataPortal.FetchChild(item));
                //Add(DataPortal.FetchChild<MasjidAdminEdit>(item));
            }
        }

        //[Fetch]
        //private void Fetch(int TicketId, string Notes, [Inject] IEventImagesDal dal, [Inject] IChildDataPortal<TicketNotesEdit> childDataPortal)
        //{
        //    var data = dal.(TicketId, Notes);
        //    using (LoadListMode)
        //    {
        //        foreach (var item in data)
        //            Add(childDataPortal.FetchChild(item));
        //        //Add(DataPortal.FetchChild<MasjidAdminEdit>(item));
        //    }
        //}
    }
}