using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class PreferenceDB:BaseDB
    {
        public PreferenceDB() : base("[Prefrence]")
        { }
        public Preference GetPreferenceByCode(int code)//קבל רשימת קטגוריה על פי קוד
        {
            return (GetList().FirstOrDefault(x => x.code_prefrence == code));
        }
        public List<Preference> GetList()//מחזיר רשימה של כל הקטגויות
        {
            Select();
            return base.list.Cast<Preference>().ToList();
        }
        public override BaseEntity CreateModel()
        {
            Preference item = new Preference();
            item.code_prefrence = Convert.ToInt32(reader["code_prefrence"]);
            item.name_prefrence = reader["name_prefrence"].ToString();
            item.status1 = Convert.ToBoolean(reader["status1"]);
            return item;
        }
             public override int GetNextKey()
        {
            List<Preference> list = MyDB.LstPreference.GetList();
            if (list.Count() == 0)
                return 1;
            else
                return (list.Max(x => x.code_prefrence) + 1);
        }

    }
}
