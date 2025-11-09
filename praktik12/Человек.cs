using System;

namespace УправлениеКурсами
{
    public abstract class Человек
    {
        protected string Имя { get; set; }
        protected string Фамилия { get; set; }
        protected string Email { get; set; }

        protected Человек(string имя, string фамилия, string email)
        {
            Имя = имя;
            Фамилия = фамилия;
            Email = email;
        }

        public string ПолучитьПолноеИмя()
        {
            return $"{Имя} {Фамилия}";
        }

        public virtual void ОтобразитьИнформацию()
        {
            Console.WriteLine($"Имя: {ПолучитьПолноеИмя()}");
            Console.WriteLine($"Email: {Email}");
        }
    }
}