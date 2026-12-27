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

namespace go.k8s.io.client_go.kubernetes.typed.apps.v1beta2;

using v1beta2 = global::go.k8s.io.client_go.kubernetes.typed.apps.v1beta2_package;
using rest = global::go.k8s.io.client_go.rest_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct FakeAppsV1beta2 {
    /*embed*/ public ж<global::go.k8s.io.client_go.testing_package.Fake> Fake;
}

internal static v1beta2.ControllerRevisionInterface ControllerRevisions⁔(/*this*/ ж<FakeAppsV1beta2> Ꮡc, @string @namespace) {
    return newFakeControllerRevisions(Ꮡc, @namespace);
}

internal static v1beta2.DaemonSetInterface DaemonSets⁔(/*this*/ ж<FakeAppsV1beta2> Ꮡc, @string @namespace) {
    return newFakeDaemonSets(Ꮡc, @namespace);
}

internal static v1beta2.DeploymentInterface Deployments⁔(/*this*/ ж<FakeAppsV1beta2> Ꮡc, @string @namespace) {
    return newFakeDeployments(Ꮡc, @namespace);
}

internal static v1beta2.ReplicaSetInterface ReplicaSets⁔(/*this*/ ж<FakeAppsV1beta2> Ꮡc, @string @namespace) {
    return newFakeReplicaSets(Ꮡc, @namespace);
}

internal static v1beta2.StatefulSetInterface StatefulSets⁔(/*this*/ ж<FakeAppsV1beta2> Ꮡc, @string @namespace) {
    return newFakeStatefulSets(Ꮡc, @namespace);
}

internal static rest.Interface RESTClient⁔(/*this*/ ref FakeAppsV1beta2 c) {
    ж<rest.RESTClient> ret = default;
    return new rest.RESTClientжInterface(ret);
}

} // end fake_package
