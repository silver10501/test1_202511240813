using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity;
using WpfAppTest1.Views;
using WpfAppTest1.ViewModels;


namespace WpfAppTest1
{
    /// <summary>
    /// アプリケーションの初期化を行うクラスです。
    /// </summary>
    internal class Bootstrapper
    {
        #region field
        /// <summary>
        /// DiContainer
        /// </summary>
        private readonly IUnityContainer _container;
        #endregion

        #region コンストラクタ
        /// <summary>
        /// Bootstrapperのインスタンスを生成します。
        /// </summary>
        public Bootstrapper()
        {
            // DIContainerを生成
            _container = new UnityContainer();
        }
        #endregion

        /// <summary>
        /// アプリケーションを実行します。
        /// </summary>
        public void Run()
        {
            // DIContainerに登録
            RegisterTypes();

            // MainViewを表示
            ShowMainView();
        }

        /// <summary>
        /// DIContainerに登録します。
        /// </summary>
        /// <param name="container"></param>
        private void RegisterTypes()
        {
            // サービスの登録
            _container.RegisterType<IMyService, MyService>();

            // ViewModelの登録
            _container.RegisterType<MainViewModel>();
        }

        /// <summary>
        /// MainViewを表示します。
        /// </summary>
        private void ShowMainView()
        {
            // MainViewを生成して表示
            var mainView = _container.Resolve<MainView>();
            mainView.Show();
        }
    }
}
