using System;
using System.Collections;
using System.Collections.Generic;

namespace Lab3_2
{
    public static class CollectionsDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== 1. УЗАГАЛЬНЕНА КОЛЕКЦІЯ: List<Vector> ===");
            List<Vector> genericList = new List<Vector>
            {
                new Vector("V1", 3, 4, 0),   
                new Vector("V2", 1, 2, 2),   
                new Vector("V3", 6, 8, 0)    
            };

            
            genericList.Add(new Vector("V4", 0, 0, 7));
            
            genericList[1] = new Vector("V2_Updated", 2, 3, 6);
            
            Vector foundInList = genericList.Find(v => v.Name == "V3");
            Console.WriteLine($"Знайдено у List<Vector>: {foundInList}");
            
            genericList.RemoveAt(0);
            
            foreach (Vector v in genericList)
                Console.WriteLine("  " + v);

            Console.WriteLine("\n=== 2. НЕУЗАГАЛЬНЕНА КОЛЕКЦІЯ: ArrayList ===");
            ArrayList nonGenericList = new ArrayList
            {
                new Vector("A1", 1, 0, 0),
                new Vector("A2", 0, 2, 0)
            };

            
            nonGenericList.Add(new Vector("A3", 0, 0, 3));
            
            nonGenericList[0] = new Vector("A1_New", 5, 0, 0);
            
            int idx = nonGenericList.IndexOf(new Vector("A2", 0, 2, 0));
            Console.WriteLine($"Індекс A2 в ArrayList: {idx}");
           
            nonGenericList.RemoveAt(1);
            
            foreach (object obj in nonGenericList)
            {
                Vector v = (Vector)obj;
                Console.WriteLine("  " + v);
            }

            Console.WriteLine("\n=== 3. ЗВИЧАЙНИЙ МАСИВ: Vector[] ===");
            Vector[] array = new Vector[3];
            array[0] = new Vector("M1", 2, 0, 0);
            array[1] = new Vector("M2", 0, 4, 0);
            array[2] = new Vector("M3", 0, 0, 6);

            Array.Resize(ref array, array.Length + 1);
            array[3] = new Vector("M4", 1, 1, 1);
            
            array[1] = new Vector("M2_Updated", 3, 4, 0);
           
            Vector foundInArray = Array.Find(array, v => v != null && v.Name == "M3");
            Console.WriteLine($"Знайдено у масиві: {foundInArray}");
            
            array[0] = null;
            
            foreach (Vector v in array)
            {
                if (v != null)
                    Console.WriteLine("  " + v);
            }
        }
    }
}