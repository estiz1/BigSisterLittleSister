using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using ViewModel;

namespace WcfServiceLibrary1
{
    [ServiceContract]
    public interface IBigSisterLittleSister
    {// userbsls
        [OperationContract]
        void AddNewUserbsls(Userbsls x);
        [OperationContract]
        void UpdateUserbsls(Userbsls x);
        [OperationContract]
        void CompletelyDeleteUserbsls(Userbsls x);
        [OperationContract]
        Userbsls FindUserbsls(int code);
        [OperationContract]
        List<Userbsls> GetAllUserbsls();
        [OperationContract]
        void DeleteUserbslsPartially(Userbsls x);
        [OperationContract]
        int GetUserbslsNextKey();
        [OperationContract]
        bool HasDoubleUsers(string x);
        [OperationContract]
        bool CheckUsers(string email_user, string sisma);
        [OperationContract]
        Userbsls FindUsersSignIn(string email_user, string password);
        //Category 
        [OperationContract]
        void AddNewCategory(Category x);
        [OperationContract]
        void UpdateCategory(Category x);
        [OperationContract]
        void CompletelyDeleteCategory(Category x);
        [OperationContract]
        Category FindCategory(int code);
        [OperationContract]
        List<Category> GetAllCategory();
        [OperationContract]
        void DeleteCategoryPartially(Category x);
        [OperationContract]
        int GetCategoryNextKey();

        //GroupActivity

        [OperationContract]
        bool ThereIsAGroupActivityOnThisDate(DateTime date);
        [OperationContract]
        Group_activity GetGroupActivityByDate(DateTime date);
        [OperationContract]
        void AddNewGroupActivity(Group_activity x);
        [OperationContract]
        void UpdateGroupActivity(Group_activity x);
        [OperationContract]
        void CompletelyDeleteGroupActivity(Group_activity x);
        [OperationContract]
        Group_activity FindGroupActivity(int code);
        [OperationContract]
        List<Group_activity> GetAllGroupActivity();
        [OperationContract]
        void DeleteGroupActivityPartially(Group_activity x);
        [OperationContract]
        int GetGroupActivityNextKey();

        //Idea 

        [OperationContract]
        void AddNewIdea(Idea x);
        [OperationContract]
        void UpdateIdea(Idea x);
        [OperationContract]
        void CompletelyDeleteIdea(Idea x);
        [OperationContract]
        Idea FindIdea(int code);
        [OperationContract]
        List<Idea> GetAllIdea();
        [OperationContract]
        void DeleteIdeaPartially(Idea x);
        [OperationContract]
        int GetIdeaNextKey();

       // Match
        [OperationContract]
        List<string> Reasonspotentialmatch(Match X);
        [OperationContract]
        int Percentpotentialmatch(Match X);
        [OperationContract]
        List<Match> Getbestmatches();
        [OperationContract]
        void AddNewMatch(Match x);
        [OperationContract]
        void UpdateMatch(Match x);
        [OperationContract]
        void CompletelyDeleteMatch(Match x);
        [OperationContract]
        Match FindMatch(int code);
        [OperationContract]
        List<Match> GetAllMatch();
        [OperationContract]
        void DeleteMatchPartially(Match  x);
        [OperationContract]
        int GetMatchNextKey();
        [OperationContract]
        Match findmatchbyuser(Userbsls codeuser);
        [OperationContract]
        List<Userbsls> Getbigsisterswithoutmatch();
        [OperationContract]
        List<Userbsls> Getlittlesisterswithoutmatch();
        [OperationContract]
        void xxxx();

        //Preference

        [OperationContract]
        void AddNewPreference(Preference x);
        [OperationContract]
        void UpdatePreference(Preference x);
        [OperationContract]
        void CompletelyDeletePreference(Preference x);
        [OperationContract]
        Preference FindPreference(int code);
        [OperationContract]
        List<Preference> GetAllPreference();
        [OperationContract]
        void DeletePreferencePartially(Preference x);
        [OperationContract]
        int GetPreferenceNextKey();
        [OperationContract]
        bool UserPreferenceAlreadyExists( int codeuser, Preference p );

        //Suggestion
        [OperationContract]
        List<Suggestion> GetApprovedSuggestionByUser(Userbsls b);
        [OperationContract]
        Suggestion GetSuggestionByDateAndUser(DateTime date, Userbsls u);
        [OperationContract]
        bool ThereIsASuggestionOnThisDate(DateTime date , Userbsls u);
        [OperationContract]
        List<Suggestion> GetSuggestionByUser(Userbsls x);
        [OperationContract]
        void AddNewSuggestion(Suggestion x);
        [OperationContract]
        void UpdateSuggestion(Suggestion x);
        [OperationContract]
        void CompletelyDeleteSuggestion(Suggestion x);
        [OperationContract]
        Suggestion FindSuggestion(int code);
        [OperationContract]
        List<Suggestion> GetAllSuggestion();
       
        [OperationContract]
        int GetSuggestionNextKey();

        //UserPreference 
        [OperationContract]
        User_preference FindUserPreferenceByUserAndPreference(int codeuser, Preference p);
        [OperationContract]
        int FindUserPreferenceRating(int codeuser, Preference p);

        [OperationContract]
        void AddNewUserPreference(User_preference x);
        [OperationContract]
        void UpdateUserPreference(User_preference x);
        [OperationContract]
        void CompletelyDeleteUserPreference(User_preference x);
        [OperationContract]
        User_preference FindUserPreference(int code);
        [OperationContract]
        List<User_preference> GetAllUserPreference();
        [OperationContract]
        void DeleteUserPreferencePartially(User_preference x);
        [OperationContract]
        int GetUserPreferenceNextKey();

        [OperationContract]
        byte[] GetImage(string fileName);
        [OperationContract]
        void SaveImage(byte[] imageArray, string fileName);

        [OperationContract]
        List<Idea> GetAllIdeaForCategory(Category x );
        [OperationContract]
        List<Suggestion> GetAllSuggestionsISent(Userbsls u);
        [OperationContract]
        List<Suggestion> GetAllSuggestionsIGot(Userbsls u);
    }
}
