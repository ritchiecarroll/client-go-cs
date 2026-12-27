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

namespace go.k8s.io.api.networking;

using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;

partial class v1beta1_package {

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref IPAddress @in) {
    return (1, 31);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref IPAddress @in) {
    return (1, 34);
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref IPAddress @in) {
    return (1, 37);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref IPAddressList @in) {
    return (1, 31);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref IPAddressList @in) {
    return (1, 34);
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref IPAddressList @in) {
    return (1, 37);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref Ingress @in) {
    return (1, 14);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref Ingress @in) {
    return (1, 19);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref Ingress @in) {
    return new schema.GroupVersionKind(Group: "networking.k8s.io", Version: "v1", Kind: "Ingress");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref Ingress @in) {
    return (1, 22);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref IngressClass @in) {
    return (1, 18);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref IngressClass @in) {
    return (1, 19);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref IngressClass @in) {
    return new schema.GroupVersionKind(Group: "networking.k8s.io", Version: "v1", Kind: "IngressClassList");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref IngressClass @in) {
    return (1, 22);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref IngressClassList @in) {
    return (1, 18);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref IngressClassList @in) {
    return (1, 19);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref IngressClassList @in) {
    return new schema.GroupVersionKind(Group: "networking.k8s.io", Version: "v1", Kind: "IngressClassList");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref IngressClassList @in) {
    return (1, 22);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref IngressList @in) {
    return (1, 14);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref IngressList @in) {
    return (1, 19);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref IngressList @in) {
    return new schema.GroupVersionKind(Group: "networking.k8s.io", Version: "v1", Kind: "IngressList");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref IngressList @in) {
    return (1, 22);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref ServiceCIDR @in) {
    return (1, 31);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref ServiceCIDR @in) {
    return (1, 34);
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref ServiceCIDR @in) {
    return (1, 37);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref ServiceCIDRList @in) {
    return (1, 31);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref ServiceCIDRList @in) {
    return (1, 34);
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref ServiceCIDRList @in) {
    return (1, 37);
}

} // end v1beta1_package
