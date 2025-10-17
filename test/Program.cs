using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace test
{
    public delegate void Operations();
    public delegate void Recipe();
    public class BlenderOperations 
    {
        public void ChopItup() => Console.WriteLine("Взбивание");
        public void Mixing() => Console.WriteLine("Смешивание");
        public void BeatItUp() => Console.WriteLine("Взбитие");
        public void HeatItUp() => Console.WriteLine("Наргревание");
        public void CoolDown() => Console.WriteLine("Охлаждение");
    }
    public class Program
    {
        static void Main(string[] args)
        {
            BlenderOperations blenderOperations = new BlenderOperations();

            Operations chopItup = new Operations(blenderOperations.ChopItup);
            Operations mixing = new Operations(blenderOperations.Mixing);
            Operations beatItUp = new Operations(blenderOperations.BeatItUp);
            Operations heatItUp = new Operations(blenderOperations.HeatItUp);
            Operations coolDown = new Operations(blenderOperations.CoolDown);

            Console.WriteLine("====== Операции блендера ======");
            Console.WriteLine();
            chopItup();
            mixing();
            beatItUp();
            heatItUp();
            coolDown();

            Console.WriteLine();

            Recipe smoothieRecipe = new Recipe(blenderOperations.ChopItup);
            smoothieRecipe += blenderOperations.Mixing;
            smoothieRecipe += blenderOperations.BeatItUp;
            
            Recipe soupRecipe = new Recipe(blenderOperations.ChopItup);
            soupRecipe += blenderOperations.HeatItUp;
            soupRecipe += blenderOperations.Mixing;

            Recipe shakeRecipe = new Recipe(blenderOperations.ChopItup);
            shakeRecipe += blenderOperations.Mixing;


            Console.WriteLine("Рецпт Смузи:");
            Console.WriteLine();
            smoothieRecipe();
            Console.WriteLine();

            Console.WriteLine("Рецпт Суп:");
            Console.WriteLine();
            soupRecipe();
            Console.WriteLine();

            Console.WriteLine("Рецпт Коктель:");
            Console.WriteLine();
            shakeRecipe();
            Console.WriteLine();
        }
    }
}
