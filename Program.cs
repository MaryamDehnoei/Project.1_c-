using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please choose your diet.");
            Console.WriteLine("1:Vegetarianism _ 2:Low calorie _ 3:Full of protein ");
            int deit=Convert.ToInt32(Console.ReadLine());
            if(deit==1)
            {
                veg();
            }
            else if(deit==2)
            {
                Low_calorie();
            }
            else if (deit==3)
            {
                Full_of_protein();
            }
        }
        static void veg()
        {
            int day = 0;
            int[] days = new int[6];
            for (int i = 0; i <= days.Length; i++) 
            {
                Console.WriteLine("day:"+day);
               
                Console.WriteLine("Please choose your breakfast.");
                Console.WriteLine("1:Avocado toast with eggs_2:Ricotta and yogurt parfait_3:Green smoothie_4:Muesli with raspberries_5:Scrambled eggs with tofu_6:Vegetable crepe_7:Fig and ricotta toast.");
                string breakfast=Convert.ToString(Console.ReadLine());
                Console.WriteLine("Please choose your lunch.");
                Console.WriteLine("1:Green beans with mushrooms_2:Mushroom feed_3:Fried eggplant_4:kal kebab_5:Mushroom and spinach pasta_6:Cumin_7:Herbal okra");
                string lunch=Convert.ToString(Console.ReadLine());
                Console.WriteLine("Please choose your dinner.");
                Console.WriteLine("1:Lentil slab_2:Spinach borani_3:khagina_4:Fruit and vegetable salad_5:Spinach and chickpea sandwich_6:Chickpea cutlet_7:Vegetable samosa");
                string dinner=Convert.ToString(Console.ReadLine());
                Console.WriteLine("day:" + day + " = "+ "breakfast:" + breakfast +" _ "+ "lunch:" + lunch +" _ "+ "dinner:" + dinner);
                day++;
            }
            
            
           
        }
        static void Low_calorie()
        {
            int day = 0;
            int[] days = new int[6];
            for (int i = 0; i <= days.Length; i++)
            {
                Console.WriteLine("day:" + day);
                
                Console.WriteLine("Please choose your breakfast.");
                Console.WriteLine("1:Green and fruit smoothie_2:Vegetable omelette_3:Yogurt and fruit_4:Whole grain bread sandwich with avocado_5:Hot chocollate and raisins_6:Eggs and vegetable_7:Almond flour pancakes");
                string breakfast = Convert.ToString(Console.ReadLine());
                Console.WriteLine("Please choose your lunch.");
                Console.WriteLine("1:Lentil feed_2:Pinto bean feed_3:Chicken and mushroom feed_4:Green bean feed_5:Fish fillet_6:Cucumber yogurt juice_7:Stuffed eggplant");
                string lunch = Convert.ToString(Console.ReadLine());
                Console.WriteLine("Please choose your dinner.");
                Console.WriteLine("1:Tuna salad_2:Fruit salad_3:Vegetable nuggets_4:Bagalaqataq_5:Leek and spring onion cake_6:Potato soup_7:Tomato paste");
                string dinner = Convert.ToString(Console.ReadLine());
                Console.WriteLine("day:" + day + " = " + "breakfast:" + breakfast + " _ " + "lunch:" + lunch + " _ " + "dinner:" + dinner);
                day++;
            }
        }
        static void Full_of_protein()
        {
            int day = 0;
            int[] days = new int[6];
            for (int i = 0; i <= days.Length; i++)
            {
                Console.WriteLine("day:" + day);
                
                Console.WriteLine("Please choose your breakfast.");
                Console.WriteLine("1:Egg and vegetable omlelette_2:Walnut cheese with bread_3:Banana and walnut concoction_4:Chocolate and almond concoction_5:Peanut butter concoction_6:Helf-baked egg_7:Boiled egg");
                string breakfast = Convert.ToString(Console.ReadLine());
                Console.WriteLine("Please choose your lunch.");
                Console.WriteLine("1:Egg and chickpea salad_2:Tuna cutlet_3:Lentil and carrot salad_4:Spinach and feta cheese omelette_5:Tuna and red bean salad_6:Omelette_7:Chicken and rice");
                string lunch = Convert.ToString(Console.ReadLine());
                Console.WriteLine("Please choose your dinner.");
                Console.WriteLine("1:Lentil rice_Potato cake_3:Bean omelette_4:Egg salad_5:Boiled checken with vegetable_6:Bean puree_7:Pea puree");
                string dinner = Convert.ToString(Console.ReadLine());
                Console.WriteLine("day:" + day + " = " + "breakfast:" + breakfast + " _ " + "lunch:" + lunch + " _ " + "dinner:" + dinner);
                day++;
            }
        }
    }
}
