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

namespace go.k8s.io.client_go.applyconfigurations.resource;

partial class v1alpha3_package {

partial struct DeviceTaintRuleSpecApplyConfiguration {
    public ж<DeviceTaintSelectorApplyConfiguration> DeviceSelector; /*`json:"deviceSelector,omitempty"`*/
    public ж<DeviceTaintApplyConfiguration> Taint; /*`json:"taint,omitempty"`*/
}

public static ж<DeviceTaintRuleSpecApplyConfiguration> DeviceTaintRuleSpec() {
    return Ꮡ(new DeviceTaintRuleSpecApplyConfiguration());
}

internal static ж<DeviceTaintRuleSpecApplyConfiguration> WithDeviceSelector⁔(/*this*/ ж<DeviceTaintRuleSpecApplyConfiguration> Ꮡb, ж<DeviceTaintSelectorApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.DeviceSelector = value;
    return Ꮡb;
}

internal static ж<DeviceTaintRuleSpecApplyConfiguration> WithTaint⁔(/*this*/ ж<DeviceTaintRuleSpecApplyConfiguration> Ꮡb, ж<DeviceTaintApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Taint = value;
    return Ꮡb;
}

} // end v1alpha3_package
