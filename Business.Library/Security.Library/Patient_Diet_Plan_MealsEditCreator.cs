using System;
using System.Threading.Tasks;
using Csla;
using Csla.Server;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Rule.Library;

namespace Rule.Library
{
    [Serializable]
    public class Patient_Diet_Plan_MealsEditCreator : ReadOnlyBase<Patient_Diet_Plan_MealsEditCreator>
    {
        public static readonly PropertyInfo<Patient_Diet_Plan_MealsEdit> ResultProperty = RegisterProperty<Patient_Diet_Plan_MealsEdit>(c => c.Result);
        public Patient_Diet_Plan_MealsEdit Result
        {
            get { return GetProperty(ResultProperty); }
            private set { LoadProperty(ResultProperty, value); }
        }

        public class Factory
        {
            private IDataPortal<Patient_Diet_Plan_MealsEditCreator> _dataPortal;

            public Factory(IDataPortal<Patient_Diet_Plan_MealsEditCreator> dataPortal)
            {
                _dataPortal = dataPortal;
            }

            public async Task<Patient_Diet_Plan_MealsEditCreator> GetPatient_Diet_Plan_MealsEditCreatorAsync(int Patient_diet_Plan_Id)
            {
                return await _dataPortal.FetchAsync(Patient_diet_Plan_Id);
            }
            
            /// <summary>
            /// Gets an existing MasjidAdminEdit object.
            /// </summary>
            //public async Task<Patient_Diet_Plan_MealsEditCreator> GetPatient_Diet_Plan_MealsEditCreatorAsync(string orgName, int userId)
            //{
            //    return await _dataPortal.FetchAsync(orgName, userId);
            //}

            /// <summary>
            /// Creates a new MasjidAdminEdit object.
            /// </summary>
            public Patient_Diet_Plan_MealsEditCreator GetPatient_Diet_Plan_MealsEditCreator(int Patient_diet_Plan_Id)
            {
                return _dataPortal.Fetch(Patient_diet_Plan_Id);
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
        private void Fetch(int Patient_diet_Plan_Id, [Inject] IChildDataPortal<Patient_Diet_Plan_MealsEdit> childDataPortal)
        {
            Result = childDataPortal.CreateChild(Patient_diet_Plan_Id);
        }
        

    }
}
