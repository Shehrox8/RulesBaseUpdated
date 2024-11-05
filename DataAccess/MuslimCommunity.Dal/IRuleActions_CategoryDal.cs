using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Rule.Dal
{
    public interface IRuleActions_CategoryDal
    {
        List<RuleActions_CategoryDto> Fetch();
        List<RuleActions_CategoryDto> FetchForMenu();
        List<RuleActions_CategoryDto> FetchForType(string type);
        RuleActions_CategoryDto Fetch(int id);
        List<RuleActions_CategoryDto> FetchAllForType(string Type);

        bool Exists(int id);

        void Insert(RuleActions_CategoryDto item);
        void Update(RuleActions_CategoryDto item);
        void Delete(int id);
    }
}