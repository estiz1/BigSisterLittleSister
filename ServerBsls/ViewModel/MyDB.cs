using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
   public class MyDB
    {
        public static CategoryDB LstCategory = new CategoryDB();
        public static Group_ActivityDB LstGroup_Activity = new Group_ActivityDB();
        public static IdeaDB LstIdea = new IdeaDB();
        public static MatchDB LstMatch = new MatchDB(); 
        public static PreferenceDB LstPreference = new PreferenceDB();
        public static SuggestionDB LstSuggestion = new SuggestionDB();
        public static User_PreferenceDB LstUser_Preference = new User_PreferenceDB();
        public static UserBslsDB LstUserBsls = new UserBslsDB();
        
    }
}
