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
    public class Diet_PlanList : ReadOnlyListBase<Diet_PlanList, Diet_PlanInfo>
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
            private IDataPortal<Diet_PlanList> _dataPortal;

            public Factory(IDataPortal<Diet_PlanList> dataPortal)
            {
                _dataPortal = dataPortal;
            }

            public async Task<Diet_PlanList> GetDiet_PlanListAsync()
            {
                return await _dataPortal.FetchAsync();
            }

            public Diet_PlanList GetDiet_PlanList()
            {
                return _dataPortal.Fetch();
            }

            public Diet_PlanList GetDiet_PlanList(string Diet_PlanName, string RoleName, string Diet_PlanToken)
            {
                return _dataPortal.Fetch(Diet_PlanName, RoleName, Diet_PlanToken);
            }
        }

        [Fetch]
        private void Fetch([Inject] IDiet_PlanDal dal,
             [Inject] IChildDataPortal<Diet_PlanInfo> childDataPortal, [Inject] IDataPortal<Rule_ActionsList> childDataPortalRule_Actions)
        {
            Fetch(null, dal, childDataPortal, childDataPortalRule_Actions);
        }

        [Fetch]
        private void Fetch(string Name, [Inject] IDiet_PlanDal dal,
                   [Inject] IChildDataPortal<Diet_PlanInfo> childDataPortal, [Inject] IDataPortal<Rule_ActionsList> childDataPortalRule_Actions)
        {
            //ControlInfo obhControlInfo = ControlList.GetControlList("PRIVATE_KEY").First<ControlInfo>();//Added Latest

            using (LoadListMode)
            {
                List<Diet_PlanDto> list = null;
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
        //private void Fetch(int orgadmin_Id, int Diet_Planadmin_Id, [Inject] IDiet_PlanDal dal)
        //{
        //    using (LoadListMode)
        //    {
        //        List<Dal.Diet_PlanDto> list = null;
        //        if (orgadmin_Id >= 1)
        //            list = dal.FetchForOrgAdmin(orgadmin_Id);
        //        else if (Diet_Planadmin_Id >= 1)
        //            list = dal.FetchForDiet_PlanAdmin(Diet_Planadmin_Id);
        //        else
        //            list = dal.Fetch();

        //        foreach (var item in list)
        //            Add(DataPortal.FetchChild<Diet_PlanInfo>(item));
        //    }
        //}
    }
}