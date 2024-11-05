//using System;
//using System.Threading.Tasks;
//using Csla;
//using Csla.Server;
//using Microsoft.EntityFrameworkCore.Infrastructure;
//using Rule.Library;

//namespace Rule.Library
//{
//    [Serializable]
//    public class NutritionFactsEditCreator : ReadOnlyBase<NutritionFactsEditCreator>
//    {
//        public static readonly PropertyInfo<Nutrition_FactsEdit> ResultProperty = RegisterProperty<Nutrition_FactsEdit>(c => c.Result);
//        public Nutrition_FactsEdit Result
//        {
//            get { return GetProperty(ResultProperty); }
//            private set { LoadProperty(ResultProperty, value); }
//        }

//        public class Factory
//        {
//            private IDataPortal<NutritionFactsEditCreator> _dataPortal;

//            public Factory(IDataPortal<NutritionFactsEditCreator> dataPortal)
//            {
//                _dataPortal = dataPortal;
//            }

//            public async Task<NutritionFactsEditCreator> GetNutritionFactsEditCreatorAsync(int FoodId)
//            {
//                return await _dataPortal.FetchAsync(FoodId);
//            }
//            public async Task<NutritionFactsEditCreator> GetNutritionFactsEditCreatorAsync(int FoodId, string? notes)
//            {
//                return await _dataPortal.FetchAsync(FoodId, notes);
//            }
//            /// <summary>
//            /// Gets an existing MasjidAdminEdit object.
//            /// </summary>
//            //public async Task<NutritionFactsEditCreator> GetNutritionFactsEditCreatorAsync(string orgName, int userId)
//            //{
//            //    return await _dataPortal.FetchAsync(orgName, userId);
//            //}

//            /// <summary>
//            /// Creates a new MasjidAdminEdit object.
//            /// </summary>
//            public NutritionFactsEditCreator GetNutritionFactsEditCreator(int FoodId)
//            {
//                return _dataPortal.Fetch(FoodId);
//            }

//            /// <summary>
//            /// Gets an existing MasjidAdminEdit object.
//            /// </summary>
//            //public MasjidAdminEditCreator GetMasjidAdminEditCreator(string orgName, int userId)
//            //{
//            //    return _dataPortal.Fetch(orgName, userId);
//            //}

//        }
//        /// <summary>
//        /// Creates a new MasjidAdminEdit object.
//        /// </summary>
//        /* public static async Task<MasjidAdminEditCreator> GetMasjidAdminEditCreatorAsync(int userId)
//         {
//             return await DataPortal.FetchAsync<MasjidAdminEditCreator>(userId);
//         }
//         public static async Task<MasjidAdminEditCreator> GetMasjidAdminEditCreatorAsync(int userId, string? p_AdminToekn, int? p_IsSuperAdmin)
//         {
//             return await DataPortal.FetchAsync<MasjidAdminEditCreator>(userId, p_AdminToekn, p_IsSuperAdmin);
//         }
//         /// <summary>
//         /// Gets an existing MasjidAdminEdit object.
//         /// </summary>
//         public static async Task<MasjidAdminEditCreator> GetMasjidAdminEditCreatorAsync(string orgName, int userId)
//         {
//             return await DataPortal.FetchAsync<MasjidAdminEditCreator>(orgName, userId);
//         }

//         /// <summary>
//         /// Creates a new MasjidAdminEdit object.
//         /// </summary>
//         public static MasjidAdminEditCreator GetMasjidAdminEditCreator(int userId)
//         {
//             return DataPortal.Fetch<MasjidAdminEditCreator>(userId);
//         }

//         /// <summary>
//         /// Gets an existing MasjidAdminEdit object.
//         /// </summary>
//         public static MasjidAdminEditCreator GetMasjidAdminEditCreator(string orgName, int userId)
//         {
//             return DataPortal.Fetch<MasjidAdminEditCreator>(orgName, userId);
//         }
//        */
//        [Fetch]
//        private void Fetch(int FoodId, [Inject] IChildDataPortal<Nutrition_FactsEdit> childDataPortal)
//        {
//            Result = childDataPortal.CreateChild(FoodId);
//        }
//        [Fetch]
//        private void Fetch(int TicketId, string? notes, [Inject] IChildDataPortal<Nutrition_FactsEdit> childDataPortal)
//        {
//            Result = childDataPortal.CreateChild(TicketId, notes);
//        }
        
//    }
//}
