/*
Copyright 2020 The Kubernetes Authors.

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

namespace go.k8s.io.utils;

using fmt = fmt_package;
using net = go.net_package;
using strconv = strconv_package;
using strings = strings_package;
using go;

partial class net_package {

partial struct Protocol /*@string*/;

public static readonly Protocol TCP = "TCP"u8;
public static readonly Protocol UDP = "UDP"u8;

partial struct LocalPort {
    public @string Description;
    public @string IP;
    public IPFamily IPFamily;
    public nint Port;
    public Protocol Protocol;
}

public static partial (ж<LocalPort>, error) NewLocalPort(@string desc, @string ip, IPFamily ipFamily, nint port, Protocol protocol) {
    if (protocol != TCP && protocol != UDP) {
        return (default, fmt.Errorf("Unsupported protocol %s"u8, protocol));
    }
    if (ipFamily != IPFamilyUnknown && ipFamily != IPv4 && ipFamily != IPv6) {
        return (default, fmt.Errorf("Invalid IP family %s"u8, ipFamily));
    }
    if (ip != ""u8) {
        var parsedIP = ParseIPSloppy(ip);
        if (parsedIP == nil) {
            return (default, fmt.Errorf("invalid ip address %s"u8, ip));
        }
        if (ipFamily != IPFamilyUnknown) {
            if (((IPFamily)(@string)(slice<byte>)parsedIP) != ipFamily) {
                return (default, fmt.Errorf("ip address and family mismatch %s, %s"u8, ip, ipFamily));
            }
        }
    }
    return (Ꮡ(new LocalPort(Description: desc, IP: ip, IPFamily: ipFamily, Port: port, Protocol: protocol)), default);
}

internal static @string String⁔(/*this*/ ref LocalPort lp) {
    var evalᴛ1 = strconv.Itoa(lp.Port);
    @string ipPort = net.JoinHostPort(lp.IP, evalᴛ1);
    var evalᴛ2 = strings.ToLower((@string)lp.Protocol);
    return fmt.Sprintf("%q (%s/%s%s)"u8, lp.Description, ipPort, evalᴛ2, lp.IPFamily);
}

partial interface Closeable {
    error Close();
}

partial interface PortOpener {
    (Closeable, error) OpenLocalPort(ж<LocalPort> lp);
}

public partial struct listenPortOpener {
}

public static readonly ж<listenPortOpener> ᏑListenPortOpener = new StaticBox<listenPortOpener>(default(listenPortOpener));
public static ref listenPortOpener ListenPortOpener => ref ((StaticBox<listenPortOpener>)ᏑListenPortOpener).ValueSlot;

internal static (Closeable, error) OpenLocalPort⁔(/*this*/ ref listenPortOpener l, ж<LocalPort> lp) {
    return openLocalPort(ref (lp).DerefOrNull());
}

internal static (Closeable, error) openLocalPort(ref LocalPort lp) {
    Closeable socket = default;
    var evalᴛ1 = strconv.Itoa(lp.Port);
    @string hostPort = net.JoinHostPort(lp.IP, evalᴛ1);
    var exprᴛ1 = lp.Protocol;
    switch (ᐧ) {
    case {} when exprᴛ1 == TCP: {
        @string network = "tcp"u8 + ((@string)lp.IPFamily);
        var (listener, err) = net.Listen(network, hostPort);
        if (err != nil) {
            return (default, err);
        }
        socket = net_ListenerᴠCloseable.ᐧFrom(listener);
        break;
    }
    case {} when exprᴛ1 == UDP: {
        @string network = "udp"u8 + ((@string)lp.IPFamily);
        var (addr, err) = net.ResolveUDPAddr(network, hostPort);
        if (err != nil) {
            return (default, err);
        }
        (var conn, err) = net.ListenUDP(network, addr);
        if (err != nil) {
            return (default, err);
        }
        socket = new net_UDPConnжCloseable(conn);
        break;
    }
    default: {
        return (default, fmt.Errorf("unknown protocol %q"u8, lp.Protocol));
    }}

    return (socket, default);
}

} // end net_package
