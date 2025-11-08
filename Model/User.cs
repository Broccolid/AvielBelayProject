using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class User : Person
    {
        private string userName;
        private int score;

        public string UserName { get => userName; set => userName = value; }
        public int Score { get => score; set => score = value; }
    }
}
