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
    public class FieldsList : ReadOnlyListBase<FieldsList, FieldsInfo>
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
            private IDataPortal<FieldsList> _dataPortal;

            public Factory(IDataPortal<FieldsList> dataPortal)
            {
                _dataPortal = dataPortal;
            }

            public async Task<FieldsList> GetFieldsListAsync()
            {
                return await _dataPortal.FetchAsync();
            }

            public FieldsList GetFieldsList()
            {
                return _dataPortal.Fetch();
            }

            public FieldsList GetFieldsList(string FieldsName, string RoleName, string FieldsToken)
            {
                return _dataPortal.Fetch(FieldsName, RoleName, FieldsToken);
            }
        }

        [Fetch]
        private void Fetch([Inject] IFieldsDal dal,
             [Inject] IChildDataPortal<FieldsInfo> childDataPortal, [Inject] IDataPortal<Rule_ActionsList> childDataPortalRule_Actions)
        {
            Fetch(null, dal, childDataPortal, childDataPortalRule_Actions);
        }

        [Fetch]
        private void Fetch(string tableName, [Inject] IFieldsDal dal,
            [Inject] IChildDataPortal<FieldsInfo> childDataPortal, [Inject] IDataPortal<Rule_ActionsList> childDataPortalRule_Actions)
        {
            //ControlInfo obhControlInfo = ControlList.GetControlList("PRIVATE_KEY").First<ControlInfo>();//Added Latest

            using (LoadListMode)
            {
                List<FieldsDto> list = null;
                //    if (Name == null)
                if (string.IsNullOrEmpty(tableName)) 
                    list = dal.Fetch();
                else
                
                    list = dal.FetchForTableName(tableName);


                foreach (var item in list)
                {

                    Add(childDataPortal.FetchChild(item));
                }
                //Add(DataPortal.FetchChild<EDocumentsInfo>(item, obhControlInfo.control_data));
                
            }
        }



        //[Fetch]
        //private void Fetch(int orgadmin_Id, int Fieldsadmin_Id, [Inject] IFieldsDal dal)
        //{
        //    using (LoadListMode)
        //    {
        //        List<Dal.FieldsDto> list = null;
        //        if (orgadmin_Id >= 1)
        //            list = dal.FetchForOrgAdmin(orgadmin_Id);
        //        else if (Fieldsadmin_Id >= 1)
        //            list = dal.FetchForFieldsAdmin(Fieldsadmin_Id);
        //        else
        //            list = dal.Fetch();

        //        foreach (var item in list)
        //            Add(DataPortal.FetchChild<FieldsInfo>(item));
        //    }
        //}
    }
}