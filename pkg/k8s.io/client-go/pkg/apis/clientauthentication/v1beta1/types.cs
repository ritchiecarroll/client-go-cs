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

namespace go.k8s.io.client_go.pkg.apis.clientauthentication;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1beta1_package {

partial struct ExecCredential {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    public ExecCredentialSpec Spec; /*`json:"spec,omitempty"`*/
    public ж<ExecCredentialStatus> Status; /*`json:"status,omitempty"`*/
}

partial struct ExecCredentialSpec {
    public ж<Cluster> Cluster; /*`json:"cluster,omitempty"`*/
    public bool Interactive; /*`json:"interactive"`*/
}

partial struct ExecCredentialStatus {
    public ж<metav1.Time> ExpirationTimestamp; /*`json:"expirationTimestamp,omitempty"`*/
    public @string Token; /*`json:"token,omitempty" datapolicy:"token"`*/
    public @string ClientCertificateData; /*`json:"clientCertificateData,omitempty"`*/
    public @string ClientKeyData; /*`json:"clientKeyData,omitempty" datapolicy:"security-key"`*/
}

partial struct Cluster {
    public @string Server; /*`json:"server"`*/
    public @string TLSServerName; /*`json:"tls-server-name,omitempty"`*/
    public bool InsecureSkipTLSVerify; /*`json:"insecure-skip-tls-verify,omitempty"`*/
    public slice<byte> CertificateAuthorityData; /*`json:"certificate-authority-data,omitempty"`*/
    public @string ProxyURL; /*`json:"proxy-url,omitempty"`*/
    public bool DisableCompression; /*`json:"disable-compression,omitempty"`*/
    public runtime.RawExtension Config; /*`json:"config,omitempty"`*/
}

} // end v1beta1_package
