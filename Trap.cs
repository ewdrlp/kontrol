using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace крдекабрь
{
    internal class Trap : GameObject, IInteractable, IDamageable
    {
        public int damage = 10;
        public Trap(string name, int id) : base(name)
        {
            Name = name;
            Id = id;
        }
        public override string Info()
        {
            //Console.WriteLine(Id);
            return  $"name {Name} + ID {Id}";
        }
        public void Interact(Player player)
        {
             player.Hp = player.Hp - damage;
        }
        public void ApplyDamage()
        {
            Disable();
        }
    }
}
