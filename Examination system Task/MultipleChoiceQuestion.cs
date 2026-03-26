using System;
using System.Collections.Generic;
using System.Text;

namespace Examination_system_Task
{
    internal class MultipleChoiceQuestion : Question
    {
        public string Answer { get; set; }


        public List<string> Choices = new List<string>(4);

        public override bool CheckAnswer(string answer)
        {
            if (answer == Answer)
                return true;
            else
                return false;
        }

        public override void Display()
        {
            Console.WriteLine($"{Header} (Multiple choise) - Marks: {Marks} ");
            for (int i = 0; i < 4; i++)
            {
                Console.WriteLine($"{i + 1}- {Choices[i]}");
            }
        }

        //public string Header { get; set; }
        //public List<string> Choices = new List<string>(4);
        //public string Answer { get; set; }
        //public int Marks { get; set; }
        //public string Level { get; set; }

        //public List<Question> questions = new List<Question>();

        //public MultipleChoiceQuestion(string header, List<string> choices, string answer, int marks, string level , int id) : base(header, marks , id)
        //{
        //    Choices = choices;
        //    Answer = answer;
        //    Level = level;
        //}


        //public override void AddQuestion()
        //{
        //    questions.Add(new MultipleChoiceQuestion(Header, Choices, Answer, Marks, Level, Id + 1));
        //}


    }
}
