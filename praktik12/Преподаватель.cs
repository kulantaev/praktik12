using System;
using System.Collections.Generic;


namespace УправлениеКурсами
{
    public class Преподаватель : Человек
    {
        public string Кафедра { get; set; }
        private List<Курс> ПреподаваемыеКурсы { get; set; }

        public Преподаватель(string имя, string фамилия, string email, string кафедра)
            : base(имя, фамилия, email)
        {
            Кафедра = кафедра;
            ПреподаваемыеКурсы = new List<Курс>();
        }

        public void НазначитьНаКурс(Курс курс)
        {
            if (!ПреподаваемыеКурсы.Contains(курс))
            {
                ПреподаваемыеКурсы.Add(курс);
                курс.НазначитьПреподавателя(this);
                Console.WriteLine($"{ПолучитьПолноеИмя()} назначен на курс: {курс.Название}");
            }
        }

        public List<Курс> ПолучитьПреподаваемыеКурсы()
        {
            return new List<Курс>(ПреподаваемыеКурсы);
        }

        public override void ОтобразитьИнформацию()
        {
            base.ОтобразитьИнформацию();
            Console.WriteLine($"Кафедра: {Кафедра}");
            Console.WriteLine($"Количество преподаваемых курсов: {ПреподаваемыеКурсы.Count}");
        }

        public void ОтобразитьИнформациюОПреподавателе()
        {
            Console.WriteLine("Информация о преподавателе");
            ОтобразитьИнформацию();
        }
    }
}