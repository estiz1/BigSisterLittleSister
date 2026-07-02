using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using System.ComponentModel;


namespace ViewModel
{
    public class Group_ActivityDB:BaseDB
    {
       
            public Group_ActivityDB() : base("Group_activity")
            { }
            public Group_activity GetGroupActivityByCode(int code)//קבל רשימת פעילות קבוצתית על פי קוד
            {
                return (GetList().FirstOrDefault(x => x.code_group_activity == code));
            }
            public List<Group_activity> GetList()//מחזיר רשימה של כל הקטגויות
            {
                Select();
                return base.list.Cast<Group_activity>().ToList();
            }
            public override BaseEntity CreateModel()
        {
            Group_activity item = new Group_activity();
                item.code_group_activity= Convert.ToInt32(reader["code_group_activity"]);
                item.date_group_activity= Convert.ToDateTime(reader["date_group_activity"]);
                item.description_group_activity= reader["description_group_activity"].ToString();
                item.name_group_activity= reader["name_group_activity"].ToString();
                item.picture_group_activity= reader["picture_group_activity"].ToString();
                item.status1= Convert.ToBoolean(reader["status1"]);
            return item;


        }
        public override int GetNextKey()
        {
            List<Group_activity> list = MyDB.LstGroup_Activity.GetList();
            if (list.Count() == 0)
                return 1;
            else
                return (list.Max(x => x.code_group_activity) + 1);
        }
    }
}
