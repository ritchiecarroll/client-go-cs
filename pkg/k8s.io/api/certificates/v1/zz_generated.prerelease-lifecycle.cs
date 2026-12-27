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

partial class v1_package {

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref CertificateSigningRequest @in) {
    return (1, 19);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref CertificateSigningRequestList @in) {
    return (1, 19);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref ClusterTrustBundle @in) {
    return (1, 37);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref ClusterTrustBundleList @in) {
    return (1, 37);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref PodCertificateRequest @in) {
    return (1, 37);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref PodCertificateRequestList @in) {
    return (1, 37);
}

} // end v1_package
