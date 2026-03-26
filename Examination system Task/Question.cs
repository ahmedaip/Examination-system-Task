using System;
using System.Collections.Generic;
using System.Text;

namespace Examination_system_Task
{
    internal abstract class Question
    {



        //protected Question()
        //{

        //}
        public string Header { get; set; }
        public int Marks { get; set; }
        public Level QLevel { get; set; }



        public virtual void Display()
        {
            Console.WriteLine($"{Header} (True/False) - Marks: {Marks} ");
        }

        public abstract bool CheckAnswer(string answer);
        //public abstract void Display(int k);



    }
}
