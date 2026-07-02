using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
   public class Idea:BaseEntity
    {
        public int code_idea {  get; set; } // קוג רעיון 
        public string name_idea { get; set; }// שם הרעיון 
        public Category code_category { get; set; }// קוד קטגוריה 
        public string picture_idea { get; set; }// תמונה של הרעיון 
        public string description_idea { get; set; }// פרוט על הרעיון 
        public bool public_idea {  get; set; } // לשים את הרעיון לכולם? 
        public bool status_idea { get; set; } // פעיל?
        

        public override string[] GetKeyFields()
        {
            return new string[] { "code_idea" };
        }

        public override string GetTableName()
        {
            return "Idea";
        }
        public override string ToString()
        {
            return this.name_idea;
        }


    }
}
