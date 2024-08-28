using System;
using System.Linq;
using System.Threading.Tasks;
using Rule.Library;
using Csla;
using Csla.Core;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Rule.Dal;

namespace Rule.Library
{
    [Serializable()]
    public class Rule_Actions : BusinessListBase<Rule_Actions, Rule_ActionsEdit>
    {
        private readonly Rule_ActionsEditCreator.Factory _Rule_ActionsEditFactory;

        public Rule_ActionsEdit Assign(int Rule_id)
        {
            var image = _Rule_ActionsEditFactory.GetRule_ActionsEditCreator(Rule_id).Result;
            Add(image);
            return image;
        }

        public async Task<Rule_ActionsEdit> AssignAsync(int Rule_id)
        {
            var imageCreator = await _Rule_ActionsEditFactory.GetRule_ActionsEditCreatorAsync(Rule_id);
            var eventEdit = imageCreator.Result;
            Add(eventEdit);
            return eventEdit;
        }

        public void Remove(int Rule_id)
        {
            var item = (from r in this
                        where r.Rule_id == Rule_id
                        select r).FirstOrDefault();
            if (item != null)
                Remove(item);
        }

        public bool Contains(int Rule_id)
        {
            var item = (from r in this
                        where r.Rule_id == Rule_id
                        select r).Count();
            return item > 0;
        }

        public string[] MobileUsers()
        {
            string[] temp = new string[Count];
            /*var result = (from r in this
                        where r.User_Id == userId
                        select r).ToList();*/
            int i = 0;
            foreach (Rule_ActionsEdit item in this)
            {

                temp[i++] = item.Note;

            }
            return temp;
        }

        public bool ContainsDeleted(int Rule_id)
        {
            var item = (from r in DeletedList
                        where r.Rule_id == Rule_id
                        select r).Count();
            return item > 0;
        }

        [FetchChild]
        private void Fetch(int Rule_id, [Inject] IRule_ActionsDal dal, [Inject] IChildDataPortal<Rule_ActionsEdit> childDataPortal)
        {
            var data = dal.FetchForRule(Rule_id);
            using (LoadListMode)
            {
                foreach (var item in data)
                    Add(childDataPortal.FetchChild(item));
                //Add(DataPortal.FetchChild<MasjidAdminEdit>(item));
            }
        }

        //[Fetch]
        //private void Fetch(int Rule_id, string Notes, [Inject] IEventImagesDal dal, [Inject] IChildDataPortal<Rule_ActionsEdit> childDataPortal)
        //{
        //    var data = dal.(Rule_id, Notes);
        //    using (LoadListMode)
        //    {
        //        foreach (var item in data)
        //            Add(childDataPortal.FetchChild(item));
        //        //Add(DataPortal.FetchChild<MasjidAdminEdit>(item));
        //    }
        //}
    }
}