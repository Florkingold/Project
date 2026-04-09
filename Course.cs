using System;
using System.Collections.Generic;
using System.Text;

namespace Kurs
{
    internal class Course
    {
        protected string Name = "None";
        protected int Duration = 0;//я візьму одну одиницю виміру хвилини, бо якщо хвилини-години це дві змінні, які треба переводити. В універі частіше кажуть "пара триває 120  хвилин" а не 2 години

        public Course(string name, int duration)//ну нам же треба буде перевірити, що я тут понаписувала, а для цього створити об*єкт, до того ж я сама згадала без підглядань як писати конструктор
        {
            Name = name;
            Duration = duration;
        }
        public override string ToString()
        {
            return $"Course: {Name}, Duration: {Duration} minutes";//наскільки я зрозуміла, переписати ту стрінг ось так щоб виводин інформацію, сподіваюся, правильно, у що ще його переписати не знаю
        }
    }

    internal class OnlineCourse :Course 
    {
        protected string Platform = "None";
        public OnlineCourse(string name, int duration, string platform)
           : base(name, duration) // він отримав від мейну стрінг інт стрінг перші два визначів через бейз узяв метод предка, третій у фігурних дужках це його метод сам визначив
        {
            Platform = platform;
        }
        public override string ToString()
        {
            return base.ToString() + $", Platform: {Platform}";//якщо так можна берему базу ту стрінг і ЩЕ РАЗ його переписуємо додаючи інформацію про платформу, це я не сама, мені допоміг знайомий з цим пунктом це переписати вже переписане надто складно для мене
        }
        public override bool Equals(object obj)
        {
            // не нульові і не одного типа
            if (obj == null || GetType() != obj.GetType())
                return false;

            OnlineCourse other = (OnlineCourse)obj;

            // інший онлайн курс рівний обєкту порівнюємо за критеріями нижче
            return Name == other.Name &&
                   Duration == other.Duration &&
                   Platform == other.Platform;
        }

        public override int GetHashCode()
        {
            // з хешкодом теж намагався пояснити друг, я його потім окремо перечитаю що це і як використовувати
            return HashCode.Combine(Name, Duration, Platform);
        }

    }


}
