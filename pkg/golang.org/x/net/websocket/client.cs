// Copyright 2009 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using bufio = bufio_package;
using context = context_package;
using io = io_package;
using net = net_package;
using http = go.net.http_package;
using url = go.net.url_package;
using time = time_package;
using go.net;

partial class websocket_package {

partial struct DialError {
    /*embed*/ public ж<Config> Config;
    public error Err;
}

internal static partial @string Error⁔(/*this*/ ref DialError e) {
    return "websocket.Dial "u8 + e.Config.Location.String() + ": "u8 + e.Err.Error();
}

public static (ж<Config> config, error err) NewConfig(@string server, @string origin) {
    ж<Config> config = default;
    error err = default;

    config = @new<Config>();
    config.Version = ProtocolVersionHybi13;
    (config.Location, err) = url.ParseRequestURI(server);
    if (err != nil) {
        return (config, err);
    }
    (config.Origin, err) = url.ParseRequestURI(origin);
    if (err != nil) {
        return (config, err);
    }
    config.Header = ((http.Header)new map<@string, slice<@string>>());
    return (config, err);
}

public static (ж<Conn> ws, error err) NewClient(ж<Config> config, io.ReadWriteCloser rwc) {
    ж<Conn> ws = default;
    error err = default;

    var br = bufio.NewReader(rwc);
    var bw = bufio.NewWriter(rwc);
    err = hybiClientHandshake(ref (config).DerefOrNull(), br, bw);
    if (err != nil) {
        return (ws, err);
    }
    var buf = bufio.NewReadWriter(br, bw);
    ws = newHybiClientConn(config, buf, rwc);
    return (ws, err);
}

public static (ж<Conn> ws, error err) Dial(@string url_, @string protocol, @string origin) {
    error err = default;

    (var config, err) = NewConfig(url_, origin);
    if (err != nil) {
        return (default, err);
    }
    if (protocol != ""u8) {
        config.Protocol = [protocol];
    }
    return DialConfig(config);
}

internal static map<@string, @string> portMap = new map<@string, @string>{
    ["ws"] = "80",
    ["wss"] = "443"
};

internal static @string parseAuthority(ref url.URL location) {
    var (_, ok) = portMap[location.Scheme, ꟷ]; if (ok) {
        var (_, _, err) = net.SplitHostPort(location.Host); if (err != nil) {
            return net.JoinHostPort(location.Host, portMap[location.Scheme]);
        }
    }
    return location.Host;
}

public static (ж<Conn> ws, error err) DialConfig(ж<Config> config) {
    return config.DialContext(context.Background());
}

internal static partial (ж<Conn>, error) DialContext⁔(/*this*/ ж<Config> Ꮡconfig, context.Context ctx) { GoFrame ᒐ = default; try {
    ref var config = ref Ꮡconfig.DerefOrNull();

    if (config.Location == nil) {
        return (default, new DialErrorжerror(Ꮡ(new DialError(Ꮡconfig, new ProtocolErrorжerror(ErrBadWebSocketLocation)))));
    }
    if (config.Origin == nil) {
        return (default, new DialErrorжerror(Ꮡ(new DialError(Ꮡconfig, new ProtocolErrorжerror(ErrBadWebSocketOrigin)))));
    }

    var dialer = config.Dialer;
    if (dialer == nil) {
        dialer = Ꮡ(new net.Dialer());
    }

    ref var err = ref heap<error>(out var Ꮡerr);
    (var client, err) = dialWithDialer(ctx, dialer, ref (Ꮡconfig).DerefOrNull());
    if (err != nil) {
        return (default, new DialErrorжerror(Ꮡ(new DialError(Ꮡconfig, err))));
    }

    var success = false;
    var clientʗ1 = client;
    defer([GoFunc("(*Config).DialContext.func1")] () => {
        if (!success) {
            _ = clientʗ1.Close();
        }
    }, ref ᒐ);

    ref var ws = ref heap<ж<Conn>>(out var Ꮡws);
    ref var wsErr = ref heap<error>(out var ᏑwsErr);
    var doneConnecting = new channel<EmptyStruct>(0);
    var clientʗ2 = client;
    var doneConnectingʗ1 = doneConnecting;
    goǃ([GoFunc("(*Config).DialContext.func2")] () => { GoFrame ᒐ = default; try {
        defer(ᴛ1 => close(ᴛ1), doneConnectingʗ1, ref ᒐ);
        (Ꮡws.ValueSlot, Ꮡerr.ValueSlot) = NewClient(Ꮡconfig, net_ConnᴠReadWriteCloser.ᐧFrom(clientʗ2));
        if (Ꮡerr.ValueSlot != nil) {
            ᏑwsErr.ValueSlot = new DialErrorжerror(Ꮡ(new DialError(Ꮡconfig, Ꮡerr.ValueSlot)));
        }
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } });

    var selᴛ1 = ctx.Done();
    var doneConnectingᴛ1 = doneConnecting;
    switch (select(ᐸꟷ(selᴛ1, ꓸꓸꓸ), ᐸꟷ(doneConnectingᴛ1, ꓸꓸꓸ))) {
    case 0 when selᴛ1.ꟷᐳ(out _): {
        _ = client.SetDeadline(time.Now());
        ᐸꟷ(doneConnecting);
        return (default, new DialErrorжerror(Ꮡ(new DialError(Ꮡconfig, ctx.Err()))));
    }
    case 1 when doneConnectingᴛ1.ꟷᐳ(out _): {
        if (wsErr == nil) {
            success = true;
        }
        return (ws, wsErr);
    }}
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

} // end websocket_package
