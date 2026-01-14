namespace ConsoleAppCounterDemo
{
    class CounterDemo
    {
        // Shared method accessed by both threads
        static void CountNumbers()
        {
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine(Thread.CurrentThread.Name + " : " + i);
                Thread.Sleep(500); 
                // Simulate work
            }
        }

        static void Main()
        {
            Thread t1 = new Thread(CountNumbers);
            Thread t2 = new Thread(CountNumbers);

            t1.Name = "Counter-1";
            t2.Name = "Counter-2";
            //start the threas block
            t1.Start();
            t2.Start();
            //joining the thread
            t1.Join();
            t2.Join();

            Console.WriteLine("Counting Finished!");
        }
    }
}