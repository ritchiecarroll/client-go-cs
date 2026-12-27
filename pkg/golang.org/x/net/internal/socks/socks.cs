// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net.@internal;

using context = context_package;
using errors = errors_package;
using io = io_package;
using net = net_package;
using strconv = strconv_package;

partial class socks_package {

partial struct Command /*num:nint*/;

internal static @string String⁔(/*this*/ Command cmd) {
    switch (cmd) {
    case var ᴛ when ᴛ == CmdConnect: {
        return "socks connect";
    }
    case var ᴛ when ᴛ == cmdBind: {
        return "socks bind";
    }
    default: {
        return "socks "u8 + strconv.Itoa((nint)cmd);
    }}

}

partial struct AuthMethod /*num:nint*/;

partial struct Reply /*num:nint*/;

internal static @string String⁔(/*this*/ Reply code) {
    switch (code) {
    case var ᴛ when ᴛ == StatusSucceeded: {
        return "succeeded";
    }
    case var ᴛ when ᴛ == (Reply)(0x01): {
        return "general SOCKS server failure";
    }
    case var ᴛ when ᴛ == (Reply)(0x02): {
        return "connection not allowed by ruleset";
    }
    case var ᴛ when ᴛ == (Reply)(0x03): {
        return "network unreachable";
    }
    case var ᴛ when ᴛ == (Reply)(0x04): {
        return "host unreachable";
    }
    case var ᴛ when ᴛ == (Reply)(0x05): {
        return "connection refused";
    }
    case var ᴛ when ᴛ == (Reply)(0x06): {
        return "TTL expired";
    }
    case var ᴛ when ᴛ == (Reply)(0x07): {
        return "command not supported";
    }
    case var ᴛ when ᴛ == (Reply)(0x08): {
        return "address type not supported";
    }
    default: {
        return "unknown code: "u8 + strconv.Itoa((nint)code);
    }}

}

public static UntypedInt Version5 => 0x05;
public static UntypedInt AddrTypeIPv4 => 0x01;
public static UntypedInt AddrTypeFQDN => 0x03;
public static UntypedInt AddrTypeIPv6 => 0x04;
public static Command CmdConnect => 0x01;
internal static Command cmdBind => 0x02;
public static AuthMethod AuthMethodNotRequired => 0x00;
public static AuthMethod AuthMethodUsernamePassword => 0x02;
public static AuthMethod AuthMethodNoAcceptableMethods => 0xff;
public static Reply StatusSucceeded => 0x00;

partial struct Addr {
    public @string Name;
    public net.IP IP;
    public nint Port;
}

internal static @string Network⁔(/*this*/ ref Addr a) { return "socks"; }

internal static @string String⁔(/*this*/ ж<Addr> Ꮡa) {
    ref var a = ref Ꮡa.DerefOrNull();

    if (Ꮡa == nil) {
        return "<nil>";
    }
    @string port = strconv.Itoa(a.Port);
    if (a.IP == nil) {
        return net.JoinHostPort(a.Name, port);
    }
    return net.JoinHostPort(a.IP.String(), port);
}

partial struct Conn {
    /*embed*/ public net_package.Conn ΔConn;
    internal net.Addr boundAddr;
}

internal static net.Addr BoundAddr⁔(/*this*/ ж<Conn> Ꮡc) {
    ref var c = ref Ꮡc.DerefOrNull();

    if (Ꮡc == nil) {
        return default;
    }
    return c.boundAddr;
}

partial struct Dialer {
    internal Command cmd;
    internal @string proxyNetwork;
    internal @string proxyAddress;
    public Func<context.Context, @string, @string, (net.Conn, error)> ProxyDial;
    public slice<AuthMethod> AuthMethods;
    public Func<context.Context, io.ReadWriter, AuthMethod, error> Authenticate;
}

internal static partial (net.Conn, error) DialContext⁔(/*this*/ ж<Dialer> Ꮡd, context.Context ctx, @string network, @string address) {
    ref var d = ref Ꮡd.DerefOrNull();

    var errΔ1 = d.validateTarget(network, address); if (errΔ1 != nil) {
        var (proxy, dst, _) = d.pathAddrs(address);
        return (default, new net.OpErrorжerror(Ꮡ(new net.OpError(Op: d.cmd.String(), Net: network, Source: proxy, Addr: dst, Err: errΔ1))));
    }
    if (ctx == nil) {
        var (proxy, dst, _) = d.pathAddrs(address);
        return (default, new net.OpErrorжerror(Ꮡ(new net.OpError(Op: d.cmd.String(), Net: network, Source: proxy, Addr: dst, Err: errors.New("nil context")))));
    }
    error err = default;
    net.Conn c = default;
    if (d.ProxyDial != nil) {
        (c, err) = d.ProxyDial(ctx, d.proxyNetwork, d.proxyAddress);
    } else {
        ref var dd = ref heap(new net.Dialer(), out var Ꮡdd);
        (c, err) = Ꮡdd.DialContext(ctx, d.proxyNetwork, d.proxyAddress);
    }
    if (err != nil) {
        var (proxy, dst, _) = d.pathAddrs(address);
        return (default, new net.OpErrorжerror(Ꮡ(new net.OpError(Op: d.cmd.String(), Net: network, Source: proxy, Addr: dst, Err: err))));
    }
    (var a, err) = Ꮡd.connect(ctx, c, address);
    if (err != nil) {
        c.Close();
        var (proxy, dst, _) = d.pathAddrs(address);
        return (default, new net.OpErrorжerror(Ꮡ(new net.OpError(Op: d.cmd.String(), Net: network, Source: proxy, Addr: dst, Err: err))));
    }
    return (new ConnжConn(Ꮡ(new Conn(ΔConn: c, boundAddr: a))), default);
}

internal static (net.Addr, error) DialWithConn⁔(/*this*/ ж<Dialer> Ꮡd, context.Context ctx, net.Conn c, @string network, @string address) {
    ref var d = ref Ꮡd.DerefOrNull();

    var errΔ1 = d.validateTarget(network, address); if (errΔ1 != nil) {
        var (proxy, dst, _) = d.pathAddrs(address);
        return (default, new net.OpErrorжerror(Ꮡ(new net.OpError(Op: d.cmd.String(), Net: network, Source: proxy, Addr: dst, Err: errΔ1))));
    }
    if (ctx == nil) {
        var (proxy, dst, _) = d.pathAddrs(address);
        return (default, new net.OpErrorжerror(Ꮡ(new net.OpError(Op: d.cmd.String(), Net: network, Source: proxy, Addr: dst, Err: errors.New("nil context")))));
    }
    var (a, err) = Ꮡd.connect(ctx, c, address);
    if (err != nil) {
        var (proxy, dst, _) = d.pathAddrs(address);
        return (default, new net.OpErrorжerror(Ꮡ(new net.OpError(Op: d.cmd.String(), Net: network, Source: proxy, Addr: dst, Err: err))));
    }
    return (a, default);
}

internal static partial (net.Conn, error) Dial⁔(/*this*/ ж<Dialer> Ꮡd, @string network, @string address) {
    ref var d = ref Ꮡd.DerefOrNull();

    var errΔ1 = d.validateTarget(network, address); if (errΔ1 != nil) {
        var (proxy, dst, _) = d.pathAddrs(address);
        return (default, new net.OpErrorжerror(Ꮡ(new net.OpError(Op: d.cmd.String(), Net: network, Source: proxy, Addr: dst, Err: errΔ1))));
    }
    error err = default;
    net.Conn c = default;
    if (d.ProxyDial != nil) {
        (c, err) = d.ProxyDial(context.Background(), d.proxyNetwork, d.proxyAddress);
    } else {
        (c, err) = net.Dial(d.proxyNetwork, d.proxyAddress);
    }
    if (err != nil) {
        var (proxy, dst, _) = d.pathAddrs(address);
        return (default, new net.OpErrorжerror(Ꮡ(new net.OpError(Op: d.cmd.String(), Net: network, Source: proxy, Addr: dst, Err: err))));
    }
    var (_, errΔ2) = Ꮡd.DialWithConn(context.Background(), c, network, address); if (errΔ2 != nil) {
        c.Close();
        return (default, errΔ2);
    }
    return (c, default);
}

internal static error validateTarget⁔(/*this*/ ref Dialer d, @string network, @string address) {
    switch (ᐧ) {
    case {} when network == "tcp"u8 || network == "tcp6"u8 || network == "tcp4"u8: {
        break;
    }
    default: {
        return errors.New("network not implemented");
    }}

    switch (d.cmd) {
    case var ᴛ when ᴛ == CmdConnect || ᴛ == cmdBind: {
        break;
    }
    default: {
        return errors.New("command not implemented");
    }}

    return default;
}

internal static (net.Addr proxy, net.Addr dst, error err) pathAddrs⁔(/*this*/ ref Dialer d, @string address) {
    net.Addr proxy = default;
    net.Addr dst = default;
    error err = default;

    foreach (var (i, s) in range(slice<@string>([d.proxyAddress, address]))) {
        ref var port = ref heap<nint>(out var Ꮡport);
        (var host, port, var errΔ1) = splitHostPort(s);
        if (errΔ1 != nil) {
            return (default, default, errΔ1);
        }
        var a = Ꮡ(new Addr(Port: port));
        a.IP = net.ParseIP(host);
        if (a.IP == nil) {
            a.Name = host;
        }
        if (i == 0) {
            proxy = new AddrжAddr(a);
        } else {
            dst = new AddrжAddr(a);
        }
    }
    return (proxy, dst, err);
}

public static ж<Dialer> NewDialer(@string network, @string address) {
    return Ꮡ(new Dialer(proxyNetwork: network, proxyAddress: address, cmd: CmdConnect));
}

internal static UntypedInt authUsernamePasswordVersion => 0x01;
internal static UntypedInt authStatusSucceeded => 0x00;

partial struct UsernamePassword {
    public @string Username;
    public @string Password;
}

internal static error Authenticate⁔(/*this*/ ref UsernamePassword up, context.Context ctx, io.ReadWriter rw, AuthMethod auth) {
    switch (auth) {
    case var ᴛ when ᴛ == AuthMethodNotRequired: {
        return default;
    }
    case var ᴛ when ᴛ == AuthMethodUsernamePassword: {
        if (len(up.Username) == 0 || len(up.Username) > 255 || len(up.Password) > 255) {
            return errors.New("invalid username/password");
        }
        var b = slice<byte>([authUsernamePasswordVersion]);
        b = append(b, (byte)len(up.Username));
        b = append(b, up.Username.ꓸꓸꓸ);
        b = append(b, (byte)len(up.Password));
        b = append(b, up.Password.ꓸꓸꓸ);
        {
            var (_, err) = rw.Write(b); if (err != nil) {
                return err;
            }
        }
        {
            var (_, err) = io.ReadFull(rw, b[..2]); if (err != nil) {
                return err;
            }
        }
        if (b[0] != authUsernamePasswordVersion) {
            return errors.New("invalid username/password version");
        }
        if (b[1] != authStatusSucceeded) {
            return errors.New("username/password authentication failed");
        }
        return default;
    }}

    return errors.New("unsupported authentication method "u8 + strconv.Itoa((nint)auth));
}

} // end socks_package
