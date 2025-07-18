using System.Collections.Generic;
using Newtonsoft.Json;

namespace VlessVPN.Models
{
    public class VlessConfig
    {
        [JsonProperty("log")]
        public LogConfig Log { get; set; } = new LogConfig();

        [JsonProperty("inbounds")]
        public List<InboundConfig> Inbounds { get; set; } = new List<InboundConfig>();

        [JsonProperty("outbounds")]
        public List<OutboundConfig> Outbounds { get; set; } = new List<OutboundConfig>();

        [JsonProperty("routing")]
        public RoutingConfig Routing { get; set; } = new RoutingConfig();
    }

    public class LogConfig
    {
        [JsonProperty("loglevel")]
        public string LogLevel { get; set; } = "warning";

        [JsonProperty("access")]
        public string Access { get; set; } = "";

        [JsonProperty("error")]
        public string Error { get; set; } = "";
    }

    public class InboundConfig
    {
        [JsonProperty("port")]
        public int Port { get; set; }

        [JsonProperty("protocol")]
        public string Protocol { get; set; } = "socks";

        [JsonProperty("settings")]
        public InboundSettings Settings { get; set; } = new InboundSettings();

        [JsonProperty("streamSettings")]
        public StreamSettings StreamSettings { get; set; } = new StreamSettings();
    }

    public class InboundSettings
    {
        [JsonProperty("auth")]
        public string Auth { get; set; } = "noauth";

        [JsonProperty("udp")]
        public bool Udp { get; set; } = true;

        [JsonProperty("ip")]
        public string Ip { get; set; } = "127.0.0.1";
    }

    public class OutboundConfig
    {
        [JsonProperty("protocol")]
        public string Protocol { get; set; } = "vless";

        [JsonProperty("settings")]
        public OutboundSettings Settings { get; set; } = new OutboundSettings();

        [JsonProperty("streamSettings")]
        public StreamSettings StreamSettings { get; set; } = new StreamSettings();

        [JsonProperty("tag")]
        public string Tag { get; set; } = "";
    }

    public class OutboundSettings
    {
        [JsonProperty("vnext")]
        public List<VNextConfig> VNext { get; set; } = new List<VNextConfig>();
    }

    public class VNextConfig
    {
        [JsonProperty("address")]
        public string Address { get; set; } = "";

        [JsonProperty("port")]
        public int Port { get; set; }

        [JsonProperty("users")]
        public List<UserConfig> Users { get; set; } = new List<UserConfig>();
    }

    public class UserConfig
    {
        [JsonProperty("id")]
        public string Id { get; set; } = "";

        [JsonProperty("encryption")]
        public string Encryption { get; set; } = "none";

        [JsonProperty("flow")]
        public string Flow { get; set; } = "";
    }

    public class StreamSettings
    {
        [JsonProperty("network")]
        public string Network { get; set; } = "tcp";

        [JsonProperty("security")]
        public string Security { get; set; } = "none";

        [JsonProperty("tlsSettings")]
        public TlsSettings TlsSettings { get; set; } = new TlsSettings();

        [JsonProperty("wsSettings")]
        public WsSettings WsSettings { get; set; } = new WsSettings();

        [JsonProperty("httpSettings")]
        public HttpSettings HttpSettings { get; set; } = new HttpSettings();
    }

    public class TlsSettings
    {
        [JsonProperty("allowInsecure")]
        public bool AllowInsecure { get; set; } = false;

        [JsonProperty("serverName")]
        public string ServerName { get; set; } = "";

        [JsonProperty("alpn")]
        public List<string> Alpn { get; set; } = new List<string>();
    }

    public class WsSettings
    {
        [JsonProperty("path")]
        public string Path { get; set; } = "";

        [JsonProperty("headers")]
        public Dictionary<string, string> Headers { get; set; } = new Dictionary<string, string>();
    }

    public class HttpSettings
    {
        [JsonProperty("host")]
        public List<string> Host { get; set; } = new List<string>();

        [JsonProperty("path")]
        public string Path { get; set; } = "";
    }

    public class RoutingConfig
    {
        [JsonProperty("domainStrategy")]
        public string DomainStrategy { get; set; } = "AsIs";

        [JsonProperty("rules")]
        public List<RoutingRule> Rules { get; set; } = new List<RoutingRule>();
    }

    public class RoutingRule
    {
        [JsonProperty("type")]
        public string Type { get; set; } = "field";

        [JsonProperty("domain")]
        public List<string> Domain { get; set; } = new List<string>();

        [JsonProperty("ip")]
        public List<string> Ip { get; set; } = new List<string>();

        [JsonProperty("outboundTag")]
        public string OutboundTag { get; set; } = "";
    }
}