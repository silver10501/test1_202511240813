using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfAppTest1.Models;
using System.Data.SQLite;

namespace WpfApp1.Services
{
    /// <summary>
    /// データベースの操作をするクラスです。
    /// </summary>
    public class DatabaseService
    {
        #region Fields
        /// <summary>
        /// データベースコネクションの文字列
        /// </summary>
        private string _connectionString;
        #endregion

        #region Constructor
        /// <summary>
        /// DatabaseServiceのインスタンスを生成します。
        /// </summary>
        /// <param name="dbPath">[in]データベースのパス</param>
        public DatabaseService(string dbPath)
        {
            _connectionString = $"Data Source={dbPath};Version=3;";
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// ユーザーデータのリストを取得します。
        /// </summary>
        /// <returns>ユーザーデータのリストを返します。</returns>
        public List<User> GetUsers()
        {
            // ユーザーデータのリストを初期化
            var users = new List<User>();

            // DBのコネクションを生成
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();

                // sqlを作成
                string sql = "SELECT id, name, email FROM users";

                // SQLiteCommandを生成
                using (var cmd = new SQLiteCommand(sql, conn))
                // SQLiteDataReaderを生成
                using (var reader = cmd.ExecuteReader())
                {
                    // DBを1行ずつ読み込み
                    while (reader.Read())
                    {
                        // ユーザーデータリストにデータを追加
                        users.Add(new User
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Email = reader.GetString(2)
                        });
                    }
                }
                return users;
            }
        }
        #endregion
    }
}
