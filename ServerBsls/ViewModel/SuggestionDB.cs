using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class SuggestionDB:BaseDB
    {
        public SuggestionDB() : base("Suggestion")
        { }
        public Suggestion GetSuggestionByCode(int code)//קבל רשימת קטגוריה על פי קוד
        {
            return (GetList().FirstOrDefault(x => x.code_suggestion == code));
        }
        public List<Suggestion> GetList()//מחזיר רשימה של כל הקטגויות
        {
            Select();
            return base.list.Cast<Suggestion>().ToList();
        }
        public override BaseEntity CreateModel()
        {
            Suggestion item = new Suggestion();
            item.code_suggestion = Convert.ToInt32(reader["code_suggestion"]);
            item.code_match = MyDB.LstMatch.GetMatchByCode(Convert.ToInt32(reader["code_match"]));
            item.code_idea = MyDB.LstIdea.GetIdeaByCode(Convert.ToInt32(reader["code_idea"]));
            item.suggestion_date = Convert.ToDateTime(reader["suggestion_date"]);
            item.accepted_bs = Convert.ToBoolean(reader["accepted_bs"]);
            item.accepted_ls = Convert.ToBoolean(reader["accepted_ls"]);
            item.code_sender = MyDB.LstUserBsls.GetUserBslsByCode(Convert.ToInt32(reader["code_sender"]));
            item.approved_suggestion = Convert.ToBoolean(reader["approved_suggestion"]);
            item.status_suggestion = reader["status_suggestion"].ToString();
            item.comments = reader["comments"].ToString();

            return item;
        }
        public override int GetNextKey()
        {
            List<Suggestion> list = MyDB.LstSuggestion.GetList();
            if (list.Count() == 0)
                return 1;
            else
                return (list.Max(x => x.code_suggestion) + 1);
        }

    }
}

