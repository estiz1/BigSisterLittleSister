using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class MatchDB:BaseDB
    {
        public MatchDB() : base("Match")
        { }
        public Match GetMatchByCode(int code)//קבל רשימת רעיונות על פי קוד
        {
            return (GetList().FirstOrDefault(x => x.code_match == code));
        }
        public List<Match> GetList()//מחזיר רשימה של כל הרעיונות
        {
            Select();
            return base.list.Cast<Match>().ToList();
        }
        public override BaseEntity CreateModel()
        {
            Match item = new Match();
            item.code_match = Convert.ToInt32(reader["code_match"]);
            item.code_bs = MyDB.LstUserBsls.GetUserBslsByCode(Convert.ToInt32(reader["code_bs"]));
            item.code_ls = MyDB.LstUserBsls.GetUserBslsByCode(Convert.ToInt32(reader["code_ls"]));
            item.status_match = Convert.ToBoolean(reader["status_match"]);



            return item;

        }
        public override int GetNextKey()
        {
            List<Match> list = MyDB.LstMatch.GetList();
            if (list.Count() == 0)
                return 1;
            else
                return (list.Max(x => x.code_match) + 1);
        }
    }
}
