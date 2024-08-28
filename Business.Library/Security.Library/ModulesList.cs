using System;
using System.Linq;
using Csla;
using System.Collections.Generic;
using System.Threading.Tasks;
using Csla.Server;
using Rule.Dal;

namespace Rule.Library
{
    [Serializable()]
    public class ModulesList : ReadOnlyListBase<ModulesList, ModulesInfo>
    {
        public void RemoveChild(int Id)
        {
            var iro = IsReadOnly;
            IsReadOnly = false;
            try
            {
                var item = this.Where(r => r.Id == Id).FirstOrDefault();
                if (item != null)
                {
                    var index = IndexOf(item);
                    Remove(item);
                }
            }
            finally
            {
                IsReadOnly = iro;
            }
        }

        public class Factory
        {
            private IDataPortal<ModulesList> _dataPortal;

            public Factory(IDataPortal<ModulesList> dataPortal)
            {
                _dataPortal = dataPortal;
            }

            public async Task<ModulesList> GetModulesListAsync()
            {
                return await _dataPortal.FetchAsync();
            }

            public ModulesList GetModulesList()
            {
                return _dataPortal.Fetch();
            }

            public ModulesList GetModulesList(string ModulesName, string RoleName, string ModulesToken)
            {
                return _dataPortal.Fetch(ModulesName, RoleName, ModulesToken);
            }
        }

        [Fetch]
        private void Fetch([Inject] IModulesDal dal,
             [Inject] IChildDataPortal<ModulesInfo> childDataPortal, [Inject] IDataPortal<Rule_ActionsList> childDataPortalRule_Actions)
        {
            Fetch(null, dal, childDataPortal, childDataPortalRule_Actions);
        }

        [Fetch]
        private void Fetch(string Name, [Inject] IModulesDal dal,
            [Inject] IChildDataPortal<ModulesInfo> childDataPortal, [Inject] IDataPortal<Rule_ActionsList> childDataPortalRule_Actions)
        {
            //ControlInfo obhControlInfo = ControlList.GetControlList("PRIVATE_KEY").First<ControlInfo>();//Added Latest

            using (LoadListMode)
            {
                List<ModulesDto> list = null;
                //    if (Name == null)
                if (string.IsNullOrEmpty(Name)) 
                    list = dal.Fetch();
                else
                
                    list = dal.FetchForName(Name);


                foreach (var item in list)
                {

                    Add(childDataPortal.FetchChild(item));
                }
                //Add(DataPortal.FetchChild<EDocumentsInfo>(item, obhControlInfo.control_data));
                
            }
        }



        //[Fetch]
        //private void Fetch(int orgadmin_Id, int Modulesadmin_Id, [Inject] IModulesDal dal)
        //{
        //    using (LoadListMode)
        //    {
        //        List<Dal.ModulesDto> list = null;
        //        if (orgadmin_Id >= 1)
        //            list = dal.FetchForOrgAdmin(orgadmin_Id);
        //        else if (Modulesadmin_Id >= 1)
        //            list = dal.FetchForModulesAdmin(Modulesadmin_Id);
        //        else
        //            list = dal.Fetch();

        //        foreach (var item in list)
        //            Add(DataPortal.FetchChild<ModulesInfo>(item));
        //    }
        //}
    }
}