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

namespace go.k8s.io.client_go.tools.clientcmd;

using fmt = fmt_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg;

partial class api_package {

partial struct Config {
    public @string Kind; /*`json:"kind,omitempty"`*/
    public @string APIVersion; /*`json:"apiVersion,omitempty"`*/
    public Preferences Preferences; /*`json:"preferences,omitzero"`*/
    public map<@string, ж<Cluster>> Clusters; /*`json:"clusters"`*/
    public map<@string, ж<AuthInfo>> AuthInfos; /*`json:"users"`*/
    public map<@string, ж<Context>> Contexts; /*`json:"contexts"`*/
    public @string CurrentContext; /*`json:"current-context"`*/
    public map<@string, runtime.Object> Extensions; /*`json:"extensions,omitempty"`*/
}

partial struct Preferences {
    public bool Colors; /*`json:"colors,omitempty"`*/
    public map<@string, runtime.Object> Extensions; /*`json:"extensions,omitempty"`*/
}

partial struct Cluster {
    public @string LocationOfOrigin; /*`json:"-"`*/
    public @string Server; /*`json:"server"`*/
    public @string TLSServerName; /*`json:"tls-server-name,omitempty"`*/
    public bool InsecureSkipTLSVerify; /*`json:"insecure-skip-tls-verify,omitempty"`*/
    public @string CertificateAuthority; /*`json:"certificate-authority,omitempty"`*/
    public slice<byte> CertificateAuthorityData; /*`json:"certificate-authority-data,omitempty"`*/
    public @string ProxyURL; /*`json:"proxy-url,omitempty"`*/
    public bool DisableCompression; /*`json:"disable-compression,omitempty"`*/
    public map<@string, runtime.Object> Extensions; /*`json:"extensions,omitempty"`*/
}

partial struct AuthInfo {
    public @string LocationOfOrigin; /*`json:"-"`*/
    public @string ClientCertificate; /*`json:"client-certificate,omitempty"`*/
    public slice<byte> ClientCertificateData; /*`json:"client-certificate-data,omitempty"`*/
    public @string ClientKey; /*`json:"client-key,omitempty"`*/
    public slice<byte> ClientKeyData; /*`json:"client-key-data,omitempty" datapolicy:"security-key"`*/
    public @string Token; /*`json:"token,omitempty" datapolicy:"token"`*/
    public @string TokenFile; /*`json:"tokenFile,omitempty"`*/
    public @string Impersonate; /*`json:"act-as,omitempty"`*/
    public @string ImpersonateUID; /*`json:"act-as-uid,omitempty"`*/
    public slice<@string> ImpersonateGroups; /*`json:"act-as-groups,omitempty"`*/
    public map<@string, slice<@string>> ImpersonateUserExtra; /*`json:"act-as-user-extra,omitempty"`*/
    public @string Username; /*`json:"username,omitempty"`*/
    public @string Password; /*`json:"password,omitempty" datapolicy:"password"`*/
    public ж<AuthProviderConfig> AuthProvider; /*`json:"auth-provider,omitempty"`*/
    public ж<ExecConfig> Exec; /*`json:"exec,omitempty"`*/
    public map<@string, runtime.Object> Extensions; /*`json:"extensions,omitempty"`*/
}

partial struct Context {
    public @string LocationOfOrigin; /*`json:"-"`*/
    public @string Cluster; /*`json:"cluster"`*/
    public @string AuthInfo; /*`json:"user"`*/
    public @string Namespace; /*`json:"namespace,omitempty"`*/
    public map<@string, runtime.Object> Extensions; /*`json:"extensions,omitempty"`*/
}

partial struct AuthProviderConfig {
    public @string Name; /*`json:"name"`*/
    public map<@string, @string> Config; /*`json:"config,omitempty"`*/
}

internal static fmt.Stringer _ᴛ1ʗ = new AuthProviderConfigжStringer(@new<AuthProviderConfig>());
internal static fmt.GoStringer _ᴛ2ʗ = new AuthProviderConfigжGoStringer(@new<AuthProviderConfig>());

internal static @string GoString⁔(/*this*/ AuthProviderConfig c) {
    return c.String();
}

internal static @string String⁔(/*this*/ AuthProviderConfig c) {
    @string cfg = "<nil>";
    if (c.Config != nil) {
        cfg = "--- REDACTED ---";
    }
    return fmt.Sprintf("api.AuthProviderConfig{Name: %q, Config: map[string]string{%s}}"u8, c.Name, cfg);
}

partial struct ExecConfig {
    public @string Command; /*`json:"command"`*/
    public slice<@string> Args; /*`json:"args"`*/
    public slice<ExecEnvVar> Env; /*`json:"env"`*/
    public @string APIVersion; /*`json:"apiVersion,omitempty"`*/
    public @string InstallHint; /*`json:"installHint,omitempty"`*/
    public bool ProvideClusterInfo; /*`json:"provideClusterInfo"`*/
    public runtime.Object Config; /*`json:"-"`*/
    public ExecInteractiveMode InteractiveMode; /*`json:"interactiveMode,omitempty"`*/
    public bool StdinUnavailable; /*`json:"-"`*/
    public @string StdinUnavailableMessage; /*`json:"-"`*/
    public PluginPolicy PluginPolicy; /*`json:"-"`*/
}

partial struct AllowlistEntry {
    public @string Command; /*`json:"-"`*/
}

partial struct PluginPolicy {
    public PolicyType PolicyType; /*`json:"-"`*/
    public slice<AllowlistEntry> Allowlist; /*`json:"-"`*/
}

partial struct PolicyType /*@string*/;

public static readonly PolicyType PluginPolicyAllowAll = "AllowAll"u8;
public static readonly PolicyType PluginPolicyDenyAll = "DenyAll"u8;
public static readonly PolicyType PluginPolicyAllowlist = "Allowlist"u8;

internal static fmt.Stringer _ᴛ3ʗ = new ExecConfigжStringer(@new<ExecConfig>());
internal static fmt.GoStringer _ᴛ4ʗ = new ExecConfigжGoStringer(@new<ExecConfig>());

internal static @string GoString⁔(/*this*/ ExecConfig c) {
    return c.String();
}

internal static @string String⁔(/*this*/ ExecConfig c) {
    slice<@string> args = default;
    if (len(c.Args) > 0) {
        args = ["--- REDACTED ---"];
    }
    @string env = "[]ExecEnvVar(nil)";
    if (len(c.Env) > 0) {
        env = "[]ExecEnvVar{--- REDACTED ---}";
    }
    @string config = "runtime.Object(nil)";
    if (c.Config != nil) {
        config = "runtime.Object(--- REDACTED ---)";
    }
    return fmt.Sprintf("api.ExecConfig{Command: %q, Args: %#v, Env: %s, APIVersion: %q, ProvideClusterInfo: %t, Config: %s, StdinUnavailable: %t}"u8, c.Command, args, env, c.APIVersion, c.ProvideClusterInfo, config, c.StdinUnavailable);
}

partial struct ExecEnvVar {
    public @string Name; /*`json:"name"`*/
    public @string Value; /*`json:"value"`*/
}

partial struct ExecInteractiveMode /*@string*/;

public static readonly ExecInteractiveMode NeverExecInteractiveMode = "Never"u8;
public static readonly ExecInteractiveMode IfAvailableExecInteractiveMode = "IfAvailable"u8;
public static readonly ExecInteractiveMode AlwaysExecInteractiveMode = "Always"u8;

public static ж<Config> NewConfig() {
    return Ꮡ(new Config(
        Clusters: new map<@string, ж<Cluster>>(),
        AuthInfos: new map<@string, ж<AuthInfo>>(),
        Contexts: new map<@string, ж<Context>>(),
        Extensions: new map<@string, runtime.Object>()
    ));
}

public static ж<Context> NewContext() {
    return Ꮡ(new Context(Extensions: new map<@string, runtime.Object>()));
}

public static ж<Cluster> NewCluster() {
    return Ꮡ(new Cluster(Extensions: new map<@string, runtime.Object>()));
}

public static ж<AuthInfo> NewAuthInfo() {
    return Ꮡ(new AuthInfo(
        Extensions: new map<@string, runtime.Object>(),
        ImpersonateUserExtra: new map<@string, slice<@string>>()
    ));
}

public static ж<Preferences> NewPreferences() {
    return Ꮡ(new Preferences(Extensions: new map<@string, runtime.Object>()));
}

} // end api_package
