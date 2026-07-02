using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Preference : BaseEntity
    {
        public int code_prefrence { get; set; } // קוד העדפה 
        public string name_prefrence { get; set; } // שם העדפה 
        public bool status1 { get; set; } // פעיל?
        public override string[] GetKeyFields()
        {
            return new string[] { "code_prefrence" };
        }

        public override string GetTableName()
        {
            return "Prefrence";
        }


        public override string ToString()
        {
            return this.name_prefrence;
        }
    }
}
