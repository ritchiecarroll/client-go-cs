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

namespace go.k8s.io.api.authentication;

using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;

partial class v1beta1_package {

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref SelfSubjectReview @in) {
    return (1, 27);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref SelfSubjectReview @in) {
    return (1, 30);
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref SelfSubjectReview @in) {
    return (1, 33);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref TokenReview @in) {
    return (1, 4);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref TokenReview @in) {
    return (1, 19);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref TokenReview @in) {
    return new schema.GroupVersionKind(Group: "authentication.k8s.io", Version: "v1", Kind: "TokenReview");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref TokenReview @in) {
    return (1, 22);
}

} // end v1beta1_package
