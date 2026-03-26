using System;
using System.Collections.Generic;
using System.Text;

namespace Examination_system_Task
{
    internal class TrueFalseQuestion : Question
    {


        public string Answer { get; set; }

        public override bool CheckAnswer(string answer)
        {
            if (answer == Answer)
                return true;
            else
                return false;
        }


        public override void Display()
        {
            Console.WriteLine($"{Header} (true/false) - Marks: {Marks} ");
        }

        //public List<Question> questions = new List<Question>();



        //public TrueFalseQuestion(string header, string answer, string level, int marks) : base(header, marks)
        //{
        //    Answer = answer;
        //    Level = level;
        //}


        //public bool CheckAnswer(string header, string answer)
        //{
        //    for (int i = 0; i < questions.Count; i++) 
        //    { 
        //        if(questions[i].Header == header)
        //        {
        //            if(answer)
        //        }

        //    }
        //}


    }
}
