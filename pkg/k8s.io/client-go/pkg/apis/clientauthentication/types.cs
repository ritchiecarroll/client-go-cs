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

namespace go.k8s.io.client_go.pkg.apis;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class clientauthentication_package {

partial struct ExecCredential {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta;
    public ExecCredentialSpec Spec;
    public ж<ExecCredentialStatus> Status;
}

partial struct ExecCredentialSpec {
    public bool Interactive;
    public ж<Cluster> Cluster;
}

partial struct ExecCredentialStatus {
    public ж<metav1.Time> ExpirationTimestamp;
    public @string Token; /*`datapolicy:"token"`*/
    public @string ClientCertificateData;
    public @string ClientKeyData; /*`datapolicy:"secret-key"`*/
}

partial struct Cluster {
    public @string Server;
    public @string TLSServerName;
    public bool InsecureSkipTLSVerify;
    public slice<byte> CertificateAuthorityData;
    public @string ProxyURL;
    public bool DisableCompression;
    public runtime.Object Config;
}

} // end clientauthentication_package
