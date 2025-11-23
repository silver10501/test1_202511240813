using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace WpfAppTest1
{
    /// <summary>
    /// App.xaml の相互作用ロジック
    /// </summary>
    public partial class App : Application
    {
        /// <summary>
        /// Bootstrapperを生成して実行します。
        /// </summary>
        /// <param name="e">[in]System.Windows.StartupEventArgs</param>
        protected override void OnStartup(StartupEventArgs e)
        {
            // 基底クラスでSystem.Windows.Application.Startupイベントを発生
            base.OnStartup(e);

            // Bootstrapperを生成して実行
            var bootstrapper = new Bootstrapper();
            bootstrapper.Run();
        }
    }
}
