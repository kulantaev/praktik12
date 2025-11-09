using System;
using System.Collections.Generic;
using System.Linq;


namespace УправлениеКурсами
{
    public class Курс
    {
        public int IdКурса { get; private set; }
        public string Название { get; set; }
        public string Описание { get; set; }
        public int Кредиты { get; set; }
        private List<Студент> Студенты { get; set; }
        public Преподаватель Преподаватель { get; private set; }
        private List<Задание> Задания { get; set; }

        public Курс(int idКурса, string название, string описание, int кредиты)
        {
            IdКурса = idКурса;
            Название = название;
            Описание = описание;
            Кредиты = кредиты;
            Студенты = new List<Студент>();
            Задания = new List<Задание>();
        }

        public void ДобавитьСтудента(Студент студент)
        {
            if (!Студенты.Contains(студент))
            {
                Студенты.Add(студент);
            }
        }

        public void НазначитьПреподавателя(Преподаватель преподаватель)
        {
            Преподаватель = преподаватель;
        }

        public void ДобавитьЗадание(Задание задание)
        {
            Задания.Add(задание);
        }

        public string ПолучитьИнформациюОКурсе()
        {
            return $"Курс: {Название} (ID: {IdКурса})\n" +
                   $"Описание: {Описание}\n" +
                   $"Кредиты: {Кредиты}\n" +
                   $"Преподаватель: {(Преподаватель != null ? Преподаватель.ПолучитьПолноеИмя() : "Не назначен")}\n" +
                   $"Студентов записано: {Студенты.Count}\n" +
                   $"Заданий: {Задания.Count}";
        }

        public int ПолучитьКоличествоСтудентов()
        {
            return Студенты.Count;
        }

        public List<Задание> ПолучитьЗадания()
        {
            return new List<Задание>(Задания);
        }

        public void ОтобразитьДеталиКурса()
        {
            Console.WriteLine("Делали курса");
            Console.WriteLine(ПолучитьИнформациюОКурсе());
        }
    }
}