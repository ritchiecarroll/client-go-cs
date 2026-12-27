namespace go.k8s.io.apimachinery.third_party.forked.golang;

using url = net.url_package;
using strings = strings_package;
using net;

partial class netutil_package {

internal static bool hasPort(@string s) { return strings.LastIndex(s, ":") > strings.LastIndex(s, "]"); }

internal static map<@string, @string> portMap = new map<@string, @string>{
    ["http"] = "80",
    ["https"] = "443",
    ["socks5"] = "1080"
};

public static @string CanonicalAddr(ж<url.URL> Ꮡurl) {
    ref var urlΔ1 = ref Ꮡurl.DerefOrNull();

    @string addr = urlΔ1.Host;
    if (!hasPort(addr)) {
        return addr + ":" + portMap[urlΔ1.Scheme];
    }
    return addr;
}

} // end netutil_package
