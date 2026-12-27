// Copyright 2026 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using context = context_package;
using Δhttp = go.net.http_package;
using go.net;

partial class http2_package {

internal static (ж<Δhttp.Response>, error) RoundTrip⁔(/*this*/ ж<ClientConn> Ꮡcc, ж<Δhttp.Request> req) {
    return Ꮡcc.roundTrip(req);
}

internal static void SetDoNotReuse⁔(/*this*/ ж<ClientConn> Ꮡcc) {
    Ꮡcc.setDoNotReuse();
}

internal static bool CanTakeNewRequest⁔(/*this*/ ж<ClientConn> Ꮡcc) {
    return Ꮡcc.canTakeNewRequest();
}

internal static bool ReserveNewRequest⁔(/*this*/ ж<ClientConn> Ꮡcc) {
    return Ꮡcc.reserveNewRequest();
}

internal static ClientConnState State⁔(/*this*/ ж<ClientConn> Ꮡcc) {
    return Ꮡcc.state();
}

internal static error Shutdown⁔(/*this*/ ж<ClientConn> Ꮡcc, context.Context ctx) {
    return Ꮡcc.shutdown(ctx);
}

internal static error Close⁔(/*this*/ ж<ClientConn> Ꮡcc) {
    return Ꮡcc.close();
}

internal static error Ping⁔(/*this*/ ж<ClientConn> Ꮡcc, context.Context ctx) {
    return Ꮡcc.ping(ctx);
}

} // end http2_package
