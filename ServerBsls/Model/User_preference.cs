using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class User_preference : BaseEntity
    {
        public int code_user_preference { get; set; } //  קוד העדפת המשתמש 
        public Userbsls code_user { get; set; } //  קוד משתמש
        public Preference code_preference { get; set; }// קוד העדפה 
        public int rating { get; set; } // דרוג 
        public bool status_User_preference { get; set; } // פעיל?

        public override string[] GetKeyFields()
        {
            return new string[] { "code_user_preference" };
        }

        public override string GetTableName()
        {
            return "User_prefrence";
        }


        public override string ToString()
        {
            return this.code_user_preference.ToString();
        }
    }
}
