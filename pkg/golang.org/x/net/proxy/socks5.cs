// Copyright 2011 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using context = context_package;
using net = net_package;
using socks = go.golang.org.x.net.@internal.socks_package;
using System.Runtime.CompilerServices;
using go.golang.org.x.net.@internal;
using io = io_package;

partial class proxy_package {

public static (Dialer, error) SOCKS5(@string network, @string address, ж<Auth> Ꮡauth, Dialer forward) {
    ref var auth = ref Ꮡauth.DerefOrNull();

    var d = socks.NewDialer(network, address);
    if (forward != nil) {
        {
            var (f, ok) = forward._<ContextDialer>(ᐧ); if (ok) {
                var fʗ1 = f;
                d.ProxyDial = [GoFunc("SOCKS5.func1")] (context.Context ctx, @string networkΔ1, @string addressΔ1) => fʗ1.DialContext(ctx, networkΔ1, addressΔ1);
            } else {
                d.ProxyDial = [MethodImpl(MethodImplOptions.NoInlining), GoFunc("SOCKS5.func2")] (context.Context ctx, @string networkΔ2, @string addressΔ2) => dialContext(ctx, forward, networkΔ2, addressΔ2);
            }
        }
    }
    if (Ꮡauth != nil) {
        ref var up = ref heap<socks.UsernamePassword>(new socks.UsernamePassword(
            Username: auth.User,
            Password: auth.Password
        ), out var Ꮡup);
        d.AuthMethods = [
            socks.AuthMethodNotRequired,
            socks.AuthMethodUsernamePassword
        ];
        d.Authenticate = Ꮡup.Authenticate;
    }
    return (new socks_DialerжDialer(d), default);
}

} // end proxy_package
