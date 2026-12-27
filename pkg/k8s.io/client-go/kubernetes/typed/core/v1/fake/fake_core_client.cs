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

namespace go.k8s.io.client_go.kubernetes.typed.core.v1;

using v1 = global::go.k8s.io.client_go.kubernetes.typed.core.v1_package;
using rest = global::go.k8s.io.client_go.rest_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct FakeCoreV1 {
    /*embed*/ public ж<global::go.k8s.io.client_go.testing_package.Fake> Fake;
}

internal static v1.ComponentStatusInterface ComponentStatuses⁔(/*this*/ ж<FakeCoreV1> Ꮡc) {
    return newFakeComponentStatuses(Ꮡc);
}

internal static v1.ConfigMapInterface ConfigMaps⁔(/*this*/ ж<FakeCoreV1> Ꮡc, @string @namespace) {
    return newFakeConfigMaps(Ꮡc, @namespace);
}

internal static v1.EndpointsInterface Endpoints⁔(/*this*/ ж<FakeCoreV1> Ꮡc, @string @namespace) {
    return newFakeEndpoints(Ꮡc, @namespace);
}

internal static v1.EventInterface Events⁔(/*this*/ ж<FakeCoreV1> Ꮡc, @string @namespace) {
    return newFakeEvents(Ꮡc, @namespace);
}

internal static v1.LimitRangeInterface LimitRanges⁔(/*this*/ ж<FakeCoreV1> Ꮡc, @string @namespace) {
    return newFakeLimitRanges(Ꮡc, @namespace);
}

internal static v1.NamespaceInterface Namespaces⁔(/*this*/ ж<FakeCoreV1> Ꮡc) {
    return newFakeNamespaces(Ꮡc);
}

internal static v1.NodeInterface Nodes⁔(/*this*/ ж<FakeCoreV1> Ꮡc) {
    return newFakeNodes(Ꮡc);
}

internal static v1.PersistentVolumeInterface PersistentVolumes⁔(/*this*/ ж<FakeCoreV1> Ꮡc) {
    return newFakePersistentVolumes(Ꮡc);
}

internal static v1.PersistentVolumeClaimInterface PersistentVolumeClaims⁔(/*this*/ ж<FakeCoreV1> Ꮡc, @string @namespace) {
    return newFakePersistentVolumeClaims(Ꮡc, @namespace);
}

internal static v1.PodInterface Pods⁔(/*this*/ ж<FakeCoreV1> Ꮡc, @string @namespace) {
    return newFakePods(Ꮡc, @namespace);
}

internal static v1.PodTemplateInterface PodTemplates⁔(/*this*/ ж<FakeCoreV1> Ꮡc, @string @namespace) {
    return newFakePodTemplates(Ꮡc, @namespace);
}

internal static v1.ReplicationControllerInterface ReplicationControllers⁔(/*this*/ ж<FakeCoreV1> Ꮡc, @string @namespace) {
    return newFakeReplicationControllers(Ꮡc, @namespace);
}

internal static v1.ResourceQuotaInterface ResourceQuotas⁔(/*this*/ ж<FakeCoreV1> Ꮡc, @string @namespace) {
    return newFakeResourceQuotas(Ꮡc, @namespace);
}

internal static v1.SecretInterface Secrets⁔(/*this*/ ж<FakeCoreV1> Ꮡc, @string @namespace) {
    return newFakeSecrets(Ꮡc, @namespace);
}

internal static v1.ServiceInterface Services⁔(/*this*/ ж<FakeCoreV1> Ꮡc, @string @namespace) {
    return newFakeServices(Ꮡc, @namespace);
}

internal static v1.ServiceAccountInterface ServiceAccounts⁔(/*this*/ ж<FakeCoreV1> Ꮡc, @string @namespace) {
    return newFakeServiceAccounts(Ꮡc, @namespace);
}

internal static rest.Interface RESTClient⁔(/*this*/ ref FakeCoreV1 c) {
    ж<rest.RESTClient> ret = default;
    return new rest.RESTClientжInterface(ret);
}

} // end fake_package
