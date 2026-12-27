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

namespace go.k8s.io.client_go.kubernetes.typed.resource.v1beta2;

using v1beta2 = global::go.k8s.io.client_go.kubernetes.typed.resource.v1beta2_package;
using rest = global::go.k8s.io.client_go.rest_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct FakeResourceV1beta2 {
    /*embed*/ public ж<global::go.k8s.io.client_go.testing_package.Fake> Fake;
}

internal static v1beta2.DeviceClassInterface DeviceClasses⁔(/*this*/ ж<FakeResourceV1beta2> Ꮡc) {
    return newFakeDeviceClasses(Ꮡc);
}

internal static v1beta2.DeviceTaintRuleInterface DeviceTaintRules⁔(/*this*/ ж<FakeResourceV1beta2> Ꮡc) {
    return newFakeDeviceTaintRules(Ꮡc);
}

internal static v1beta2.ResourceClaimInterface ResourceClaims⁔(/*this*/ ж<FakeResourceV1beta2> Ꮡc, @string @namespace) {
    return newFakeResourceClaims(Ꮡc, @namespace);
}

internal static v1beta2.ResourceClaimTemplateInterface ResourceClaimTemplates⁔(/*this*/ ж<FakeResourceV1beta2> Ꮡc, @string @namespace) {
    return newFakeResourceClaimTemplates(Ꮡc, @namespace);
}

internal static v1beta2.ResourceSliceInterface ResourceSlices⁔(/*this*/ ж<FakeResourceV1beta2> Ꮡc) {
    return newFakeResourceSlices(Ꮡc);
}

internal static rest.Interface RESTClient⁔(/*this*/ ref FakeResourceV1beta2 c) {
    ж<rest.RESTClient> ret = default;
    return new rest.RESTClientжInterface(ret);
}

} // end fake_package
