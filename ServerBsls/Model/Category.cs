using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Category: BaseEntity
    {
        public int code_category {  get; set; }// קוד קטגוריה 
        public string name_category { get; set; }// שם קטגוריה 
        public bool status_category { get; set; }// סטטוס 

        public override string[] GetKeyFields()
        {
            return new string[] { "code_category" };
        }

        public override string GetTableName()
        {
            return "Category";
        }
        public override string ToString()
        {
            return this.name_category;
        }


    }
}
