using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Text.Json;
using System.Windows.Input;
using TodoApp.Model;

namespace TodoApp.ViewModel
{
    internal class TodoListViewModel : BaseViewModel, IQueryAttributable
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
            DetailCommand = new Command<int>(async (id) => await DetailTodoCommand(id));
            EditCommand = new Command<int>(async (id) => await EditTodoCommand(id));
            DeleteCommand = new Command<int>(async (id) => await DeleteTodoCommand(id));
        }

        #region SQLite作成時に削除
        TodoItem? AddTodoItem;
        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("newTodo", out var value)
             && value is TodoItem todo)
            {
                // 一覧に追加
                AddTodoItem = todo;
            }
        }
        #endregion

        public async Task LoadTodoAsync()  
        {
            if (IsBusy)
                return;

            try
            {
                IsBusy = true;
                ErrorMessage = string.Empty;

                #region モックデータを読み込む
                using Stream stream = await FileSystem.OpenAppPackageFileAsync("mock-todos.json");

                List<TodoItem>? items = await JsonSerializer.DeserializeAsync<List<TodoItem>> (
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

                if(AddTodoItem != null)
                {
                    TodoItems.Add(AddTodoItem);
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
        private async Task DetailTodoCommand(int id)
        {
            await Shell.Current.GoToAsync(nameof(Views.TodoDetailPage),
                new Dictionary<string, object>
                {
                    { "Id", id }
                });
        }

        /// <summary>
        /// 選択したToDoの編集画面へ遷移する
        /// </summary>
        private async Task EditTodoCommand(int id)
        {
            await Shell.Current.GoToAsync(
                nameof(Views.TodoEditPage),
                new Dictionary<string, object>
                {
                    { "Id", id }
                }
                );
        }

        /// <summary>
        /// Handles the delete todo command.
        /// </summary>
        private async Task DeleteTodoCommand(int id)
        {
            bool result = await Shell.Current.DisplayAlertAsync("確認", "削除してもよろしいですか？", "いいえ", "はい");
            TodoItem? todo = TodoItems.FirstOrDefault(x => x.Id == id);
            if(todo != null && !result)
            {
                TodoItems.Remove(todo);
            }
        }
    }
}
