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

namespace go.k8s.io.client_go.tools.clientcmd.api;

using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg;

partial class v1_package {

partial struct Config {
    public @string Kind; /*`json:"kind,omitempty"`*/
    public @string APIVersion; /*`json:"apiVersion,omitempty"`*/
    public Preferences Preferences; /*`json:"preferences,omitzero"`*/
    public slice<NamedCluster> Clusters; /*`json:"clusters"`*/
    public slice<NamedAuthInfo> AuthInfos; /*`json:"users"`*/
    public slice<NamedContext> Contexts; /*`json:"contexts"`*/
    public @string CurrentContext; /*`json:"current-context"`*/
    public slice<NamedExtension> Extensions; /*`json:"extensions,omitempty"`*/
}

partial struct Preferences {
    public bool Colors; /*`json:"colors,omitempty"`*/
    public slice<NamedExtension> Extensions; /*`json:"extensions,omitempty"`*/
}

partial struct Cluster {
    public @string Server; /*`json:"server"`*/
    public @string TLSServerName; /*`json:"tls-server-name,omitempty"`*/
    public bool InsecureSkipTLSVerify; /*`json:"insecure-skip-tls-verify,omitempty"`*/
    public @string CertificateAuthority; /*`json:"certificate-authority,omitempty"`*/
    public slice<byte> CertificateAuthorityData; /*`json:"certificate-authority-data,omitempty"`*/
    public @string ProxyURL; /*`json:"proxy-url,omitempty"`*/
    public bool DisableCompression; /*`json:"disable-compression,omitempty"`*/
    public slice<NamedExtension> Extensions; /*`json:"extensions,omitempty"`*/
}

partial struct AuthInfo {
    public @string ClientCertificate; /*`json:"client-certificate,omitempty"`*/
    public slice<byte> ClientCertificateData; /*`json:"client-certificate-data,omitempty"`*/
    public @string ClientKey; /*`json:"client-key,omitempty"`*/
    public slice<byte> ClientKeyData; /*`json:"client-key-data,omitempty" datapolicy:"security-key"`*/
    public @string Token; /*`json:"token,omitempty" datapolicy:"token"`*/
    public @string TokenFile; /*`json:"tokenFile,omitempty"`*/
    public @string Impersonate; /*`json:"as,omitempty"`*/
    public @string ImpersonateUID; /*`json:"as-uid,omitempty"`*/
    public slice<@string> ImpersonateGroups; /*`json:"as-groups,omitempty"`*/
    public map<@string, slice<@string>> ImpersonateUserExtra; /*`json:"as-user-extra,omitempty"`*/
    public @string Username; /*`json:"username,omitempty"`*/
    public @string Password; /*`json:"password,omitempty" datapolicy:"password"`*/
    public ж<AuthProviderConfig> AuthProvider; /*`json:"auth-provider,omitempty"`*/
    public ж<ExecConfig> Exec; /*`json:"exec,omitempty"`*/
    public slice<NamedExtension> Extensions; /*`json:"extensions,omitempty"`*/
}

partial struct Context {
    public @string Cluster; /*`json:"cluster"`*/
    public @string AuthInfo; /*`json:"user"`*/
    public @string Namespace; /*`json:"namespace,omitempty"`*/
    public slice<NamedExtension> Extensions; /*`json:"extensions,omitempty"`*/
}

partial struct NamedCluster {
    public @string Name; /*`json:"name"`*/
    public Cluster Cluster; /*`json:"cluster"`*/
}

partial struct NamedContext {
    public @string Name; /*`json:"name"`*/
    public Context Context; /*`json:"context"`*/
}

partial struct NamedAuthInfo {
    public @string Name; /*`json:"name"`*/
    public AuthInfo AuthInfo; /*`json:"user"`*/
}

partial struct NamedExtension {
    public @string Name; /*`json:"name"`*/
    public runtime.RawExtension Extension; /*`json:"extension"`*/
}

partial struct AuthProviderConfig {
    public @string Name; /*`json:"name"`*/
    public map<@string, @string> Config; /*`json:"config"`*/
}

partial struct ExecConfig {
    public @string Command; /*`json:"command"`*/
    public slice<@string> Args; /*`json:"args"`*/
    public slice<ExecEnvVar> Env; /*`json:"env"`*/
    public @string APIVersion; /*`json:"apiVersion,omitempty"`*/
    public @string InstallHint; /*`json:"installHint,omitempty"`*/
    public bool ProvideClusterInfo; /*`json:"provideClusterInfo"`*/
    public ExecInteractiveMode InteractiveMode; /*`json:"interactiveMode,omitempty"`*/
}

partial struct ExecEnvVar {
    public @string Name; /*`json:"name"`*/
    public @string Value; /*`json:"value"`*/
}

partial struct ExecInteractiveMode /*@string*/;

public static readonly ExecInteractiveMode NeverExecInteractiveMode = "Never"u8;
public static readonly ExecInteractiveMode IfAvailableExecInteractiveMode = "IfAvailable"u8;
public static readonly ExecInteractiveMode AlwaysExecInteractiveMode = "Always"u8;

} // end v1_package
