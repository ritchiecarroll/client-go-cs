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

partial class v1_package {

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref IPAddress @in) {
    return (1, 33);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref IPAddressList @in) {
    return (1, 33);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref Ingress @in) {
    return (1, 19);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref IngressClass @in) {
    return (1, 19);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref IngressClassList @in) {
    return (1, 19);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref IngressList @in) {
    return (1, 19);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref NetworkPolicy @in) {
    return (1, 7);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref NetworkPolicyList @in) {
    return (1, 19);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref ServiceCIDR @in) {
    return (1, 33);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref ServiceCIDRList @in) {
    return (1, 33);
}

} // end v1_package
