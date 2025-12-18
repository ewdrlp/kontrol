using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace крдекабрь
{
    internal class Checkpoint : GameObject, IInteractable
    {
        public int LastCheckpointId;
        
        public override string Info()
        {
            //Console.WriteLine(Id);
            return $"name {Name} + ID {Id}";

        }
        public Checkpoint(string name, int id) : base(name)
        {
            Name = name;
            Id = id;
        }
        public void Interactive()
        {
            LastCheckpointId = Id;
        }

    }
}
