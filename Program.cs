// See https://aka.ms/new-console-template for more information
using крдекабрь;
using static System.Formats.Asn1.AsnWriter;

Console.WriteLine("Hello, World!");
static void Main(string[] args)
{
    Scene scene = new Scene();
    Door door = new Door("door", 1);
    scene.Objects.Add(door);
    Checkpoint checkpoint = new Checkpoint("checkpoint", 2);
    Trap trap = new Trap("trap", 3);
    Light light = new Light("light", 4);
    Button button = new Button("button", 5);
    TimedTrap timedTrap = new TimedTrap("timedirap", 6);
    scene.Objects.Add(checkpoint);
    scene.Objects.Add(trap);
    scene.Objects.Add(light);
    scene.Objects.Add(button);
    scene.Objects.Add(timedTrap);
    Console.WriteLine("1 all objects; 2 - all interact items; 3 - id with интеракт; 4 - отключить по айди; 5 - включитьпо а ди");
    int n = int.Parse(Console.ReadLine());
    if (n == 1)
    {
        scene.PrintAll();
    }
    if (n == 2)
    {
        Console.WriteLine("interactive:");
        foreach (var item in scene.Objects)
        {
            if (item is IInteractable)
            {

                Console.WriteLine(item.Info());
            }
        }
    }
    if (n == 3)
    {
        Console.WriteLine("enter id");
        int idishka = int.Parse(Console.ReadLine());
        foreach (var item in scene.Objects)
        {
            if (idishka == item.Id)
            {
                item.Interactive();
            }


        }

    }
    if (n == 4)
    {
        Console.WriteLine("enter id");
        int idishka1 = int.Parse(Console.ReadLine());
        foreach (var item in scene.Objects)
        {
            if (idishka1 == item.Id)
            {
                item.Disable();
            }


        }
    }
    if (n == 5)
    {
        Console.WriteLine("enter id");
        int idishka2 = int.Parse(Console.ReadLine());
        foreach (var item in scene.Objects)
        {
            if (idishka2 == item.Id)
            {
                item.Enable();
            }


        }
    }

    //scene.PrintAll();
    //Console.WriteLine("interactive:");
    //foreach (var item in scene.Objects)
    //{
    //    if (item is IInteractable)
    //    {
            
    //        Console.WriteLine(item.Info());
    //    }
    //}
    //Console.WriteLine("what id do you want interact");
    //int idishka = int.Parse(Console.ReadLine());
    //Console.WriteLine("If you want off item - enter 1; if you want on item - enter 2");
    //int onoff = int.Parse(Console.ReadLine());
    //foreach (var item in scene.Objects)
    //{
    //    if (item.Id == idishka && onoff == 1)
    //    {
    //        item.Disable();
    //    }
    //    if (item.Id == idishka && onoff == 2)
    //    {
    //        item.Enable();
    //    }
    //}
    
    
}
Main(args);

//Console.WriteLine("1 all objects");
//int n = int.Parse(Console.ReadLine());
//if (n == 1)
//{
//    scene.PrintAll();
//}
//if (n == 2)
//{
//    Console.WriteLine("interactive:");
//    foreach (var item in scene.Objects)
//    {
//        if (item is IInteractable)
//        {

//            Console.WriteLine(item.Info());
//        }
//    }
//}
//if (n == 3)
//{
//    Console.WriteLine("enter id");
//    int idishka = int.Parse(Console.ReadLine());
//    foreach (var item in scene.Objects)
//    {
//        if(idishka == item.Id)
//        {
//            item.Interactive();
//        }       

        
//    }

//}
//if (n == 4)
//{
//    Console.WriteLine("enter id");
//    int idishka1 = int.Parse(Console.ReadLine());
//    foreach (var item in scene.Objects)
//    {
//        if (idishka1 == item.Id)
//        {
//            item.Disable();
//        }


//    }
//}
//if (n == 5)
//{
//    Console.WriteLine("enter id");
//    int idishka2 = int.Parse(Console.ReadLine());
//    foreach (var item in scene.Objects)
//    {
//        if (idishka2 == item.Id)
//        {
//            item.Enable();
//        }


//    }
//}


//scene.PrintAll();