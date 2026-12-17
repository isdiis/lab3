using lab3.Helper;
using lab3.Model;
using lab3.ViewModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    public partial class WindowEmployee : Window
    {
        public WindowEmployee()
        {
            InitializeComponent();
            // Связываем представление (View) с моделью представления (PersonViewModel).
            // Вся логика списка и кнопок теперь берётся из объекта PersonViewModel
            DataContext = new PersonViewModel();
        }
    }
}