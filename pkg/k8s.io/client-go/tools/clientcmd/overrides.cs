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

using strconv = strconv_package;
using strings = strings_package;
using pflag = github.com.spf13.pflag_package;
using clientcmdapi = global::go.k8s.io.client_go.tools.clientcmd.api_package;
using api = global::go.k8s.io.client_go.tools.clientcmd.api_package;
using github.com.spf13;

partial class clientcmd_package {

partial struct ConfigOverrides {
    public clientcmdapi.AuthInfo AuthInfo;
    public clientcmdapi.Cluster ClusterDefaults;
    public clientcmdapi.Cluster ClusterInfo;
    public clientcmdapi.Context Context;
    public @string CurrentContext;
    public @string Timeout;
}

partial struct ConfigOverrideFlags {
    public AuthOverrideFlags AuthOverrideFlags;
    public ClusterOverrideFlags ClusterOverrideFlags;
    public ContextOverrideFlags ContextOverrideFlags;
    public FlagInfo CurrentContext;
    public FlagInfo Timeout;
}

partial struct AuthOverrideFlags {
    public FlagInfo ClientCertificate;
    public FlagInfo ClientKey;
    public FlagInfo Token;
    public FlagInfo Impersonate;
    public FlagInfo ImpersonateUID;
    public FlagInfo ImpersonateGroups;
    public FlagInfo Username;
    public FlagInfo Password;
}

partial struct ContextOverrideFlags {
    public FlagInfo ClusterName;
    public FlagInfo AuthInfoName;
    public FlagInfo Namespace;
}

partial struct ClusterOverrideFlags {
    public FlagInfo APIServer;
    public FlagInfo APIVersion;
    public FlagInfo CertificateAuthority;
    public FlagInfo InsecureSkipTLSVerify;
    public FlagInfo TLSServerName;
    public FlagInfo ProxyURL;
    public FlagInfo DisableCompression;
}

partial struct FlagInfo {
    public @string LongName;
    public @string ShortName;
    public @string Default;
    public @string Description;
}

internal static FlagInfo AddSecretAnnotation⁔(/*this*/ FlagInfo f, ж<pflag.FlagSet> flags) {
    flags.SetAnnotation(f.LongName, "classified", ["true"]);
    return f;
}

internal static FlagInfo BindStringFlag⁔(/*this*/ FlagInfo f, ж<pflag.FlagSet> flags, ж<@string> target) {
    if (len(f.LongName) > 0) {
        flags.StringVarP(target, f.LongName, f.ShortName, f.Default, f.Description);
    }
    return f;
}

internal static FlagInfo BindTransformingStringFlag⁔(/*this*/ FlagInfo f, ж<pflag.FlagSet> flags, ж<@string> target, Func<@string, (@string, error)> transformer) {
    if (len(f.LongName) > 0) {
        flags.VarP(new transformingStringValueжValue(newTransformingStringValue(f.Default, target, transformer)), f.LongName, f.ShortName, f.Description);
    }
    return f;
}

internal static FlagInfo BindStringArrayFlag⁔(/*this*/ FlagInfo f, ж<pflag.FlagSet> flags, ж<slice<@string>> target) {
    if (len(f.LongName) > 0) {
        var sliceVal = slice<@string>([]);
        if (len(f.Default) > 0) {
            sliceVal = [f.Default];
        }
        flags.StringArrayVarP(target, f.LongName, f.ShortName, sliceVal, f.Description);
    }
    return f;
}

internal static FlagInfo BindBoolFlag⁔(/*this*/ FlagInfo f, ж<pflag.FlagSet> flags, ж<bool> target) {
    if (len(f.LongName) > 0) {
        var (boolVal, err) = strconv.ParseBool(f.Default);
        if (err != nil) {
            boolVal = false;
        }

        flags.BoolVarP(target, f.LongName, f.ShortName, boolVal, f.Description);
    }
    return f;
}

public static readonly @string FlagClusterName = "cluster"u8;
public static readonly @string FlagAuthInfoName = "user"u8;
public static readonly @string FlagContext = "context"u8;
public static readonly @string FlagNamespace = "namespace"u8;
public static readonly @string FlagAPIServer = "server"u8;
public static readonly @string FlagTLSServerName = "tls-server-name"u8;
public static readonly @string FlagInsecure = "insecure-skip-tls-verify"u8;
public static readonly @string FlagCertFile = "client-certificate"u8;
public static readonly @string FlagKeyFile = "client-key"u8;
public static readonly @string FlagCAFile = "certificate-authority"u8;
public static readonly @string FlagEmbedCerts = "embed-certs"u8;
public static readonly @string FlagBearerToken = "token"u8;
public static readonly @string FlagImpersonate = "as"u8;
public static readonly @string FlagImpersonateUID = "as-uid"u8;
public static readonly @string FlagImpersonateGroup = "as-group"u8;
public static readonly @string FlagUsername = "username"u8;
public static readonly @string FlagPassword = "password"u8;
public static readonly @string FlagTimeout = "request-timeout"u8;
public static readonly @string FlagProxyURL = "proxy-url"u8;
public static readonly @string FlagDisableCompression = "disable-compression"u8;

public static ConfigOverrideFlags RecommendedConfigOverrideFlags(@string prefix) {
    return new ConfigOverrideFlags(
        AuthOverrideFlags: RecommendedAuthOverrideFlags(prefix),
        ClusterOverrideFlags: RecommendedClusterOverrideFlags(prefix),
        ContextOverrideFlags: RecommendedContextOverrideFlags(prefix),

        CurrentContext: new FlagInfo(prefix + FlagContext, "", "", "The name of the kubeconfig context to use"),
        Timeout: new FlagInfo(prefix + FlagTimeout, "", "0", "The length of time to wait before giving up on a single server request. Non-zero values should contain a corresponding time unit (e.g. 1s, 2m, 3h). A value of zero means don't timeout requests.")
    );
}

public static AuthOverrideFlags RecommendedAuthOverrideFlags(@string prefix) {
    return new AuthOverrideFlags(
        ClientCertificate: new FlagInfo(prefix + FlagCertFile, "", "", "Path to a client certificate file for TLS"),
        ClientKey: new FlagInfo(prefix + FlagKeyFile, "", "", "Path to a client key file for TLS"),
        Token: new FlagInfo(prefix + FlagBearerToken, "", "", "Bearer token for authentication to the API server"),
        Impersonate: new FlagInfo(prefix + FlagImpersonate, "", "", "Username to impersonate for the operation"),
        ImpersonateUID: new FlagInfo(prefix + FlagImpersonateUID, "", "", "UID to impersonate for the operation"),
        ImpersonateGroups: new FlagInfo(prefix + FlagImpersonateGroup, "", "", "Group to impersonate for the operation, this flag can be repeated to specify multiple groups."),
        Username: new FlagInfo(prefix + FlagUsername, "", "", "Username for basic authentication to the API server"),
        Password: new FlagInfo(prefix + FlagPassword, "", "", "Password for basic authentication to the API server")
    );
}

public static ClusterOverrideFlags RecommendedClusterOverrideFlags(@string prefix) {
    return new ClusterOverrideFlags(
        APIServer: new FlagInfo(prefix + FlagAPIServer, "", "", "The address and port of the Kubernetes API server"),
        CertificateAuthority: new FlagInfo(prefix + FlagCAFile, "", "", "Path to a cert file for the certificate authority"),
        InsecureSkipTLSVerify: new FlagInfo(prefix + FlagInsecure, "", "false", "If true, the server's certificate will not be checked for validity. This will make your HTTPS connections insecure"),
        TLSServerName: new FlagInfo(prefix + FlagTLSServerName, "", "", "If provided, this name will be used to validate server certificate. If this is not provided, hostname used to contact the server is used."),
        ProxyURL: new FlagInfo(prefix + FlagProxyURL, "", "", "If provided, this URL will be used to connect via proxy"),
        DisableCompression: new FlagInfo(prefix + FlagDisableCompression, "", "", "If true, opt-out of response compression for all requests to the server")
    );
}

public static ContextOverrideFlags RecommendedContextOverrideFlags(@string prefix) {
    return new ContextOverrideFlags(
        ClusterName: new FlagInfo(prefix + FlagClusterName, "", "", "The name of the kubeconfig cluster to use"),
        AuthInfoName: new FlagInfo(prefix + FlagAuthInfoName, "", "", "The name of the kubeconfig user to use"),
        Namespace: new FlagInfo(prefix + FlagNamespace, "n", "", "If present, the namespace scope for this CLI request")
    );
}

public static void BindOverrideFlags(ж<ConfigOverrides> overrides, ж<pflag.FlagSet> flags, ConfigOverrideFlags flagNames) {
    BindAuthInfoFlags(overrides.ᏑAuthInfo, flags, flagNames.AuthOverrideFlags);
    BindClusterFlags(overrides.ᏑClusterInfo, flags, flagNames.ClusterOverrideFlags);
    BindContextFlags(overrides.ᏑContext, flags, flagNames.ContextOverrideFlags);
    flagNames.CurrentContext.BindStringFlag(flags, overrides.ᏑCurrentContext);
    flagNames.Timeout.BindStringFlag(flags, overrides.ᏑTimeout);
}

public static void BindAuthInfoFlags(ж<clientcmdapi.AuthInfo> authInfo, ж<pflag.FlagSet> flags, AuthOverrideFlags flagNames) {
    flagNames.ClientCertificate.BindStringFlag(flags, authInfo.ᏑClientCertificate).AddSecretAnnotation(flags);
    flagNames.ClientKey.BindStringFlag(flags, authInfo.ᏑClientKey).AddSecretAnnotation(flags);
    flagNames.Token.BindStringFlag(flags, authInfo.ᏑToken).AddSecretAnnotation(flags);
    flagNames.Impersonate.BindStringFlag(flags, authInfo.ᏑImpersonate).AddSecretAnnotation(flags);
    flagNames.ImpersonateUID.BindStringFlag(flags, authInfo.ᏑImpersonateUID).AddSecretAnnotation(flags);
    flagNames.ImpersonateGroups.BindStringArrayFlag(flags, authInfo.ᏑImpersonateGroups).AddSecretAnnotation(flags);
    flagNames.Username.BindStringFlag(flags, authInfo.ᏑUsername).AddSecretAnnotation(flags);
    flagNames.Password.BindStringFlag(flags, authInfo.ᏑPassword).AddSecretAnnotation(flags);
}

public static void BindClusterFlags(ж<clientcmdapi.Cluster> clusterInfo, ж<pflag.FlagSet> flags, ClusterOverrideFlags flagNames) {
    flagNames.APIServer.BindStringFlag(flags, clusterInfo.ᏑServer);
    flagNames.CertificateAuthority.BindStringFlag(flags, clusterInfo.ᏑCertificateAuthority);
    flagNames.InsecureSkipTLSVerify.BindBoolFlag(flags, clusterInfo.ᏑInsecureSkipTLSVerify);
    flagNames.TLSServerName.BindStringFlag(flags, clusterInfo.ᏑTLSServerName);
    flagNames.ProxyURL.BindStringFlag(flags, clusterInfo.ᏑProxyURL);
    flagNames.DisableCompression.BindBoolFlag(flags, clusterInfo.ᏑDisableCompression);
}

public static void BindContextFlags(ж<clientcmdapi.Context> contextInfo, ж<pflag.FlagSet> flags, ContextOverrideFlags flagNames) {
    flagNames.ClusterName.BindStringFlag(flags, contextInfo.ᏑCluster);
    flagNames.AuthInfoName.BindStringFlag(flags, contextInfo.ᏑAuthInfo);
    flagNames.Namespace.BindTransformingStringFlag(flags, contextInfo.ᏑNamespace, RemoveNamespacesPrefix);
}

public static (@string, error) RemoveNamespacesPrefix(@string value) {
    foreach (var (_, prefix) in range(slice<@string>(["namespaces/", "namespace/", "ns/"]))) {
        if (len(value) > len(prefix) && strings.EqualFold(value.slice(0, len(prefix)), prefix)) {
            value = value.slice(len(prefix));
            break;
        }
    }
    return (value, default);
}

} // end clientcmd_package
