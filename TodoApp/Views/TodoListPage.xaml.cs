using Microsoft.VisualBasic;
using System.Diagnostics;
using TodoApp.Model;
using TodoApp.ViewModel;

namespace TodoApp.Views;

public partial class TodoListPage : ContentPage
{
    public TodoListPage()
	{
		InitializeComponent();

        // BindingContextを設定
        BindingContext = new TodoListViewModel();

        // ダミーデータの設定
        cvTodoList.ItemsSource = new List<TodoItem>
		{
			new TodoItem { Id = 1, Title = "買い物", Description = "牛乳とパンを買う", DueDate = DateTime.Now.AddDays(1), IsCompleted = false },
			new TodoItem { Id = 2, Title = "掃除", IsCompleted = false },
			new TodoItem { Id = 3, Title = "勉強", Description = "プログラミングの勉強をする", DueDate = DateTime.Now.AddDays(3), IsCompleted = false },
		};
    }
}