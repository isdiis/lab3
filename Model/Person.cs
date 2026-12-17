using System;
using lab3.ViewModel; // Подключаем ViewModel для доступа к списку должностей при конвертации

namespace lab3.Model // Пространство имен моделей проекта
{
    public class Person // Класс модели сотрудника для хранения в JSON
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime Birthday { get; set; }

        // Навигационное свойство для связи с должностью
        public virtual Role Role { get; set; }
    }
}
