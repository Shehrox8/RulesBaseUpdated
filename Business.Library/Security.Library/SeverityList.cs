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
    public class SeverityList : ReadOnlyListBase<SeverityList, SeverityInfo>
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
            private IDataPortal<SeverityList> _dataPortal;

            public Factory(IDataPortal<SeverityList> dataPortal)
            {
                _dataPortal = dataPortal;
            }

            public async Task<SeverityList> GetSeverityListAsync()
            {
                return await _dataPortal.FetchAsync();
            }

            public SeverityList GetSeverityList()
            {
                return _dataPortal.Fetch();
            }

          
        }

        [Fetch]
        private void Fetch([Inject] ISeverityDal dal,
             [Inject] IChildDataPortal<SeverityInfo> childDataPortal)
        {
            Fetch(null, dal, childDataPortal);
        }

        [Fetch]
        private void Fetch(string Name ,[Inject] ISeverityDal dal,
                   [Inject] IChildDataPortal<SeverityInfo> childDataPortal)
        {
            //ControlInfo obhControlInfo = ControlList.GetControlList("PRIVATE_KEY").First<ControlInfo>();//Added Latest

            using (LoadListMode)
            {
                List<SeverityDto> list = null;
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
        [Fetch]
        private void Fetch(bool onlyActive ,[Inject] ISeverityDal dal,
                [Inject] IChildDataPortal<SeverityInfo> childDataPortal)
        {
            //ControlInfo obhControlInfo = ControlList.GetControlList("PRIVATE_KEY").First<ControlInfo>();//Added Latest

            using (LoadListMode)
            {
                List<SeverityDto> list = null;
                if (onlyActive)
                    list = dal.FetchActive();
                else

                    list = dal.Fetch();


                foreach (var item in list)
                {

                    Add(childDataPortal.FetchChild(item));
                }
                //Add(DataPortal.FetchChild<EDocumentsInfo>(item, obhControlInfo.control_data));

            }
        }

    }
}