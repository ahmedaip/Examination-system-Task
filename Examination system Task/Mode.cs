using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection.Emit;
using System.Text;

namespace Examination_system_Task
{
    internal class Mode
    {

        public static List<Question> questions = new List<Question>();

        public void DoctorMode()
        {
            Console.Write("How many questions do you want to add?   ");
            int n = Convert.ToInt32(Console.ReadLine());


            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\nAdding Qusetion {i + 1}:");
                Console.WriteLine("Select Question Type: 1- True/False, 2- Choose One, 3- Multiple Choise");
                int type = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Enter Question Level (easy/meduim/hard)");
                string level = Console.ReadLine();

                Level qlevel;

                if (level == "easy" || level == "Easy")
                    qlevel = Level.easy;
                else if (level == "medium" || level == "Medium")
                    qlevel = Level.medium;
                else// if (level == "hard" || level == "Hard")
                    qlevel = Level.hard;




                Console.Write("Enter header:  ");
                string header = Console.ReadLine();

                Console.Write("Enter marks: ");
                int marks = Convert.ToInt32(Console.ReadLine());

                //List<TrueFalseQuestion> trueFalseQuestions = new List<TrueFalseQuestion>();
                //List<ChooseOneQuestion> chooseOneQuestions = new List<ChooseOneQuestion>();
                //List<MultipleChoiceQuestion> multipleChoiceQuestions = new List<MultipleChoiceQuestion>();
                //List<Question> questions = new List<Question>();

                // Question questions;

                Question q = null;
                if (type == 1)
                {
                    TrueFalseQuestion question = new TrueFalseQuestion();
                    Console.Write("Enter correct answer (true/false):  ");
                    string answer = Console.ReadLine();
                    question.Header = header;
                    question.Answer = answer;
                    question.Marks = marks;
                    question.QLevel = qlevel;
                    q = question;
                    questions.Add(q);

                    //trueFalseQuestions.Add(question);
                }
                else if (type == 2)
                {
                    ChooseOneQuestion question = new ChooseOneQuestion();
                    for (int j = 0; j < 4; j++)
                    {
                        Console.Write($"Enter Choice {j + 1} :  ");
                        string c = Console.ReadLine();
                        question.Choices.Add(c);
                    }
                    Console.Write("Enter Correct choice number (1-4):  ");
                    int answer = Convert.ToInt32(Console.ReadLine());
                    question.Header = header;
                    question.Answer = answer;
                    question.Marks = marks;
                    question.QLevel = qlevel;
                    q = question;
                    questions.Add(q);

                    //chooseOneQuestions.Add(question);
                }
                else if (type == 3)
                {
                    MultipleChoiceQuestion question = new MultipleChoiceQuestion();
                    for (int j = 0; j < 4; j++)
                    {
                        Console.Write($"Enter Choice {j + 1} :  ");
                        string c = Console.ReadLine();
                        question.Choices.Add(c);
                    }
                    Console.Write("Enter Correct answers (comma separated, e.g. 1,3):  ");
                    string answer = Console.ReadLine();
                    question.Header = header;
                    question.Answer = answer;
                    question.Marks = marks;
                    question.QLevel = qlevel;
                    q = question;
                    questions.Add(q);

                    //multipleChoiceQuestions.Add(question);
                }

            }


        }

        public void StudentMode()
        {
            Console.WriteLine("Choose Exam Type: 1- Practical Exam, 2- Final Exam");
            int type = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter Exam Level (easy/meduim/hard)  ");
            string level = Console.ReadLine();

            Level qlevel;

            if (level == "easy" || level == "Easy")
                qlevel = Level.easy;
            else if (level == "medium" || level == "Medium")
                qlevel = Level.medium;
            else// if (level == "hard" || level == "Hard")
                qlevel = Level.hard;

            Console.WriteLine("\n---Exam Started---");
            Console.WriteLine("========================\n");


            int sum = 0, score = 0;
            if (type == 1)
            {

                for (int i = 0; i < questions.Count / 2 && questions.Count > 1; i++)
                {
                    if (questions[i].QLevel == qlevel)
                    {
                        questions[i].Display();
                        string answer = Console.ReadLine();
                        if (questions[i].CheckAnswer(answer))
                        {
                            score += questions[i].Marks;
                        }
                        sum += questions[i].Marks;
                    }
                }

                Console.WriteLine($"Your Result = {score}/{sum}");

            }
            else if (type == 2)
            {

                for (int i = 0; i < questions.Count; i++)
                {
                    if (questions[i].QLevel == qlevel)
                    {
                        questions[i].Display();
                        string answer = Console.ReadLine();
                        if (questions[i].CheckAnswer(answer))
                        {
                            score += questions[i].Marks;
                        }
                        sum += questions[i].Marks;
                    }
                }
                Console.WriteLine("\n");
                Console.WriteLine($"\nYour Result = {score}/{sum}\n");

            }

        }
    }
}