using System;
using System.Threading.Tasks;
using Csla;
using Csla.Server;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Rule.Library;

namespace Rule.Library
{
    [Serializable]
    public class Rule_ActionsEditCreator : ReadOnlyBase<Rule_ActionsEditCreator>
    {
        public static readonly PropertyInfo<Rule_ActionsEdit> ResultProperty = RegisterProperty<Rule_ActionsEdit>(c => c.Result);
        public Rule_ActionsEdit Result
        {
            get { return GetProperty(ResultProperty); }
            private set { LoadProperty(ResultProperty, value); }
        }

        public class Factory
        {
            private IDataPortal<Rule_ActionsEditCreator> _dataPortal;

            public Factory(IDataPortal<Rule_ActionsEditCreator> dataPortal)
            {
                _dataPortal = dataPortal;
            }

            public async Task<Rule_ActionsEditCreator> GetRule_ActionsEditCreatorAsync(int Rule_id)
            {
                return await _dataPortal.FetchAsync(Rule_id);
            }
            public async Task<Rule_ActionsEditCreator> GetRule_ActionsEditCreatorAsync(int Rule_id, string? notes)
            {
                return await _dataPortal.FetchAsync(Rule_id, notes);
            }
            /// <summary>
            /// Gets an existing MasjidAdminEdit object.
            /// </summary>
            //public async Task<Rule_ActionsEditCreator> GetRule_ActionsEditCreatorAsync(string orgName, int userId)
            //{
            //    return await _dataPortal.FetchAsync(orgName, userId);
            //}

            /// <summary>
            /// Creates a new MasjidAdminEdit object.
            /// </summary>
            public Rule_ActionsEditCreator GetRule_ActionsEditCreator(int Rule_id)
            {
                return _dataPortal.Fetch(Rule_id);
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
        private void Fetch(int Rule_id, [Inject] IChildDataPortal<Rule_ActionsEdit> childDataPortal)
        {
            Result = childDataPortal.CreateChild(Rule_id);
        }
        [Fetch]
        private void Fetch(int Rule_id, string? notes, [Inject] IChildDataPortal<Rule_ActionsEdit> childDataPortal)
        {
            Result = childDataPortal.CreateChild(Rule_id, notes);
        }

    }
}
