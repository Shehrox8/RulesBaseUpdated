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
    public class RulesList : ReadOnlyListBase<RulesList, RulesInfo>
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
            private IDataPortal<RulesList> _dataPortal;

            public Factory(IDataPortal<RulesList> dataPortal)
            {
                _dataPortal = dataPortal;
            }

            public async Task<RulesList> GetRulesListAsync()
            {
                return await _dataPortal.FetchAsync();
            }

            public RulesList GetRulesList()
            {
                return _dataPortal.Fetch();
            }

            public RulesList GetRulesList(string RulesName, string RoleName, string RulesToken)
            {
                return _dataPortal.Fetch(RulesName, RoleName, RulesToken);
            }
        }

        [Fetch]
        private void Fetch([Inject] IRulesDal dal,
             [Inject] IChildDataPortal<RulesInfo> childDataPortal, [Inject] IDataPortal<Rule_ActionsNewList> childDataPortalRule_Actions)
        {
            Fetch(null, dal, childDataPortal, childDataPortalRule_Actions);
        }

        [Fetch]
        private void Fetch(string Module_name, [Inject] IRulesDal dal,
            [Inject] IChildDataPortal<RulesInfo> childDataPortal, [Inject] IDataPortal<Rule_ActionsNewList> childDataPortalRule_Actions)
        {
            //ControlInfo obhControlInfo = ControlList.GetControlList("PRIVATE_KEY").First<ControlInfo>();//Added Latest

            using (LoadListMode)
            {
                List<RulesDto> list = null;
                //    if (name == null)
                //if (string.IsNullOrEmpty(Module_name)) 
                    list = dal.Fetch();
                //else
                
                    //list = dal.FetchForModule_name(Module_name);


                foreach (var item in list)
                {
                    //Rule_ActionsNewList.Factory o = new Rule_ActionsNewList.Factory(childDataPortalRule_Actions);

                    //List<Rule_ActionsDto> list2 = o.GetRule_ActionsNewList(item.Id);
                    //item.Notes = list2;
                    Add(childDataPortal.FetchChild(item));
                }
                //Add(DataPortal.FetchChild<EDocumentsInfo>(item, obhControlInfo.control_data));
                
            }
        }



        //[Fetch]
        //private void Fetch(int orgadmin_Id, int Rulesadmin_Id, [Inject] IRulesDal dal)
        //{
        //    using (LoadListMode)
        //    {
        //        List<Dal.RulesDto> list = null;
        //        if (orgadmin_Id >= 1)
        //            list = dal.FetchForOrgAdmin(orgadmin_Id);
        //        else if (Rulesadmin_Id >= 1)
        //            list = dal.FetchForRulesAdmin(Rulesadmin_Id);
        //        else
        //            list = dal.Fetch();

        //        foreach (var item in list)
        //            Add(DataPortal.FetchChild<RulesInfo>(item));
        //    }
        //}
    }
}