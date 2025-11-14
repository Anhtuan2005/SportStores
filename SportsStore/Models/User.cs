using System.Data;

namespace SportsStore.Models
{
    public class User

    {

        public int Id { get; set; }



        public string? NameUser { get; set; }



        public string? RoleUser { get; set; }



        public string? PasswordUser { get; set; }



        public void CopyFrom(DataSet.Sport.AdminUser row)

        {



            this.Id = row.Id;

            this.NameUser = row.NameUser;

            this.RoleUser = row.RoleUser;

            this.PasswordUser = row.PasswordUser;

        }



        public void CopyTo(DataSet.Sport.AdminUser row)

        {

            //row.Id = this.Id; 

            row.NameUser = this.NameUser;

            row.RoleUser = this.RoleUser;

            row.PasswordUser = this.PasswordUser;

        }

    }

} 

