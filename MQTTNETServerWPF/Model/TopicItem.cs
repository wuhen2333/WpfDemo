using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MQTTNETServerWPF.Model
{
    /// <summary>
    /// 主题实体类
    /// </summary>
    public class TopicItem
    {
        /// <summary>
        /// 主题名称
        /// </summary>
        public string Topic { get; set; }
        /// <summary>
        /// 主题数量
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// 客户端集合
        /// </summary>
        public List<string> Clients { get; set; } = new List<string>();
    }
}
