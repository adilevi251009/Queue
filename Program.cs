using System;
using System.Data.SqlTypes;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Unit4.CollectionsLib;

namespace Queue
{
    public class Program
    {
        static void Main(string[] args)
        {
            Queue<string> qName = new Queue<string>();
            Console.WriteLine(qName.IsEmpty());

            qName.Insert("Adi");
            qName.Insert("Shira");
            qName.Insert("Noam");

            Console.WriteLine(qName.IsEmpty());
            Console.WriteLine(qName);

            Console.WriteLine(qName.Head());
            Console.WriteLine(qName);
            while (!qName.IsEmpty())
            {
                Console.WriteLine(qName.Remove());
            }
            Console.WriteLine(qName.IsEmpty());

            Queue<int> q = new Queue<int>();
            q.Insert(8);
            q.Insert(7);
            q.Insert(17);
            q.Insert(16);
            q.Insert(5);

            Console.WriteLine(CountQueue(q));


            Console.WriteLine(FindInQueue(q, 77));


            Console.WriteLine(CreateQueue());


            Console.WriteLine("the new queue = copy: " + (CopyQueue(q)));
        }

        public static bool FindInQueue(Queue<int> q, int num)
        {
            Queue<int> temp = new Queue<int>();
            bool isFound = false;
            while (!q.IsEmpty())
            {
                temp.Insert(q.Head());
                if (q.Remove() == num)
                {
                    isFound=true;
                }
            }
            while (!temp.IsEmpty())//לרוב (אפילו תמיד) יהיה בתוכנית של תור
            {
                q.Insert(temp.Remove());
            }
            return isFound;
        }

        public static int CountQueue(Queue<int> q)
        {
            int count = 0;
            Queue<int> temp = new Queue<int>();
            while(!q.IsEmpty())
            {
                count++;
                temp.Insert(q.Head());
                q.Remove();
            }
            while(!temp.IsEmpty())
            {
                q.Insert(temp.Remove());
            }
            return count;
        }

        public static Queue<int> CreateQueue()
        {
            Queue<int> q = new Queue<int>();
            Console.WriteLine("Please Enter Num (enter -1 to finish)");
            int num = int.Parse(Console.ReadLine());
            while(num!=-1)
            {
                q.Insert(num);
                num = int.Parse(Console.ReadLine());
            }
            return q;
        }

        public static Queue<int> CopyQueue(Queue<int> q)
        {
            Queue<int> temp = new Queue<int>();
            Queue<int> newQ = new Queue<int>();
            while (!q.IsEmpty())
            {
                newQ.Insert(q.Head());
                temp.Insert(q.Remove());
            }
            while (!temp.IsEmpty())
            {
                q.Insert(temp.Remove());
            }
            return newQ;
        }

        public static void Change_Queue(Queue<int> q)
        {
            q.Insert(0);
            Console.WriteLine(q);
        }

        public static void Change_CopyQueue(Queue<int> q, Queue<int> newQ)
        {
            q.Insert(0);
            newQ.Insert(1);
            Console.WriteLine(newQ);
            Console.WriteLine(q);
        }
    }
}
