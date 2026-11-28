using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;

namespace TodoApp.ViewModel
{
    internal class BaseViewModel : ObservableObject
    {
        /// <summary>
        /// 処理中状態
        /// </summary>
        private bool IsBusy = false;

        /// <summary>
        /// エラーメッセージ
        /// </summary>
        private string ErrorMessage = string.Empty;

    }
}
