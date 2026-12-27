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

using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;

partial class v1beta1_package {

partial struct OpaqueDeviceConfigurationApplyConfiguration {
    public ж<@string> Driver; /*`json:"driver,omitempty"`*/
    public ж<runtime.RawExtension> Parameters; /*`json:"parameters,omitempty"`*/
}

public static ж<OpaqueDeviceConfigurationApplyConfiguration> OpaqueDeviceConfiguration() {
    return Ꮡ(new OpaqueDeviceConfigurationApplyConfiguration());
}

internal static ж<OpaqueDeviceConfigurationApplyConfiguration> WithDriver⁔(/*this*/ ж<OpaqueDeviceConfigurationApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Driver = Ꮡvalue;
    return Ꮡb;
}

internal static ж<OpaqueDeviceConfigurationApplyConfiguration> WithParameters⁔(/*this*/ ж<OpaqueDeviceConfigurationApplyConfiguration> Ꮡb, runtime.RawExtension valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Parameters = Ꮡvalue;
    return Ꮡb;
}

} // end v1beta1_package
