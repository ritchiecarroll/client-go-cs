// Copyright 2025 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using Δhttp = go.net.http_package;
using go.net;

partial class http2_package {

internal static bool http2ConfigStrictMaxConcurrentRequests(ref Δhttp.HTTP2Config h2) {
    return h2.StrictMaxConcurrentRequests;
}

} // end http2_package
