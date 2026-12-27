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

using resourcev1alpha3 = global::go.k8s.io.api.resource.v1alpha3_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1alpha3 = global::go.k8s.io.api.resource.v1alpha3_package;

partial class v1alpha3_package {

partial struct DeviceTaintApplyConfiguration {
    public ж<@string> Key; /*`json:"key,omitempty"`*/
    public ж<@string> Value; /*`json:"value,omitempty"`*/
    public ж<resourcev1alpha3.DeviceTaintEffect> Effect; /*`json:"effect,omitempty"`*/
    public ж<v1.Time> TimeAdded; /*`json:"timeAdded,omitempty"`*/
}

public static ж<DeviceTaintApplyConfiguration> DeviceTaint() {
    return Ꮡ(new DeviceTaintApplyConfiguration());
}

internal static ж<DeviceTaintApplyConfiguration> WithKey⁔(/*this*/ ж<DeviceTaintApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Key = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeviceTaintApplyConfiguration> WithValue⁔(/*this*/ ж<DeviceTaintApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Value = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeviceTaintApplyConfiguration> WithEffect⁔(/*this*/ ж<DeviceTaintApplyConfiguration> Ꮡb, resourcev1alpha3.DeviceTaintEffect valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Effect = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeviceTaintApplyConfiguration> WithTimeAdded⁔(/*this*/ ж<DeviceTaintApplyConfiguration> Ꮡb, v1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TimeAdded = Ꮡvalue;
    return Ꮡb;
}

} // end v1alpha3_package
