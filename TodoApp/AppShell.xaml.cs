namespace TodoApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            //ToDo登録画面
            Routing.RegisterRoute(nameof(Views.TodoAddPage), typeof(Views.TodoAddPage));

            //ToDo詳細画面
            Routing.RegisterRoute(nameof(Views.TodoDetailPage), typeof(Views.TodoDetailPage));

            //ToDo編集画面
            Routing.RegisterRoute(nameof(Views.TodoEditPage), typeof(Views.TodoEditPage));

        }
    }
}
