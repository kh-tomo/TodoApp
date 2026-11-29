using TodoApp.ViewModel;

namespace TodoApp.Views;

public partial class TodoDetailPage : ContentPage
{
    public TodoDetailPage()
    {
        InitializeComponent();

        // BindingContextを設定
        BindingContext = new TodoDetailViewModel();
    }
}