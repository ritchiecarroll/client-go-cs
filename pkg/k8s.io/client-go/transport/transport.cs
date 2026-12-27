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
using tls = crypto.tls_package;
using x509 = crypto.x509_package;
using pem = encoding.pem_package;
using fmt = fmt_package;
using http = go.net.http_package;
using os = os_package;
using sync = sync_package;
using time = time_package;
using utilnet = go.k8s.io.apimachinery.pkg.util.net_package;
using clientgofeaturegate = go.k8s.io.client_go.features_package;
using metrics = go.k8s.io.client_go.tools.metrics_package;
using klog = go.k8s.io.klog.v2.klog_package;
using crypto;
using encoding;
using features = go.k8s.io.client_go.features_package;
using github.com.go_logr;
using go.k8s.io.apimachinery.pkg.util;
using go.k8s.io.client_go;
using go.k8s.io.client_go.tools;
using go.k8s.io.klog.v2;
using go.net;
using logr = github.com.go_logr.logr_package;
using ꓸꓸꓸWrapperFunc = variadic<transport_package.WrapperFunc>;

partial class transport_package {

public static (http.RoundTripper, error) New(ж<Config> Ꮡconfig) {
    ref var config = ref Ꮡconfig.DerefOrNull();

    metrics.EnsureRegistered();
    if (config.Transport != nil && (config.HasCA() || config.HasCertAuth() || config.HasCertCallback() || config.TLS.Insecure)) {
        return (default, fmt.Errorf("using a custom transport with TLS certificate options or the insecure flag is not allowed"u8));
    }

    if (!isValidHolders(ref (Ꮡconfig).DerefOrNull())) {
        return (default, fmt.Errorf("misconfigured holder for dialer or cert callback"u8));
    }

    http.RoundTripper rt = default;
    error err = default;

    if (config.Transport != nil) {
        rt = config.Transport;
    } else {
        (rt, err) = tlsCache.get(Ꮡconfig);
        if (err != nil) {
            return (default, err);
        }
    }

    return HTTPWrappersForConfig(Ꮡconfig, rt);
}

internal static bool isValidHolders(ref Config config) {
    if (config.TLS.GetCertHolder != nil && config.TLS.GetCertHolder.GetCert == nil) {
        return false;
    }

    if (config.DialHolder != nil && config.DialHolder.Dial == nil) {
        return false;
    }

    return true;
}

public static (ж<tls.Config>, error) TLSConfigFor(ж<Config> Ꮡc) {
    ref var c = ref Ꮡc.DerefOrNull();

    if (!(c.HasCA() || c.HasCertAuth() || c.HasCertCallback() || c.TLS.Insecure || len(c.TLS.ServerName) > 0 || len(c.TLS.NextProtos) > 0)) {
        return (default, default);
    }
    if (c.HasCA() && c.TLS.Insecure) {
        return (default, fmt.Errorf("specifying a root certificates file with the insecure flag is not allowed"u8));
    }
    {
        var err = loadTLSFiles(ref (Ꮡc).DerefOrNull()); if (err != nil) {
            return (default, err);
        }
    }

    var tlsConfig = Ꮡ(new tls.Config(
        MinVersion: tls.VersionTLS12,
        InsecureSkipVerify: c.TLS.Insecure,
        ServerName: c.TLS.ServerName,
        NextProtos: c.TLS.NextProtos
    ));

    if (c.HasCA()) {
        var (rootCAs, err) = rootCertPool(c.TLS.CAData);
        if (err != nil) {
            return (default, fmt.Errorf("unable to load root certificates: %w"u8, err));
        }
        tlsConfig.RootCAs = rootCAs;
    }

    ж<tls.Certificate> staticCert = default;
    if (c.HasCertAuth() && !c.TLS.ReloadTLSFiles) {
        ref var cert = ref heap<tls.Certificate>(out var Ꮡcert);
        (cert, var err) = tls.X509KeyPair(c.TLS.CertData, c.TLS.KeyData);
        if (err != nil) {
            return (default, err);
        }
        staticCert = Ꮡcert;
    }

    Func<(ж<tls.Certificate>, error)> dynamicCertLoader = default;
    if (c.TLS.ReloadTLSFiles) {
        dynamicCertLoader = cachingCertificateLoader(c.TLS.CertFile, c.TLS.KeyFile);
    }

    if (c.HasCertAuth() || c.HasCertCallback()) {
        var dynamicCertLoaderʗ1 = dynamicCertLoader;
        var staticCertʗ1 = staticCert;
        tlsConfig.GetClientCertificate = [GoFunc("TLSConfigFor.func1")] (ж<tls.Certificate>, error) (ж<tls.CertificateRequestInfo> _) => {
            if (staticCertʗ1 != nil) {
                return (staticCertʗ1, default);
            }
            if (dynamicCertLoaderʗ1 != nil) {
                return dynamicCertLoaderʗ1();
            }
            if (Ꮡc.Value.HasCertCallback()) {
                var (cert, err) = Ꮡc.Value.TLS.GetCertHolder.GetCert();
                if (err != nil) {
                    return (default, err);
                }
                if (cert != nil) {
                    return (cert, default);
                }
            }

            return (Ꮡ(new tls.Certificate()), default);
        };
    }

    return (tlsConfig, default);
}

internal static partial error loadTLSFiles(ref Config c) {
    if (clientgofeaturegate.FeatureGates().Enabled(clientgofeaturegate.ClientsAllowCARotation)) {
        if (len(c.TLS.CAFile) > 0 && len(c.TLS.CAData) == 0) {
            c.TLS.ReloadCAFiles = true;
        }
    } else if (c.TLS.ReloadCAFiles) {
        return fmt.Errorf("ReloadCAFiles=true requires ClientsAllowCARotation to be enabled"u8);
    }

    if (len(c.TLS.CertFile) > 0 && len(c.TLS.CertData) == 0 && len(c.TLS.KeyFile) > 0 && len(c.TLS.KeyData) == 0) {
        c.TLS.ReloadTLSFiles = true;
    }

    error err = default;
    (c.TLS.CAData, err) = dataFromSliceOrFile(c.TLS.CAData, c.TLS.CAFile);
    if (err != nil) {
        return err;
    }

    (c.TLS.CertData, err) = dataFromSliceOrFile(c.TLS.CertData, c.TLS.CertFile);
    if (err != nil) {
        return err;
    }

    (c.TLS.KeyData, err) = dataFromSliceOrFile(c.TLS.KeyData, c.TLS.KeyFile);
    return err;
}

internal static (slice<byte>, error) dataFromSliceOrFile(slice<byte> data, @string @file) {
    if (len(data) > 0) {
        return (data, default);
    }
    if (len(@file) > 0) {
        var (fileData, err) = os.ReadFile(@file);
        if (err != nil) {
            return (slice<byte>([]), err);
        }
        return (fileData, default);
    }
    return (default, default);
}

internal static partial (ж<x509.CertPool>, error) rootCertPool(slice<byte> caData) {
    if (len(caData) == 0) {
        if (clientgofeaturegate.FeatureGates().Enabled(clientgofeaturegate.ClientsAllowCARotation)) {
            return (x509.NewCertPool(), default);
        }
        return (default, default);
    }

    var certPool = x509.NewCertPool();
    var ok = certPool.AppendCertsFromPEM(caData); if (!ok) {
        return (default, createErrorParsingCAData(caData));
    }
    return (certPool, default);
}

internal static error createErrorParsingCAData(slice<byte> pemCerts) {
    while (len(pemCerts) > 0) {
        ж<pem.Block> block = default;
        (block, pemCerts) = pem.Decode(pemCerts);
        if (block == nil) {
            return fmt.Errorf("unable to parse bytes as PEM block"u8);
        }

        if (block.Type != "CERTIFICATE"u8 || len(block.Headers) != 0) {
            continue;
        }

        var (_, err) = x509.ParseCertificate(block.Bytes); if (err != nil) {
            return fmt.Errorf("failed to parse certificate: %w"u8, err);
        }
    }
    return fmt.Errorf("no valid certificate authority data seen"u8);
}

public delegate http.RoundTripper WrapperFunc(http.RoundTripper rt);

public static WrapperFunc Wrappers(params ꓸꓸꓸWrapperFunc fnsʗp) {
    var fns = fnsʗp.slice();

    if (len(fns) == 0) {
        return default;
    }
    if (len(fns) == 2 && fns[0] == nil) {
        return fns[1];
    }
    var fnsʗ1 = fns;
    return [GoFunc("Wrappers.func1")] (http.RoundTripper rt) => {
        var @base = rt;
        foreach (var (_, fn) in range(fnsʗ1)) {
            if (fn != nil) {
                @base = fn(@base);
            }
        }
        return @base;
    };
}

public static WrapperFunc ContextCanceller(context.Context ctx, error err) {
    return [GoFunc("ContextCanceller.func1")] (http.RoundTripper rt) => new contextCancellerжRoundTripper(Ꮡ(new contextCanceller(
            ctx: ctx,
            rt: rt,
            err: err
        )));
}

partial struct contextCanceller {
    internal context.Context ctx;
    internal http.RoundTripper rt;
    internal error err;
}

internal static (ж<http.Response>, error) RoundTrip⁔(/*this*/ ref contextCanceller b, ж<http.Request> req) {
    var selᴛ1 = b.ctx.Done();
    switch (builtin.trySelect(ᐸꟷ(selᴛ1, ꓸꓸꓸ))) {
    case 0 when selᴛ1.ꟷᐳ(out _): {
        return (default, b.err);
    }
    default: {
        return b.rt.RoundTrip(req);
    }}
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object roundTripperTypeˢ = (@string)"roundTripperType"u8;

internal partial interface tryCancelRequest_canceler /*dyn*/ {
    void CancelRequest(ж<http.Request> _);
}

internal static void tryCancelRequest(http.RoundTripper rt, ж<http.Request> Ꮡreq) {
    ref var req = ref Ꮡreq.DerefOrNull();

    switch (rt.type()) {
    case {} ΔrtΔ1 when ΔrtΔ1._<tryCancelRequest_canceler>(out var rtΔ1): {
        rtΔ1.CancelRequest(Ꮡreq);
        break;
    }
    case {} ΔrtΔ1 when ΔrtΔ1._<utilnet.RoundTripperWrapper>(out var rtΔ1): {
        tryCancelRequest(rtΔ1.WrappedRoundTripper(), Ꮡreq);
        break;
    }
    default: {
        var rtΔ1 = rt;
        klog.FromContext(req.Context()).Info("Warning: unable to cancel request", roundTripperTypeˢ, fmt.Sprintf("%T"u8, rtΔ1));
        break;
    }}
}

partial struct certificateCacheEntry {
    internal ж<tls.Certificate> cert;
    internal error err;
    internal time.Time birth;
}

internal static bool isStale⁔(/*this*/ ref certificateCacheEntry c) {
    return time.Since(c.birth) > time.Second;
}

internal static certificateCacheEntry newCertificateCacheEntry(@string certFile, @string keyFile) {
    ref var cert = ref heap<tls.Certificate>(out var Ꮡcert);
    (cert, var err) = tls.LoadX509KeyPair(certFile, keyFile);
    return new certificateCacheEntry(cert: Ꮡcert, err: err, birth: time.Now());
}

internal static Func<(ж<tls.Certificate>, error)> cachingCertificateLoader(@string certFile, @string keyFile) {
    var current = newCertificateCacheEntry(certFile, keyFile);
    ref var currentMtx = ref heap(new sync.RWMutex(), out var ᏑcurrentMtx);

    return [GoFunc("cachingCertificateLoader.func1")] () => { GoFrame ᒐ = default; try {
        ᏑcurrentMtx.RLock();
        if (current.isStale()) {
            ᏑcurrentMtx.RUnlock();

            ᏑcurrentMtx.Lock();
            defer(ᏑcurrentMtx.Unlock, ref ᒐ);

            if (current.isStale()) {
                current = newCertificateCacheEntry(certFile, keyFile);
            }
        } else {
            defer(ᏑcurrentMtx.RUnlock, ref ᒐ);
        }

        return (current.cert, current.err);
    } catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } };
}

} // end transport_package
