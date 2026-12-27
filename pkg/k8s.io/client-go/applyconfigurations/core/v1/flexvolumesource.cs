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

partial struct FlexVolumeSourceApplyConfiguration {
    public ж<@string> Driver; /*`json:"driver,omitempty"`*/
    public ж<@string> FSType; /*`json:"fsType,omitempty"`*/
    public ж<LocalObjectReferenceApplyConfiguration> SecretRef; /*`json:"secretRef,omitempty"`*/
    public ж<bool> ReadOnly; /*`json:"readOnly,omitempty"`*/
    public map<@string, @string> Options; /*`json:"options,omitempty"`*/
}

public static ж<FlexVolumeSourceApplyConfiguration> FlexVolumeSource() {
    return Ꮡ(new FlexVolumeSourceApplyConfiguration());
}

internal static ж<FlexVolumeSourceApplyConfiguration> WithDriver⁔(/*this*/ ж<FlexVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Driver = Ꮡvalue;
    return Ꮡb;
}

internal static ж<FlexVolumeSourceApplyConfiguration> WithFSType⁔(/*this*/ ж<FlexVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.FSType = Ꮡvalue;
    return Ꮡb;
}

internal static ж<FlexVolumeSourceApplyConfiguration> WithSecretRef⁔(/*this*/ ж<FlexVolumeSourceApplyConfiguration> Ꮡb, ж<LocalObjectReferenceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.SecretRef = value;
    return Ꮡb;
}

internal static ж<FlexVolumeSourceApplyConfiguration> WithReadOnly⁔(/*this*/ ж<FlexVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ReadOnly = Ꮡvalue;
    return Ꮡb;
}

internal static ж<FlexVolumeSourceApplyConfiguration> WithOptions⁔(/*this*/ ж<FlexVolumeSourceApplyConfiguration> Ꮡb, map<@string, @string> entries) {
    ref var b = ref Ꮡb.DerefOrNull();

    if (b.Options == nil && len(entries) > 0) {
        b.Options = new map<@string, @string>(len(entries));
    }
    foreach (var (k, v) in entries) {
        b.Options[k] = v;
    }
    return Ꮡb;
}

} // end v1_package
