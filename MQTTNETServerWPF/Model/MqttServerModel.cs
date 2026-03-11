using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MQTTNETServerWPF.Model
{
    /// <summary>
    /// 服务器实体模型
    /// </summary>
    public class MqttServerModel
    {
        /// <summary>
        /// ip地址
        /// </summary>
        public string ServerIP { get; set; }
        /// <summary>
        /// 端口
        /// </summary>
        public string ServerPort { get; set; }
        /// <summary>
        /// 帐号
        /// </summary>
        public string ServerName { get; set; }
        /// <summary>
        /// 密码
        /// </summary>
        public string ServerPwd { get; set; }

        public MqttServerModel(string ip,string port,string name,string pass)
        {
            this.ServerIP = ip;
            this.ServerPort = port;
            this.ServerName = name;
            this.ServerPwd = pass;
        }
    }
}
