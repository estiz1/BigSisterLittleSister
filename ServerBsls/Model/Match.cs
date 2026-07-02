using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
   public class Match : BaseEntity
    {
        public int code_match { get; set; } // קוד התאמה 
        public Userbsls code_bs { get; set; } // קוד אחות גדולה
        public Userbsls code_ls { get; set; } // קוד אחות קטנה 
        public bool status_match { get; set; } // פעיל?

        public override string[] GetKeyFields()
        {
            return new string[] { "code_match" };
        }

        public override string GetTableName()
        {
            return "Match";
        }


        public override string ToString()
        {
            return this.code_match.ToString();
        }
    }
}
