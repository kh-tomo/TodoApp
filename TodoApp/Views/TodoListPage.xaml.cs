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

    }
    protected override void OnAppearing()
    {
        base.OnAppearing();

        if(BindingContext is TodoListViewModel viewModel)
        {
            // ToDo一覧を読み込む
            viewModel.LoadTodosCommand.Execute(null);
        }
    }
}