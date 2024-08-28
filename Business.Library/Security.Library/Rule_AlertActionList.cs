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
    public class Rule_Alert_ActionsList : ReadOnlyListBase<Rule_Alert_ActionsList, Rule_Alert_ActionsInfo>
    {
        public void RemoveChild(int id,int action_id)
        {
            var iro = IsReadOnly;
            IsReadOnly = false;
            try
            {
                var item = this.Where(r => r.RuleAlert_id == id && r.Action_id == action_id ).FirstOrDefault();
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
        private static List<Rule_Alert_ActionsDto> l;
        public class Factory
        {
            private IDataPortal<Rule_Alert_ActionsList> _dataPortal;

            public Factory(IDataPortal<Rule_Alert_ActionsList> dataPortal)
            {
                _dataPortal = dataPortal;
            }

            public async Task<Rule_Alert_ActionsList> GetRule_Alert_ActionsListAsync()
            {
                return await _dataPortal.FetchAsync();
            }

            public Rule_Alert_ActionsList GetRule_Alert_ActionsList()
            {
                return _dataPortal.Fetch();
            }
            public List<Rule_Alert_ActionsDto> GetRule_Alert_ActionsListForRuleId(int AlertRuleId)
            {
                 _dataPortal.Fetch(0, AlertRuleId);
                return l;

            }


        }

        [Fetch]
        private void Fetch([Inject] IRule_Alert_ActionsDal dal,
             [Inject] IChildDataPortal<Rule_Alert_ActionsInfo> childDataPortal, [Inject] IDataPortal<Rule_ActionsList> childDataPortalRule_Actions)
        {
            Fetch(0, 0, dal, childDataPortal, childDataPortalRule_Actions);
        }

        [Fetch]
        private void Fetch(int Action_id,  int RuleAlert_id, [Inject] IRule_Alert_ActionsDal dal,
            [Inject] IChildDataPortal<Rule_Alert_ActionsInfo> childDataPortal, [Inject] IDataPortal<Rule_ActionsList> childDataPortalRule_Actions)
        {
            //ControlInfo obhControlInfo = ControlList.GetControlList("PRIVATE_KEY").First<ControlInfo>();//Added Latest

            using (LoadListMode)
            {
                List<Rule_Alert_ActionsDto> list = null;
                //    if (Name == null)
                if (Action_id != 0 && RuleAlert_id == 0) 
                    list = dal.FetchForAction(Action_id);

                else if (Action_id == 0 && RuleAlert_id != 0)
                {

                    list = dal.FetchForRuleAlert(RuleAlert_id);
                    l = list;
                }
                else if (Action_id != 0 && RuleAlert_id != 0)
                    list = dal.FetchForRuleAlertAction(Action_id, RuleAlert_id);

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
        //private void Fetch(int orgadmin_Id, int Rule_Alert_Actionsadmin_Id, [Inject] IRule_Alert_ActionsDal dal)
        //{
        //    using (LoadListMode)
        //    {
        //        List<Dal.Rule_Alert_ActionsDto> list = null;
        //        if (orgadmin_Id >= 1)
        //            list = dal.FetchForOrgAdmin(orgadmin_Id);
        //        else if (Rule_Alert_Actionsadmin_Id >= 1)
        //            list = dal.FetchForRule_Alert_ActionsAdmin(Rule_Alert_Actionsadmin_Id);
        //        else
        //            list = dal.Fetch();

        //        foreach (var item in list)
        //            Add(DataPortal.FetchChild<Rule_Alert_ActionsInfo>(item));
        //    }
        //}
    }
}