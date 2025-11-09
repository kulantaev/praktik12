using System;
using System.Collections.Generic;

namespace УправлениеКурсами
{
    public class Студент : Человек
    {
        public int СтуденческийId { get; private set; }
        public DateTime ДатаЗачисления { get; private set; }
        private List<Курс> ЗаписанныеКурсы { get; set; }

        public Студент(string имя, string фамилия, string email, int студенческийId)
            : base(имя, фамилия, email)
        {
            СтуденческийId = студенческийId;
            ДатаЗачисления = DateTime.Now;
            ЗаписанныеКурсы = new List<Курс>();
        }

        public void ЗаписатьсяНаКурс(Курс курс)
        {
            if (!ЗаписанныеКурсы.Contains(курс))
            {
                ЗаписанныеКурсы.Add(курс);
                курс.ДобавитьСтудента(this);
                Console.WriteLine($"{ПолучитьПолноеИмя()} записался на курс: {курс.Название}");
            }
        }

        public List<Курс> ПолучитьЗаписанныеКурсы()
        {
            return new List<Курс>(ЗаписанныеКурсы);
        }

        public override void ОтобразитьИнформацию()
        {
            base.ОтобразитьИнформацию();
            Console.WriteLine($"Студенческий ID: {СтуденческийId}");
            Console.WriteLine($"Дата зачисления: {ДатаЗачисления:dd.MM.yyyy}");
            Console.WriteLine($"Количество записанных курсов: {ЗаписанныеКурсы.Count}");
        }

        public void ОтобразитьИнформациюОСтуденте()
        {
            Console.WriteLine("Информация о студенте");
            ОтобразитьИнформацию();
        }
    }
}