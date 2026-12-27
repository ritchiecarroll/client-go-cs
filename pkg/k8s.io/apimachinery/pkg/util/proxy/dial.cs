/*
Copyright 2015 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.util;

using context = context_package;
using tls = crypto.tls_package;
using fmt = fmt_package;
using net = global::go.net_package;
using http = global::go.net.http_package;
using url = global::go.net.url_package;
using utilnet = global::go.k8s.io.apimachinery.pkg.util.net_package;
using netutil = global::go.k8s.io.apimachinery.third_party.forked.golang.netutil_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using crypto;
using github.com.go_logr;
using global::go;
using global::go.k8s.io.apimachinery.third_party.forked.golang;
using global::go.k8s.io.klog.v2;
using global::go.net;
using logr = github.com.go_logr.logr_package;

partial class proxy_package {

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object typeˢ = (@string)"type"u8;
internal static readonly object errˢ = (@string)"err"u8;

public static (net.Conn, error) DialURL(context.Context ctx, ж<url.URL> Ꮡurl, http.RoundTripper transport) {
    ref var urlΔ1 = ref Ꮡurl.DerefOrNull();

    @string dialAddr = netutil.CanonicalAddr(Ꮡurl);

    var (dialer, err) = utilnet.DialerFor(transport);
    if (err != nil) {
        klog.FromContext(ctx).V(5).Info("Unable to unwrap transport to get dialer", typeˢ, fmt.Sprintf("%T"u8, transport), errˢ, err);
    }

    var exprᴛ1 = urlΔ1.Scheme;
    switch (ᐧ) {
    case {} when exprᴛ1 == "http"u8: {
        if (dialer != nil) {
            return dialer(ctx, "tcp", dialAddr);
        }
        ref var d = ref heap(new net.Dialer(), out var Ꮡd);
        return Ꮡd.DialContext(ctx, "tcp", dialAddr);
    }
    case {} when exprᴛ1 == "https"u8: {
        var (tlsConfig, errΔ5) = utilnet.TLSClientConfig(transport);
        if (errΔ5 != nil) {
            klog.FromContext(ctx).V(5).Info("Unable to unwrap transport to get at TLS config", typeˢ, fmt.Sprintf("%T"u8, transport), errˢ, errΔ5);
        }

        if (dialer != nil) {
            var (netConn, errΔ6) = dialer(ctx, "tcp", dialAddr);
            if (errΔ6 != nil) {
                return (default, errΔ6);
            }
            if (tlsConfig == nil) {
                klog.FromContext(ctx).Info("Warning: using custom dialer with no TLSClientConfig, defaulting to InsecureSkipVerify");
                tlsConfig = Ꮡ(new tls.Config(
                    InsecureSkipVerify: true
                ));
            } else if (len(tlsConfig.ServerName) == 0 && !tlsConfig.InsecureSkipVerify) {
                @string inferredHost = dialAddr;
                var (host, _, errΔ7) = net.SplitHostPort(dialAddr); if (errΔ7 == nil) {
                    inferredHost = host;
                }
                var tlsConfigCopy = tlsConfig.Clone();
                tlsConfigCopy.ServerName = inferredHost;
                tlsConfig = tlsConfigCopy;
            }

            if (supportsHTTP11(tlsConfig.NextProtos)) {
                tlsConfig = tlsConfig.Clone();
                tlsConfig.NextProtos = ["http/1.1"];
            }

            var tlsConn = tls.Client(netConn, tlsConfig);
            var errΔ8 = tlsConn.HandshakeContext(ctx); if (errΔ8 != nil) {
                netConn.Close();
                return (default, errΔ8);
            }
            return (new tls.ConnжConn(tlsConn), default);
        } else {
            var tlsDialer = new tls.Dialer(
                Config: tlsConfig
            );
            return tlsDialer.DialContext(ctx, "tcp", dialAddr);
        }
        break;
    }
    default: {
        return (default, fmt.Errorf("unknown scheme: %s"u8, urlΔ1.Scheme));
    }}

}

internal static bool supportsHTTP11(slice<@string> nextProtos) {
    if (len(nextProtos) == 0) {
        return true;
    }
    foreach (var (_, proto) in range(nextProtos)) {
        if (proto == "http/1.1"u8) {
            return true;
        }
    }
    return false;
}

} // end proxy_package
