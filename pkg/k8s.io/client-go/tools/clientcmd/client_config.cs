/*
Copyright 2014 The Kubernetes Authors.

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

using fmt = fmt_package;
using io = io_package;
using http = net.http_package;
using url = net.url_package;
using os = os_package;
using strings = strings_package;
using unicode = unicode_package;
using restclient = global::go.k8s.io.client_go.rest_package;
using clientauth = global::go.k8s.io.client_go.tools.auth_package;
using clientcmdapi = global::go.k8s.io.client_go.tools.clientcmd.api_package;
using klog = global::go.k8s.io.klog.v2.klog_package;
using api = global::go.k8s.io.client_go.tools.clientcmd.api_package;
using auth = global::go.k8s.io.client_go.tools.auth_package;
using fs = global::go.io.fs_package;
using global::go.io;
using global::go.k8s.io.client_go.tools.clientcmd;
using global::go.k8s.io.klog.v2;
using net;
using rest = global::go.k8s.io.client_go.rest_package;
using time = time_package;

partial class clientcmd_package {

internal static readonly @string clusterExtensionKey = "client.authentication.k8s.io/exec"u8;

public static readonly ж<clientcmdapi.Cluster> ᏑClusterDefaults = new StaticBox<clientcmdapi.Cluster>(new clientcmdapi.Cluster(Server: getDefaultServer()));
public static ref clientcmdapi.Cluster ClusterDefaults => ref ((StaticBox<clientcmdapi.Cluster>)ᏑClusterDefaults).ValueSlot;
public static readonly ж<DirectClientConfig> ᏑDefaultClientConfig = new StaticBox<DirectClientConfig>(default(DirectClientConfig));
public static ref DirectClientConfig DefaultClientConfig => ref ((StaticBox<DirectClientConfig>)ᏑDefaultClientConfig).ValueSlot;
internal static void initᴛDefaultClientConfig() { DefaultClientConfig = new DirectClientConfig(clientcmdapi.NewConfig().Value, "", Ꮡ(new ConfigOverrides(
    ClusterDefaults: ClusterDefaults
)), default, new ClientConfigLoadingRulesжConfigAccess(NewDefaultClientConfigLoadingRules()), new promptedCredentials()); }

internal static @string getDefaultServer() {
    @string server = os.Getenv("KUBERNETES_MASTER"); if (len(server) > 0) {
        return server;
    }
    return "http://localhost:8080";
}

partial interface ClientConfig {
    (clientcmdapi.Config, error) RawConfig();
    (ж<restclient.Config>, error) ClientConfig();
    (@string, bool, error) Namespace();
    ConfigAccess ConfigAccess();
}

partial interface OverridingClientConfig :
    ClientConfig
{
    (clientcmdapi.Config, error) MergedRawConfig();
}

public delegate restclient.AuthProviderConfigPersister PersistAuthProviderConfigForUser(@string user);

partial struct promptedCredentials {
    internal @string username;
    internal @string password; /*`datapolicy:"password"`*/
}

partial struct DirectClientConfig {
    internal clientcmdapi.Config config;
    internal @string contextName;
    internal ж<ConfigOverrides> overrides;
    internal io.Reader fallbackReader;
    internal ConfigAccess configAccess;
    internal promptedCredentials promptedCredentials;
}

public static OverridingClientConfig NewDefaultClientConfig(clientcmdapi.Config config, ж<ConfigOverrides> overrides) {
    return new DirectClientConfigжOverridingClientConfig(Ꮡ(new DirectClientConfig(config, config.CurrentContext, overrides, default, new ClientConfigLoadingRulesжConfigAccess(NewDefaultClientConfigLoadingRules()), new promptedCredentials())));
}

public static OverridingClientConfig NewNonInteractiveClientConfig(clientcmdapi.Config config, @string contextName, ж<ConfigOverrides> overrides, ConfigAccess configAccess) {
    return new DirectClientConfigжOverridingClientConfig(Ꮡ(new DirectClientConfig(config, contextName, overrides, default, configAccess, new promptedCredentials())));
}

public static OverridingClientConfig NewInteractiveClientConfig(clientcmdapi.Config config, @string contextName, ж<ConfigOverrides> overrides, io.Reader fallbackReader, ConfigAccess configAccess) {
    return new DirectClientConfigжOverridingClientConfig(Ꮡ(new DirectClientConfig(config, contextName, overrides, fallbackReader, configAccess, new promptedCredentials())));
}

public static (OverridingClientConfig, error) NewClientConfigFromBytes(slice<byte> configBytes) {
    var (config, err) = Load(configBytes);
    if (err != nil) {
        return (default, err);
    }

    return (new DirectClientConfigжOverridingClientConfig(Ꮡ(new DirectClientConfig(config.Value, "", Ꮡ(new ConfigOverrides()), default, default, new promptedCredentials()))), default);
}

public static partial (ж<restclient.Config>, error) RESTConfigFromKubeConfig(slice<byte> configBytes) {
    var (clientConfig, err) = NewClientConfigFromBytes(configBytes);
    if (err != nil) {
        return (default, err);
    }
    return clientConfig.ClientConfig();
}

internal static (clientcmdapi.Config, error) RawConfig⁔(/*this*/ ref DirectClientConfig config) {
    return (config.config, default);
}

internal static (clientcmdapi.Config, error) MergedRawConfig⁔(/*this*/ ж<DirectClientConfig> Ꮡconfig) {
    ref var config = ref Ꮡconfig.DerefOrNull();

    var errΔ1 = config.ConfirmUsable(); if (errΔ1 != nil) {
        return (new clientcmdapi.Config(), errΔ1);
    }
    var merged = Ꮡconfig.Ꮡconfig.DeepCopy();

    ref var mergedAuthInfo = ref heap<clientcmdapi.AuthInfo>(out var ᏑmergedAuthInfo);
    (mergedAuthInfo, var err) = config.getAuthInfo();
    if (err != nil) {
        return (new clientcmdapi.Config(), err);
    }
    var (mergedAuthInfoName, _) = config.getAuthInfoName();
    merged.AuthInfos[mergedAuthInfoName] = ᏑmergedAuthInfo;

    ref var mergedContext = ref heap<clientcmdapi.Context>(out var ᏑmergedContext);
    (mergedContext, err) = config.getContext();
    if (err != nil) {
        return (new clientcmdapi.Config(), err);
    }
    var (mergedContextName, _) = config.getContextName();
    merged.Contexts[mergedContextName] = ᏑmergedContext;
    merged.CurrentContext = mergedContextName;

    ref var configClusterInfo = ref heap<clientcmdapi.Cluster>(out var ᏑconfigClusterInfo);
    (configClusterInfo, err) = config.getCluster();
    if (err != nil) {
        return (new clientcmdapi.Config(), err);
    }
    var (configClusterName, _) = config.getClusterName();
    merged.Clusters[configClusterName] = ᏑconfigClusterInfo;
    return (merged.Value, default);
}

internal static (ж<restclient.Config>, error) ClientConfig⁔(/*this*/ ref DirectClientConfig config) {
    var (configAuthInfo, err) = config.getAuthInfo();
    if (err != nil) {
        return (default, err);
    }

    (_, err) = config.getContext();
    if (err != nil) {
        return (default, err);
    }

    (var configClusterInfo, err) = config.getCluster();
    if (err != nil) {
        return (default, err);
    }

    var errΔ1 = config.ConfirmUsable(); if (errΔ1 != nil) {
        return (default, errΔ1);
    }

    var clientConfig = Ꮡ(new restclient.Config());
    clientConfig.Host = configClusterInfo.Server;
    if (configClusterInfo.ProxyURL != ""u8) {
        var (u, errΔ2) = parseProxyURL(configClusterInfo.ProxyURL);
        if (errΔ2 != nil) {
            return (default, errΔ2);
        }
        clientConfig.Proxy = http.ProxyURL(u);
    }

    clientConfig.DisableCompression = configClusterInfo.DisableCompression;

    if (config.overrides != nil && len(config.overrides.Timeout) > 0) {
        var (timeout, errΔ3) = ParseTimeout(config.overrides.Timeout);
        if (errΔ3 != nil) {
            return (default, errΔ3);
        }
        clientConfig.Timeout = timeout;
    }

    {
        var (u, errΔ4) = url.ParseRequestURI(clientConfig.Host); if (errΔ4 == nil && u.Opaque == ""u8 && len(u.Path) > 1) {
            u.RawQuery = "";
            u.Fragment = "";
            clientConfig.Host = u.String();
        }
    }
    if (len(configAuthInfo.Impersonate) > 0) {
        clientConfig.Impersonate = new restclient.ImpersonationConfig(
            UserName: configAuthInfo.Impersonate,
            UID: configAuthInfo.ImpersonateUID,
            Groups: configAuthInfo.ImpersonateGroups,
            Extra: configAuthInfo.ImpersonateUserExtra
        );
    }

    if (restclient.IsConfigTransportTLS(clientConfig.Value)) {
        error errΔ5 = default;
        restclient.AuthProviderConfigPersister persister = default;
        if (config.configAccess != nil) {
            var (authInfoName, _) = config.getAuthInfoName();
            persister = PersisterForUser(config.configAccess, authInfoName);
        }
        (var userAuthPartialConfig, errΔ5) = config.getUserIdentificationPartialConfig(configAuthInfo, config.fallbackReader, persister, configClusterInfo);
        if (errΔ5 != nil) {
            return (default, errΔ5);
        }
        var errΔ6 = merge(clientConfig, userAuthPartialConfig); if (errΔ6 != nil) {
            return (default, errΔ6);
        }

        var serverAuthPartialConfig = getServerIdentificationPartialConfig(configClusterInfo);
        var errΔ7 = merge(clientConfig, serverAuthPartialConfig); if (errΔ7 != nil) {
            return (default, errΔ7);
        }
    }

    return (clientConfig, default);
}

internal static ж<restclient.Config> getServerIdentificationPartialConfig(clientcmdapi.Cluster configClusterInfo) {
    var configClientConfig = Ꮡ(new restclient.Config());
    configClientConfig.CAFile = configClusterInfo.CertificateAuthority;
    configClientConfig.CAData = configClusterInfo.CertificateAuthorityData;
    configClientConfig.Insecure = configClusterInfo.InsecureSkipTLSVerify;
    configClientConfig.ServerName = configClusterInfo.TLSServerName;

    return configClientConfig;
}

internal static (ж<restclient.Config>, error) getUserIdentificationPartialConfig⁔(/*this*/ ref DirectClientConfig config, clientcmdapi.AuthInfo configAuthInfo, io.Reader fallbackReader, restclient.AuthProviderConfigPersister persistAuthConfig, clientcmdapi.Cluster configClusterInfo) {
    var mergedConfig = Ꮡ(new restclient.Config());

    if (len(configAuthInfo.Token) > 0) {
        mergedConfig.BearerToken = configAuthInfo.Token;
        mergedConfig.BearerTokenFile = configAuthInfo.TokenFile;
    } else if (len(configAuthInfo.TokenFile) > 0) {
        var (tokenBytes, err) = os.ReadFile(configAuthInfo.TokenFile);
        if (err != nil) {
            return (default, err);
        }
        mergedConfig.BearerToken = (@string)tokenBytes;
        mergedConfig.BearerTokenFile = configAuthInfo.TokenFile;
    }
    if (len(configAuthInfo.Impersonate) > 0) {
        mergedConfig.Impersonate = new restclient.ImpersonationConfig(
            UserName: configAuthInfo.Impersonate,
            UID: configAuthInfo.ImpersonateUID,
            Groups: configAuthInfo.ImpersonateGroups,
            Extra: configAuthInfo.ImpersonateUserExtra
        );
    }
    if (len(configAuthInfo.ClientCertificate) > 0 || len(configAuthInfo.ClientCertificateData) > 0) {
        mergedConfig.CertFile = configAuthInfo.ClientCertificate;
        mergedConfig.CertData = configAuthInfo.ClientCertificateData;
        mergedConfig.KeyFile = configAuthInfo.ClientKey;
        mergedConfig.KeyData = configAuthInfo.ClientKeyData;
    }
    if (len(configAuthInfo.Username) > 0 || len(configAuthInfo.Password) > 0) {
        mergedConfig.Username = configAuthInfo.Username;
        mergedConfig.Password = configAuthInfo.Password;
    }
    if (configAuthInfo.AuthProvider != nil) {
        mergedConfig.AuthProvider = configAuthInfo.AuthProvider;
        mergedConfig.AuthConfigPersister = persistAuthConfig;
    }
    if (configAuthInfo.Exec != nil) {
        mergedConfig.ExecProvider = configAuthInfo.Exec;
        var evalᴛ1 = cleanANSIEscapeCodes(mergedConfig.ExecProvider.InstallHint);
        mergedConfig.ExecProvider.InstallHint = evalᴛ1;
        mergedConfig.ExecProvider.Config = configClusterInfo.Extensions[clusterExtensionKey];
    }

    if (!canIdentifyUser(mergedConfig.Value) && (fallbackReader != nil)) {
        if (len(config.promptedCredentials.username) > 0 && len(config.promptedCredentials.password) > 0) {
            mergedConfig.Username = config.promptedCredentials.username;
            mergedConfig.Password = config.promptedCredentials.password;
            return (mergedConfig, default);
        }
        var prompter = NewPromptingAuthLoader(fallbackReader);
        var (promptedAuthInfo, err) = prompter.Prompt();
        if (err != nil) {
            return (default, err);
        }
        var promptedConfig = makeUserIdentificationConfig(promptedAuthInfo.Value);
        var previouslyMergedConfig = mergedConfig;
        mergedConfig = Ꮡ(new restclient.Config());
        var errΔ1 = merge(mergedConfig, promptedConfig); if (errΔ1 != nil) {
            return (default, errΔ1);
        }
        var errΔ2 = merge(mergedConfig, previouslyMergedConfig); if (errΔ2 != nil) {
            return (default, errΔ2);
        }
        config.promptedCredentials.username = mergedConfig.Username;
        config.promptedCredentials.password = mergedConfig.Password;
    }

    return (mergedConfig, default);
}

internal static ж<restclient.Config> makeUserIdentificationConfig(clientauth.Info info) {
    var config = Ꮡ(new restclient.Config());
    config.Username = info.User;
    config.Password = info.Password;
    config.CertFile = info.CertFile;
    config.KeyFile = info.KeyFile;
    config.BearerToken = info.BearerToken;
    return config;
}

internal static bool canIdentifyUser(restclient.Config config) {
    return len(config.Username) > 0 || (len(config.CertFile) > 0 || len(config.CertData) > 0) || len(config.BearerToken) > 0 || config.AuthProvider != nil || config.ExecProvider != nil;
}

internal static @string cleanANSIEscapeCodes(@string s) {
    ref var spaceControlCharacters = ref heap<unicode.RangeTable>(new unicode.RangeTable(
        R16: [
            new(Lo: 0x0009, Hi: 0x000D, Stride: 1)
        ]
    ), out var ᏑspaceControlCharacters);

    var allowedRanges = slice<ж<unicode.RangeTable>>([
        unicode.L,
        unicode.M,
        unicode.N,
        unicode.P,
        unicode.S,
        unicode.Z,
        ᏑspaceControlCharacters
    ]);
    ref var builder = ref heap<strings.Builder>(new strings.Builder(), out var Ꮡbuilder);
    foreach (var (_, roon) in s) {
        if (unicode.IsOneOf(allowedRanges, roon)) {
            Ꮡbuilder.WriteRune(roon);
        } else {
            fmt.Fprintf(new strings_BuilderжWriter(Ꮡbuilder), "%U"u8, roon);
        }
    }
    return builder.String();
}

internal static (@string, bool, error) Namespace⁔(/*this*/ ref DirectClientConfig config) {
    if (config.overrides != nil && config.overrides.Context.Namespace != ""u8) {
        return (config.overrides.Context.Namespace, true, default);
    }

    var errΔ1 = config.ConfirmUsable(); if (errΔ1 != nil) {
        return ("", false, errΔ1);
    }

    var (configContext, err) = config.getContext();
    if (err != nil) {
        return ("", false, err);
    }

    if (len(configContext.Namespace) == 0) {
        return ("default", false, default);
    }

    return (configContext.Namespace, false, default);
}

internal static ConfigAccess ConfigAccess⁔(/*this*/ ref DirectClientConfig config) {
    return config.configAccess;
}

internal static error ConfirmUsable⁔(/*this*/ ref DirectClientConfig config) {
    var validationErrors = new slice<error>(0);

    ref var contextName = ref heap(new @string(), out var ᏑcontextName);
    if (len(config.contextName) != 0) {
        contextName = config.contextName;
    } else {
        contextName = config.config.CurrentContext;
    }

    if (len(contextName) > 0) {
        var (_, exists) = config.config.Contexts[contextName, ꟷ];
        if (!exists) {
            validationErrors = append(validationErrors, (error)(new errContextNotFoundжerror(Ꮡ(new errContextNotFound(contextName)))));
        }
    }

    var (authInfoName, _) = config.getAuthInfoName();
    var (authInfo, _) = config.getAuthInfo();
    validationErrors = appendꓸꓸꓸ(validationErrors, validateAuthInfo(authInfoName, authInfo));
    var (clusterName, _) = config.getClusterName();
    var (cluster, _) = config.getCluster();
    validationErrors = appendꓸꓸꓸ(validationErrors, validateClusterInfo(clusterName, cluster));
    if (len(validationErrors) == 1 && AreEqual(validationErrors[0], ErrEmptyCluster)) {
        return newErrConfigurationInvalid([ErrEmptyConfig]);
    }
    return newErrConfigurationInvalid(validationErrors);
}

internal static (@string, bool) getContextName⁔(/*this*/ ref DirectClientConfig config) {
    if (config.overrides != nil && len(config.overrides.CurrentContext) != 0) {
        return (config.overrides.CurrentContext, true);
    }
    if (len(config.contextName) != 0) {
        return (config.contextName, false);
    }

    return (config.config.CurrentContext, false);
}

internal static (@string, bool) getAuthInfoName⁔(/*this*/ ref DirectClientConfig config) {
    if (config.overrides != nil && len(config.overrides.Context.AuthInfo) != 0) {
        return (config.overrides.Context.AuthInfo, true);
    }
    var (context, _) = config.getContext();
    return (context.AuthInfo, false);
}

internal static (@string, bool) getClusterName⁔(/*this*/ ref DirectClientConfig config) {
    if (config.overrides != nil && len(config.overrides.Context.Cluster) != 0) {
        return (config.overrides.Context.Cluster, true);
    }
    var (context, _) = config.getContext();
    return (context.Cluster, false);
}

internal static (clientcmdapi.Context, error) getContext⁔(/*this*/ ref DirectClientConfig config) {
    var contexts = config.config.Contexts;
    var (contextName, @required) = config.getContextName();

    var mergedContext = clientcmdapi.NewContext();
    var (configContext, exists) = contexts[contextName, ꟷ]; if (exists) {
        var err = merge(mergedContext, configContext); if (err != nil) {
            return (new clientcmdapi.Context(), err);
        }
    } else if (@required) {
        return (new clientcmdapi.Context(), fmt.Errorf("context %q does not exist"u8, contextName));
    }
    if (config.overrides != nil) {
        var err = merge(mergedContext, config.overrides.ᏑContext); if (err != nil) {
            return (new clientcmdapi.Context(), err);
        }
    }

    return (mergedContext.Value, default);
}

internal static (clientcmdapi.AuthInfo, error) getAuthInfo⁔(/*this*/ ref DirectClientConfig config) {
    var authInfos = config.config.AuthInfos;
    var (authInfoName, @required) = config.getAuthInfoName();

    var mergedAuthInfo = clientcmdapi.NewAuthInfo();
    var (configAuthInfo, exists) = authInfos[authInfoName, ꟷ]; if (exists) {
        var err = merge(mergedAuthInfo, configAuthInfo); if (err != nil) {
            return (new clientcmdapi.AuthInfo(), err);
        }
    } else if (@required) {
        return (new clientcmdapi.AuthInfo(), fmt.Errorf("auth info %q does not exist"u8, authInfoName));
    }
    if (config.overrides != nil) {
        var err = merge(mergedAuthInfo, config.overrides.ᏑAuthInfo); if (err != nil) {
            return (new clientcmdapi.AuthInfo(), err);
        }

        if (len(config.overrides.AuthInfo.ClientKey) > 0 || len(config.overrides.AuthInfo.ClientKeyData) > 0) {
            mergedAuthInfo.ClientKey = config.overrides.AuthInfo.ClientKey;
            mergedAuthInfo.ClientKeyData = config.overrides.AuthInfo.ClientKeyData;
        }
        if (len(config.overrides.AuthInfo.ClientCertificate) > 0 || len(config.overrides.AuthInfo.ClientCertificateData) > 0) {
            mergedAuthInfo.ClientCertificate = config.overrides.AuthInfo.ClientCertificate;
            mergedAuthInfo.ClientCertificateData = config.overrides.AuthInfo.ClientCertificateData;
        }
    }

    return (mergedAuthInfo.Value, default);
}

internal static (clientcmdapi.Cluster, error) getCluster⁔(/*this*/ ref DirectClientConfig config) {
    var clusterInfos = config.config.Clusters;
    var (clusterInfoName, @required) = config.getClusterName();

    var mergedClusterInfo = clientcmdapi.NewCluster();
    if (config.overrides != nil) {
        var err = merge(mergedClusterInfo, config.overrides.ᏑClusterDefaults); if (err != nil) {
            return (new clientcmdapi.Cluster(), err);
        }
    }
    var (configClusterInfo, exists) = clusterInfos[clusterInfoName, ꟷ]; if (exists) {
        var err = merge(mergedClusterInfo, configClusterInfo); if (err != nil) {
            return (new clientcmdapi.Cluster(), err);
        }
    } else if (@required) {
        return (new clientcmdapi.Cluster(), fmt.Errorf("cluster %q does not exist"u8, clusterInfoName));
    }
    if (config.overrides != nil) {
        var err = merge(mergedClusterInfo, config.overrides.ᏑClusterInfo); if (err != nil) {
            return (new clientcmdapi.Cluster(), err);
        }
    }

    if (config.overrides != nil) {
        nint caLen = len(config.overrides.ClusterInfo.CertificateAuthority);
        nint caDataLen = len(config.overrides.ClusterInfo.CertificateAuthorityData);
        if (config.overrides.ClusterInfo.InsecureSkipTLSVerify || caLen > 0 || caDataLen > 0) {
            mergedClusterInfo.InsecureSkipTLSVerify = config.overrides.ClusterInfo.InsecureSkipTLSVerify;
            mergedClusterInfo.CertificateAuthority = config.overrides.ClusterInfo.CertificateAuthority;
            mergedClusterInfo.CertificateAuthorityData = config.overrides.ClusterInfo.CertificateAuthorityData;
        }

        if (config.overrides.ClusterInfo.TLSServerName != ""u8 || config.overrides.ClusterInfo.Server != ""u8) {
            mergedClusterInfo.TLSServerName = config.overrides.ClusterInfo.TLSServerName;
        }
    }

    return (mergedClusterInfo.Value, default);
}

partial struct inClusterClientConfig {
    internal ж<ConfigOverrides> overrides;
    internal Func<(ж<restclient.Config>, error)> inClusterConfigProvider;
}

internal static ClientConfig _ᴛ1ʗ = new inClusterClientConfigжClientConfig(Ꮡ(new inClusterClientConfig()));

internal static (clientcmdapi.Config, error) RawConfig⁔(/*this*/ ref inClusterClientConfig config) {
    return (new clientcmdapi.Config(), fmt.Errorf("inCluster environment config doesn't support multiple clusters"u8));
}

internal static partial (ж<restclient.Config>, error) ClientConfig⁔(/*this*/ ref inClusterClientConfig config) {
    var inClusterConfigProvider = config.inClusterConfigProvider;
    if (inClusterConfigProvider == nil) {
        inClusterConfigProvider = restclient.InClusterConfig;
    }

    var (icc, err) = inClusterConfigProvider();
    if (err != nil) {
        return (default, err);
    }

    if (config.overrides != nil) {
        @string server = config.overrides.ClusterInfo.Server; if (len(server) > 0) {
            icc.Host = server;
        }
        if (len(config.overrides.AuthInfo.Token) > 0 || len(config.overrides.AuthInfo.TokenFile) > 0) {
            icc.BearerToken = config.overrides.AuthInfo.Token;
            icc.BearerTokenFile = config.overrides.AuthInfo.TokenFile;
        }
        @string certificateAuthorityFile = config.overrides.ClusterInfo.CertificateAuthority; if (len(certificateAuthorityFile) > 0) {
            icc.TLSClientConfig.CAFile = certificateAuthorityFile;
        }
    }

    return (icc, default);
}

internal static (@string, bool, error) Namespace⁔(/*this*/ ref inClusterClientConfig config) {
    {
        @string ns = os.Getenv("POD_NAMESPACE"); if (ns != ""u8) {
            return (ns, false, default);
        }
    }

    var (data, err) = os.ReadFile("/var/run/secrets/kubernetes.io/serviceaccount/namespace"); if (err == nil) {
        @string ns = strings.TrimSpace((@string)data); if (len(ns) > 0) {
            return (ns, false, default);
        }
    }

    return ("default", false, default);
}

internal static ConfigAccess ConfigAccess⁔(/*this*/ ref inClusterClientConfig config) {
    return new ClientConfigLoadingRulesжConfigAccess(NewDefaultClientConfigLoadingRules());
}

internal static partial bool Possible⁔(/*this*/ ref inClusterClientConfig config) {
    var (fi, err) = os.Stat("/var/run/secrets/kubernetes.io/serviceaccount/token");
    return os.Getenv("KUBERNETES_SERVICE_HOST") != ""u8 && os.Getenv("KUBERNETES_SERVICE_PORT") != ""u8 && err == nil && !fi.IsDir();
}

public static partial (ж<restclient.Config>, error) BuildConfigFromFlags(@string masterUrl, @string kubeconfigPath) {
    if (kubeconfigPath == ""u8 && masterUrl == ""u8) {
        klog.Warning("Neither --kubeconfig nor --master was specified.  Using the inClusterConfig.  This might not work.");
        var (kubeconfig, err) = restclient.InClusterConfig();
        if (err == nil) {
            return (kubeconfig, default);
        }
        klog.Warning("error creating inClusterConfig, falling back to default config: ", err);
    }
    return NewNonInteractiveDeferredLoadingClientConfig(
        new ClientConfigLoadingRulesжClientConfigLoader(Ꮡ(new ClientConfigLoadingRules(ExplicitPath: kubeconfigPath))),
        Ꮡ(new ConfigOverrides(ClusterInfo: new clientcmdapi.Cluster(Server: masterUrl)))).ClientConfig();
}

public static partial (ж<restclient.Config>, error) BuildConfigFromKubeconfigGetter(@string masterUrl, KubeconfigGetter kubeconfigGetter) {
    var cc = NewNonInteractiveDeferredLoadingClientConfig(
        new ClientConfigGetterжClientConfigLoader(Ꮡ(new ClientConfigGetter(kubeconfigGetter: kubeconfigGetter))),
        Ꮡ(new ConfigOverrides(ClusterInfo: new clientcmdapi.Cluster(Server: masterUrl))));
    return cc.ClientConfig();
}

} // end clientcmd_package
