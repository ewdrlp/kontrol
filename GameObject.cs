using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace крдекабрь
{
    internal abstract class GameObject
    {
        public int Id { get; set; }

        private bool isactive;
        public string Name {  get; set; }
        public bool IsActive { get; set; }
        

        public GameObject(string name)
        {
            Name = name;
            
            //Id += 1;
        }
        public void Enable()
        {
            Console.WriteLine( Name + " On");
            IsActive = true;
        }

        public void Disable()
        {
            Console.WriteLine(Name + " Off");
            IsActive = false;
        }
        public abstract string Info();

        //public TimedTrap timedTrap;
        //public virtual void Update()
        //{
        //    if()
        //}
        

    }
}
