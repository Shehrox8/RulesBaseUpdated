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
    public class Food_ItemList : ReadOnlyListBase<Food_ItemList, Food_ItemInfo>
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
            private IDataPortal<Food_ItemList> _dataPortal;

            public Factory(IDataPortal<Food_ItemList> dataPortal)
            {
                _dataPortal = dataPortal;
            }

            public async Task<Food_ItemList> GetFood_ItemListAsync()
            {
                return await _dataPortal.FetchAsync();
            }

            public Food_ItemList GetFood_ItemList()
            {
                return _dataPortal.Fetch();
            }

            public Food_ItemList GetFood_ItemList(string Food_ItemName, string RoleName, string Food_ItemToken)
            {
                return _dataPortal.Fetch(Food_ItemName, RoleName, Food_ItemToken);
            }
        }

        [Fetch]
        private void Fetch([Inject] IFood_ItemDal dal,
             [Inject] IChildDataPortal<Food_ItemInfo> childDataPortal, [Inject] IDataPortal<Rule_ActionsList> childDataPortalRule_Actions)
        {
            Fetch(null, dal, childDataPortal, childDataPortalRule_Actions);
        }

        [Fetch]
        private void Fetch(string Name, [Inject] IFood_ItemDal dal,
                   [Inject] IChildDataPortal<Food_ItemInfo> childDataPortal, [Inject] IDataPortal<Rule_ActionsList> childDataPortalRule_Actions)
        {
            //ControlInfo obhControlInfo = ControlList.GetControlList("PRIVATE_KEY").First<ControlInfo>();//Added Latest

            using (LoadListMode)
            {
                List<Food_ItemDto> list = null;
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
        //private void Fetch(int orgadmin_Id, int Food_Itemadmin_Id, [Inject] IFood_ItemDal dal)
        //{
        //    using (LoadListMode)
        //    {
        //        List<Dal.Food_ItemDto> list = null;
        //        if (orgadmin_Id >= 1)
        //            list = dal.FetchForOrgAdmin(orgadmin_Id);
        //        else if (Food_Itemadmin_Id >= 1)
        //            list = dal.FetchForFood_ItemAdmin(Food_Itemadmin_Id);
        //        else
        //            list = dal.Fetch();

        //        foreach (var item in list)
        //            Add(DataPortal.FetchChild<Food_ItemInfo>(item));
        //    }
        //}
    }
}