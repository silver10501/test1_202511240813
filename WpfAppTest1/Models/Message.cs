using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.Models
{
    /// <summary>
    /// MessageテーブルのModelクラスです。
    /// </summary>
    public class Message
    {
        #region Properties
        /// <summary>
        /// MessageID
        /// </summary>
        public int MessageID { get; set; }

        /// <summary>
        /// Sender
        /// </summary>
        public string Sender { get; set; }

        /// <summary>
        /// Content
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// CreatAt
        /// </summary>
        public DateTime CreatedAt { get; set; }
        #endregion

    }
}
