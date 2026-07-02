using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Userbsls : BaseEntity
    {
        public int code_user { get; set; }// קוד משתמש
        public string name_user { get; set; }//1 שם משתמש 
        public string phone_user { get; set; }//1 מספר טלאפון  
        public string email_user { get; set; }// 1 אימייל
        public DateTime user_birthday { get; set; }// יום הולדת1 
        public string user_address { get; set; }// כתובת
        public string user_city { get; set; }//עיר
        public bool bigsister { get; set; }// אחות גדולה
        public bool english { get; set; }// אנגלית
        public bool french { get; set; }// צרפתית
        public bool spanish { get; set; }// ספרדית
        public bool russian { get; set; }// רוסית 
        public bool status1 { get; set; } // פעיל?
        public string sisma { get; set; } // 1סיסמה  
        public string photo { get; set; } //1 תמונה
        public string about_me { get; set; } // 1עלי
        public string school { get; set; } // בית ספר1
        public string grade { get; set; } // כיתה1
        

        public override string[] GetKeyFields()
        {
            return new string[] { "code_user" };
        }

        public override string GetTableName()
        {
            return "Userbsls";
        }


        public override string ToString()
        {
            return this.name_user;
        }


    }
}
