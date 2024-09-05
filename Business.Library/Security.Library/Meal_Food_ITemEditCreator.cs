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
    [Serializable]
    public class Meal_Food_ITemEditCreator : ReadOnlyBase<Meal_Food_ITemEditCreator>
    {
        public static readonly PropertyInfo<Meal_FoodItemsEdit> ResultProperty = RegisterProperty<Meal_FoodItemsEdit>(c => c.Result);
        public Meal_FoodItemsEdit Result
        {
            get { return GetProperty(ResultProperty); }
            private set { LoadProperty(ResultProperty, value); }
        }

        public class Factory
        {
            private IDataPortal<Meal_Food_ITemEditCreator> _dataPortal;

            public Factory(IDataPortal<Meal_Food_ITemEditCreator> dataPortal)
            {
                _dataPortal = dataPortal;
            }

            public async Task<Meal_Food_ITemEditCreator> GetMeal_Food_itemEditCreatorAsync(int MealId)
            {
                return await _dataPortal.FetchAsync(MealId);
            }
            public async Task<Meal_Food_ITemEditCreator> GetMeal_Food_ItemEditCreatorAsync(int mealId)
            {
                return await _dataPortal.FetchAsync(mealId);
            }
            /// <summary>
            /// Gets an existing MasjidAdminEdit object.
            /// </summary>
            //public async Task<TicketNotesEditCreator> GetTicketNotesEditCreatorAsync(string orgName, int userId)
            //{
            //    return await _dataPortal.FetchAsync(orgName, userId);
            //}

            /// <summary>
            /// Creates a new MasjidAdminEdit object.
            /// </summary>
            public Meal_Food_ITemEditCreator GetMeal_Food_ItemEditCreator(int MealId)
            {
                return _dataPortal.Fetch(MealId);
            }

            /// <summary>
            /// Gets an existing MasjidAdminEdit object.
            /// </summary>
            //public MasjidAdminEditCreator GetMasjidAdminEditCreator(string orgName, int userId)
            //{
            //    return _dataPortal.Fetch(orgName, userId);
            //}

        }
        /// <summary>
        /// Creates a new MasjidAdminEdit object.
        /// </summary>
        /* public static async Task<MasjidAdminEditCreator> GetMasjidAdminEditCreatorAsync(int userId)
         {
             return await DataPortal.FetchAsync<MasjidAdminEditCreator>(userId);
         }
         public static async Task<MasjidAdminEditCreator> GetMasjidAdminEditCreatorAsync(int userId, string? p_AdminToekn, int? p_IsSuperAdmin)
         {
             return await DataPortal.FetchAsync<MasjidAdminEditCreator>(userId, p_AdminToekn, p_IsSuperAdmin);
         }
         /// <summary>
         /// Gets an existing MasjidAdminEdit object.
         /// </summary>
         public static async Task<MasjidAdminEditCreator> GetMasjidAdminEditCreatorAsync(string orgName, int userId)
         {
             return await DataPortal.FetchAsync<MasjidAdminEditCreator>(orgName, userId);
         }

         /// <summary>
         /// Creates a new MasjidAdminEdit object.
         /// </summary>
         public static MasjidAdminEditCreator GetMasjidAdminEditCreator(int userId)
         {
             return DataPortal.Fetch<MasjidAdminEditCreator>(userId);
         }

         /// <summary>
         /// Gets an existing MasjidAdminEdit object.
         /// </summary>
         public static MasjidAdminEditCreator GetMasjidAdminEditCreator(string orgName, int userId)
         {
             return DataPortal.Fetch<MasjidAdminEditCreator>(orgName, userId);
         }
        */
        [Fetch]
        private void Fetch(int MealId, [Inject] IChildDataPortal<Meal_FoodItemsEdit> childDataPortal)
        {
            Result = childDataPortal.CreateChild(MealId);
        }


    }
}