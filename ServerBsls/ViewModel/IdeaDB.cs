using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class IdeaDB:BaseDB
    {
        public IdeaDB() : base("Idea")
        { }
        public Idea GetIdeaByCode(int code)//קבל רשימת רעיונות על פי קוד
        {
            return (GetList().FirstOrDefault(x => x.code_idea == code));
        }
        public List<Idea> GetList()//מחזיר רשימה של כל הרעיונות
        {
            Select();
            return base.list.Cast<Idea>().ToList();
        }
        public override BaseEntity CreateModel()
        {
            Idea item = new Idea();
            item.code_idea = Convert.ToInt32(reader["code_idea"]);
            item.name_idea = reader["name_idea"].ToString();
            item.code_category = MyDB.LstCategory.GetCategoryByCode(Convert.ToInt32(reader["code_category"]));
            item.picture_idea = reader["picture_idea"].ToString();
            item.description_idea = reader["description_idea"].ToString();
            item.public_idea= Convert.ToBoolean(reader["public_idea"]);
            item.status_idea = Convert.ToBoolean(reader["status_idea"]);
            


            return item;

        }
        public override int GetNextKey()
        {
            List<Idea> list = MyDB.LstIdea.GetList();
            if (list.Count() == 0)
                return 1;
            else
                return (list.Max(x => x.code_idea) + 1);
        }
    }
}
