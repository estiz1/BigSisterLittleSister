using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class UserBslsDB:BaseDB
    {
        public UserBslsDB() : base("Userbsls")
        { }
        public Userbsls GetUserBslsByCode(int code)//קבל רשימת קטגוריה על פי קוד
        {
            return (GetList().FirstOrDefault(x => x.code_user == code));
        }
        public List<Userbsls> GetList()//מחזיר רשימה של כל הקטגויות
        {
            Select();
            return base.list.Cast<Userbsls>().ToList();
        }
        public override BaseEntity CreateModel()
        {
            Userbsls item = new Userbsls();
            item.code_user = Convert.ToInt32(reader["code_user"]);
            item.name_user = reader["name_user"].ToString();
            item.phone_user = reader["phone_user"].ToString();
            item.email_user = reader["email_user"].ToString();
            item.user_birthday = Convert.ToDateTime(reader["user_birthday"]);
            item.user_address = reader["user_address"].ToString();
            item.user_city = reader["user_city"].ToString();
            item.bigsister = Convert.ToBoolean(reader["bigsister"]);
            item.english = Convert.ToBoolean(reader["english"]);
            item.french = Convert.ToBoolean(reader["french"]);
            item.spanish = Convert.ToBoolean(reader["spanish"]);
            item.russian = Convert.ToBoolean(reader["russian"]);
            item.status1 = Convert.ToBoolean(reader["status1"]);
            item.sisma = reader["sisma"].ToString();
            item.photo = reader["photo"].ToString();
            item.about_me = reader["about_me"].ToString();
            item.school = reader["school"].ToString();
            item.grade = reader["grade"].ToString();
           
            

            return item;
        }
        public override int GetNextKey()
        {
            List<Userbsls> list = MyDB.LstUserBsls.GetList();
            if (list.Count() == 0)
                return 1;
            else
                return (list.Max(x => x.code_user) + 1);
        }

    }
}
    

