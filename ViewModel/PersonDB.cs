using Model;
using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class PersonDB : BaseDB
    {
        public PersonList SelectAll()
        {
            command.CommandText = $"SELECT * FROM PersonTBL";
            PersonList groupList = new PersonList(base.Select());
            return groupList;
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Person p = entity as Person;
            p.Pass = reader["pass"].ToString();
            p.FirstName = reader["firstName"].ToString();
            p.LastName = reader["lastName"].ToString();
            p.Mail = reader["mail"].ToString();
            p.DateOfBirth = (DateTime)reader["dateOfBirth"];
            base.CreateModel(entity);
            return p;
        }
        public override BaseEntity NewEntity()
        {
            return new Person();
        }
        static private PersonList list = new PersonList();

        public static Person SelectById(int id)
        {
            PersonDB db = new PersonDB();
            list = db.SelectAll();

            Person g = list.Find(item => item.Id == id);
            return g;
        }

        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Person p = entity as Person;
            if (p != null)
            {
                string sqlStr = $"DELETE FROM PersonTBL where id=@pid";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@pid", p.Id));
            }
        }

        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Person p = entity as Person;
            if (p != null)
            {
                string sqlStr = $"UPDATE PersonTBL SET Pass=@pPass, FirstName=@pFirstName," +
                    $" LastName=@pLastName, Mail=@pMail, DateOfBirth=@pDateOfBirth" +
                    $" WHERE Id=@id";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@pPass", p.Pass));
                command.Parameters.Add(new OleDbParameter("@pFirstName", p.FirstName));
                command.Parameters.Add(new OleDbParameter("@pLastName", p.LastName));
                command.Parameters.Add(new OleDbParameter("@pMail", p.Mail));
                command.Parameters.Add(new OleDbParameter("@pDateOfBirth", p.DateOfBirth));
                command.Parameters.Add(new OleDbParameter("@id", p.Id));

            }
        }
        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Person p = entity as Person;
            if (p != null)
            {
                string sqlStr = $"Insert INTO PersonTBL (Pass,FirstName,LastName,Mail,DateOfBirth) " +
                    $"VALUES (@pPass,@pFirstName,@pLastName,@pMail,@pDateOfBirth)";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@pPass", p.Pass));
                command.Parameters.Add(new OleDbParameter("@pFirstName", p.FirstName));
                command.Parameters.Add(new OleDbParameter("@pLastName", p.LastName));
                command.Parameters.Add(new OleDbParameter("@pMail", p.Mail));
                command.Parameters.Add(new OleDbParameter("@pDateOfBirth", p.DateOfBirth));
            }
        }


    }
}