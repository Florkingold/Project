namespace Kurs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //            Course first = new Course("Become a millionaire for Hamsters", 120); як альтернатива тому що нижче, припустімо, якщо ці курси мають бути десь окрім ліста
            //            Course second = new Course("Make AI do all your work", 60);

            //            List<Course> courses = new List<Course>()
            //{
            //    first,
            //    second
            //};


            //List<Course> courses = new List<Course>() з появою онлайн курсів не працюватиме бо ті мають додатковий параметер 

            //{ new Course("Bacame a millioner for Humsters", 120),
            //  new Course("Make AI do all your work", 60),
            //  new Course("Cryptotrade for poor", 1200, "Zoom")

            //         };

            List<Course> courses = new List<Course>();//тут ми створили порожній сисок і пододавали вказуючи об*єкти якого класу і так, онлайнкурс це теж курс бо він нащадок

            
            courses.Add(new Course("Bacame a millioner for Humsters", 120));
            courses.Add(new Course("Make AI do all your work", 90));

            
            courses.Add(new OnlineCourse("Cryptotrade for poor", 90, "Zoom"));
            courses.Add(new OnlineCourse("Infogipsism and snake oil", 2000, "Coursera"));
            foreach (var c in courses)
            {
               // усі курси це курси, том у ніяких іф виводжу усі
                    Console.WriteLine(c);
            }
            Console.WriteLine("**********");


            foreach (var c in courses)
            {
                if (c is OnlineCourse) // не всі курси онлайн виведуться тільки онлайн
                    Console.WriteLine(c);//могла б через меню зробити, але це практична невелика, не захотіла дописувати ду вайл світч і т д
            }
        }
    }
}
