using System;
using System.Collections.Generic;
using System.Text;

namespace Examination_system_Task
{
    internal class ChooseOneQuestion : Question
    {


        public int Answer { get; set; }


        public List<string> Choices = new List<string>(4);

        public override bool CheckAnswer(string answer)
        {
            if (Convert.ToInt32(answer) == Answer)
                return true;
            else
                return false;
        }

        public override void Display()
        {
            Console.WriteLine($"{Header} (Choose one) - Marks: {Marks} ");
            for (int i = 0; i < 4; i++)
            {
                Console.WriteLine($"{i + 1}- {Choices[i]}");
            }

        }




        //public List<Question> questions = new List<Question>();

        //public ChooseOneQuestion(string header, List<string> choices, int answer, int marks, string level, int id) : base(header, marks, id)
        //{
        //    Choices = choices;
        //    Answer = answer;
        //    Level = level;
        //}

        //public override void AddQuestion()
        //{
        //    questions.Add(new ChooseOneQuestion(Header, Choices, Answer, Marks, Level, i + 1));
        //}


    }
}
