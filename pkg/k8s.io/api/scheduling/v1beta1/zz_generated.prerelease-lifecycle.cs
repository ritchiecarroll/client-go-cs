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

namespace go.k8s.io.api.scheduling;

using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;

partial class v1beta1_package {

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref PodGroup @in) {
    return (1, 37);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref PodGroup @in) {
    return (1, 40);
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref PodGroup @in) {
    return (1, 43);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref PodGroupList @in) {
    return (1, 37);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref PodGroupList @in) {
    return (1, 40);
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref PodGroupList @in) {
    return (1, 43);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref PriorityClass @in) {
    return (1, 11);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref PriorityClass @in) {
    return (1, 14);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref PriorityClass @in) {
    return new schema.GroupVersionKind(Group: "scheduling.k8s.io", Version: "v1", Kind: "PriorityClass");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref PriorityClass @in) {
    return (1, 22);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref PriorityClassList @in) {
    return (1, 11);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref PriorityClassList @in) {
    return (1, 14);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref PriorityClassList @in) {
    return new schema.GroupVersionKind(Group: "scheduling.k8s.io", Version: "v1", Kind: "PriorityClassList");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref PriorityClassList @in) {
    return (1, 22);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref Workload @in) {
    return (1, 37);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref Workload @in) {
    return (1, 40);
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref Workload @in) {
    return (1, 43);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref WorkloadList @in) {
    return (1, 37);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref WorkloadList @in) {
    return (1, 40);
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref WorkloadList @in) {
    return (1, 43);
}

} // end v1beta1_package
