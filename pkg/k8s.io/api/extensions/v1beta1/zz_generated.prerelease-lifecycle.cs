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

namespace go.k8s.io.api.extensions;

using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;

partial class v1beta1_package {

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref DaemonSet @in) {
    return (1, 1);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref DaemonSet @in) {
    return (1, 8);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref DaemonSet @in) {
    return new schema.GroupVersionKind(Group: "apps", Version: "v1", Kind: "DaemonSet");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref DaemonSet @in) {
    return (1, 16);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref DaemonSetList @in) {
    return (1, 1);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref DaemonSetList @in) {
    return (1, 8);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref DaemonSetList @in) {
    return new schema.GroupVersionKind(Group: "apps", Version: "v1", Kind: "DaemonSetList");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref DaemonSetList @in) {
    return (1, 16);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref Deployment @in) {
    return (1, 1);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref Deployment @in) {
    return (1, 8);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref Deployment @in) {
    return new schema.GroupVersionKind(Group: "apps", Version: "v1", Kind: "Deployment");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref Deployment @in) {
    return (1, 16);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref DeploymentList @in) {
    return (1, 1);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref DeploymentList @in) {
    return (1, 8);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref DeploymentList @in) {
    return new schema.GroupVersionKind(Group: "apps", Version: "v1", Kind: "DeploymentList");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref DeploymentList @in) {
    return (1, 16);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref DeploymentRollback @in) {
    return (1, 2);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref DeploymentRollback @in) {
    return (1, 8);
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref DeploymentRollback @in) {
    return (1, 16);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref Ingress @in) {
    return (1, 1);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref Ingress @in) {
    return (1, 14);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref Ingress @in) {
    return new schema.GroupVersionKind(Group: "networking.k8s.io", Version: "v1", Kind: "Ingress");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref Ingress @in) {
    return (1, 22);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref IngressList @in) {
    return (1, 1);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref IngressList @in) {
    return (1, 14);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref IngressList @in) {
    return new schema.GroupVersionKind(Group: "networking.k8s.io", Version: "v1", Kind: "IngressList");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref IngressList @in) {
    return (1, 22);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref NetworkPolicy @in) {
    return (1, 3);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref NetworkPolicy @in) {
    return (1, 9);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref NetworkPolicy @in) {
    return new schema.GroupVersionKind(Group: "networking.k8s.io", Version: "v1", Kind: "NetworkPolicy");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref NetworkPolicy @in) {
    return (1, 16);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref NetworkPolicyList @in) {
    return (1, 3);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref NetworkPolicyList @in) {
    return (1, 9);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref NetworkPolicyList @in) {
    return new schema.GroupVersionKind(Group: "networking.k8s.io", Version: "v1", Kind: "NetworkPolicyList");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref NetworkPolicyList @in) {
    return (1, 16);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref ReplicaSet @in) {
    return (1, 2);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref ReplicaSet @in) {
    return (1, 8);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref ReplicaSet @in) {
    return new schema.GroupVersionKind(Group: "apps", Version: "v1", Kind: "ReplicaSet");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref ReplicaSet @in) {
    return (1, 16);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref ReplicaSetList @in) {
    return (1, 2);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref ReplicaSetList @in) {
    return (1, 8);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref ReplicaSetList @in) {
    return new schema.GroupVersionKind(Group: "apps", Version: "v1", Kind: "ReplicaSetList");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref ReplicaSetList @in) {
    return (1, 16);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref Scale @in) {
    return (1, 1);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref Scale @in) {
    return (1, 2);
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref Scale @in) {
    return (1, 16);
}

} // end v1beta1_package
