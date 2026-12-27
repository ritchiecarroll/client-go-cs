// Copyright 2011 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using context = context_package;
using net = net_package;

partial class proxy_package {

public partial struct direct {
}

public static readonly ж<direct> ᏑDirect = new StaticBox<direct>(new direct());
public static ref direct Direct => ref ((StaticBox<direct>)ᏑDirect).ValueSlot;

internal static Dialer _ᴛ1ʗ = Direct;
internal static ContextDialer _ᴛ2ʗ = Direct;

internal static (net.Conn, error) Dial⁔(/*this*/ direct _, @string network, @string addr) {
    return net.Dial(network, addr);
}

internal static (net.Conn, error) DialContext⁔(/*this*/ direct _, context.Context ctx, @string network, @string addr) {
    ref var d = ref heap(new net.Dialer(), out var Ꮡd);
    return Ꮡd.DialContext(ctx, network, addr);
}

} // end proxy_package
