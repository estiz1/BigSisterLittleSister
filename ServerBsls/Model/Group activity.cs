using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Group_activity:BaseEntity

    {
        public int code_group_activity { get; set; }// פעילות קבוצתית

        public DateTime date_group_activity { get; set; }// תאריך לפעילות קבוצתית

        public string name_group_activity { get; set; }// שם לפעילות קבוצתית

        public string description_group_activity { get; set; }// פרוט לפעילות קבוצתית

        public string picture_group_activity { get; set; }// תמונה לפעילות קבוצתית

        public bool status1 { get; set; }// סטטוס


        public override string[] GetKeyFields()
        {
            return new string[] { "code_group_activity" };
        }

        public override string GetTableName()
        {
            return "Group_activity";
        }

        public override string ToString()
        {
            return this.name_group_activity;
        }

    }
}
