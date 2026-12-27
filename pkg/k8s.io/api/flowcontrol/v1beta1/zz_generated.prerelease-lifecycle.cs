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

namespace go.k8s.io.api.flowcontrol;

using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;

partial class v1beta1_package {

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref FlowSchema @in) {
    return (1, 20);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref FlowSchema @in) {
    return (1, 23);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref FlowSchema @in) {
    return new schema.GroupVersionKind(Group: "flowcontrol.apiserver.k8s.io", Version: "v1beta3", Kind: "FlowSchema");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref FlowSchema @in) {
    return (1, 26);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref FlowSchemaList @in) {
    return (1, 20);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref FlowSchemaList @in) {
    return (1, 23);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref FlowSchemaList @in) {
    return new schema.GroupVersionKind(Group: "flowcontrol.apiserver.k8s.io", Version: "v1beta3", Kind: "FlowSchemaList");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref FlowSchemaList @in) {
    return (1, 26);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref PriorityLevelConfiguration @in) {
    return (1, 20);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref PriorityLevelConfiguration @in) {
    return (1, 23);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref PriorityLevelConfiguration @in) {
    return new schema.GroupVersionKind(Group: "flowcontrol.apiserver.k8s.io", Version: "v1beta3", Kind: "PriorityLevelConfiguration");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref PriorityLevelConfiguration @in) {
    return (1, 26);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref PriorityLevelConfigurationList @in) {
    return (1, 20);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref PriorityLevelConfigurationList @in) {
    return (1, 23);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref PriorityLevelConfigurationList @in) {
    return new schema.GroupVersionKind(Group: "flowcontrol.apiserver.k8s.io", Version: "v1beta3", Kind: "PriorityLevelConfigurationList");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref PriorityLevelConfigurationList @in) {
    return (1, 26);
}

} // end v1beta1_package
