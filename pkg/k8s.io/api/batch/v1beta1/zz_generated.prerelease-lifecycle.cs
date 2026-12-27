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

namespace go.k8s.io.api.batch;

using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;

partial class v1beta1_package {

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref CronJob @in) {
    return (1, 8);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref CronJob @in) {
    return (1, 21);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref CronJob @in) {
    return new schema.GroupVersionKind(Group: "batch", Version: "v1", Kind: "CronJob");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref CronJob @in) {
    return (1, 25);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref CronJobList @in) {
    return (1, 8);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref CronJobList @in) {
    return (1, 21);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref CronJobList @in) {
    return new schema.GroupVersionKind(Group: "batch", Version: "v1", Kind: "CronJobList");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref CronJobList @in) {
    return (1, 25);
}

} // end v1beta1_package
