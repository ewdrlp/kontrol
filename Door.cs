using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace крдекабрь
{
    internal class Door : GameObject, IInteractable
    {
        private bool requiredAccess;

        //public string Name { get; set; }
        
        public Door (string name, int id) : base(name)
        {
            Name = name;
            Id = id;
        }
        public override string Info()
        {
            //Console.WriteLine(Id);
            //Console.WriteLine(Name);
            return $"name {Name} + ID {Id}"; 
        }
        public void Interact(Player player)
        {
            if (requiredAccess == true || player.HasAccessCard)
            {
                Console.WriteLine("door opened");
            }
            else
            {
                Console.WriteLine("access denied");
            }
            
                
            
        }

    }
}
