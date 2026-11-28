using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Text.Json;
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
        public ICommand LoadTodosCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand DetailCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }

        public TodoListViewModel()
        {
            TodoItems = new ObservableCollection<TodoItem>();
            //Commandの初期化
            LoadTodosCommand = new Command(async () => await LoadTodoAsync());
            AddCommand = new Command(async () => await AddTodoCommand());
            DetailCommand = new Command(async () => await DetailTodoCommand());
            EditCommand = new Command(async () => await EditTodoCommand());
            DeleteCommand = new Command(DeleteTodoCommand);
        }

        private async Task LoadTodoAsync()  
        {
            if (IsBusy)
                return;

            try
            {
                IsBusy = true;
                ErrorMessage = string.Empty;

                #region モックデータを読み込む
                using Stream stream = await FileSystem.OpenAppPackageFileAsync("mock-todos.json");

                List<TodoItem> items = await JsonSerializer.DeserializeAsync<List<TodoItem>>(
                    stream,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                #endregion

                if (items == null)
                {
                    return;
                }

                TodoItems.Clear();

                foreach (var item in items)
                {
                    TodoItems.Add(item);
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "ToDo一覧の取得に失敗しました。" + ex.Message;
                Console.WriteLine(ErrorMessage);
            }
            finally
            {
                IsBusy = false;
            }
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
            await Shell.Current.GoToAsync(nameof(Views.TodoDetailPage));
        }

        /// <summary>
        /// 選択したToDoの編集画面へ遷移する
        /// </summary>
        private async Task EditTodoCommand()
        {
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
