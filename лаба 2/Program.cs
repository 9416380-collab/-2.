using System;
using System.Collections.Generic;
using System.Text;

namespace Lab3_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            
            CollectionsDemo.Run();

            Console.WriteLine("\n=== 4. БІНАРНЕ ДЕРЕВО (Прямий обхід / Pre-order) ===");
            

            BinaryTree<Vector> tree = new BinaryTree<Vector>();
            tree.Add(new Vector("Root", 3, 4, 0));    
            tree.Add(new Vector("Left1", 1, 2, 2));    
            tree.Add(new Vector("Left2", 1, 0, 0));   
            tree.Add(new Vector("Right1", 6, 8, 0));   
            tree.Add(new Vector("Right2", 2, 3, 6));   

            Console.WriteLine("Обхід дерева у прямому порядку (Корінь -> Ліве -> Праве):");
            foreach (Vector v in tree)
            {
                Console.WriteLine("  " + v);
            }

            
            Console.WriteLine("\n=== 5. ДЕМОНСТРАЦІЯ СОРТУВАННЯ (IComparable та IComparer) ===");
            List<Vector> vectorsForSort = new List<Vector>(tree);

            vectorsForSort.Sort(); 
            Console.WriteLine("Сортування за зростанням довжини (IComparable<Vector>):");
            foreach (Vector v in vectorsForSort)
                Console.WriteLine("  " + v);

            vectorsForSort.Sort(new VectorDescendingComparer()); 
            Console.WriteLine("\nСортування за спаданням довжини (IComparer<Vector>):");
            foreach (Vector v in vectorsForSort)
                Console.WriteLine("  " + v);
        }
    }
}