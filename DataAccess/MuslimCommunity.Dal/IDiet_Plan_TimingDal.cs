using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public interface IDiet_Plan_TimingDal
    {
        List<Diet_Plan_TimingDto> Fetch();
        Diet_Plan_TimingDto Fetch(int id);
        Diet_Plan_TimingDto FetchForDietPlanTime(int dietid,int timeid);
        List<Diet_Plan_TimingDto> FetchForDietPlanId(int deitPlanId);
        bool Exists(int id);

        void Insert(Diet_Plan_TimingDto item);
        void Update(Diet_Plan_TimingDto item);
        void Delete(int id);
    }
}