using System;
using System.Linq;
using Csla;
using System.Collections.Generic;
using System.Threading.Tasks;
using Csla.Server;
using Rule.Dal;
using Rule.DalEfCore;

namespace Rule.Library
{
    [Serializable()]
    public class RuleActions_CategoryList : ReadOnlyListBase<RuleActions_CategoryList, RuleActions_CategoryInfo>
    {
        public void RemoveChild(int id)
        {
            var iro = IsReadOnly;
            IsReadOnly = false;
            try
            {
                var item = this.FirstOrDefault(r => r.Id == id);
                if (item != null)
                {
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
            private readonly IDataPortal<RuleActions_CategoryList> _dataPortal;

            public Factory(IDataPortal<RuleActions_CategoryList> dataPortal)
            {
                _dataPortal = dataPortal;
            }

            public async Task<RuleActions_CategoryList> GetRuleActions_CategoryListAsync()
            {
                return await _dataPortal.FetchAsync();
            }

            public RuleActions_CategoryList GetRuleActions_CategoryList()
            {
                return _dataPortal.Fetch();
            }

            public RuleActions_CategoryList GetRuleActions_CategoryList(int Category_id)
            {
                return _dataPortal.Fetch(Category_id);
            }

            public RuleActions_CategoryList GetRuleActions_CategoryList(string userName, string RoleName, string UserToken)
            {
                return _dataPortal.Fetch(userName, RoleName, UserToken);
            }
        }

        [Fetch]
        private void Fetch(string type,bool child,[Inject] IRuleActions_CategoryDal dal, [Inject] IChildDataPortal<RuleActions_CategoryInfo> childDataPortal)
        {
            using (LoadListMode)
            {
                List<RuleActions_CategoryDto> categories = null ;
                // Fetch all categories
                if (type != null && child == false)
                {
                     categories = dal.FetchForType(type);

                }
                else if (child == false && type == null)
                {
                     categories = dal.Fetch();
                }
                 if (child && categories != null)
                {
                // Build the tree structure
                var categoryTree = BuildCategoryTree(categories, childDataPortal);

                // Add each category to the list
                foreach (var item in categoryTree)
                {
                    Add(item);
                }
                }
                else
                {
                    foreach (var item in categories)
                    {
                        Add(childDataPortal.FetchChild(item));
                    }
                }
            }
        }

        private List<RuleActions_CategoryInfo> BuildCategoryTree(List<RuleActions_CategoryDto> categories, IChildDataPortal<RuleActions_CategoryInfo> childDataPortal)
        {
            var lookup = categories.ToLookup(c => c.Parent_Cat);

            List<RuleActions_CategoryInfo> BuildTree(int? parentId)
            {
                return lookup[parentId]
                    .Select(c =>
                    {
                        var categoryInfo = childDataPortal.FetchChild(c);
                        categoryInfo.Children = BuildTree(c.Id); // Recursively build children
                        return categoryInfo;
                    }).ToList();
            }

            return BuildTree(null); // Start with root categories (where Parent_Cat is null)
        }
    }
}
