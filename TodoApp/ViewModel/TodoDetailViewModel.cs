using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Windows.Input;
using TodoApp.Model;

namespace TodoApp.ViewModel
{
    internal class TodoDetailViewModel:BaseViewModel, IQueryAttributable
    {
        private TodoItem? _todo;
        public TodoItem? Todo
        {
            get => _todo;
            set
            {
                if (_todo == value)
                    return;

                _todo = value;
                OnPropertyChanged(nameof(Todo));
            }
        }

        private int SelectedId { get; set; }

        //Commandの定義
        public ICommand LoadTodoCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand BackCommand { get; }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
           if(query.TryGetValue("Id", out var value))
            {
                SelectedId = Convert.ToInt32(value);
                LoadTodoCommand.Execute(SelectedId);
            }
        }

        public TodoDetailViewModel()
        {
            //Commandの初期化
            LoadTodoCommand = new Command<int>(async (id) => await LoadTodoAsync(id));
            EditCommand = new Command(async () => await EditTodoAsync(SelectedId));
            BackCommand = new Command(async () => await CancelAsync());
        }

        /// <summary>
        /// Todo詳細を取得
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        private async Task LoadTodoAsync(int id)
        {
            if (IsBusy)
                return;

            try
            {
                IsBusy = true;
                ErrorMessage = string.Empty;

                #region モックデータを読み込む
                using Stream stream = await FileSystem.OpenAppPackageFileAsync("mock-todos.json");

                List<TodoItem>? items = await JsonSerializer.DeserializeAsync<List<TodoItem>>(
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

                Todo = items!.FirstOrDefault(x => x.Id == id);
                
            }
            catch (Exception ex)
            {
                ErrorMessage = "ToDoの取得に失敗しました。" + ex.Message;
                Console.WriteLine(ErrorMessage);
            }
            finally
            {
                IsBusy = false;
            }
        }

        /// <summary>
        /// 編集画面へ遷移する
        /// </summary>
        /// <returns></returns>
        private async Task EditTodoAsync(int id)
        {
            Console.WriteLine("編集画面へ遷移する");
            await Shell.Current.GoToAsync(
                nameof(Views.TodoEditPage),
                new Dictionary<string, object>
                {
                    { "Id", id }
                }
                );
        }

        /// <summary>
        /// 一覧画面へ戻る
        /// </summary>
        /// <returns></returns>
        private async Task CancelAsync()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
