using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace крдекабрь
{
    internal class Button : GameObject, IInteractable
    {
        private ITriggerable target;
        public Button (string name, int id) : base(name)
        {
            Name = name;
            Id = id;
        }
        public void Interact(Player player)
        {
            target.Trigger();
            Console.WriteLine("button is on");
        }
        public override string Info()
        {
           return $"name {Name} + ID {Id}";
        } 
    }
}
