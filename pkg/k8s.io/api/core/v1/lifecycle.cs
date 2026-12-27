/*
Copyright 2020 The Kubernetes Authors.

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

namespace go.k8s.io.api.core;

using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using global::go.k8s.io.apimachinery.pkg.runtime;

partial class v1_package {

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref ComponentStatus @in) {
    return (1, 0);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref ComponentStatus @in) {
    return (1, 19);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref ComponentStatusList @in) {
    return (1, 0);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref ComponentStatusList @in) {
    return (1, 19);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref Endpoints @in) {
    return (1, 33);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref Endpoints @in) {
    return new schema.GroupVersionKind(Group: "discovery.k8s.io", Version: "v1", Kind: "EndpointSlice");
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref EndpointsList @in) {
    return (1, 33);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref EndpointsList @in) {
    return new schema.GroupVersionKind(Group: "discovery.k8s.io", Version: "v1", Kind: "EndpointSliceList");
}

} // end v1_package
