using System;
using System.Linq;
using Csla;
using System.Collections.Generic;
using System.Threading.Tasks;
using Csla.Server;
using Rule.Dal;
using Csla.Core;

namespace Rule.Library
{
    [Serializable()]
    public class Food_ItemList : ReadOnlyListBase<Food_ItemList, Food_ItemInfo>, IReportTotalRowCount
    {
        #region IReportTotalRowCount Members
        private int _totalRowCount;

        /// <summary>

        /// TotalRowCount - this property returns the total row count for the initial list that passed to the

        /// constructor.

        /// </summary>

        int IReportTotalRowCount.TotalRowCount
        {
            get { return _totalRowCount; }

        }

        public int TotalRecordCount
        {
            get { return _totalRowCount; }
        }

        #endregion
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

            
        }

        [Fetch]
        private void Fetch([Inject] IFood_ItemDal dal,
             [Inject] IChildDataPortal<Food_ItemInfo> childDataPortal)
        {
            Fetch(null,0, dal, childDataPortal);
        }

        [Fetch]
        private void Fetch(string Name,int CategoryId, [Inject] IFood_ItemDal dal,
                   [Inject] IChildDataPortal<Food_ItemInfo> childDataPortal)
        {
            //ControlInfo obhControlInfo = ControlList.GetControlList("PRIVATE_KEY").First<ControlInfo>();//Added Latest

            using (LoadListMode)
            {
                List<Food_ItemDto> list = null;
                //    if (Name == null)
                if (!string.IsNullOrEmpty(Name))
                    list = dal.FetchForName(Name);
                else if(CategoryId != 0)
                    list = dal.FetchForCategoryId(CategoryId);
                else
                    list = dal.Fetch();



                foreach (var item in list)
                {

                    Add(childDataPortal.FetchChild(item));
                }
                //Add(DataPortal.FetchChild<EDocumentsInfo>(item, obhControlInfo.control_data));

            }
        }
        [Fetch]
        private void Fetch(string Name, int pageSize, int currentPage, [Inject] IFood_ItemDal dal,
                 [Inject] IChildDataPortal<Food_ItemInfo> childDataPortal)
        {

            using (LoadListMode)
            {
                int totalCount = 0;
                List<Food_ItemDto> list = null;
                //    if (Name == null)
                if (!string.IsNullOrEmpty(Name) && pageSize == 0 && currentPage == 0)
                list = dal.FetchForName(Name);
                else if (string.IsNullOrEmpty(Name) && pageSize != 0 && currentPage != 0)
                {
                    list = dal.FetchPaginated(pageSize,currentPage,ref  totalCount);
                    _totalRowCount = totalCount;
                }
                else if (!string.IsNullOrEmpty(Name) && pageSize != 0 && currentPage != 0)
                {
                    list = dal.FetchForNamePaginated(Name,pageSize, currentPage, ref totalCount);
                    _totalRowCount = totalCount;
                }
                else
                    list = dal.Fetch();


                foreach (var item in list)
                {

                    Add(childDataPortal.FetchChild(item));
                }

            }
        }
    }
}