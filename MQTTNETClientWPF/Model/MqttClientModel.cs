using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MQTTNETClientWPF.Model
{
    /// <summary>
    /// mqtt客户端模型
    /// </summary>
    public class MqttClientModel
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
        /// <summary>
        /// 客户端Id
        /// </summary>
        public string ClientId { get; set; }

        public MqttClientModel(string ip, string port, string name, string pass,string clientid)
        {
            this.ServerIP = ip;
            this.ServerPort = port;
            this.ServerName = name;
            this.ServerPwd = pass;
            this.ClientId = clientid;
        }
    }
}
