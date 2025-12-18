using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace крдекабрь
{
    internal class Scene
    {
        public List<GameObject> Objects = new List<GameObject>();
        public void PrintAll()
        {
            foreach (GameObject obj in Objects)
            {
                Console.WriteLine(obj.Info());
            }
        }
        public void Tick()
        {
            foreach(TimedTrap obj in Objects)
            {
                if(obj is IUpdatable)
                {
                    obj.Update();
                }
            }
        }

    }
}
