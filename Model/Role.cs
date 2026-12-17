using System;
using System.Collections.Generic;
using System.ComponentModel;  // Пространство имен для интерфейса INotifyPropertyChanged
using System.Runtime.CompilerServices;// Пространство имен для атрибута CallerMemberName
using System.Text;

namespace lab3.Model // Пространство имен моделей проекта
{
    public class Role
    {
        public int Id { get; set; }
        public string NameRole { get; set; }

        public Role()
        {
            this.Persons = new HashSet<Person>();
        }

        // Связь с таблицей сотрудников
        public virtual ICollection<Person> Persons { get; set; }
    }
}