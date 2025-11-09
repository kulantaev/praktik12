using System;

namespace УправлениеКурсами
{
    public class Задание
    {
        public int IdЗадания { get; private set; }
        public string Название { get; set; }
        public string Описание { get; set; }
        public DateTime СрокСдачи { get; set; }
        public int МаксимальныйБалл { get; set; }

        public Задание(int idЗадания, string название, string описание, DateTime срокСдачи, int максимальныйБалл)
        {
            IdЗадания = idЗадания;
            Название = название;
            Описание = описание;
            СрокСдачи = срокСдачи;
            МаксимальныйБалл = максимальныйБалл;
        }

        public string ПолучитьДеталиЗадания()
        {
            return $"Задание: {Название} (ID: {IdЗадания})\n" +
                   $"Описание: {Описание}\n" +
                   $"Срок сдачи: {СрокСдачи:dd.MM.yyyy}\n" +
                   $"Максимальный балл: {МаксимальныйБалл}";
        }

        public bool Просрочено()
        {
            return DateTime.Now > СрокСдачи;
        }

        public void ОтобразитьИнформациюОЗадании()
        {
            Console.WriteLine("Информация о задании");
            Console.WriteLine(ПолучитьДеталиЗадания());
            Console.WriteLine($"Статус: {(Просрочено() ? "ПРОСРОЧЕНО" : "В сроке")}");
        }
    }
}