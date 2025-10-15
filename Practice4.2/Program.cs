using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice4._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LinkedList<int> score = new LinkedList<int>();

            score.AddLast(45);
            score.AddFirst(32);
            score.AddFirst(45);
            score.AddLast(12);
            score.AddLast(67);
            score.AddFirst(90);
            score.AddLast(89);
            printItems("1st", score);

            score.Remove(12); //rEMOVES THE FIRST OCCURENCE OF ITEM
            printItems("2nd", score);

            LinkedListNode<int> node = score.First; //move pointer to first

            node = node.Next; //Move pointer tot the next node
            node = node.Next;

            score.Remove(node); //removes the current node
            printItems("3rd", score);

            node = score.FindLast(45);
            score.Remove(node);
            printItems("4th", score);


            score.FindLast(45); 
            score.RemoveFirst();
            printItems("5th", score);

            score.RemoveLast(); //remove last item
            score.RemoveFirst(); //remove first item
            printItems("6th", score);

            //  score.RemoveFirst();

            Console.ReadKey();
        }
        private static void printItems(string msg, LinkedList<int> items)
        {
            Console.Write($"{msg}: \t");
            foreach (var item in items)
            {
                Console.Write($"[{item}]");
            }
           Console.WriteLine("\n");



        }


    }
}

    

