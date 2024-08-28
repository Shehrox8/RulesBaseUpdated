using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public interface IDiet_PlanDal
    {
        List<Diet_PlanDto> Fetch();
        Diet_PlanDto Fetch(int id);
        List<Diet_PlanDto> FetchForName(string Name);

        bool Exists(int id);

        void Insert(Diet_PlanDto item);
        void Update(Diet_PlanDto item);
        void Delete(int id);
    }
}