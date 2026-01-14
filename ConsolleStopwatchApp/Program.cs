namespace ConsolleStopwatchApp
{
    internal class MyStopwatch
    {
        // Stores elapsed seconds
        private int seconds = 0;
        // Indicates stopwatch running state
        private bool running = false;
        // Thread for counting time
        private Thread timerThread;       

        // Method to start stopwatch
        public void Start()
        {
            if (running) return;          
            // Prevent multiple starts
            running = true;

            // Create and start a new thread
            timerThread = new Thread(RunTimer);
            timerThread.Start();
        }

        // Method executed by thread
        private void RunTimer()
        {
            while (running)
            { // Wait for 1 second
                Thread.Sleep(1000);      
                seconds++;               
                // Increase time
                Console.WriteLine("Time: " + seconds + " sec");
            }
        }

        // Pause stopwatch
        public void Pause()
        {
            running = false;             
            // Stop loop
        }

        // Stop and reset stopwatch
        public void Stop()
        {
            running = false;
            seconds = 0;
            Console.WriteLine("Stopwatch Reset!");
        }
    }

    class Program
    {
        static void Main()
        {
            MyStopwatch sw = new MyStopwatch();

            Console.WriteLine("1.Start  2.Pause  3.Stop  4.Exit");

            while (true)
            {
                Console.Write("Enter choice: ");
                int ch = int.Parse(Console.ReadLine());

                if (ch == 1) sw.Start();
                else if (ch == 2) sw.Pause();
                else if (ch == 3) sw.Stop();
                else break;
            }
        }
    }
}