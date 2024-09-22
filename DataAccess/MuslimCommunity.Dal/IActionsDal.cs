using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public interface IActionsDal
    {
        List<ActionsDto> Fetch();
        ActionsDto Fetch(int id);

        List<ActionsDto> FetchForCategory(int Category_id);
        List<ActionsDto> FetchForActionTaker(string ActionTakerName);
        List<ActionsDto> FetchForActionTakerAndCategory(string ActionTakerName,int categoryId);

        bool Exists(int id);

        void Insert(ActionsDto item);
        void Update(ActionsDto item);
        void Delete(int id);
    }
}