/*
Copyright 2024 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.tools;

using httpstream = global::go.k8s.io.apimachinery.pkg.util.httpstream_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using streamhttp = global::go.k8s.io.streaming.pkg.httpstream_package;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.klog.v2;
using global::go.k8s.io.streaming.pkg;
using ꓸꓸꓸstring = variadic<@string>;

partial class portforward_package {

internal static httpstream.Dialer _ᴛ1ʗ = new FallbackDialerжDialer(Ꮡ(new FallbackDialer()));
internal static streamhttp.Dialer _ᴛ2ʗ = new StreamingFallbackDialerжDialer(Ꮡ(new StreamingFallbackDialer()));

partial struct FallbackDialer {
    internal httpstream.Dialer primary;
    internal httpstream.Dialer secondary;
    internal Func<error, bool> shouldFallback;
}

public static httpstream.Dialer NewFallbackDialer(httpstream.Dialer primary, httpstream.Dialer secondary, Func<error, bool> shouldFallback) {
    return new FallbackDialerжDialer(Ꮡ(new FallbackDialer(
        primary: primary,
        secondary: secondary,
        shouldFallback: shouldFallback
    )));
}

partial struct StreamingFallbackDialer {
    internal streamhttp.Dialer primary;
    internal streamhttp.Dialer secondary;
    internal Func<error, bool> shouldFallback;
}

public static streamhttp.Dialer NewFallbackDialerForStreaming(streamhttp.Dialer primary, streamhttp.Dialer secondary, Func<error, bool> shouldFallback) {
    return new StreamingFallbackDialerжDialer(Ꮡ(new StreamingFallbackDialer(
        primary: primary,
        secondary: secondary,
        shouldFallback: shouldFallback
    )));
}

internal static partial (httpstream.Connection, @string, error) Dial⁔(/*this*/ ref FallbackDialer f, params ꓸꓸꓸstring protocolsʗp) {
    var protocols = protocolsʗp.slice();

    var (conn, version, err) = f.primary.Dial(protocols.ꓸꓸꓸ);
    if (err != nil && f.shouldFallback(err)) {
        klog.V(4).Infof("fallback to secondary dialer from primary dialer err: %v", err);
        return f.secondary.Dial(protocols.ꓸꓸꓸ);
    }
    return (conn, version, err);
}

internal static partial (streamhttp.Connection, @string, error) Dial⁔(/*this*/ ref StreamingFallbackDialer f, params ꓸꓸꓸstring protocolsʗp) {
    var protocols = protocolsʗp.slice();

    var (conn, version, err) = f.primary.Dial(protocols.ꓸꓸꓸ);
    if (err != nil && f.shouldFallback(err)) {
        klog.V(4).Infof("fallback to secondary dialer from primary dialer err: %v", err);
        return f.secondary.Dial(protocols.ꓸꓸꓸ);
    }
    return (conn, version, err);
}

} // end portforward_package
