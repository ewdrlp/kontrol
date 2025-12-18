using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace крдекабрь
{
    internal class Light : GameObject, ITriggerable
    {
        public bool IsOn;
        public Light(string name, int id): base(name)
        {
            Name = name;
            Id = id;
        }
        public override string Info()
        {
            return $"name {Name} + ID {Id}";
        }
        public void Trigger()
        {
            if (IsOn)
            {
                IsOn = false;
            }
            else
            {
                IsOn = true;
            }
        }
    }
}
