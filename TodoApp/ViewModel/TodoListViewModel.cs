using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;
using TodoApp.Model;

namespace TodoApp.ViewModel
{
    internal class TodoListViewModel : BaseViewModel
    {
        /// <summary>
        /// ToDo一覧
        /// </summary>
        public ObservableCollection<TodoItem> TodoItems { get; } = new();

        //Commandの定義
        public ICommand AddCommand { get; }
        public ICommand DetailCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }

        public TodoListViewModel()
        {
            TodoItems = new ObservableCollection<TodoItem>();
            //Commandの初期化
            AddCommand = new Command(async () => await AddTodoCommand());
            DetailCommand = new Command(async () => await DetailTodoCommand());
            EditCommand = new Command(async () => await EditTodoCommand());
            DeleteCommand = new Command(DeleteTodoCommand);
        }

        /// <summary>
        /// 登録画面へ遷移する
        /// </summary>
        private async Task AddTodoCommand()
        {
            await Shell.Current.GoToAsync(nameof(Views.TodoAddPage));

        }

        /// <summary>
        /// 選択したToDoの詳細画面へ遷移する
        /// </summary>
        private async Task DetailTodoCommand()
        {
            Console.WriteLine("🍎");
            await Shell.Current.GoToAsync(nameof(Views.TodoDetailPage));
        }

        /// <summary>
        /// 選択したToDoの編集画面へ遷移する
        /// </summary>
        private async Task EditTodoCommand()
        {
            Console.WriteLine("🍎");
            await Shell.Current.GoToAsync(nameof(Views.TodoEditPage));
        }

        /// <summary>
        /// Handles the delete todo command.
        /// </summary>
        private void DeleteTodoCommand()
        {
            Console.WriteLine("Delete button clicked");
        }
    }
}
