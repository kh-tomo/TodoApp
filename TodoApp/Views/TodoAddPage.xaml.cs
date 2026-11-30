using TodoApp.ViewModel;

namespace TodoApp.Views;

public partial class TodoAddPage : ContentPage
{
    public TodoAddPage()
    {
        InitializeComponent();
        // BindingContextを設定
        BindingContext = new TodoAddViewModel();
    }
}