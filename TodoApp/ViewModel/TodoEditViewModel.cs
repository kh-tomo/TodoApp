using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Windows.Input;
using TodoApp.Model;

namespace TodoApp.ViewModel
{
    internal class TodoEditViewModel : BaseViewModel, IQueryAttributable
    {
        public int Id { get; set; }
        private string _title;
        public string Title
        {
            get => _title;
            set
            {
                if (_title == value)
                    return;

                _title = value;
                OnPropertyChanged(nameof(Title));
            }
        }
        private string? _description;
        public string? Description
        {
            get => _description;
            set
            {
                if (_description == value)
                    return;

                _description = value;
                OnPropertyChanged(nameof(Description));
            }
        }
        public DateTime? _dueData;
        public DateTime? DueDate
        {
            get => _dueData;
            set
            {
                if (_dueData == value)
                    return;

                _dueData = value;
                OnPropertyChanged(nameof(DueDate));
            }
        }
        public bool HasDueDate => DueDate.HasValue;
        public bool IsCompleted { get; set; }

        //Commandの定義
        public ICommand LoadTodoCommand { get; }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("Id", out var value))
            {
                int id = Convert.ToInt32(value);
                LoadTodoCommand.Execute(id);
            }
        }

        public TodoEditViewModel()
        {
            //Commandの初期化
            LoadTodoCommand = new Command<int>(async (id) => await LoadTodoAsync(id));
        }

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

                TodoItem? todo = items.FirstOrDefault(x => x.Id == id);
                Id = todo?.Id ?? 0;
                Title = todo!.Title;
                Description = todo?.Description;
                DueDate = todo?.DueDate;
                IsCompleted = todo?.IsCompleted ?? false;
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
    }
}
