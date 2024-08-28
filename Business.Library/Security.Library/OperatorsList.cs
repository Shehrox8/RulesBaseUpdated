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
    public class OperatorsList : ReadOnlyListBase<OperatorsList, OperatorsInfo>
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
            private IDataPortal<OperatorsList> _dataPortal;

            public Factory(IDataPortal<OperatorsList> dataPortal)
            {
                _dataPortal = dataPortal;
            }

            public async Task<OperatorsList> GetOperatorsListAsync()
            {
                return await _dataPortal.FetchAsync();
            }

            public OperatorsList GetOperatorsList()
            {
                return _dataPortal.Fetch();
            }

            public OperatorsList GetOperatorsList(string OperatorsName, string RoleName, string OperatorsToken)
            {
                return _dataPortal.Fetch(OperatorsName, RoleName, OperatorsToken);
            }
        }

        [Fetch]
        private void Fetch([Inject] IOperatorsDal dal,
             [Inject] IChildDataPortal<OperatorsInfo> childDataPortal, [Inject] IDataPortal<Rule_ActionsList> childDataPortalRule_Actions)
        {
            Fetch(null, dal, childDataPortal, childDataPortalRule_Actions);
        }

        [Fetch]
        private void Fetch(string dataType, [Inject] IOperatorsDal dal,
            [Inject] IChildDataPortal<OperatorsInfo> childDataPortal, [Inject] IDataPortal<Rule_ActionsList> childDataPortalRule_Actions)
        {
            //ControlInfo obhControlInfo = ControlList.GetControlList("PRIVATE_KEY").First<ControlInfo>();//Added Latest

            using (LoadListMode)
            {
                List<OperatorsDto> list = null;
                if (string.IsNullOrEmpty(dataType))
                    list = dal.Fetch();
                else

                    list = dal.FetchForDataType(dataType);

                foreach (var item in list)
                {

                    Add(childDataPortal.FetchChild(item));
                }
                //Add(DataPortal.FetchChild<EDocumentsInfo>(item, obhControlInfo.control_data));
                
            }
        }



        //[Fetch]
        //private void Fetch(int orgadmin_Id, int Operatorsadmin_Id, [Inject] IOperatorsDal dal)
        //{
        //    using (LoadListMode)
        //    {
        //        List<Dal.OperatorsDto> list = null;
        //        if (orgadmin_Id >= 1)
        //            list = dal.FetchForOrgAdmin(orgadmin_Id);
        //        else if (Operatorsadmin_Id >= 1)
        //            list = dal.FetchForOperatorsAdmin(Operatorsadmin_Id);
        //        else
        //            list = dal.Fetch();

        //        foreach (var item in list)
        //            Add(DataPortal.FetchChild<OperatorsInfo>(item));
        //    }
        //}
    }
}