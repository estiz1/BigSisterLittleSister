using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Suggestion : BaseEntity

    {
        public int code_suggestion { get; set; } // קוד המלצה 
        public Match code_match { get; set; }//  קוד התאמה
        public Idea code_idea {get; set;} // קוד רעיון
        public DateTime suggestion_date { get; set; }// תאריך להמלצה
        public bool accepted_bs {  get; set; }// מאושר עי אחות גדולה
        public bool accepted_ls { get; set; }// מאושר עי אחות קטנה
        public Userbsls code_sender { get; set; }// קוד שולח 
        public bool approved_suggestion { get; set; }// המלצה אושרה 
        public string status_suggestion { get; set; } // פעיל?
        public string comments { get; set; }
        public override string[] GetKeyFields()
        {
            return new string[] { "code_suggestion" };
        }

        public override string GetTableName()
        {
            return "Suggestion";
        }


        public override string ToString()
        {
            return this.code_suggestion.ToString();
        }
    }

}
