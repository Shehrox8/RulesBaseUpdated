using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public interface IAction_TakerDal
    {
        List<Action_TakerDto> Fetch();
        Action_TakerDto Fetch(int id);

        List<Action_TakerDto> FetchForName(string Name);

        bool Exists(int id);

        void Insert(Action_TakerDto item);
        void Update(Action_TakerDto item);
        void Delete(int id);
    }
}