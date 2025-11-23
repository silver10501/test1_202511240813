using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfAppTest1
{
    #region Public Methods
    /// <summary>
    /// サービス管理クラスのインターフェースです。
    /// </summary>
    public interface IMyService
    {
        /// <summary>
        /// メッセージを取得します。
        /// </summary>
        /// <returns>メッセージを返します。</returns>
        string GetMessage();
    }
    #endregion
}
