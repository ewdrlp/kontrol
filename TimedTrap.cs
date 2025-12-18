using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace крдекабрь
{
    internal class TimedTrap : Trap, IUpdatable
    {
        public int Delay { get; set; } = 3;

        public override string Info()
        {
            return $"name {Name} + ID {Id}";
        }
        public TimedTrap(string name, int id) : base(name, id)
        {
            Name = name ;
            Id = id ;
            IsActive = false;
        }
        public void Update()
        {
            if (Delay > 0 && IsActive == false)
            {
                Delay--;
            }
            else
            {
                IsActive = true;
            }
        }
    }
}
