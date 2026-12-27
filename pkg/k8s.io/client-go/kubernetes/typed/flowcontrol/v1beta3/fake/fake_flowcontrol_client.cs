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

namespace go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta3;

using v1beta3 = global::go.k8s.io.client_go.kubernetes.typed.flowcontrol.v1beta3_package;
using rest = global::go.k8s.io.client_go.rest_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct FakeFlowcontrolV1beta3 {
    /*embed*/ public ж<global::go.k8s.io.client_go.testing_package.Fake> Fake;
}

internal static v1beta3.FlowSchemaInterface FlowSchemas⁔(/*this*/ ж<FakeFlowcontrolV1beta3> Ꮡc) {
    return newFakeFlowSchemas(Ꮡc);
}

internal static v1beta3.PriorityLevelConfigurationInterface PriorityLevelConfigurations⁔(/*this*/ ж<FakeFlowcontrolV1beta3> Ꮡc) {
    return newFakePriorityLevelConfigurations(Ꮡc);
}

internal static rest.Interface RESTClient⁔(/*this*/ ref FakeFlowcontrolV1beta3 c) {
    ж<rest.RESTClient> ret = default;
    return new rest.RESTClientжInterface(ret);
}

} // end fake_package
