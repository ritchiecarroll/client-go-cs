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

namespace go.k8s.io.api.discovery;

using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;

partial class v1beta1_package {

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref EndpointSlice @in) {
    return (1, 16);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref EndpointSlice @in) {
    return (1, 21);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref EndpointSlice @in) {
    return new schema.GroupVersionKind(Group: "discovery.k8s.io", Version: "v1", Kind: "EndpointSlice");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref EndpointSlice @in) {
    return (1, 25);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref EndpointSliceList @in) {
    return (1, 16);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref EndpointSliceList @in) {
    return (1, 21);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref EndpointSliceList @in) {
    return new schema.GroupVersionKind(Group: "discovery.k8s.io", Version: "v1", Kind: "EndpointSlice");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref EndpointSliceList @in) {
    return (1, 25);
}

} // end v1beta1_package
