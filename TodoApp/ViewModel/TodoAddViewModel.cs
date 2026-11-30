using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using TodoApp.Model;

namespace TodoApp.ViewModel
{
    internal class TodoAddViewModel : BaseViewModel
    {
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; } = null;

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public TodoAddViewModel()
        {
            SaveCommand = new Command(async () => await SaveAsync());
            CancelCommand = new Command(async () => await CancelAsync());
        }

        /// <summary>
        /// Validates that the todo title is not empty.
        /// </summary>
        /// <returns><see langword="true"/> if the title is valid; otherwise, <see langword="false"/>.</returns>

        private async Task<bool> Validate()
        {
            if(string.IsNullOrWhiteSpace(Title))
            {
                ErrorMessage = "タイトルは必須です。";
                await Shell.Current.DisplayAlertAsync("エラー", ErrorMessage, "OK");
                return false;
            }
            ErrorMessage = string.Empty;
            return true;
        }

        /// <summary>
        /// ToDo登録
        /// </summary>
        private async Task SaveAsync()
        {
            if (IsBusy)
                return;
            if(!await Validate())
                return;
            try
            {
                IsBusy = true;
                var todo = new TodoItem
                {
                    Title = Title,
                    Description = Description,
                    DueDate = DueDate,
                    IsCompleted = false,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now,
                };

                await Shell.Current.GoToAsync("..",
                    //下記はSQLite導入時削除
                    new Dictionary<string, object>
                {
                    { "newTodo", todo }
                }); 
            }
            catch(Exception ex)
            {
                ErrorMessage = "ToDoの登録に失敗しました。";
                System.Diagnostics.Debug.WriteLine(ErrorMessage + ex.Message);
            }
            finally
            {
                IsBusy = false;
            }

        }

        /// <summary>
        /// 編集をキャンセル
        /// </summary>
        private async Task CancelAsync()
        {
            await Shell.Current.GoToAsync("..");

        }
    }
}
