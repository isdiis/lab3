using lab3.Model;
using lab3.ViewModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace lab3.Helper
{
    public class FindRole  // Класс-предикат для поиска должности
    {
        int id; // Искомый код должности
        public FindRole(int id) // Конструктор принимает нужный Id
        {
            this.id = id; // Сохраняем Id
        }
        public bool RolePredicate(Role role) // Метод-условие для поиска в List.Find()
        {
            return role.Id == id; // Возвращает true, если код текущей должности совпадает с искомым
        }
    }
}
