/*
Copyright 2018 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.plugin.pkg.client.auth;

using bytes = bytes_package;
using tls = crypto.tls_package;
using x509 = crypto.x509_package;
using errors = errors_package;
using fmt = fmt_package;
using io = io_package;
using net = net_package;
using http = global::go.net.http_package;
using os = os_package;
using exec = global::go.os.exec_package;
using filepath = path.filepath_package;
using reflect = reflect_package;
using strings = strings_package;
using sync = sync_package;
using time = time_package;
using term = golang.org.x.term_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using serializer = global::go.k8s.io.apimachinery.pkg.runtime.serializer_package;
using utilnet = global::go.k8s.io.apimachinery.pkg.util.net_package;
using sets = global::go.k8s.io.apimachinery.pkg.util.sets_package;
using clientauthentication = global::go.k8s.io.client_go.pkg.apis.clientauthentication_package;
using install = global::go.k8s.io.client_go.pkg.apis.clientauthentication.install_package;
using clientauthenticationv1 = global::go.k8s.io.client_go.pkg.apis.clientauthentication.v1_package;
using clientauthenticationv1beta1 = global::go.k8s.io.client_go.pkg.apis.clientauthentication.v1beta1_package;
using api = global::go.k8s.io.client_go.tools.clientcmd.api_package;
using metrics = global::go.k8s.io.client_go.tools.metrics_package;
using transport = global::go.k8s.io.client_go.transport_package;
using connrotation = global::go.k8s.io.client_go.util.connrotation_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using clock = global::go.k8s.io.utils.clock_package;
using dump = global::go.k8s.io.utils.dump_package;
using context = context_package;
using crypto;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.client_go;
using global::go.k8s.io.client_go.pkg.apis;
using global::go.k8s.io.client_go.pkg.apis.clientauthentication;
using global::go.k8s.io.client_go.tools;
using global::go.k8s.io.client_go.tools.clientcmd;
using global::go.k8s.io.client_go.util;
using global::go.k8s.io.klog.v2;
using global::go.k8s.io.utils;
using global::go.net;
using global::go.os;
using golang.org.x;
using path;

partial class exec_package {

internal static readonly @string execInfoEnv = "KUBERNETES_EXEC_INFO"u8;
internal static readonly @string installHintVerboseHelp = """


It looks like you are trying to use a client-go credential plugin that is not installed.

To learn more about this feature, consult the documentation available at:
      https://kubernetes.io/docs/reference/access-authn-authz/authentication/#client-go-credential-plugins
"""u8.Raw();

internal static ж<runtime.Scheme> scheme = runtime.NewScheme();
internal static serializer.CodecFactory codecs = serializer.NewCodecFactory(scheme);

internal static void init() {
    install.Install(scheme);
}

internal static ж<cache> globalCache = newCache();
internal static map<@string, schema.GroupVersion> apiVersions = new map<@string, schema.GroupVersion>{
    [clientauthenticationv1beta1.SchemeGroupVersion.String()] = clientauthenticationv1beta1.SchemeGroupVersion,
    [clientauthenticationv1.SchemeGroupVersion.String()] = clientauthenticationv1.SchemeGroupVersion
};

internal static ж<cache> newCache() {
    return Ꮡ(new cache(m: new map<@string, ж<Authenticator>>()));
}

internal partial struct cacheKey_key /*dyn*/ {
    internal ж<api.ExecConfig> conf;
    internal ж<clientauthentication.Cluster> cluster;
}

internal static @string cacheKey(ж<api.ExecConfig> conf, ж<clientauthentication.Cluster> cluster) {
    var key = new cacheKey_key(
        conf: conf,
        cluster: cluster
    );
    return dump.Pretty(key);
}

partial struct cache {
    internal sync.Mutex mu;
    internal map<@string, ж<Authenticator>> m;
}

internal static (ж<Authenticator>, bool) get⁔(/*this*/ ж<cache> Ꮡc, @string s) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    c.mu.Lock();
    /* defer c.mu.Unlock() */ ᒐd1 = true;
    var (a, ok) = c.m[s, ꟷ];
    return (a, ok);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

internal static ж<Authenticator> put⁔(/*this*/ ж<cache> Ꮡc, @string s, ж<Authenticator> a) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var c = ref Ꮡc.DerefOrNull();

    c.mu.Lock();
    /* defer c.mu.Unlock() */ ᒐd1 = true;
    var (existing, ok) = c.m[s, ꟷ];
    if (ok) {
        return existing;
    }
    c.m[s] = a;
    return a;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡc.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

partial struct sometimes {
    internal nint threshold;
    internal time.Duration interval;
    internal clock.Clock clock;
    internal sync.Mutex mu;
    internal nint count;
    internal time.Time window;
}

internal static void Do⁔(/*this*/ ж<sometimes> Ꮡs, Action f) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var s = ref Ꮡs.DerefOrNull();

    s.mu.Lock();
    /* defer s.mu.Unlock() */ ᒐd1 = true;

    var now = s.clock.Now();
    if (s.window.IsZero()) {
        s.window = now;
    }

    var inWindow = now.Sub(s.window) < s.interval; if (!inWindow) {
        s.window = now;
        s.count = 0;
    }

    var underThreshold = s.count < s.threshold; if (underThreshold) {
        s.count++;
        f();
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡs.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

public static (ж<Authenticator>, error) GetAuthenticator(ж<api.ExecConfig> config, ж<clientauthentication.Cluster> cluster) {
    metrics.EnsureRegistered();
    return newAuthenticator(globalCache, term.IsTerminal, config, cluster);
}

internal static (ж<Authenticator>, error) newAuthenticator(ж<cache> c, Func<nint, bool> isTerminalFunc, ж<api.ExecConfig> Ꮡconfig, ж<clientauthentication.Cluster> cluster) {
    ref var config = ref Ꮡconfig.DerefOrNull();

    @string key = cacheKey(Ꮡconfig, cluster);
    var (aΔ1, okΔ1) = c.get(key); if (okΔ1) {
        return (aΔ1, default);
    }

    ref var gv = ref heap<schema.GroupVersion>(out var Ꮡgv);
    (gv, var ok) = apiVersions[config.APIVersion, ꟷ];
    if (!ok) {
        return (default, fmt.Errorf("exec plugin: invalid apiVersion %q"u8, config.APIVersion));
    }

    var connTracker = connrotation.NewConnectionTracker();
    var defaultDialer = connrotation.NewDialerWithTracker(
        new connrotation.DialFunc((Ꮡ(new net.Dialer(Timeout: (time.Duration)(30000000000L), KeepAlive: (time.Duration)(30000000000L)))).DialContext),
        connTracker);

    var err = ValidatePluginPolicy(config.PluginPolicy); if (err != nil) {
        return (default, fmt.Errorf("invalid plugin policy: %w"u8, err));
    }

    var allowlistLookup = sets.New<@string>();
    foreach (var (_, entry) in range(config.PluginPolicy.Allowlist)) {
        if (entry.Command != ""u8) {
            allowlistLookup.Insert(entry.Command);
        }
    }

    var a = Ꮡ(new Authenticator(
        cmd: filepath.Clean(config.Command),
        args: config.Args,
        group: gv,
        cluster: cluster,
        provideClusterInfo: config.ProvideClusterInfo,

        allowlistLookup: allowlistLookup,
        execPluginPolicy: config.PluginPolicy,

        installHint: config.InstallHint,
        sometimes: Ꮡ(new sometimes(
            threshold: 10,
            interval: time.Hour,
            clock: new clock_RealClockᴠClock(new clock.RealClock())
        )),

        stdin: new os_FileжReader(os.Stdin),
        stderr: new os.FileжWriter(os.Stderr),
        interactiveFunc: [GoFunc("newAuthenticator.func1")] () => isInteractive(isTerminalFunc, ref (Ꮡconfig).DerefOrNull()),
        now: time.Now,
        environ: os.Environ,

        connTracker: connTracker
    ));

    foreach (var (_, env) in range(config.Env)) {
        a.env = append(a.env, env.Name + "="u8 + env.Value);
    }

    a.getCert = Ꮡ(new transport.GetCertHolder(GetCert: a.cert));
    a.dial = Ꮡ(new transport.DialHolder(Dial: defaultDialer.DialContext));

    return (c.put(key, a), default);
}

internal static (bool, error) isInteractive(Func<nint, bool> isTerminalFunc, ref api.ExecConfig config) {
    bool shouldBeInteractive = default;
    var exprᴛ1 = config.InteractiveMode;
    switch (ᐧ) {
    case {} when exprᴛ1 == api.NeverExecInteractiveMode: {
        shouldBeInteractive = false;
        break;
    }
    case {} when exprᴛ1 == api.IfAvailableExecInteractiveMode: {
        shouldBeInteractive = !config.StdinUnavailable && isTerminalFunc((nint)os.Stdin.Fd());
        break;
    }
    case {} when exprᴛ1 == api.AlwaysExecInteractiveMode: {
        if (!isTerminalFunc((nint)os.Stdin.Fd())) {
            return (false, errors.New("standard input is not a terminal"));
        }
        if (config.StdinUnavailable) {
            @string suffix = "";
            if (len(config.StdinUnavailableMessage) > 0) {
                suffix = fmt.Sprintf(": %s"u8, config.StdinUnavailableMessage);
            }
            return (false, fmt.Errorf("standard input is unavailable%s"u8, suffix));
        }
        shouldBeInteractive = true;
        break;
    }
    default: {
        return (false, fmt.Errorf("unknown interactiveMode: %q"u8, config.InteractiveMode));
    }}

    return (shouldBeInteractive, default);
}

partial struct Authenticator {
    internal @string cmd;
    internal slice<@string> args;
    internal schema.GroupVersion group;
    internal slice<@string> env;
    internal ж<clientauthentication.Cluster> cluster;
    internal bool provideClusterInfo;
    internal sets.Set<@string> allowlistLookup;
    internal api.PluginPolicy execPluginPolicy;
    internal ж<sometimes> sometimes;
    internal @string installHint;
    internal io.Reader stdin;
    internal io.Writer stderr;
    internal Func<(bool, error)> interactiveFunc;
    internal Func<time.Time> now;
    internal Func<slice<@string>> environ;
    internal ж<connrotation.ConnectionTracker> connTracker;
    internal sync.Mutex mu;
    internal ж<credentials> cachedCreds;
    internal time.Time exp;
    internal ж<transport.GetCertHolder> getCert;
    internal ж<transport.DialHolder> dial;
}

partial struct credentials {
    internal @string token; /*`datapolicy:"token"`*/
    internal ж<tls.Certificate> cert; /*`datapolicy:"secret-key"`*/
}

internal static error UpdateTransportConfig⁔(/*this*/ ж<Authenticator> Ꮡa, ж<transport.Config> Ꮡc) {
    ref var a = ref Ꮡa.DerefOrNull();
    ref var c = ref Ꮡc.DerefOrNull();

    if (c.HasTokenAuth() || c.HasBasicAuth() || c.HasCertAuth()) {
        return default;
    }

    c.Wrap([GoFunc("(*Authenticator).UpdateTransportConfig.func1")] (http.RoundTripper rt) => new roundTripperжRoundTripper(Ꮡ(new roundTripper(Ꮡa, rt))));

    if (c.HasCertCallback()) {
        return errors.New("can't add TLS certificate callback: transport.Config.TLS.GetCert already set");
    }
    c.TLS.GetCertHolder = a.getCert;

    if (c.DialHolder != nil) {
        if (c.DialHolder.Dial == nil) {
            return errors.New("invalid transport.Config.DialHolder: wrapped Dial function is nil");
        }

        var d = connrotation.NewDialerWithTracker((c.DialHolder.Dial is {} fnᴛ1 ? new connrotation.DialFunc(fnᴛ1) : null), a.connTracker);
        c.DialHolder = Ꮡ(new transport.DialHolder(Dial: d.DialContext));
    } else {
        c.DialHolder = a.dial;
    }

    return default;
}

internal static utilnet.RoundTripperWrapper _ᴛ1ʗ = new roundTripperжRoundTripperWrapper(Ꮡ(new roundTripper()));

partial struct roundTripper {
    internal ж<Authenticator> a;
    internal http.RoundTripper @base;
}

internal static http.RoundTripper WrappedRoundTripper⁔(/*this*/ ref roundTripper r) {
    return r.@base;
}

internal static partial (ж<http.Response>, error) RoundTrip⁔(/*this*/ ref roundTripper r, ж<http.Request> Ꮡreq) {
    ref var req = ref Ꮡreq.DerefOrNull();

    if (req.Header.Get("Authorization") != ""u8) {
        return r.@base.RoundTrip(Ꮡreq);
    }

    var (creds, err) = r.a.getCreds();
    if (err != nil) {
        return (default, fmt.Errorf("getting credentials: %v"u8, err));
    }
    if (creds.token != ""u8) {
        req.Header.Set("Authorization", "Bearer "u8 + creds.token);
    }

    (var res, err) = r.@base.RoundTrip(Ꮡreq);
    if (err != nil) {
        return (default, err);
    }
    if (res.StatusCode == http.StatusUnauthorized) {
        var errΔ1 = r.a.maybeRefreshCreds(creds); if (errΔ1 != nil) {
            klog.Errorf("refreshing credentials: %v", errΔ1);
        }
    }
    return (res, default);
}

internal static partial bool credsExpired⁔(/*this*/ ref Authenticator a) {
    if (a.exp.IsZero()) {
        return false;
    }
    return a.now().After(a.exp);
}

internal static (ж<tls.Certificate>, error) cert⁔(/*this*/ ж<Authenticator> Ꮡa) {
    var (creds, err) = Ꮡa.getCreds();
    if (err != nil) {
        return (default, err);
    }
    return (creds.cert, default);
}

internal static (ж<credentials>, error) getCreds⁔(/*this*/ ж<Authenticator> Ꮡa) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var a = ref Ꮡa.DerefOrNull();

    a.mu.Lock();
    /* defer a.mu.Unlock() */ ᒐd1 = true;

    if (a.cachedCreds != nil && !a.credsExpired()) {
        return (a.cachedCreds, default);
    }

    var err = Ꮡa.refreshCredsLocked(); if (err != nil) {
        return (default, err);
    }

    return (a.cachedCreds, default);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡa.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

internal static error maybeRefreshCreds⁔(/*this*/ ж<Authenticator> Ꮡa, ж<credentials> creds) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var a = ref Ꮡa.DerefOrNull();

    a.mu.Lock();
    /* defer a.mu.Unlock() */ ᒐd1 = true;

    if (creds != a.cachedCreds) {
        return default;
    }

    return Ꮡa.refreshCredsLocked();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡa.DerefOrNull().mu.Unlock(); ᒐ.Run(); } }

internal static partial error refreshCredsLocked⁔(/*this*/ ж<Authenticator> Ꮡa) {
    ref var a = ref Ꮡa.DerefOrNull();

    var (interactive, err) = a.interactiveFunc();
    if (err != nil) {
        return fmt.Errorf("exec plugin cannot support interactive mode: %w"u8, err);
    }

    var cred = Ꮡ(new clientauthentication.ExecCredential(
        Spec: new clientauthentication.ExecCredentialSpec(
            Interactive: interactive
        )
    ));
    if (a.provideClusterInfo) {
        cred.Spec.Cluster = a.cluster;
    }

    var env = appendꓸꓸꓸ(a.environ(), a.env);
    (var data, err) = runtime.Encode(codecs.LegacyCodec(a.group), new clientauthentication.ExecCredentialжObject(cred));
    if (err != nil) {
        return fmt.Errorf("encode ExecCredentials: %v"u8, err);
    }
    env = append(env, fmt.Sprintf("%s=%s"u8, execInfoEnv, data));

    var stdout = Ꮡ(new bytes.Buffer());
    var cmd = exec.Command(a.cmd, a.args.ꓸꓸꓸ);
    cmd.Env = env;
    cmd.Stderr = a.stderr;
    cmd.Stdout = new bytes_BufferжWriter(stdout);
    if (interactive) {
        cmd.Stdin = a.stdin;
    }

    err = a.updateCommandAndCheckAllowlistLocked(cmd);
    incrementPolicyMetric(err);
    if (err != nil) {
        return err;
    }

    err = cmd.Run();
    incrementCallsMetric(err);
    if (err != nil) {
        return Ꮡa.wrapCmdRunErrorLocked(err);
    }

    (_, var gvk, err) = codecs.UniversalDecoder(a.group).Decode(stdout.Bytes(), nil, new clientauthentication.ExecCredentialжObject(cred));
    if (err != nil) {
        return fmt.Errorf("decoding stdout: %v"u8, err);
    }
    if (gvk.Group != a.group.Group || gvk.Version != a.group.Version) {
        return fmt.Errorf("exec plugin is configured to use API version %s, plugin returned version %s"u8,
            a.group, new schema.GroupVersion(Group: gvk.Group, Version: gvk.Version));
    }

    if (cred.Status == nil) {
        return fmt.Errorf("exec plugin didn't return a status field"u8);
    }
    if (cred.Status.Token == ""u8 && cred.Status.ClientCertificateData == ""u8 && cred.Status.ClientKeyData == ""u8) {
        return fmt.Errorf("exec plugin didn't return a token or cert/key pair"u8);
    }
    if ((cred.Status.ClientCertificateData == ""u8) != (cred.Status.ClientKeyData == ""u8)) {
        return fmt.Errorf("exec plugin returned only certificate or key, not both"u8);
    }

    if (cred.Status.ExpirationTimestamp != nil) {
        a.exp = cred.Status.ExpirationTimestamp.ΔTime;
    } else {
        a.exp = new time.Time();
    }

    var newCreds = Ꮡ(new credentials(
        token: cred.Status.Token
    ));
    if (cred.Status.ClientKeyData != ""u8 && cred.Status.ClientCertificateData != ""u8) {
        ref var cert = ref heap<tls.Certificate>(out var Ꮡcert);
        (cert, var errΔ1) = tls.X509KeyPair(slice<byte>(cred.Status.ClientCertificateData), slice<byte>(cred.Status.ClientKeyData));
        if (errΔ1 != nil) {
            return fmt.Errorf("failed parsing client key/certificate: %v"u8, errΔ1);
        }

        (cert.Leaf, errΔ1) = x509.ParseCertificate(cert.ΔCertificate[0]);
        if (errΔ1 != nil) {
            return fmt.Errorf("failed parsing client leaf certificate: %v"u8, errΔ1);
        }
        newCreds.cert = Ꮡcert;
    }

    var oldCreds = a.cachedCreds;
    a.cachedCreds = newCreds;
    if (oldCreds != nil && !reflect.DeepEqual(oldCreds.cert.OrTypedNil(), a.cachedCreds.cert.OrTypedNil())) {
        if (oldCreds.cert != nil && oldCreds.cert.Leaf != nil) {
            var evalᴛ1 = time.Since(oldCreds.cert.Leaf.NotBefore);
            metrics.ClientCertRotationAge.Observe(evalᴛ1);
        }
        a.connTracker.CloseAll();
    }

    var expiry = new time.Time();
    if (a.cachedCreds.cert != nil && a.cachedCreds.cert.Leaf != nil) {
        expiry = a.cachedCreds.cert.Leaf.NotAfter;
    }
    expirationMetrics.set(Ꮡa, expiry);
    return default;
}

internal static error wrapCmdRunErrorLocked⁔(/*this*/ ж<Authenticator> Ꮡa, error err) {
    ref var a = ref Ꮡa.DerefOrNull();

    switch (err.type()) {
    case ж<exec.Error>: {
        ref var builder = ref heap<strings.Builder>(new strings.Builder(), out var Ꮡbuilder);
        fmt.Fprintf(new strings_BuilderжWriter(Ꮡbuilder), "exec: executable %s not found"u8, a.cmd);

        a.sometimes.Do([GoFunc("(*Authenticator).wrapCmdRunErrorLocked.func1")] () => {
            fmt.Fprint(new strings_BuilderжWriter(Ꮡbuilder), installHintVerboseHelp);
            if (Ꮡa.Value.installHint != ""u8) {
                fmt.Fprintf(new strings_BuilderжWriter(Ꮡbuilder), "\n\n%s"u8, Ꮡa.Value.installHint);
            }
        });

        return errors.New(builder.String());
    }
    case ж<exec.ExitError>: {
        var e = err._<ж<exec.ExitError>>();
        var evalᴛ1 = e.ProcessState.ExitCode();
        return fmt.Errorf(
            "exec: executable %s failed with exit code %d"u8,
            a.cmd,
            evalᴛ1);
    }
    default: {
        return fmt.Errorf("exec: %v"u8, err);
    }}

}

internal static error updateCommandAndCheckAllowlistLocked⁔(/*this*/ ref Authenticator a, ж<exec.Cmd> Ꮡcmd) {
    ref var cmd = ref Ꮡcmd.DerefOrNull();

    var exprᴛ1 = a.execPluginPolicy.PolicyType;
    switch (ᐧ) {
    case {} when exprᴛ1 == (api.PolicyType)(""u8) || exprᴛ1 == api.PluginPolicyAllowAll: {
        return default;
    }
    case {} when exprᴛ1 == api.PluginPolicyDenyAll: {
        return fmt.Errorf("plugin %q not allowed: policy set to %q"u8, a.cmd, api.PluginPolicyDenyAll);
    }
    case {} when exprᴛ1 == api.PluginPolicyAllowlist: {
        return a.checkAllowlistLocked(Ꮡcmd);
    }
    default: {
        return fmt.Errorf("unknown plugin policy %q"u8, a.execPluginPolicy.PolicyType);
    }}

}

internal static error checkAllowlistLocked⁔(/*this*/ ref Authenticator a, ж<exec.Cmd> Ꮡcmd) {
    ref var cmd = ref Ꮡcmd.DerefOrNull();

    if (a.allowlistLookup.Has(a.cmd) || a.allowlistLookup.Has(cmd.Path)) {
        return default;
    }

    @string cmdResolvedPath = default;
    error cmdResolvedErr = default;
    if (cmd.Path != a.cmd) {
        cmdResolvedPath = cmd.Path;
        cmdResolvedErr = cmd.Err;
    } else {
        (cmdResolvedPath, cmdResolvedErr) = exec.LookPath(cmd.Path);
        if (cmdResolvedPath != ""u8) {
            cmd.Path = cmdResolvedPath;
        }
    }

    if (cmdResolvedErr != nil) {
        return fmt.Errorf("plugin path %q cannot be resolved for credential plugin allowlist check: %w"u8, cmd.Path, cmdResolvedErr);
    }

    if (a.allowlistLookup.Has(cmdResolvedPath)) {
        return default;
    }

    a.resolveAllowListEntriesLocked(cmd.Path);

    if (a.allowlistLookup.Has(cmdResolvedPath)) {
        return default;
    }

    return fmt.Errorf("plugin path %q is not permitted by the credential plugin allowlist"u8, cmd.Path);
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object nameˢ = (@string)"name"u8;

internal static void resolveAllowListEntriesLocked⁔(/*this*/ ref Authenticator a, @string commandHint) {
    @string hintName = filepath.Base(commandHint);
    foreach (var (_, entry) in range(a.execPluginPolicy.Allowlist)) {
        @string entryBasename = filepath.Base(entry.Command);
        if (hintName != ""u8 && hintName != entryBasename) {
            continue;
        }
        var (entryResolvedPath, err) = exec.LookPath(entry.Command);
        if (err != nil) {
            klog.V(5).ErrorS(err, "resolving credential plugin allowlist", nameˢ, entry.Command);
            continue;
        }
        if (entryResolvedPath != ""u8) {
            a.allowlistLookup.Insert(entryResolvedPath);
        }
    }
}

public static error ValidatePluginPolicy(api.PluginPolicy policy) {
    var exprᴛ1 = policy.PolicyType;
    switch (ᐧ) {
    case {} when exprᴛ1 == (api.PolicyType)(""u8) || exprᴛ1 == api.PluginPolicyAllowAll || exprᴛ1 == api.PluginPolicyDenyAll: {
        if (policy.Allowlist != nil) {
            return fmt.Errorf("misconfigured credential plugin allowlist: plugin policy is %q but allowlist is non-nil"u8, policy.PolicyType);
        }
        return default;
    }
    case {} when exprᴛ1 == api.PluginPolicyAllowlist: {
        return validateAllowlist(policy.Allowlist);
    }
    default: {
        return fmt.Errorf("unknown plugin policy: %q"u8, policy.PolicyType);
    }}

}

internal static api.AllowlistEntry emptyAllowlistEntry;

internal static error validateAllowlist(slice<api.AllowlistEntry> list) {
    if (list == nil) {
        return fmt.Errorf("credential plugin policy set to %q, but allowlist is unspecified"u8, api.PluginPolicyAllowlist);
    }

    if (len(list) == 0) {
        return fmt.Errorf("credential plugin policy set to %q, but allowlist is empty; use %q policy instead"u8, api.PluginPolicyAllowlist, api.PluginPolicyDenyAll);
    }

    foreach (var (i, item) in range(list)) {
        if (item == emptyAllowlistEntry) {
            return fmt.Errorf("misconfigured credential plugin allowlist: empty allowlist entry #%d"u8, i + 1);
        }

        @string cleaned = filepath.Clean(item.Command); if (cleaned != item.Command) {
            return fmt.Errorf("non-normalized file path: %q vs %q"u8, item.Command, cleaned);
        } else if (item.Command == ""u8) {
            return fmt.Errorf("empty file path: %q"u8, item.Command);
        }
    }

    return default;
}

} // end exec_package
