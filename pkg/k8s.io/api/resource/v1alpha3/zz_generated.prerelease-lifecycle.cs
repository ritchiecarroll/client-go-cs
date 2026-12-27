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

namespace go.k8s.io.api.resource;

partial class v1alpha3_package {

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref DeviceTaintRule @in) {
    return (1, 33);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref DeviceTaintRule @in) {
    return (1, 36);
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref DeviceTaintRule @in) {
    return (1, 39);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref DeviceTaintRuleList @in) {
    return (1, 33);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref DeviceTaintRuleList @in) {
    return (1, 36);
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref DeviceTaintRuleList @in) {
    return (1, 39);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref ResourcePoolStatusRequest @in) {
    return (1, 36);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref ResourcePoolStatusRequest @in) {
    return (1, 39);
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref ResourcePoolStatusRequest @in) {
    return (1, 42);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref ResourcePoolStatusRequestList @in) {
    return (1, 36);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref ResourcePoolStatusRequestList @in) {
    return (1, 39);
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref ResourcePoolStatusRequestList @in) {
    return (1, 42);
}

} // end v1alpha3_package
