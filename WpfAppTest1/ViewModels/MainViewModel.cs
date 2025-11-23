using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp1.Models;
using WpfApp1.Services;
using WpfAppTest1.Models;

namespace WpfAppTest1.ViewModels
{
    /// <summary>
    /// MainViewのViewModelです。
    /// </summary>
    public class MainViewModel
    {
        #region fields
        /// <summary>
        /// サービス管理クラス
        /// </summary>
        private readonly IMyService _service;
        #endregion

        #region Property
        /// <summary>
        /// メッセージ
        /// </summary>
        public string Message => _service.GetMessage();

        /// <summary>
        /// 表示用ユーザーデータリスト
        /// </summary>
        public ObservableCollection<User> Users { get; set; }
        #endregion

        #region Constructor
        /// <summary>
        /// MainViewModelのコンストラクタ
        /// </summary>
        /// <param name="service">[in]サービス管理クラス</param>
        public MainViewModel(IMyService service)
        {
            _service = service;

            // 表示用データを読み込み
            LoadData();
        }

        /// <summary>
        /// デザイン用のMainViewModelのコンストラクタ
        /// </summary>
        public MainViewModel()
        {
        }
        #endregion

        #region Private Methods
        /// <summary>
        /// 表示用データを読み込みます。
        /// </summary>
        private void LoadData()
        {
            // 表示用ユーザーデータリストを初期化
            Users = new ObservableCollection<User>();

            // DBのパスを作成
            string dbPath = Constants.DbPath;

            // Userデータリストを取得
            var dbService = new DatabaseService(dbPath);
            var users = dbService.GetUsers();

            // 表示用ユーザーデータリストにデータを追加
            foreach (var user in users)
            {
                Users.Add(user);
            }
        }
        #endregion
    }
}
