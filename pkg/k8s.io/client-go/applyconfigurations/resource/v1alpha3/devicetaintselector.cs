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

partial struct DeviceTaintSelectorApplyConfiguration {
    public ж<@string> Driver; /*`json:"driver,omitempty"`*/
    public ж<@string> Pool; /*`json:"pool,omitempty"`*/
    public ж<@string> Device; /*`json:"device,omitempty"`*/
}

public static ж<DeviceTaintSelectorApplyConfiguration> DeviceTaintSelector() {
    return Ꮡ(new DeviceTaintSelectorApplyConfiguration());
}

internal static ж<DeviceTaintSelectorApplyConfiguration> WithDriver⁔(/*this*/ ж<DeviceTaintSelectorApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Driver = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeviceTaintSelectorApplyConfiguration> WithPool⁔(/*this*/ ж<DeviceTaintSelectorApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Pool = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeviceTaintSelectorApplyConfiguration> WithDevice⁔(/*this*/ ж<DeviceTaintSelectorApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Device = Ꮡvalue;
    return Ꮡb;
}

} // end v1alpha3_package
