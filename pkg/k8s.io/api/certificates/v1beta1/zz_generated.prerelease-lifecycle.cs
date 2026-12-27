/*
Copyright The Kubernetes Authors.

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

namespace go.k8s.io.api.certificates;

using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;

partial class v1beta1_package {

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref CertificateSigningRequest @in) {
    return (1, 12);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref CertificateSigningRequest @in) {
    return (1, 19);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref CertificateSigningRequest @in) {
    return new schema.GroupVersionKind(Group: "certificates.k8s.io", Version: "v1", Kind: "CertificateSigningRequest");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref CertificateSigningRequest @in) {
    return (1, 22);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref CertificateSigningRequestList @in) {
    return (1, 12);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref CertificateSigningRequestList @in) {
    return (1, 19);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref CertificateSigningRequestList @in) {
    return new schema.GroupVersionKind(Group: "certificates.k8s.io", Version: "v1", Kind: "CertificateSigningRequestList");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref CertificateSigningRequestList @in) {
    return (1, 22);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref ClusterTrustBundle @in) {
    return (1, 33);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref ClusterTrustBundle @in) {
    return (1, 37);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref ClusterTrustBundle @in) {
    return new schema.GroupVersionKind(Group: "certificates.k8s.io", Version: "v1", Kind: "ClusterTrustBundle");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref ClusterTrustBundle @in) {
    return (1, 40);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref ClusterTrustBundleList @in) {
    return (1, 33);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref ClusterTrustBundleList @in) {
    return (1, 37);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref ClusterTrustBundleList @in) {
    return new schema.GroupVersionKind(Group: "certificates.k8s.io", Version: "v1", Kind: "ClusterTrustBundleList");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref ClusterTrustBundleList @in) {
    return (1, 40);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref PodCertificateRequest @in) {
    return (1, 35);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref PodCertificateRequest @in) {
    return (1, 37);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref PodCertificateRequest @in) {
    return new schema.GroupVersionKind(Group: "certificates.k8s.io", Version: "v1", Kind: "PodCertificateRequest");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref PodCertificateRequest @in) {
    return (1, 40);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref PodCertificateRequestList @in) {
    return (1, 35);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref PodCertificateRequestList @in) {
    return (1, 37);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref PodCertificateRequestList @in) {
    return new schema.GroupVersionKind(Group: "certificates.k8s.io", Version: "v1", Kind: "PodCertificateRequestList");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref PodCertificateRequestList @in) {
    return (1, 40);
}

} // end v1beta1_package
