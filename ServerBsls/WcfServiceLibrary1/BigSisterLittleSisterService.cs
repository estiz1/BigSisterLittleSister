using Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModel;
using System.Drawing;



namespace WcfServiceLibrary1
{
    public class BigSisterLittleSisterService : IBigSisterLittleSister
    {

        //UserBsls

        public void AddNewUserbsls(Userbsls x)
        {
            MyDB.LstUserBsls.Add(x);
            MyDB.LstUserBsls.SaveChanges();
        }

        public void UpdateUserbsls(Userbsls x)
        {
            Userbsls a = MyDB.LstUserBsls.GetUserBslsByCode(x.code_user);
            a.name_user = x.name_user;
            a.phone_user = x.phone_user;
            a.email_user = x.email_user;
            a.user_birthday = x.user_birthday;
            a.user_address = x.user_address;
            a.bigsister = x.bigsister;
            a.user_city = x.user_city;
            a.english = x.english;
            a.french = x.french;
            a.spanish = x.spanish;
            a.russian = x.russian;
            a.status1 = x.status1;
            a.sisma = x.sisma;
            a.photo = x.photo;
            a.about_me = x.about_me;
            a.school = x.school;
            a.grade = x.grade;

            MyDB.LstUserBsls.Update(a);
            MyDB.LstUserBsls.SaveChanges();
        }
        public void CompletelyDeleteUserbsls(Userbsls x)
        {
            Userbsls a = MyDB.LstUserBsls.GetUserBslsByCode(x.code_user);
            MyDB.LstUserBsls.Delete(a);
            MyDB.LstUserBsls.SaveChanges();
        }
        public Userbsls FindUserbsls(int code)
        {
            Userbsls a = MyDB.LstUserBsls.GetUserBslsByCode(code);
            return a;
        }
        public List<Userbsls> GetAllUserbsls()
        {
            List<Userbsls> lst = MyDB.LstUserBsls.GetList().Where(x => x.status1 == true).ToList();
            return lst;
        }
        public void DeleteUserbslsPartially(Userbsls x)
        {
            Userbsls a = MyDB.LstUserBsls.GetUserBslsByCode(x.code_user);
            a.status1 = false;
            MyDB.LstUserBsls.Update(a);
            MyDB.LstUserBsls.SaveChanges();
        }
        public int GetUserbslsNextKey()//return next available code for Users
        {
            return MyDB.LstUserBsls.GetNextKey();
        }
        public bool HasDoubleUsers(string x)
        {
            Userbsls u9 = MyDB.LstUserBsls.GetList().FirstOrDefault(u => u.email_user == x);
            if (u9 != null)
                return true;
            return false;
        }
        public bool CheckUsers(string email_user, string sisma)
        {
            // בודק אם המייל והסיסמה מתאימים


            Userbsls a = MyDB.LstUserBsls.GetList().FirstOrDefault(x => x.email_user == email_user && x.sisma == sisma && x.status1 == true);
            if (a == null)
                return false;
            return true;
        }
        public Userbsls FindUsersSignIn(string email_user, string password)
        {
            // בודק אם המייל והסיסמה מתאימים
            Userbsls a = MyDB.LstUserBsls.GetList().FirstOrDefault(x => x.email_user == email_user && x.sisma == password && x.status1 == true);
            return a;
        }

        //Category

        public void AddNewCategory(Category x)
        {
            MyDB.LstCategory.Add(x);
            MyDB.LstCategory.SaveChanges();
        }

        public void UpdateCategory(Category x)
        {
            Category a = MyDB.LstCategory.GetCategoryByCode(x.code_category);
            a.name_category = x.name_category;
            a.status_category = x.status_category;
            MyDB.LstCategory.Update(a);
            MyDB.LstCategory.SaveChanges();
        }
        public void CompletelyDeleteCategory(Category x)
        {
            Category a = MyDB.LstCategory.GetCategoryByCode(x.code_category);
            MyDB.LstCategory.Delete(a);
            MyDB.LstCategory.SaveChanges();
        }
        public Category FindCategory(int code)
        {
            Category a = MyDB.LstCategory.GetCategoryByCode(code);
            return a;
        }
        public List<Category> GetAllCategory()
        {
            List<Category> lst = MyDB.LstCategory.GetList().Where(x => x.status_category == true).ToList();
            return lst;
        }
        public void DeleteCategoryPartially(Category x)
        {
            Category a = MyDB.LstCategory.GetCategoryByCode(x.code_category);
            a.status_category = false;
            MyDB.LstCategory.Update(a);
            MyDB.LstCategory.SaveChanges();
        }
        public int GetCategoryNextKey()//return next available code for Users
        {
            return MyDB.LstCategory.GetNextKey();
        }

        //Group_activity
        public void AddNewGroupActivity(Group_activity x)
        {
            MyDB.LstGroup_Activity.Add(x);
            MyDB.LstGroup_Activity.SaveChanges();
        }

        public bool ThereIsAGroupActivityOnThisDate(DateTime date)
        {
            Group_activity a = MyDB.LstGroup_Activity.GetList().FirstOrDefault(x => x.date_group_activity.Date == date.Date && x.status1 == true);
            if (a == null)
                return false;
            return true;
        }
        public Group_activity GetGroupActivityByDate(DateTime date)
        {
            Group_activity a = MyDB.LstGroup_Activity.GetList().FirstOrDefault(x => x.date_group_activity.Date == date.Date && x.status1 == true);
            return a;

        }
        public void UpdateGroupActivity(Group_activity x)
        {
            Group_activity a = MyDB.LstGroup_Activity.GetGroupActivityByCode(x.code_group_activity);
            a.date_group_activity = x.date_group_activity;
            a.name_group_activity = x.name_group_activity;
            a.description_group_activity = x.description_group_activity;
            a.picture_group_activity = x.picture_group_activity;
            a.status1 = x.status1;

            MyDB.LstGroup_Activity.Update(a);
            MyDB.LstGroup_Activity.SaveChanges();
        }
        public void CompletelyDeleteGroupActivity(Group_activity x)
        {
            Group_activity a = MyDB.LstGroup_Activity.GetGroupActivityByCode(x.code_group_activity);
            MyDB.LstGroup_Activity.Delete(a);
            MyDB.LstGroup_Activity.SaveChanges();
        }
        public Group_activity FindGroupActivity(int code)
        {
            Group_activity a = MyDB.LstGroup_Activity.GetGroupActivityByCode(code);
            return a;
        }
        public List<Group_activity> GetAllGroupActivity()
        {
            List<Group_activity> lst = MyDB.LstGroup_Activity.GetList().Where(x => x.status1 == true).ToList();
            return lst;
        }
        public void DeleteGroupActivityPartially(Group_activity x)
        {
            Group_activity a = MyDB.LstGroup_Activity.GetGroupActivityByCode(x.code_group_activity);
            a.status1 = false;
            MyDB.LstGroup_Activity.Update(a);
            MyDB.LstGroup_Activity.SaveChanges();
        }
        public int GetGroupActivityNextKey()//return next available code for Users
        {
            return MyDB.LstGroup_Activity.GetNextKey();
        }

        //Idea 
        public void AddNewIdea(Idea x)
        {
            MyDB.LstIdea.Add(x);
            MyDB.LstIdea.SaveChanges();
        }

        public void UpdateIdea(Idea x)
        {
            Idea a = MyDB.LstIdea.GetIdeaByCode(x.code_idea);

            a.name_idea = x.name_idea;
            a.code_category = x.code_category;
            a.picture_idea = x.picture_idea;
            a.description_idea = x.description_idea;
            a.public_idea = x.public_idea;
            a.status_idea = x.status_idea;


            MyDB.LstIdea.Update(a);
            MyDB.LstIdea.SaveChanges();
        }
        public void CompletelyDeleteIdea(Idea x)
        {
            Idea a = MyDB.LstIdea.GetIdeaByCode(x.code_idea);
            MyDB.LstIdea.Delete(a);
            MyDB.LstIdea.SaveChanges();
        }
        public Idea FindIdea(int code)
        {
            Idea a = MyDB.LstIdea.GetIdeaByCode(code);
            return a;
        }
        public List<Idea> GetAllIdea()
        {
            List<Idea> lst = MyDB.LstIdea.GetList().Where(x => x.status_idea == true).ToList();
            return lst;
        }
        public void DeleteIdeaPartially(Idea x)
        {
            Idea a = MyDB.LstIdea.GetIdeaByCode(x.code_idea);
            a.status_idea = false;
            MyDB.LstIdea.Update(a);
            MyDB.LstIdea.SaveChanges();
        }
        public int GetIdeaNextKey()//return next available code for Users
        {
            return MyDB.LstIdea.GetNextKey();
        }

        //Match
        public List<Userbsls> Getlittlesisterswithoutmatch()
        {
            List<Userbsls> listlittlesister = MyDB.LstUserBsls.GetList().Where(x => x.bigsister == false && x.status1 == true).ToList();
            List<Userbsls> lst = new List<Userbsls>();
            foreach (Userbsls ls in listlittlesister)
            {
                Match m = findmatchbyuser(ls);
                if (m == null)
                    lst.Add(ls);
            }
            return lst;
        }

        public List<Userbsls> Getbigsisterswithoutmatch()
        {
            List<Userbsls> listbigsister = MyDB.LstUserBsls.GetList().Where(x => x.bigsister == true && x.status1 == true).ToList();
            List<Userbsls> lst = new List<Userbsls>();
            foreach (Userbsls ls in listbigsister)
            {
                Match m = findmatchbyuser(ls);
                if (m == null)
                    lst.Add(ls);
            }
            return lst;
        }
        public List<Match> Getbestmatches()
        {
            List<Match> lst = new List<Match>();
            List<Userbsls> listlittlesister = Getlittlesisterswithoutmatch();
            List<Userbsls> listbigsister = Getbigsisterswithoutmatch();
            foreach (Userbsls ls in listlittlesister)
            {
                int max = 0;
                Match maxmatch = new Match();
                maxmatch.code_bs = listbigsister[0];
                maxmatch.code_ls = ls;
                maxmatch.status_match = false;

                foreach (Userbsls bs in listbigsister)
                {
                    Match m = new Match();
                    m.code_bs = bs;
                    m.code_ls = ls;
                    int percent = Percentpotentialmatch(m);
                    if (percent > max)
                    {
                        max = percent;
                        maxmatch.code_bs = bs;
                        maxmatch.code_ls = ls;
                    }
                }
                lst.Add(maxmatch);

            }
            return lst;

        }


        public int Percentpotentialmatch(Match m)
        {
            const int MAX_RATING_DIFF = 4;

            List<User_preference> listpreferencebs = MyDB.LstUser_Preference.GetList()
                .Where(x => x.code_user.code_user == m.code_bs.code_user && x.status_User_preference == true)
                .ToList();

            List<User_preference> listpreferencels = MyDB.LstUser_Preference.GetList()
                .Where(x => x.code_user.code_user == m.code_ls.code_user && x.status_User_preference == true)
                .ToList();

            // ── Language check ───────────────────────────────────────────────
            bool shareLanguage = (m.code_bs.english && m.code_ls.english) ||
                     (m.code_bs.spanish && m.code_ls.spanish) ||
                     (m.code_bs.french && m.code_ls.french) ||
                     (m.code_bs.russian && m.code_ls.russian);
            if (!shareLanguage)
                return 0;

            // ── Extract special preferences BEFORE scoring ───────────────────
            User_preference pref1bs = listpreferencebs.FirstOrDefault(x => x.code_preference.code_prefrence == 1);
            User_preference pref1ls = listpreferencels.FirstOrDefault(x => x.code_preference.code_prefrence == 1);

            User_preference pref2bs = listpreferencebs.FirstOrDefault(x => x.code_preference.code_prefrence == 2);
            User_preference pref2ls = listpreferencels.FirstOrDefault(x => x.code_preference.code_prefrence == 2);

            // Strip both special preferences from the scored list
            listpreferencebs = listpreferencebs
                .Where(x => x.code_preference.code_prefrence != 1 &&
                            x.code_preference.code_prefrence != 2)
                .ToList();
            listpreferencels = listpreferencels
                .Where(x => x.code_preference.code_prefrence != 1 &&
                            x.code_preference.code_prefrence != 2)
                .ToList();

            // ── Core percentage calculation ──────────────────────────────────
            var sharedPreferences = listpreferencebs
                .Join(listpreferencels,
                      bs => bs.code_preference.code_prefrence,
                      ls => ls.code_preference.code_prefrence,
                      (bs, ls) => new { bs.rating, lsRating = ls.rating })
                .ToList();

            if (!sharedPreferences.Any())
                return 0;

            double totalScore = 0;
            foreach (var pair in sharedPreferences)
            {
                int diff = Math.Abs(pair.rating - pair.lsRating);
                totalScore += (1.0 - (double)diff / MAX_RATING_DIFF) * 100.0;
            }

            int percent = (int)Math.Round(totalScore / sharedPreferences.Count);

            // ── Apply city rule (preference 1 - lives close) ─────────────────
            if (pref1bs != null && pref1ls != null)
            {
                bool eitherRatedHigh = pref1bs.rating >= 4 || pref1ls.rating >= 4;
                bool eitherRatedMid = pref1bs.rating == 3 || pref1ls.rating == 3;
                bool sameCity = m.code_bs.user_city == m.code_ls.user_city;

                if (eitherRatedHigh && !sameCity)
                    return 0;
                else if (eitherRatedMid && !sameCity)
                    percent = Math.Max(0, percent - 3);
                // rated 1/2 → ignore completely
            }

            // ── Apply school rule (preference 2) ─────────────────────────────
            if (pref2bs != null && pref2ls != null)
            {
                bool eitherRatedHigh = pref2bs.rating >= 4 || pref2ls.rating >= 4;
                bool eitherRatedMid = pref2bs.rating == 3 || pref2ls.rating == 3;
                bool sameSchool = m.code_bs.school == m.code_ls.school;

                if (eitherRatedHigh && !sameSchool)
                    return 0;
                else if (eitherRatedMid && !sameSchool)
                    percent = Math.Max(0, percent - 3);
                // rated 1/2 → ignore completely
            }

            return percent;
        }
        public List<string> Reasonspotentialmatch(Match s)

        {
            List<string> reasons = new List<string>();
            List<User_preference> listpreferencebs = MyDB.LstUser_Preference.GetList().Where(x => x.code_user.code_user == s.code_bs.code_user && x.status_User_preference == true).ToList();
            List<User_preference> listpreferencels = MyDB.LstUser_Preference.GetList().Where(x => x.code_user.code_user == s.code_ls.code_user && x.status_User_preference == true).ToList();
            bool shareLanguage = (s.code_bs.english && s.code_ls.english) ||
                      (s.code_bs.spanish && s.code_ls.spanish) ||
                      (s.code_bs.russian && s.code_ls.russian) ||
                      (s.code_bs.french && s.code_ls.french);
            if (shareLanguage == false)
            {
                reasons.Add(" לא מדברים אותו שפה");
                return reasons;
            }
            foreach (User_preference upbs in listpreferencebs)
            {
                foreach (User_preference upls in listpreferencels)
                {


                    if ((upbs.code_user.user_city != upls.code_user.user_city) && (upbs.code_preference.code_prefrence == 1) && (upls.code_preference.code_prefrence == 1) && ((upbs.rating == 4 || upbs.rating == 5) || (upls.rating == 4 || upls.rating == 5)))
                    {
                        reasons.Clear();
                        reasons.Add(" לא גרים באותו עיר ");
                        return reasons;
                    }
                    if ((upbs.code_user.school != upls.code_user.school) && (upbs.code_preference.code_prefrence == 2) && (upls.code_preference.code_prefrence == 2) && ((upbs.rating == 4 || upbs.rating == 5) || (upls.rating == 4 || upls.rating == 5)))
                    {
                        reasons.Clear();
                        reasons.Add(" לא לומדים באותו בית ספר  ");
                        return reasons;
                    }
                    if (upbs.code_preference.code_prefrence == upls.code_preference.code_prefrence && upls.code_preference.code_prefrence != 1 && upls.code_preference.code_prefrence != 2)
                    {

                        if (Math.Abs(upbs.rating - upls.rating) == 1)
                            reasons.Add("  " + upbs.code_preference.name_prefrence);
                        //skip to end of listpreferencels because we found the same preference
                        break;
                    }
                }

            }
            if (reasons.Count == 0)
                foreach (User_preference upbs in listpreferencebs)
                {
                    foreach (User_preference upls in listpreferencels)
                    {
                        if (upbs.code_preference.code_prefrence == upls.code_preference.code_prefrence)
                        {
                            if (Math.Abs(upbs.rating - upls.rating) == 2)
                                reasons.Add("Preference: " + upbs.code_preference.name_prefrence + " is rated " + upbs.rating + " by big sister and " + upls.rating + " by little sister");
                            //skip to end of listpreferencels because we found the same preference
                            break;
                        }
                    }

                }

            if (reasons.Count == 0)
                foreach (User_preference upbs in listpreferencebs)
                {
                    foreach (User_preference upls in listpreferencels)
                    {
                        if (upbs.code_preference.code_prefrence == upls.code_preference.code_prefrence)
                        {
                            if (Math.Abs(upbs.rating - upls.rating) == 3)
                                reasons.Add("Preference: " + upbs.code_preference.name_prefrence + " is rated " + upbs.rating + " by big sister and " + upls.rating + " by little sister");
                            //skip to end of listpreferencels because we found the same preference
                            break;
                        }
                    }

                }
            if (reasons.Count == 0)
                reasons.Add("There are no similar preferences between the big sister and the little sister");
            return reasons;
        }
        public void xxxx() { }
        public void AddNewMatch(Match x)
        {
            MyDB.LstMatch.Add(x);
            MyDB.LstMatch.SaveChanges();
        }

        public void UpdateMatch(Match x)
        {
            Match a = MyDB.LstMatch.GetMatchByCode(x.code_match);
            a.code_bs = x.code_bs;
            a.code_ls = x.code_ls;
            a.status_match = x.status_match;

            MyDB.LstMatch.Update(a);
            MyDB.LstMatch.SaveChanges();
        }
        public void CompletelyDeleteMatch(Match x)
        {
            Match a = MyDB.LstMatch.GetMatchByCode(x.code_match);
            MyDB.LstMatch.Delete(a);
            MyDB.LstMatch.SaveChanges();
        }
        public Match FindMatch(int code)
        {
            Match a = MyDB.LstMatch.GetMatchByCode(code);
            return a;
        }
        public List<Match> GetAllMatch()
        {
            List<Match> lst = MyDB.LstMatch.GetList().Where(x => x.status_match == true).ToList();
            return lst;
        }
        public void DeleteMatchPartially(Match x)
        {
            Match a = MyDB.LstMatch.GetMatchByCode(x.code_match);
            a.status_match = false;
            MyDB.LstMatch.Update(a);
            MyDB.LstMatch.SaveChanges();
        }
        public int GetMatchNextKey()//return next available code for Users
        {
            return MyDB.LstMatch.GetNextKey();
        }

        public Match findmatchbyuser(Userbsls codeuser)
        {
            List<Match> lst = MyDB.LstMatch.GetList();
            return lst.FirstOrDefault(m => (m.code_bs.code_user == codeuser.code_user || m.code_ls.code_user == codeuser.code_user) && m.status_match == true);
        }

        //Preference
        public void AddNewPreference(Preference x)
        {
            MyDB.LstPreference.Add(x);
            MyDB.LstPreference.SaveChanges();
        }

        public void UpdatePreference(Preference x)
        {
            Preference a = MyDB.LstPreference.GetPreferenceByCode(x.code_prefrence);
            a.name_prefrence = x.name_prefrence;
            a.status1 = x.status1;

            MyDB.LstPreference.Update(a);
            MyDB.LstPreference.SaveChanges();
        }
        public void CompletelyDeletePreference(Preference x)
        {
            Preference a = MyDB.LstPreference.GetPreferenceByCode(x.code_prefrence);
            MyDB.LstPreference.Delete(a);
            MyDB.LstPreference.SaveChanges();
        }
        public Preference FindPreference(int code)
        {
            Preference a = MyDB.LstPreference.GetPreferenceByCode(code);
            return a;
        }
        public List<Preference> GetAllPreference()
        {
            List<Preference> lst = MyDB.LstPreference.GetList().Where(x => x.status1 == true).OrderBy(X => X.name_prefrence).ToList();
            return lst;
        }
        public void DeletePreferencePartially(Preference x)
        {
            Preference a = MyDB.LstPreference.GetPreferenceByCode(x.code_prefrence);
            a.status1 = false;
            MyDB.LstPreference.Update(a);
            MyDB.LstPreference.SaveChanges();
        }
        public int GetPreferenceNextKey()//return next available code for Users
        {
            return MyDB.LstPreference.GetNextKey();
        }

        public bool UserPreferenceAlreadyExists(int codeuser, Preference p)
        {
            User_preference up = MyDB.LstUser_Preference.GetList().FirstOrDefault(x => x.code_user.code_user == codeuser && x.code_preference.code_prefrence == p.code_prefrence);
            if (up == null)
                return false;
            return true;

        }
        public int FindUserPreferenceRating(int codeuser, Preference p)
        {
            User_preference up = MyDB.LstUser_Preference.GetList().FirstOrDefault(x => x.code_user.code_user == codeuser && x.code_preference.code_prefrence == p.code_prefrence);
            return up.rating;
        }
        //Suggestion
        public void AddNewSuggestion(Suggestion x)
        {
            MyDB.LstSuggestion.Add(x);
            MyDB.LstSuggestion.SaveChanges();
        }
        public bool ThereIsASuggestionOnThisDate(DateTime date, Userbsls u)
        {
            Suggestion a = MyDB.LstSuggestion.GetList().FirstOrDefault(x => x.approved_suggestion == true && x.suggestion_date.Date.ToShortDateString() == date.Date.ToShortDateString() && (u.code_user == x.code_match.code_bs.code_user || u.code_user == x.code_match.code_ls.code_user));
            if (a == null)
                return false;
            return true;
        }
        public Suggestion GetSuggestionByDateAndUser(DateTime date, Userbsls u)
        {
            Suggestion a = MyDB.LstSuggestion.GetList().FirstOrDefault(x => x.approved_suggestion == true && x.suggestion_date.Date.ToShortDateString() == date.Date.ToShortDateString() && (u.code_user == x.code_match.code_bs.code_user || u.code_user == x.code_match.code_ls.code_user));
            return a;
        }
        public List<Suggestion> GetSuggestionByUser(Userbsls b)
        {
            List<Suggestion> lst = MyDB.LstSuggestion.GetList().Where(x => (b.code_user == x.code_match.code_bs.code_user) || (b.code_user == x.code_match.code_ls.code_user)).ToList();
            return lst;
        }
        public List<Suggestion> GetApprovedSuggestionByUser(Userbsls b)
        {
            List<Suggestion> lst = MyDB.LstSuggestion.GetList().Where(x => ((b.code_user == x.code_match.code_bs.code_user) || (b.code_user == x.code_match.code_ls.code_user)) && x.approved_suggestion == true).ToList();
            return lst;
        }

        public void UpdateSuggestion(Suggestion x)
        {
            Suggestion a = MyDB.LstSuggestion.GetSuggestionByCode(x.code_suggestion);
            a.code_match = x.code_match;
            a.comments = x.comments;
            a.code_idea = x.code_idea;
            a.suggestion_date = x.suggestion_date;
            a.accepted_bs = x.accepted_bs;
            a.accepted_ls = x.accepted_ls;
            a.code_sender = x.code_sender;
            a.approved_suggestion = x.approved_suggestion;
            a.status_suggestion = x.status_suggestion;
            MyDB.LstSuggestion.Update(a);
            MyDB.LstSuggestion.SaveChanges();
        }
        public void CompletelyDeleteSuggestion(Suggestion x)
        {
            Suggestion a = MyDB.LstSuggestion.GetSuggestionByCode(x.code_suggestion);
            MyDB.LstSuggestion.Delete(a);
            MyDB.LstSuggestion.SaveChanges();
        }
        public Suggestion FindSuggestion(int code)
        {
            Suggestion a = MyDB.LstSuggestion.GetSuggestionByCode(code);
            return a;
        }
        public List<Suggestion> GetAllSuggestion()
        {
            List<Suggestion> lst = MyDB.LstSuggestion.GetList();
            return lst;
        }

        public int GetSuggestionNextKey()//return next available code for Users
        {
            return MyDB.LstSuggestion.GetNextKey();
        }

        //user_preference
        public void AddNewUserPreference(User_preference x)
        {
            MyDB.LstUser_Preference.Add(x);
            MyDB.LstUser_Preference.SaveChanges();
        }

        public void UpdateUserPreference(User_preference x)
        {
            User_preference a = MyDB.LstUser_Preference.GetUser_preferenceByCode(x.code_user_preference);
            a.code_user = x.code_user;
            a.code_preference = x.code_preference;
            a.rating = x.rating;
            a.status_User_preference = x.status_User_preference;
            MyDB.LstUser_Preference.Update(a);
            MyDB.LstUser_Preference.SaveChanges();
        }
        public void CompletelyDeleteUserPreference(User_preference x)
        {
            User_preference a = MyDB.LstUser_Preference.GetUser_preferenceByCode(x.code_user_preference);
            MyDB.LstUser_Preference.Delete(a);
            MyDB.LstUser_Preference.SaveChanges();
        }
        public User_preference FindUserPreference(int code)
        {
            User_preference a = MyDB.LstUser_Preference.GetUser_preferenceByCode(code);
            return a;
        }
        public List<User_preference> GetAllUserPreference()
        {
            List<User_preference> lst = MyDB.LstUser_Preference.GetList().Where(x => x.status_User_preference == true).ToList();
            return lst;
        }
        public void DeleteUserPreferencePartially(User_preference x)
        {
            User_preference a = MyDB.LstUser_Preference.GetUser_preferenceByCode(x.code_user_preference);
            a.status_User_preference = false;
            MyDB.LstUser_Preference.Update(a);
            MyDB.LstUser_Preference.SaveChanges();
        }
        public int GetUserPreferenceNextKey()//return next available code for Users
        {
            return MyDB.LstUser_Preference.GetNextKey();
        }
        public User_preference FindUserPreferenceByUserAndPreference(int codeuser, Preference p)
        {
            User_preference up = MyDB.LstUser_Preference.GetList()
                .FirstOrDefault(x => x.code_user.code_user == codeuser
                                  && x.code_preference.code_prefrence == p.code_prefrence);
            return up;
        }
        public byte[] GetImage(string fileName) //get an image file
        {
            string path = BaseDB.GetCurrentPath() + @"ViewModel\Pictures\" + fileName;
            if (File.Exists(path))
                return (File.ReadAllBytes(path));//קורא את כל קובץ התמונה מהמקום שלהוממיר אותה לקובץ ביטים
            return null;
        }
        public void SaveImage(byte[] imageArray, string fileName) //save image file to project
        {
            var stream = new MemoryStream(imageArray);
            System.Drawing.Image img = System.Drawing.Image.FromStream(stream);
            string path = BaseDB.GetCurrentPath() + @"ViewModel\Pictures\" + fileName;
            img.Save(path);
        }

        public List<Idea> GetAllIdeaForCategory(Category c)
        { return (GetAllIdea().Where(x => x.code_category.code_category == c.code_category && x.public_idea == true).ToList()); }

        public List<Suggestion> GetAllSuggestionsISent(Userbsls u)
        {
            List<Suggestion> y = GetAllSuggestion();
            y = y.Where(x => x.code_sender.code_user == u.code_user).ToList();
            if (u.bigsister == true)
            {
                return y.Where(x => ((x.accepted_ls == false && x.accepted_bs == true && x.status_suggestion == "מחכה לתשובה") || (x.accepted_bs == true && x.accepted_ls == true &&( x.status_suggestion == "מאושר"||x.status_suggestion== "מאושר והמקבל ראה")) || (x.accepted_bs == true && x.accepted_ls == false && x.status_suggestion == "לא אושר" || x.status_suggestion== "לא אושר והמקבל ראה"))).ToList();
            }
            return y.Where(x => ((x.accepted_bs == false && x.accepted_ls == true && x.status_suggestion == "מחכה לתשובה") || (x.accepted_ls == true && x.accepted_bs == true && (x.status_suggestion == "מאושר" || x.status_suggestion == "מאושר והמקבל ראה")) || (x.accepted_ls == true && x.accepted_bs == false && x.status_suggestion == "לא אושר" || x.status_suggestion == "לא אושר והמקבל ראה"))).ToList();

        }

        public List<Suggestion> GetAllSuggestionsIGot(Userbsls u)
        {
            Userbsls mymatch;

            if (u.bigsister == true)
            { mymatch = findmatchbyuser(u).code_ls; }
            else
            { mymatch = findmatchbyuser(u).code_bs; }
            List<Suggestion> y = GetAllSuggestion();
            y = y.Where(x => x.code_sender.code_user == mymatch.code_user).ToList();
            if (mymatch.bigsister == true)
            {
                return y.Where(x => ((x.accepted_ls == false && x.accepted_bs == true && x.status_suggestion == "מחכה לתשובה") || (x.accepted_bs == true && x.accepted_ls == true && (x.status_suggestion == "מאושר" || x.status_suggestion == "מאושר והשולח ראה")) || (x.accepted_bs == true && x.accepted_ls == false && x.status_suggestion == "לא אושר" || x.status_suggestion == "לא אושר והשולח ראה"))).ToList();
            }
            return y.Where(x => ((x.accepted_bs == false && x.accepted_ls == true && x.status_suggestion == "מחכה לתשובה") || (x.accepted_ls == true && x.accepted_bs == true && (x.status_suggestion == "מאושר" || x.status_suggestion == "מאושר והשולח ראה")) || (x.accepted_ls == true && x.accepted_bs == false && x.status_suggestion == "לא אושר" || x.status_suggestion == "לא אושר והשולח ראה"))).ToList();



        }
    }
}

