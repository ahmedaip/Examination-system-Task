namespace Examination_system_Task
{


    enum Level
    {
        easy,
        medium,
        hard
    }

    internal class Program
    {

        static void Main(string[] args)
        {


            //TrueFalseQuestion t = new TrueFalseQuestion();
            //t.AddQuestion();
            //Console.WriteLine(t.Marks);
            //Console.WriteLine(t.Header);
            //Console.WriteLine(t.Answer);
            //Console.WriteLine(t.Level);

            //t.Display(2);


            while (true)
            {
                Console.WriteLine("1. Doctor Mode");
                Console.WriteLine("2. Student Mode");
                Console.WriteLine("3. Exit");

                int choice = Convert.ToInt32(Console.ReadLine());
                Mode m = new Mode();
                if (choice == 1)
                    m.DoctorMode();

                else if (choice == 2)
                    m.StudentMode();
                else
                    return;

            }
        }
    }
}
