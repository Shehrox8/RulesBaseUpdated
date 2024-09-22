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
    public class Patient_Diet_Plan_NotesList : ReadOnlyListBase<Patient_Diet_Plan_NotesList, Patient_Diet_Plan_NotesInfo>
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
            private IDataPortal<Patient_Diet_Plan_NotesList> _dataPortal;

            public Factory(IDataPortal<Patient_Diet_Plan_NotesList> dataPortal)
            {
                _dataPortal = dataPortal;
            }

            public async Task<Patient_Diet_Plan_NotesList> GetPatient_Diet_Plan_NotesListAsync()
            {
                return await _dataPortal.FetchAsync();
            }

            public Patient_Diet_Plan_NotesList GetPatient_Diet_Plan_NotesList()
            {
                return _dataPortal.Fetch();
            }


        }

        [Fetch]
        private void Fetch([Inject] IPatient_Diet_Plan_NotesDal dal, [Inject] IChildDataPortal<Patient_Diet_Plan_NotesInfo> childDataPortal)
        {
            Fetch(0,null, dal, childDataPortal);
        }

        [Fetch]
        private void Fetch(int PatientDietPlanId,DateTime? date, [Inject] IPatient_Diet_Plan_NotesDal dal,
            [Inject] IChildDataPortal<Patient_Diet_Plan_NotesInfo> childDataPortal)
        {
            using (LoadListMode)
            {
                List<Patient_Diet_Plan_NotesDto> list = null;
                //    if (name == null)
                if (PatientDietPlanId > 0 && date == null)
                    list = dal.FetchForPatientDietPlanId(PatientDietPlanId);
                else if(PatientDietPlanId > 0 && date != null)
                    list = dal.FetchForPatientDietPlanIdByDate(PatientDietPlanId,date);
                else
                    list = dal.Fetch();
                foreach (var item in list)
                    Add(childDataPortal.FetchChild(item));
            }
        }
    }
}


        
    