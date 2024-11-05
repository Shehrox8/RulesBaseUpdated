using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public interface IMealsDal
    {
        List<MealsDto> Fetch();
        MealsDto Fetch(int id);
        List<MealsDto> FetchForName(string Name);
        List<MealsDto> FetchForTimeId(int TimeId);

        bool Exists(int id);

        void Insert(MealsDto item);
        void Update(MealsDto item);
        void Delete(int id);
    }
}