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

namespace go.k8s.io.client_go;

using context = context_package;
using fmt = fmt_package;
using net = net_package;
using http = go.net.http_package;
using runtime = runtime_package;
using strings = strings_package;
using sync = sync_package;
using time = time_package;
using weak = weak_package;
using utilnet = go.k8s.io.apimachinery.pkg.util.net_package;
using clientgofeaturegate = go.k8s.io.client_go.features_package;
using metrics = go.k8s.io.client_go.tools.metrics_package;
using klog = go.k8s.io.klog.v2.klog_package;
using features = go.k8s.io.client_go.features_package;
using github.com.go_logr;
using go.k8s.io.client_go;
using go.k8s.io.client_go.tools;
using go.k8s.io.client_go.util;
using go.k8s.io.klog.v2;
using go.net;
using logr = github.com.go_logr.logr_package;
using tls = crypto.tls_package;
using url = go.net.url_package;

partial class transport_package {

partial struct tlsTransportCache {
    internal sync.Mutex mu;
    internal map<tlsCacheKey, weak.Pointer<trackedTransport>> transports;
    internal map<tlsCacheKey, http.RoundTripper> strongTransports;
}

internal static UntypedInt idleConnsPerHost => 25;

internal static ж<tlsTransportCache> tlsCache = newTLSCache();

internal static ж<tlsTransportCache> newTLSCache() {
    return Ꮡ(new tlsTransportCache(
        transports: new map<tlsCacheKey, weak.Pointer<trackedTransport>>(),
        strongTransports: new map<tlsCacheKey, http.RoundTripper>()
    ));
}

partial struct tlsCacheKey {
    internal bool insecure;
    internal @string caData;
    internal @string caFile;
    internal @string certData;
    internal @string keyData; /*`datapolicy:"security-key"`*/
    internal @string certFile;
    internal @string keyFile;
    internal @string serverName;
    internal @string nextProtos;
    internal bool disableCompression;
    internal ж<GetCertHolder> getCert;
    internal ж<DialHolder> dial;
}

internal static @string String⁔(/*this*/ tlsCacheKey t) {
    @string keyText = "<none>";
    if (len(t.keyData) > 0) {
        keyText = "<redacted>";
    }
    return fmt.Sprintf("insecure:%v, caData:%#v, caFile:%s, certData:%#v, keyData:%s, serverName:%s, disableCompression:%t, getCert:%p, dial:%p"u8,
        t.insecure, t.caData, t.caFile, t.certData, keyText, t.serverName, t.disableCompression, t.getCert.OrTypedNil(), t.dial.OrTypedNil());
}

internal static partial (http.RoundTripper, error) get⁔(/*this*/ ж<tlsTransportCache> Ꮡc, ж<Config> Ꮡconfig) { GoFrame ᒐ = default; try {
    ref var c = ref Ꮡc.DerefOrNull();
    ref var config = ref Ꮡconfig.DerefOrNull();

    var (key, canCache, err) = tlsConfigKey(ref (Ꮡconfig).DerefOrNull());
    if (err != nil) {
        return (default, err);
    }

    if (canCache) {
        c.mu.Lock();
        defer(Ꮡc.Ꮡmu.Unlock, ref ᒐ);
        defer([GoFunc("(*tlsTransportCache).get.func1")] () => {
            var evalᴛ1 = Ꮡc.Value.lenLocked();
            metrics.TransportCacheEntries.Observe(evalᴛ1);
        }, ref ᒐ);

        var (t, ok) = c.getLocked(key); if (ok) {
            if (t != nil) {
                metrics.TransportCreateCalls.Increment("hit");
                return (t, default);
            }
            metrics.TransportCreateCalls.Increment("miss-gc");
        } else {
            metrics.TransportCreateCalls.Increment("miss");
        }
    } else {
        metrics.TransportCreateCalls.Increment("uncacheable");
    }

    (var tlsConfig, err) = TLSConfigFor(Ꮡconfig);
    if (err != nil) {
        return (default, err);
    }
    if (tlsConfig == nil && config.DialHolder == nil && config.Proxy == nil) {
        return (http.DefaultTransport, default);
    }

    Func<context.Context, @string, @string, (net.Conn, error)> dial = default;
    if (config.DialHolder != nil) {
        dial = config.DialHolder.Dial;
    } else {
        var recvʗ1 = (Ꮡ(new net.Dialer(
            Timeout: (time.Duration)(30000000000L),
            KeepAlive: (time.Duration)(30000000000L)
        )));
        dial = (context.Context p1, @string p2, @string p3) => recvʗ1.DialContext(p1, p2, p3);
    }

    context.CancelFunc cancel = default;
    if (config.TLS.ReloadTLSFiles && tlsConfig != nil && tlsConfig.GetClientCertificate != nil) {
        var logger = klog.Background().WithName("tls-transport-cache");
        var dynamicCertDialer = certRotatingDialer(logger, (tlsConfig.GetClientCertificate is {} fnᴛ1 ? new reloadFunc(fnᴛ1) : null), (dial is {} fnᴛ2 ? new utilnet.DialFunc(fnᴛ2) : null));
        var dynamicCertDialerʗ1 = dynamicCertDialer;
                tlsConfig.GetClientCertificate = (ж<tls.CertificateRequestInfo> p1) => dynamicCertDialerʗ1.GetClientCertificate(p1);
        var recvʗ2 = dynamicCertDialer.connDialer;
        dial = (context.Context p1, @string p2, @string p3) => recvʗ2.DialContext(p1, p2, p3);
        context.Context ctx = default;
        (ctx, cancel) = context.WithCancel(context.Background());
        var dynamicCertDialerʗ2 = dynamicCertDialer;
        goǃ(dynamicCertDialerʗ2.run, ctx.Done());
    }
    
    var proxy = http.ProxyFromEnvironment;
    if (config.Proxy != nil) {
        proxy = config.Proxy;
    }

    var httpTransport = utilnet.SetTransportDefaults(Ꮡ(new http.Transport(
        Proxy: proxy,
        TLSHandshakeTimeout: (time.Duration)(10000000000L),
        TLSClientConfig: tlsConfig,
        MaxIdleConnsPerHost: idleConnsPerHost,
        DialContext: dial,
        DisableCompression: config.DisableCompression
    )));
    http.RoundTripper transport = new http.TransportжRoundTripper(httpTransport);

    if (config.TLS.ReloadCAFiles && tlsConfig != nil && tlsConfig.RootCAs != nil && len(config.TLS.CAFile) > 0) {
        transport = new atomicTransportHolderжRoundTripper(newAtomicTransportHolder(config.TLS.CAFile, config.TLS.CAData, httpTransport));
    }

    if (!canCache && cancel == nil) {
        return (transport, default);
    }

    if (!clientgofeaturegate.FeatureGates().Enabled(clientgofeaturegate.ClientsAllowTLSCacheGC)) {
        if (canCache) {
            c.strongTransports[key] = transport;
        }
        return (transport, default);
    }

    var transportWithGC = Ꮡ(new trackedTransport(rt: transport));

    if (cancel != nil) {
        var transportCertRotationGCCalls = metrics.TransportCertRotationGCCalls;
        var cancelʗ1 = cancel;
        var transportCertRotationGCCallsʗ1 = transportCertRotationGCCalls;
        runtime.AddCleanup(transportWithGC, [GoFunc("(*tlsTransportCache).get.func2")] (EmptyStruct _) => {
            cancelʗ1();
            transportCertRotationGCCallsʗ1.Increment();
        }, new EmptyStruct(), new object?[] { transportCertRotationGCCalls });
    }

    if (canCache) {
        ref var wp = ref heap<weak.Pointer<trackedTransport>>(weak.Make<trackedTransport>(transportWithGC), out var Ꮡwp);
        c.transports[key] = wp;
        var transportCacheGCCalls = metrics.TransportCacheGCCalls;
        var transportCacheEntries = metrics.TransportCacheEntries;
        var transportCacheEntriesʗ1 = transportCacheEntries;
        var transportCacheGCCallsʗ1 = transportCacheGCCalls;
        var wpʗ1 = wp;
        runtime.AddCleanup(transportWithGC, [GoFunc("(*tlsTransportCache).get.func3")] (tlsCacheKey keyΔ1) => { GoFrame ᒐ = default; try {
            Ꮡc.Value.mu.Lock();
            defer(Ꮡc.Ꮡmu.Unlock, ref ᒐ);

            if (Ꮡc.Value.transports[keyΔ1] != wpʗ1) {
                transportCacheGCCallsʗ1.Increment("skipped");
                return;
            }
            delete(Ꮡc.Value.transports, keyΔ1);
            transportCacheGCCallsʗ1.Increment("deleted");
            transportCacheEntriesʗ1.Observe(Ꮡc.Value.lenLocked());
        } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }, key, new object?[] { Ꮡc, transportCacheGCCalls, transportCacheEntries }, new object?[] { wp });
    }

    return (new trackedTransportжRoundTripper(transportWithGC), default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

internal static partial (http.RoundTripper, bool) getLocked⁔(/*this*/ ref tlsTransportCache c, tlsCacheKey key) {
    if (!clientgofeaturegate.FeatureGates().Enabled(clientgofeaturegate.ClientsAllowTLSCacheGC)) {
        var (vΔ1, okΔ1) = c.strongTransports[key, ꟷ];
        return (vΔ1, okΔ1);
    }

    var (wp, ok) = c.transports[key, ꟷ];
    if (!ok) {
        return (default, false);
    }

    var v = wp.Value();

    if (v == nil) {
        return (default, true);
    }

    return (new trackedTransportжRoundTripper(v), true);
}

internal static partial nint lenLocked⁔(/*this*/ ref tlsTransportCache c) {
    if (!clientgofeaturegate.FeatureGates().Enabled(clientgofeaturegate.ClientsAllowTLSCacheGC)) {
        return len(c.strongTransports);
    }
    return len(c.transports);
}

partial struct trackedTransport {
    internal http.RoundTripper rt;
}

internal static http.RoundTripper _ᴛ2ʗ = new trackedTransportжRoundTripper(Ꮡ(new trackedTransport()));
internal static utilnet.RoundTripperWrapper _ᴛ3ʗ = new trackedTransportжRoundTripperWrapper(Ꮡ(new trackedTransport()));

internal static partial (ж<http.Response>, error) RoundTrip⁔(/*this*/ ref trackedTransport v, ж<http.Request> req) {
    return v.rt.RoundTrip(req);
}

internal static http.RoundTripper WrappedRoundTripper⁔(/*this*/ ref trackedTransport v) {
    return v.rt;
}

internal static (tlsCacheKey, bool, error) tlsConfigKey(ref Config c) {
    var err = loadTLSFiles(ref c); if (err != nil) {
        return (new tlsCacheKey(), false, err);
    }

    if (c.Proxy != nil) {
        return (new tlsCacheKey(), false, default);
    }

    var evalᴛ1 = strings.Join(c.TLS.NextProtos, ",");
    var k = new tlsCacheKey(
        insecure: c.TLS.Insecure,
        serverName: c.TLS.ServerName,
        nextProtos: evalᴛ1,
        disableCompression: c.DisableCompression,
        getCert: c.TLS.GetCertHolder,
        dial: c.DialHolder
    );

    if (c.TLS.ReloadTLSFiles) {
        k.certFile = c.TLS.CertFile;
        k.keyFile = c.TLS.KeyFile;
    } else {
        k.certData = (@string)c.TLS.CertData;
        k.keyData = (@string)c.TLS.KeyData;
    }

    if (c.TLS.ReloadCAFiles) {
        k.caFile = c.TLS.CAFile;
    } else {
        k.caData = (@string)c.TLS.CAData;
    }

    return (k, true, default);
}

} // end transport_package
