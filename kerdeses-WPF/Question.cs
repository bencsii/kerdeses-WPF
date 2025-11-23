using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kerdeses_WPF
{
    internal class QuestionClass
    {
        string question;
        string answer;
        string correctAnswer;


        public string Question { get => question;}
        public string Answer { get => answer;}
        public string CorrectAnswer { get => correctAnswer;}

        public QuestionClass(string question, string answer, string correctAnswer)
        {
            this.question = question;
            this.answer = answer;
            this.correctAnswer = correctAnswer;
        }

        public override string ToString()
        {
            return $"{this.question},{this.answer},{this.correctAnswer}";
        }


    }



}
