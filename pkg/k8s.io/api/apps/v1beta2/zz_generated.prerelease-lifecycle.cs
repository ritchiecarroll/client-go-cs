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

namespace go.k8s.io.api.apps;

using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;

partial class v1beta2_package {

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref ControllerRevision @in) {
    return (1, 8);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref ControllerRevision @in) {
    return (1, 9);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref ControllerRevision @in) {
    return new schema.GroupVersionKind(Group: "apps", Version: "v1", Kind: "ControllerRevision");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref ControllerRevision @in) {
    return (1, 16);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref ControllerRevisionList @in) {
    return (1, 8);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref ControllerRevisionList @in) {
    return (1, 9);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref ControllerRevisionList @in) {
    return new schema.GroupVersionKind(Group: "apps", Version: "v1", Kind: "ControllerRevisionList");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref ControllerRevisionList @in) {
    return (1, 16);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref DaemonSet @in) {
    return (1, 8);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref DaemonSet @in) {
    return (1, 9);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref DaemonSet @in) {
    return new schema.GroupVersionKind(Group: "apps", Version: "v1", Kind: "DaemonSet");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref DaemonSet @in) {
    return (1, 16);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref DaemonSetList @in) {
    return (1, 8);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref DaemonSetList @in) {
    return (1, 9);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref DaemonSetList @in) {
    return new schema.GroupVersionKind(Group: "apps", Version: "v1", Kind: "DaemonSetList");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref DaemonSetList @in) {
    return (1, 16);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref Deployment @in) {
    return (1, 8);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref Deployment @in) {
    return (1, 9);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref Deployment @in) {
    return new schema.GroupVersionKind(Group: "apps", Version: "v1", Kind: "Deployment");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref Deployment @in) {
    return (1, 16);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref DeploymentList @in) {
    return (1, 8);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref DeploymentList @in) {
    return (1, 9);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref DeploymentList @in) {
    return new schema.GroupVersionKind(Group: "apps", Version: "v1", Kind: "DeploymentList");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref DeploymentList @in) {
    return (1, 16);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref ReplicaSet @in) {
    return (1, 8);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref ReplicaSet @in) {
    return (1, 9);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref ReplicaSet @in) {
    return new schema.GroupVersionKind(Group: "apps", Version: "v1", Kind: "ReplicaSet");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref ReplicaSet @in) {
    return (1, 16);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref ReplicaSetList @in) {
    return (1, 8);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref ReplicaSetList @in) {
    return (1, 9);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref ReplicaSetList @in) {
    return new schema.GroupVersionKind(Group: "apps", Version: "v1", Kind: "ReplicaSetList");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref ReplicaSetList @in) {
    return (1, 16);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref Scale @in) {
    return (1, 8);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref Scale @in) {
    return (1, 9);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref Scale @in) {
    return new schema.GroupVersionKind(Group: "autoscaling", Version: "v1", Kind: "Scale");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref Scale @in) {
    return (1, 16);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref StatefulSet @in) {
    return (1, 8);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref StatefulSet @in) {
    return (1, 9);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref StatefulSet @in) {
    return new schema.GroupVersionKind(Group: "apps", Version: "v1", Kind: "StatefulSet");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref StatefulSet @in) {
    return (1, 16);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref StatefulSetList @in) {
    return (1, 8);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref StatefulSetList @in) {
    return (1, 9);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref StatefulSetList @in) {
    return new schema.GroupVersionKind(Group: "apps", Version: "v1", Kind: "StatefulSetList");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref StatefulSetList @in) {
    return (1, 16);
}

} // end v1beta2_package
