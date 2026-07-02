using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class User_PreferenceDB:BaseDB
    {
        public User_PreferenceDB() : base("User_prefrence")
        { }
        public User_preference GetUser_preferenceByCode(int code)//קבל רשימת קטגוריה על פי קוד
        {
            return (GetList().FirstOrDefault(x => x.code_user_preference == code));
        }
        public List<User_preference> GetList()//מחזיר רשימה של כל הקטגויות
        {
            Select();
            return base.list.Cast<User_preference>().ToList();
        }
        public override BaseEntity CreateModel()
        {
            User_preference item = new User_preference();
            item.code_user_preference = Convert.ToInt32(reader["code_user_preference"]);
            item.code_user = MyDB.LstUserBsls.GetUserBslsByCode(Convert.ToInt32(reader["code_user"]));
            item.code_preference = MyDB.LstPreference.GetPreferenceByCode(Convert.ToInt32(reader["code_preference"]));
            item.rating = Convert.ToInt32(reader["rating"]);
            item.status_User_preference = Convert.ToBoolean(reader["status_User_preference"]);

            return item;
        }
        public override int GetNextKey()
        {
            List<User_preference> list = MyDB.LstUser_Preference.GetList();
            if (list.Count() == 0)
                return 1;
            else
                return (list.Max(x => x.code_user_preference) + 1);
        }

    }
}

