using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace крдекабрь
{
    internal class Player
    {
        public int Hp { get; set; } = 50;
        public bool HasAccessCard { get; set; } = true;
        public int LastCheckpointId { get; set; }
        public Player(int hp)
        {
          Hp = hp;  
        }
    }
}
