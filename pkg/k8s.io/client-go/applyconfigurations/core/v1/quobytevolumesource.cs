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

namespace go.k8s.io.client_go.applyconfigurations.core;

partial class v1_package {

partial struct QuobyteVolumeSourceApplyConfiguration {
    public ж<@string> Registry; /*`json:"registry,omitempty"`*/
    public ж<@string> Volume; /*`json:"volume,omitempty"`*/
    public ж<bool> ReadOnly; /*`json:"readOnly,omitempty"`*/
    public ж<@string> User; /*`json:"user,omitempty"`*/
    public ж<@string> Group; /*`json:"group,omitempty"`*/
    public ж<@string> Tenant; /*`json:"tenant,omitempty"`*/
}

public static ж<QuobyteVolumeSourceApplyConfiguration> QuobyteVolumeSource() {
    return Ꮡ(new QuobyteVolumeSourceApplyConfiguration());
}

internal static ж<QuobyteVolumeSourceApplyConfiguration> WithRegistry⁔(/*this*/ ж<QuobyteVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Registry = Ꮡvalue;
    return Ꮡb;
}

internal static ж<QuobyteVolumeSourceApplyConfiguration> WithVolume⁔(/*this*/ ж<QuobyteVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Volume = Ꮡvalue;
    return Ꮡb;
}

internal static ж<QuobyteVolumeSourceApplyConfiguration> WithReadOnly⁔(/*this*/ ж<QuobyteVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ReadOnly = Ꮡvalue;
    return Ꮡb;
}

internal static ж<QuobyteVolumeSourceApplyConfiguration> WithUser⁔(/*this*/ ж<QuobyteVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.User = Ꮡvalue;
    return Ꮡb;
}

internal static ж<QuobyteVolumeSourceApplyConfiguration> WithGroup⁔(/*this*/ ж<QuobyteVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Group = Ꮡvalue;
    return Ꮡb;
}

internal static ж<QuobyteVolumeSourceApplyConfiguration> WithTenant⁔(/*this*/ ж<QuobyteVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Tenant = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
