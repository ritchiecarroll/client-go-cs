// Copyright 2014 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

partial class http2_package {

internal static UntypedInt inflowMinRefresh => /* 4 << 10 */ 4096;

partial struct inflow {
    internal int32 avail;
    internal int32 unsent;
}

internal static void init⁔(/*this*/ ref inflow f, int32 n) {
    f.avail = n;
}

internal static int32 /*connAdd*/ add⁔(/*this*/ ref inflow f, nint n) {
    if (n < 0) {
        throw panic("negative update");
    }
    var unsent = (int64)f.unsent + (int64)n;
    const int64 maxWindow = /* 1<<31 - 1 */ 2147483647;
    if (unsent + (int64)f.avail > maxWindow) {
        throw panic("flow control update exceeds maximum window size");
    }
    f.unsent = (int32)unsent;
    if (f.unsent < inflowMinRefresh && f.unsent < f.avail) {
        return 0;
    }
    f.avail += f.unsent;
    f.unsent = 0;
    return (int32)unsent;
}

internal static bool take⁔(/*this*/ ref inflow f, uint32 n) {
    if (n > (uint32)f.avail) {
        return false;
    }
    f.avail -= (int32)n;
    return true;
}

internal static bool takeInflows(ref inflow f1, ref inflow f2, uint32 n) {
    if (n > (uint32)f1.avail || n > (uint32)f2.avail) {
        return false;
    }
    f1.avail -= (int32)n;
    f2.avail -= (int32)n;
    return true;
}

partial struct outflow {
    internal incomparable _;
    internal int32 n;
    internal ж<outflow> conn;
}

internal static void setConnFlow⁔(/*this*/ ref outflow f, ж<outflow> cf) { f.conn = cf; }

internal static int32 available⁔(/*this*/ ref outflow f) {
    var n = f.n;
    if (f.conn != nil && f.conn.n < n) {
        n = f.conn.n;
    }
    return n;
}

internal static void take⁔(/*this*/ ref outflow f, int32 n) {
    if (n > f.available()) {
        throw panic("internal error: took too much");
    }
    f.n -= n;
    if (f.conn != nil) {
        f.conn.n -= n;
    }
}

internal static bool add⁔(/*this*/ ref outflow f, int32 n) {
    var sum = f.n + n;
    if ((sum > n) == (f.n > 0)) {
        f.n = sum;
        return true;
    }
    return false;
}

} // end http2_package
