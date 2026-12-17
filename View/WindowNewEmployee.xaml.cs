using lab3.ViewModel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace lab3.View
{
    public partial class WindowNewEmployee : Window
    {
        // Конструктор диалогового окна: срабатывает в момент открытия окна добавления/редактирования
        public WindowNewEmployee()
        {
            InitializeComponent(); // Загружаем и отрисовываем все элементы из XAML-разметки
            // Загружаем список должностей из БД в выпадающий список
            CbRole.ItemsSource = new RoleViewModel().ListRole;
        }

        // Обработчик нажатия на кнопку "Сохранить"
        private void BtSave_Click(object sender, RoutedEventArgs e)
        {
            // Устанавливаем результат диалогового окна в true.
            // Эта команда автоматически закрывает модальное окно и сигнализирует вызывающей команде (AddPerson/EditPerson),
            // что пользователь подтвердил ввод данных (а не нажал "Отменить" или крестик)
            DialogResult = true;
        }
    }
}
