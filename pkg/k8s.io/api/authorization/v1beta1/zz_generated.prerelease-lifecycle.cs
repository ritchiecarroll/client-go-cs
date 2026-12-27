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

namespace go.k8s.io.api.authorization;

using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;

partial class v1beta1_package {

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref LocalSubjectAccessReview @in) {
    return (1, 2);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref LocalSubjectAccessReview @in) {
    return (1, 19);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref LocalSubjectAccessReview @in) {
    return new schema.GroupVersionKind(Group: "authorization.k8s.io", Version: "v1", Kind: "LocalSubjectAccessReview");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref LocalSubjectAccessReview @in) {
    return (1, 22);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref SelfSubjectAccessReview @in) {
    return (1, 2);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref SelfSubjectAccessReview @in) {
    return (1, 19);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref SelfSubjectAccessReview @in) {
    return new schema.GroupVersionKind(Group: "authorization.k8s.io", Version: "v1", Kind: "SelfSubjectAccessReview");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref SelfSubjectAccessReview @in) {
    return (1, 22);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref SelfSubjectRulesReview @in) {
    return (1, 8);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref SelfSubjectRulesReview @in) {
    return (1, 19);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref SelfSubjectRulesReview @in) {
    return new schema.GroupVersionKind(Group: "authorization.k8s.io", Version: "v1", Kind: "SelfSubjectRulesReview");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref SelfSubjectRulesReview @in) {
    return (1, 22);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref SubjectAccessReview @in) {
    return (1, 2);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref SubjectAccessReview @in) {
    return (1, 19);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref SubjectAccessReview @in) {
    return new schema.GroupVersionKind(Group: "authorization.k8s.io", Version: "v1", Kind: "SubjectAccessReview");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref SubjectAccessReview @in) {
    return (1, 22);
}

} // end v1beta1_package
