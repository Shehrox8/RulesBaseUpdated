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
    public class Rule_ActionsNewList : ReadOnlyListBase<Rule_ActionsNewList, Rule_ActionsNewInfo>
    {
        public void RemoveChild(int Rule_id, int Actions_id, int ActionTaker_id)
        {
            var iro = IsReadOnly;
            IsReadOnly = false;
            try
            {
                var item = this.Where(r => r.Rule_id == Rule_id && r.Actions_id == Actions_id && r.ActionTaker_id == ActionTaker_id).FirstOrDefault();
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
            private IDataPortal<Rule_ActionsNewList> _dataPortal;

            public Factory(IDataPortal<Rule_ActionsNewList> dataPortal)
            {
                _dataPortal = dataPortal;
            }

            public async Task<Rule_ActionsNewList> GetRule_ActionsNewListAsync()
            {
                return await _dataPortal.FetchAsync();
            }

            public Rule_ActionsNewList GetRule_ActionsNewList()
            {
                return _dataPortal.Fetch();
            }

            public Rule_ActionsNewList GetRule_ActionsNewList(string Rule_ActionsNewName, string RoleName, string Rule_ActionsNewToken)
            {
                return _dataPortal.Fetch(Rule_ActionsNewName, RoleName, Rule_ActionsNewToken);
            }
        }

        [Fetch]
        private void Fetch([Inject] IRule_ActionsNewDal dal,
             [Inject] IChildDataPortal<Rule_ActionsNewInfo> childDataPortal, [Inject] IDataPortal<Rule_ActionsList> childDataPortalRule_Actions)
        {
            Fetch(0, 0, 0, dal, childDataPortal, childDataPortalRule_Actions);
        }

        [Fetch]
        private void Fetch(int Rule_id, int Actions_id, int ActionTaker_id, [Inject] IRule_ActionsNewDal dal,
            [Inject] IChildDataPortal<Rule_ActionsNewInfo> childDataPortal, [Inject] IDataPortal<Rule_ActionsList> childDataPortalRule_Actions)
        {
            //ControlInfo obhControlInfo = ControlList.GetControlList("PRIVATE_KEY").First<ControlInfo>();//Added Latest

            using (LoadListMode)
            {
                List<Rule_ActionsNewDto> list = null;
                //    if (Name == null)
                if (Rule_id != 0 && Actions_id == 0 && ActionTaker_id == 0) 
                    list = dal.FetchForRule(Rule_id);

                else if (Rule_id == 0 && Actions_id != 0 && ActionTaker_id == 0)
                    list = dal.FetchForActions(Actions_id);

                else if (Rule_id == 0 && Actions_id == 0 && ActionTaker_id != 0)
                    list = dal.FetchForActionTaker(ActionTaker_id);

                else if (Rule_id != 0 && Actions_id != 0 && ActionTaker_id != 0)
                    list = dal.FetchForRuleActionTaker(Rule_id, Actions_id, ActionTaker_id);
                else if (Rule_id != 0 && Actions_id == 0 && ActionTaker_id != 0)
                    list = dal.FetchForRuleandActionTaker(Rule_id,  ActionTaker_id);
                else
                    list = dal.Fetch();


                foreach (var item in list)
                {

                    Add(childDataPortal.FetchChild(item));
                }
                //Add(DataPortal.FetchChild<EDocumentsInfo>(item, obhControlInfo.control_data));
                
            }
        }



        //[Fetch]
        //private void Fetch(int orgadmin_Id, int Rule_ActionsNewadmin_Id, [Inject] IRule_ActionsNewDal dal)
        //{
        //    using (LoadListMode)
        //    {
        //        List<Dal.Rule_ActionsNewDto> list = null;
        //        if (orgadmin_Id >= 1)
        //            list = dal.FetchForOrgAdmin(orgadmin_Id);
        //        else if (Rule_ActionsNewadmin_Id >= 1)
        //            list = dal.FetchForRule_ActionsNewAdmin(Rule_ActionsNewadmin_Id);
        //        else
        //            list = dal.Fetch();

        //        foreach (var item in list)
        //            Add(DataPortal.FetchChild<Rule_ActionsNewInfo>(item));
        //    }
        //}
    }
}