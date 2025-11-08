using Model;
using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class RoleDB : BaseDB
    {
        public RoleList SelectAll()
        {
            command.CommandText = $"SELECT * FROM RoleTBL";
            RoleList roleList = new RoleList(base.Select());
            return roleList;
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Role r = entity as Role;
            r.Type = reader["Type"].ToString();
            base.CreateModel(entity);
            return r;
        }
        public override BaseEntity NewEntity()
        {
            return new Role();
        }
        static private RoleList list = new RoleList();

        public static Role SelectById(int id)
        {
            RoleDB db = new RoleDB();
            list = db.SelectAll();

            Role g = list.Find(item => item.Id == id);
            return g;
        }

        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Role r = entity as Role;
            if (r != null)
            {
                string sqlStr = $"DELETE FROM RoleTBL where id=@pid";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@pid", r.Id));
            }
        }

        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Role r = entity as Role;
            if (r != null)
            {
                string sqlStr = $"UPDATE RoleTBL SET Type=@rType WHERE ID=@id";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@rType", r.Type));
                command.Parameters.Add(new OleDbParameter("@id", r.Id));
            }
        }
        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Role r = entity as Role;
            if (r != null)
            {
                string sqlStr = $"Insert INTO RoleTBL (Type) VALUES (@rType)";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@rType", r.Type));
            }
        }

    }
}
