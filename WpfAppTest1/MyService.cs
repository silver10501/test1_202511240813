using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfAppTest1
{
    /// <summary>
    /// サービス管理クラスです。
    /// </summary>
    public class MyService : IMyService
    {
        #region Public Methods
        /// <summary>
        /// メッセージを取得します。
        /// </summary>
        /// <returns>メッセージを返します。</returns>
        public string GetMessage() => "Hello from Unity!";
        #endregion
    }
}
