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

namespace go.k8s.io.api.coordination;

using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;

partial class v1beta1_package {

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref Lease @in) {
    return (1, 12);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref Lease @in) {
    return (1, 19);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref Lease @in) {
    return new schema.GroupVersionKind(Group: "coordination.k8s.io", Version: "v1", Kind: "Lease");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref Lease @in) {
    return (1, 22);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref LeaseCandidate @in) {
    return (1, 33);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref LeaseCandidate @in) {
    return (1, 36);
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref LeaseCandidate @in) {
    return (1, 39);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref LeaseCandidateList @in) {
    return (1, 33);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref LeaseCandidateList @in) {
    return (1, 36);
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref LeaseCandidateList @in) {
    return (1, 39);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref LeaseList @in) {
    return (1, 12);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref LeaseList @in) {
    return (1, 19);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref LeaseList @in) {
    return new schema.GroupVersionKind(Group: "coordination.k8s.io", Version: "v1", Kind: "LeaseList");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref LeaseList @in) {
    return (1, 22);
}

} // end v1beta1_package
