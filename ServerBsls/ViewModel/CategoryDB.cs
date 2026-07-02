using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace ViewModel
{
    public class CategoryDB : BaseDB
    {
        public CategoryDB() : base("Category")
        { }
        public Category GetCategoryByCode(int code)//קבל רשימת קטגוריה על פי קוד
        {
            return (GetList().FirstOrDefault(x => x.code_category == code));
        }
        public List<Category> GetList()//מחזיר רשימה של כל הקטגויות
        {
            Select();
            return base.list.Cast<Category>().ToList();
        }
        public override BaseEntity CreateModel()
        {
            Category item = new Category();
            item.status_category = Convert.ToBoolean(reader["status_category"]);
            item.code_category = Convert.ToInt32(reader["code_category"]);
            item.name_category = reader["name_category"].ToString();
            item.status_category = Convert.ToBoolean(reader["status_category"]);

            return item;
        }
             public override int GetNextKey()
        {
            List<Category> list = MyDB.LstCategory.GetList();
            if (list.Count() == 0)
                return 1;
            else
                return (list.Max(x => x.code_category) + 1);
        }

    }
    }

