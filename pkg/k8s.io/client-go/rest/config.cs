/*
Copyright 2016 The Kubernetes Authors.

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
using errors = errors_package;
using fmt = fmt_package;
using net = net_package;
using http = global::go.net.http_package;
using url = global::go.net.url_package;
using os = os_package;
using filepath = global::go.path.filepath_package;
using gruntime = runtime_package;
using strings = strings_package;
using time = time_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using serializer = global::go.k8s.io.apimachinery.pkg.runtime.serializer_package;
using cbor = global::go.k8s.io.apimachinery.pkg.runtime.serializer.cbor_package;
using features = global::go.k8s.io.client_go.features_package;
using version = global::go.k8s.io.client_go.pkg.version_package;
using clientcmdapi = global::go.k8s.io.client_go.tools.clientcmd.api_package;
using metrics = global::go.k8s.io.client_go.tools.metrics_package;
using transport = global::go.k8s.io.client_go.transport_package;
using certutil = global::go.k8s.io.client_go.util.cert_package;
using flowcontrol = global::go.k8s.io.client_go.util.flowcontrol_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using api = global::go.k8s.io.client_go.tools.clientcmd.api_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.runtime.serializer;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.pkg;
using global::go.k8s.io.client_go.tools;
using global::go.k8s.io.client_go.util;
using global::go.k8s.io.klog.v2;
using global::go.net;
using global::go.path;
using x509 = crypto.x509_package;

partial class rest_package {

public const float32 DefaultQPS = 5.0f;
public const nint DefaultBurst = 10;

public static error ErrNotInCluster = errors.New("unable to load in-cluster configuration, KUBERNETES_SERVICE_HOST and KUBERNETES_SERVICE_PORT must be defined");

partial struct Config {
    public @string Host;
    public @string APIPath;
    /*embed*/ public ContentConfig ContentConfig;
    public @string Username;
    public @string Password; /*`datapolicy:"password"`*/
    public @string BearerToken; /*`datapolicy:"token"`*/
    public @string BearerTokenFile;
    public ImpersonationConfig Impersonate;
    public ж<clientcmdapi.AuthProviderConfig> AuthProvider;
    public AuthProviderConfigPersister AuthConfigPersister;
    public ж<clientcmdapi.ExecConfig> ExecProvider;
    /*embed*/ public TLSClientConfig TLSClientConfig;
    public @string UserAgent;
    public bool DisableCompression;
    public http.RoundTripper Transport;
    public transport.WrapperFunc WrapTransport;
    public float32 QPS;
    public nint Burst;
    public flowcontrol.RateLimiter RateLimiter;
    public WarningHandler WarningHandler;
    public WarningHandlerWithContext WarningHandlerWithContext;
    public time.Duration Timeout;
    public Func<context.Context, @string, @string, (net.Conn, error)> Dial;
    public Func<ж<http.Request>, (ж<url.URL>, error)> Proxy;
}

internal static fmt.Stringer _ᴛ1ʗ = new ConfigжStringer(@new<Config>());
internal static fmt.GoStringer _ᴛ2ʗ = new ConfigжGoStringer(@new<Config>());

partial struct sanitizedConfig /*ж<Config>*/;

partial struct sanitizedAuthConfigPersister {
    /*embed*/ public AuthProviderConfigPersister AuthProviderConfigPersister;
}

internal static @string GoString⁔(/*this*/ sanitizedAuthConfigPersister _) {
    return "rest.AuthProviderConfigPersister(--- REDACTED ---)";
}
internal static @string String⁔(/*this*/ sanitizedAuthConfigPersister _) {
    return "rest.AuthProviderConfigPersister(--- REDACTED ---)";
}

partial struct sanitizedObject {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.runtime_package.Object Object;
}

internal static @string GoString⁔(/*this*/ sanitizedObject _) {
    return "runtime.Object(--- REDACTED ---)";
}
internal static @string String⁔(/*this*/ sanitizedObject _) {
    return "runtime.Object(--- REDACTED ---)";
}

internal static @string GoString⁔(/*this*/ ж<Config> Ꮡc) {
    return Ꮡc.String();
}

internal static @string String⁔(/*this*/ ж<Config> Ꮡc) {
    if (Ꮡc == nil) {
        return "<nil>";
    }
    var cc = new sanitizedConfig(CopyConfig(Ꮡc));
    if (cc.Password != ""u8) {
        cc.Password = "--- REDACTED ---";
    }
    if (cc.BearerToken != ""u8) {
        cc.BearerToken = "--- REDACTED ---";
    }
    if (cc.AuthConfigPersister != nil) {
        cc.AuthConfigPersister = new sanitizedAuthConfigPersister(cc.AuthConfigPersister);
    }
    if (cc.ExecProvider != nil && cc.ExecProvider.Config != nil) {
        cc.ExecProvider.Config = new sanitizedObject(Object: cc.ExecProvider.Config);
    }
    return fmt.Sprintf("%#v"u8, cc);
}

partial struct ImpersonationConfig {
    public @string UserName;
    public @string UID;
    public slice<@string> Groups;
    public map<@string, slice<@string>> Extra;
}

partial struct TLSClientConfig {
    public bool Insecure;
    public @string ServerName;
    public @string CertFile;
    public @string KeyFile;
    public @string CAFile;
    public slice<byte> CertData;
    public slice<byte> KeyData; /*`datapolicy:"security-key"`*/
    public slice<byte> CAData;
    public slice<@string> NextProtos;
}

internal static fmt.Stringer _ᴛ3ʗ = new TLSClientConfig();
internal static fmt.GoStringer _ᴛ4ʗ = new TLSClientConfig();

partial struct sanitizedTLSClientConfig /*TLSClientConfig*/;

internal static @string GoString⁔(/*this*/ TLSClientConfig c) {
    return c.String();
}

internal static @string String⁔(/*this*/ TLSClientConfig c) {
    var cc = new sanitizedTLSClientConfig(new TLSClientConfig(
        Insecure: c.Insecure,
        ServerName: c.ServerName,
        CertFile: c.CertFile,
        KeyFile: c.KeyFile,
        CAFile: c.CAFile,
        CertData: c.CertData,
        KeyData: c.KeyData,
        CAData: c.CAData,
        NextProtos: c.NextProtos
    ));
    if (len(cc.CertData) != 0) {
        cc.CertData = slice<byte>("--- TRUNCATED ---"u8);
    }
    if (len(cc.KeyData) != 0) {
        cc.KeyData = slice<byte>("--- REDACTED ---"u8);
    }
    return fmt.Sprintf("%#v"u8, cc);
}

partial struct ContentConfig {
    public @string AcceptContentTypes;
    public @string ContentType;
    public ж<schema.GroupVersion> GroupVersion;
    public runtime.NegotiatedSerializer NegotiatedSerializer;
}

public static (ж<RESTClient>, error) RESTClientFor(ж<Config> Ꮡconfig) {
    ref var config = ref Ꮡconfig.DerefOrNull();

    if (config.GroupVersion == nil) {
        return (default, fmt.Errorf("GroupVersion is required when initializing a RESTClient"u8));
    }
    if (config.NegotiatedSerializer == nil) {
        return (default, fmt.Errorf("NegotiatedSerializer is required when initializing a RESTClient"u8));
    }

    var (_, _, err) = DefaultServerUrlFor(Ꮡconfig);
    if (err != nil) {
        return (default, err);
    }

    (var httpClient, err) = HTTPClientFor(Ꮡconfig);
    if (err != nil) {
        return (default, err);
    }

    return RESTClientForConfigAndClient(Ꮡconfig, httpClient);
}

public static (ж<RESTClient>, error) RESTClientForConfigAndClient(ж<Config> Ꮡconfig, ж<http.Client> httpClient) {
    ref var config = ref Ꮡconfig.DerefOrNull();

    metrics.EnsureRegistered();

    if (config.GroupVersion == nil) {
        return (default, fmt.Errorf("GroupVersion is required when initializing a RESTClient"u8));
    }
    if (config.NegotiatedSerializer == nil) {
        return (default, fmt.Errorf("NegotiatedSerializer is required when initializing a RESTClient"u8));
    }

    var (baseURL, versionedAPIPath, err) = DefaultServerUrlFor(Ꮡconfig);
    if (err != nil) {
        return (default, err);
    }

    var rateLimiter = config.RateLimiter;
    if (rateLimiter == nil) {
        var qps = config.QPS;
        if (config.QPS == 0.0F) {
            qps = DefaultQPS;
        }
        nint burst = config.Burst;
        if (config.Burst == 0) {
            burst = DefaultBurst;
        }
        if (qps > 0F) {
            rateLimiter = flowcontrol.NewTokenBucketRateLimiter(qps, burst);
        }
    }

    schema.GroupVersion gv = default;
    if (config.GroupVersion != nil) {
        gv = config.GroupVersion.Value;
    }
    var evalᴛ1 = runtime.NewClientNegotiator(config.NegotiatedSerializer, gv);
    var clientContent = new ClientContentConfig(
        AcceptContentTypes: config.AcceptContentTypes,
        ContentType: config.ContentType,
        GroupVersion: gv,
        Negotiator: evalᴛ1
    );

    (var restClient, err) = NewRESTClient(baseURL, versionedAPIPath, clientContent, rateLimiter, httpClient);
    maybeSetWarningHandler(restClient, config.WarningHandler, config.WarningHandlerWithContext);
    return (restClient, err);
}

internal static void maybeSetWarningHandler(ж<RESTClient> Ꮡc, WarningHandler handler, WarningHandlerWithContext handlerWithContext) {
    ref var c = ref Ꮡc.DerefOrNull();

    if (Ꮡc == nil) {
        return;
    }
    switch (ᐧ) {
    case {} when handlerWithContext != nil: {
        c.warningHandler = handlerWithContext;
        break;
    }
    case {} when handler != nil: {
        c.warningHandler = new warningLoggerNopContext(l: handler);
        break;
    }}

}

public static (ж<RESTClient>, error) UnversionedRESTClientFor(ж<Config> Ꮡconfig) {
    ref var config = ref Ꮡconfig.DerefOrNull();

    if (config.NegotiatedSerializer == nil) {
        return (default, fmt.Errorf("NegotiatedSerializer is required when initializing a RESTClient"u8));
    }

    var (_, _, err) = DefaultServerUrlFor(Ꮡconfig);
    if (err != nil) {
        return (default, err);
    }

    (var httpClient, err) = HTTPClientFor(Ꮡconfig);
    if (err != nil) {
        return (default, err);
    }

    return UnversionedRESTClientForConfigAndClient(Ꮡconfig, httpClient);
}

public static (ж<RESTClient>, error) UnversionedRESTClientForConfigAndClient(ж<Config> Ꮡconfig, ж<http.Client> httpClient) {
    ref var config = ref Ꮡconfig.DerefOrNull();

    if (config.NegotiatedSerializer == nil) {
        return (default, fmt.Errorf("NegotiatedSerializer is required when initializing a RESTClient"u8));
    }

    var (baseURL, versionedAPIPath, err) = DefaultServerUrlFor(Ꮡconfig);
    if (err != nil) {
        return (default, err);
    }

    var rateLimiter = config.RateLimiter;
    if (rateLimiter == nil) {
        var qps = config.QPS;
        if (config.QPS == 0.0F) {
            qps = DefaultQPS;
        }
        nint burst = config.Burst;
        if (config.Burst == 0) {
            burst = DefaultBurst;
        }
        if (qps > 0F) {
            rateLimiter = flowcontrol.NewTokenBucketRateLimiter(qps, burst);
        }
    }

    var gv = metav1.SchemeGroupVersion;
    if (config.GroupVersion != nil) {
        gv = config.GroupVersion.Value;
    }
    var evalᴛ1 = runtime.NewClientNegotiator(config.NegotiatedSerializer, gv);
    var clientContent = new ClientContentConfig(
        AcceptContentTypes: config.AcceptContentTypes,
        ContentType: config.ContentType,
        GroupVersion: gv,
        Negotiator: evalᴛ1
    );

    (var restClient, err) = NewRESTClient(baseURL, versionedAPIPath, clientContent, rateLimiter, httpClient);
    maybeSetWarningHandler(restClient, config.WarningHandler, config.WarningHandlerWithContext);
    return (restClient, err);
}

public static error SetKubernetesDefaults(ж<Config> Ꮡconfig) {
    ref var config = ref Ꮡconfig.DerefOrNull();

    if (len(config.UserAgent) == 0) {
        config.UserAgent = DefaultKubernetesUserAgent();
    }
    return default;
}

internal static @string adjustCommit(@string c) {
    if (len(c) == 0) {
        return "unknown";
    }
    if (len(c) > 7) {
        return c[..7];
    }
    return c;
}

internal static @string adjustVersion(@string v) {
    if (len(v) == 0) {
        return "unknown";
    }
    var seg = strings.SplitN(v, "-", 2);
    return seg[0];
}

internal static @string adjustCommand(@string p) {
    if (len(p) == 0) {
        return "unknown";
    }
    return filepath.Base(p);
}

internal static @string buildUserAgent(@string command, @string version, @string os, @string arch, @string commit) {
    return fmt.Sprintf(
        "%s/%s (%s/%s) kubernetes/%s"u8, command, version, os, arch, commit);
}

public static @string DefaultKubernetesUserAgent() {
    return buildUserAgent(
        adjustCommand(os.Args[0]),
        adjustVersion(version.Get().GitVersion),
        gruntime.GOOS,
        gruntime.GOARCH,
        adjustCommit(version.Get().GitCommit));
}

public static (ж<Config>, error) InClusterConfig() {
    @string tokenFile = "/var/run/secrets/kubernetes.io/serviceaccount/token";
    @string rootCAFile = "/var/run/secrets/kubernetes.io/serviceaccount/ca.crt";
    @string host = os.Getenv("KUBERNETES_SERVICE_HOST");
    @string port = os.Getenv("KUBERNETES_SERVICE_PORT");
    if (len(host) == 0 || len(port) == 0) {
        return (default, ErrNotInCluster);
    }

    var (token, err) = os.ReadFile(tokenFile);
    if (err != nil) {
        return (default, err);
    }

    ref var tlsClientConfig = ref heap<TLSClientConfig>(new TLSClientConfig(), out var ᏑtlsClientConfig);

    var (_, errΔ1) = certutil.NewPool(rootCAFile); if (errΔ1 != nil) {
        klog.Errorf("Expected to load root CA config from %s, but got err: %v", rootCAFile, errΔ1);
    } else {
        tlsClientConfig.CAFile = rootCAFile;
    }

    return (Ꮡ(new Config(
        Host: "https://"u8 + net.JoinHostPort(host, port),
        TLSClientConfig: tlsClientConfig,
        BearerToken: ((@string)token),
        BearerTokenFile: tokenFile
    )), default);
}

public static bool IsConfigTransportTLS(Config configʗp) {
    ref var config = ref heap(configʗp, out var Ꮡconfig);

    var (baseURL, _, err) = DefaultServerUrlFor(Ꮡconfig);
    if (err != nil) {
        return false;
    }
    return baseURL.Scheme == "https"u8;
}

public static error LoadTLSFiles(ж<Config> Ꮡc) {
    ref var c = ref Ꮡc.DerefOrNull();

    error err = default;
    (c.CAData, err) = dataFromSliceOrFile(c.CAData, c.CAFile);
    if (err != nil) {
        return err;
    }

    (c.CertData, err) = dataFromSliceOrFile(c.CertData, c.CertFile);
    if (err != nil) {
        return err;
    }

    (c.KeyData, err) = dataFromSliceOrFile(c.KeyData, c.KeyFile);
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

public static ж<Config> AddUserAgent(ж<Config> Ꮡconfig, @string userAgent) {
    ref var config = ref Ꮡconfig.DerefOrNull();

    @string fullUserAgent = DefaultKubernetesUserAgent() + "/"u8 + userAgent;
    config.UserAgent = fullUserAgent;
    return Ꮡconfig;
}

public static ж<Config> AnonymousClientConfig(ж<Config> Ꮡconfig) {
    ref var config = ref Ꮡconfig.DerefOrNull();

    return Ꮡ(new Config(
        Host: config.Host,
        APIPath: config.APIPath,
        ContentConfig: config.ContentConfig,
        TLSClientConfig: new TLSClientConfig(
            Insecure: config.Insecure,
            ServerName: config.ServerName,
            CAFile: config.TLSClientConfig.CAFile,
            CAData: config.TLSClientConfig.CAData,
            NextProtos: config.TLSClientConfig.NextProtos
        ),
        RateLimiter: config.RateLimiter,
        WarningHandler: config.WarningHandler,
        WarningHandlerWithContext: config.WarningHandlerWithContext,
        UserAgent: config.UserAgent,
        DisableCompression: config.DisableCompression,
        QPS: config.QPS,
        Burst: config.Burst,
        Timeout: config.Timeout,
        Dial: config.Dial,
        Proxy: config.Proxy
    ));
}

public static partial ж<Config> CopyConfig(ж<Config> Ꮡconfig) {
    ref var config = ref Ꮡconfig.DerefOrNull();

    var c = Ꮡ(new Config(
        Host: config.Host,
        APIPath: config.APIPath,
        ContentConfig: config.ContentConfig,
        Username: config.Username,
        Password: config.Password,
        BearerToken: config.BearerToken,
        BearerTokenFile: config.BearerTokenFile,
        Impersonate: new ImpersonationConfig(
            UserName: config.Impersonate.UserName,
            UID: config.Impersonate.UID,
            Groups: config.Impersonate.Groups,
            Extra: config.Impersonate.Extra
        ),
        AuthProvider: config.AuthProvider,
        AuthConfigPersister: config.AuthConfigPersister,
        ExecProvider: config.ExecProvider,
        TLSClientConfig: new TLSClientConfig(
            Insecure: config.TLSClientConfig.Insecure,
            ServerName: config.TLSClientConfig.ServerName,
            CertFile: config.TLSClientConfig.CertFile,
            KeyFile: config.TLSClientConfig.KeyFile,
            CAFile: config.TLSClientConfig.CAFile,
            CertData: config.TLSClientConfig.CertData,
            KeyData: config.TLSClientConfig.KeyData,
            CAData: config.TLSClientConfig.CAData,
            NextProtos: config.TLSClientConfig.NextProtos
        ),
        UserAgent: config.UserAgent,
        DisableCompression: config.DisableCompression,
        Transport: config.Transport,
        WrapTransport: config.WrapTransport,
        QPS: config.QPS,
        Burst: config.Burst,
        RateLimiter: config.RateLimiter,
        WarningHandler: config.WarningHandler,
        WarningHandlerWithContext: config.WarningHandlerWithContext,
        Timeout: config.Timeout,
        Dial: config.Dial,
        Proxy: config.Proxy
    ));
    if (config.ExecProvider != nil && config.ExecProvider.Config != nil) {
        var evalᴛ1 = config.ExecProvider.Config.DeepCopyObject();
        c.ExecProvider.Config = evalᴛ1;
    }
    return c;
}

public static partial serializer.CodecFactory CodecFactoryForGeneratedClient(ж<runtime.Scheme> scheme, serializer.CodecFactory codecs) {
    if (!features.FeatureGates().Enabled(features.ClientsAllowCBOR)) {
        return codecs;
    }

    return serializer.NewCodecFactory(scheme, serializer.WithSerializer(cbor.NewSerializerInfo));
}

} // end rest_package
