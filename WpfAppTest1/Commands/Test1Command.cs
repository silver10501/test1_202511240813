using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace WpfApp1.Commands
{
    /// <summary>
    /// Test1コマンドを定義するクラスです。
    /// </summary>
    public class Test1Command : ICommand
    {
        #region Properties
        /// <summary>
        /// コマンド実行時の処理
        /// </summary>
        private readonly Action<object> _execute;

        /// <summary>
        /// コマンドが実行できるかどうか
        /// </summary>
        private readonly Predicate<object> _canExecute;
        #endregion

        #region Events
        /// <summary>
        /// コマンドが実行可能か
        /// </summary>
        public event EventHandler CanExecuteChanged;
        #endregion

        #region Constructor
        /// <summary>
        /// Test1Commandのインスタンスを生成します。
        /// </summary>
        /// <param name="execute">[in]コマンド実行時の処理</param>
        /// <param name="canExecute">[in]コマンドが実行できるかどうか</param>
        public Test1Command(Action<object> execute, Predicate<object> canExecute)
        {
            _execute = execute;
            _canExecute = canExecute;
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// コマンドが実行できるかどうかを判定します。
        /// </summary>
        /// <param name="parameter">[in]引数は使用しない</param>
        /// <returns>true:実行可能 false:実行不可</returns>
        public bool CanExecute(object parameter) => _canExecute.Invoke(parameter);

        /// <summary>
        /// コマンドを実行します。
        /// </summary>
        /// <param name="parameter">[in]引数は使用しない</param>
        public void Execute(object parameter) => _execute(parameter);

        /// <summary>
        /// コマンドが実行可能かどうかを更新します。
        /// </summary>
        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
        #endregion
    }
}
