using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace крдекабрь
{
    internal interface IInteractable
    {
        public void Interact(Player player)
        {
           
        }
    }
    internal interface ITriggerable
    {
        void Trigger()
        {

        }
    }
    internal interface IDamageable
    {
        void ApplyDamage(int amount)
        {

        }
    }
    internal interface IUpdatable
    {
       public void Update()
        {

        }
    }
}
