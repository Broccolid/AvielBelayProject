using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Games : BaseEntity
    {
        private Levels levelsId;
        private DateTime dateOfPlay;
        private User whoOpened;
        public Levels LevelsId { get => levelsId; set => levelsId = value; }
        public DateTime DateOfPlay { get => dateOfPlay; set => dateOfPlay = value; }
        public User WhoOpened { get => whoOpened; set => whoOpened = value; }
    }
}
