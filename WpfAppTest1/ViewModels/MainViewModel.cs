using NLog;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using WpfApp1.Commands;
using WpfApp1.Models;
using WpfApp1.Services;
using WpfAppTest1.Models;
using System.Runtime.CompilerServices;


namespace WpfAppTest1.ViewModels
{
    /// <summary>
    /// MainViewのViewModelです。
    /// </summary>
    public class MainViewModel : INotifyPropertyChanged
    {
        #region Fields
        /// <summary>
        /// サービス管理クラス
        /// </summary>
        private readonly IMyService _service;

        /// <summary>
        /// NLogライブラリのLoggerクラス
        /// </summary>
        private static readonly Logger _logger = LogManager.GetCurrentClassLogger();

        /// <summary>
        /// PropertyChangedEventHandler
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;
        #endregion

        #region Property
        /// <summary>
        /// メッセージ
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 表示用ユーザーデータリスト
        /// </summary>
        public ObservableCollection<User> Users
        {
            get => _users;
            set
            {
                if (_users != value)
                {
                    _users = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// Usersの実体
        /// </summary>
        private ObservableCollection<User> _users;
        #endregion

        #region Constructor
        /// <summary>
        /// MainViewModelのコンストラクタ
        /// </summary>
        /// <param name="service">[in]サービス管理クラス</param>
        public MainViewModel(IMyService service)
        {
            _service = service;

            // テスト1コマンドを生成
            Test1Command = new Test1Command(_ => LoadData(), _ => true);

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

        #region Commands
        /// <summary>
        /// テスト1コマンド
        /// </summary>
        public ICommand Test1Command { get; }
        #endregion

        #region Private Methods
        /// <summary>
        /// 表示用データを読み込みます。
        /// </summary>
        private void LoadData()
        {
            _logger.Info("start");

            // DBのパスを作成
            string dbPath = Constants.DbPath;
            // データベース操作クラスを生成
            var dbService = new DatabaseService(dbPath);

            // メッセージリストを取得
            var messages = dbService.GetMessages();
            // 先頭のメッセージを取得
            Message = messages
                .Select(m => m.Content)
                .FirstOrDefault();

            // 表示用ユーザーデータリストを初期化
            Users = new ObservableCollection<User>();

            // Userデータリストを取得
            var users = dbService.GetUsers();

            // 表示用ユーザーデータリストにデータを追加
            foreach (var user in users)
            {
                Users.Add(user);
            }

            _logger.Info("end");
        }

        /// <summary>
        /// PropertyChangedイベントを送信。
        /// <para>
        /// PropertyChangedはxamlのBindingでイベントが登録されるから、起動時にはnullでエラーになるから
        /// null条件演算子で、nullでない場合にイベントを発火する。
        /// </para>
        /// </summary>
        /// <param name="propertyName">[in]プロパティ名</param>
        private void OnPropertyChanged([CallerMemberName] string propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        #endregion
    }
}
