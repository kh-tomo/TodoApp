using TodoApp.ViewModel;

namespace TodoApp.Views;

public partial class TodoEditPage : ContentPage
{
    public TodoEditPage()
    {
        InitializeComponent();

        // BindingContextを設定
        BindingContext = new TodoEditViewModel();
    }
}