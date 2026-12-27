// Copyright 2018 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net.@internal;

using context = context_package;
using errors = errors_package;
using io = io_package;
using net = net_package;
using strconv = strconv_package;
using time = time_package;

partial class socks_package {

internal static time.Time noDeadline = new time.Time();
internal static time.Time aLongTimeAgo = time.Unix(1, 0);

internal static partial (net.Addr, error ctxErr) connect⁔(/*this*/ ж<Dialer> Ꮡd, context.Context ctx, net.Conn c, @string address) { net.Addr _ᴛ1 = default; error ctxErr = default; GoFrame ᒐ = default; try {
    ref var d = ref Ꮡd.DerefOrNull();

    var (host, port, err) = splitHostPort(address);
    if (err != nil) {
        (_ᴛ1, ctxErr) = (default, err); goto ᒐdone;
    }
    {
        var (deadline, ok) = ctx.Deadline(); if (ok && !deadline.IsZero()) {
            c.SetDeadline(deadline);
            defer(c.SetDeadline, noDeadline, ref ᒐ);
        }
    }
    if (!AreEqual(ctx, context.Background())) {
        var errCh = new channel<error>(1);
        var done = new channel<EmptyStruct>(0);
        var doneʗ1 = done;
        var errChʗ1 = errCh;
        defer([GoFunc("(*Dialer).connect.func1")] () => {
            close(doneʗ1);
            if (ctxErr == nil) {
                ctxErr = ᐸꟷ(errChʗ1);
            }
        }, ref ᒐ);
        var doneʗ2 = done;
        var errChʗ2 = errCh;
        goǃ([GoFunc("(*Dialer).connect.func2")] () => {
            var selᴛ1 = ctx.Done();
            var doneᴛ1 = doneʗ2;
            switch (select(ᐸꟷ(selᴛ1, ꓸꓸꓸ), ᐸꟷ(doneᴛ1, ꓸꓸꓸ))) {
            case 0 when selᴛ1.ꟷᐳ(out _): {
                c.SetDeadline(aLongTimeAgo);
                errChʗ2.ᐸꟷ(ctx.Err());
                break;
            }
            case 1 when doneᴛ1.ꟷᐳ(out _): {
                errChʗ2.ᐸꟷ(default);
                break;
            }}
        });
    }

    var b = new slice<byte>(0, 6 + len(host));
    b = append(b, (byte)(Version5));
    if (len(d.AuthMethods) == 0 || d.Authenticate == nil) {
        b = append(b, (byte)1, (byte)AuthMethodNotRequired);
    } else {
        var ams = d.AuthMethods;
        if (len(ams) > 255) {
            (_ᴛ1, ctxErr) = (default, errors.New("too many authentication methods")); goto ᒐdone;
        }
        b = append(b, (byte)len(ams));
        foreach (var (_, amΔ1) in range(ams)) {
            b = append(b, (byte)amΔ1);
        }
    }
    (_, ctxErr) = c.Write(b); if (ctxErr != nil) {
        goto ᒐdone;
    }

    (_, ctxErr) = io.ReadFull(net_ConnᴠReader.ᐧFrom(c), b[..2]); if (ctxErr != nil) {
        goto ᒐdone;
    }
    if (b[0] != Version5) {
        (_ᴛ1, ctxErr) = (default, errors.New("unexpected protocol version "u8 + strconv.Itoa((nint)b[0]))); goto ᒐdone;
    }
    AuthMethod am = (AuthMethod)(nint)b[1];
    if (am == AuthMethodNoAcceptableMethods) {
        (_ᴛ1, ctxErr) = (default, errors.New("no acceptable authentication methods")); goto ᒐdone;
    }
    if (d.Authenticate != nil) {
        ctxErr = d.Authenticate(ctx, net_ConnᴠReadWriter.ᐧFrom(c), am); if (ctxErr != nil) {
            goto ᒐdone;
        }
    }

    b = b[..0];
    b = append(b, (byte)(Version5), (byte)d.cmd, (byte)0);
    var ip = net.ParseIP(host); if (ip != nil) {
        var ip4 = ip.To4(); if (ip4 != nil) {
            b = append(b, (byte)(AddrTypeIPv4));
            b = appendꓸꓸꓸ(b, ip4);
        } else if (ip.To16() is var ip6 && ip6 != nil) {
            b = append(b, (byte)(AddrTypeIPv6));
            b = appendꓸꓸꓸ(b, ip6);
        } else {
            (_ᴛ1, ctxErr) = (default, errors.New("unknown address type")); goto ᒐdone;
        }
    } else {
        if (len(host) > 255) {
            (_ᴛ1, ctxErr) = (default, errors.New("FQDN too long")); goto ᒐdone;
        }
        b = append(b, (byte)(AddrTypeFQDN));
        b = append(b, (byte)len(host));
        b = append(b, host.ꓸꓸꓸ);
    }
    b = append(b, (byte)(port >> 8), (byte)port);
    (_, ctxErr) = c.Write(b); if (ctxErr != nil) {
        goto ᒐdone;
    }

    (_, ctxErr) = io.ReadFull(net_ConnᴠReader.ᐧFrom(c), b[..4]); if (ctxErr != nil) {
        goto ᒐdone;
    }
    if (b[0] != Version5) {
        (_ᴛ1, ctxErr) = (default, errors.New("unexpected protocol version "u8 + strconv.Itoa((nint)b[0]))); goto ᒐdone;
    }
    Reply cmdErr = (Reply)(nint)b[1]; if (cmdErr != StatusSucceeded) {
        (_ᴛ1, ctxErr) = (default, errors.New("unknown error "u8 + cmdErr.String())); goto ᒐdone;
    }
    if (b[2] != 0) {
        (_ᴛ1, ctxErr) = (default, errors.New("non-zero reserved field")); goto ᒐdone;
    }
    nint l = 2;
    ref var a = ref heap(new Addr(), out var Ꮡa);
    switch (b[3]) {
    case var ᴛ when ᴛ == AddrTypeIPv4: {
        l += net.IPv4len;
        a.IP = new net.IP(net.IPv4len);
        break;
    }
    case var ᴛ when ᴛ == AddrTypeIPv6: {
        l += net.IPv6len;
        a.IP = new net.IP(net.IPv6len);
        break;
    }
    case var ᴛ when ᴛ == AddrTypeFQDN: {
        var (_, errΔ2) = io.ReadFull(net_ConnᴠReader.ᐧFrom(c), b[..1]); if (errΔ2 != nil) {
            (_ᴛ1, ctxErr) = (default, errΔ2); goto ᒐdone;
        }
        l += (nint)b[0];
        break;
    }
    default: {
        (_ᴛ1, ctxErr) = (default, errors.New("unknown address type "u8 + strconv.Itoa((nint)b[3]))); goto ᒐdone;
    }}

    if (cap(b) < l) {
        b = new slice<byte>(l);
    } else {
        b = b.slice(0, l);
    }
    (_, ctxErr) = io.ReadFull(net_ConnᴠReader.ᐧFrom(c), b); if (ctxErr != nil) {
        goto ᒐdone;
    }
    if (a.IP != nil) {
        copy(a.IP, b);
    } else {
        a.Name = (@string)(b.slice(0, len(b) - 2));
    }
    a.Port = (nint)b[len(b) - 2] << 8 | (nint)b[len(b) - 1];
    (_ᴛ1, ctxErr) = (new AddrжAddr(Ꮡa), default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return (_ᴛ1, ctxErr); }

internal static (@string, nint, error) splitHostPort(@string address) {
    var (host, port, err) = net.SplitHostPort(address);
    if (err != nil) {
        return ("", 0, err);
    }
    (var portnum, err) = strconv.Atoi(port);
    if (err != nil) {
        return ("", 0, err);
    }
    if (1 > portnum || portnum > 0xffff) {
        return ("", 0, errors.New("port number out of range "u8 + port));
    }
    return (host, portnum, default);
}

} // end socks_package
