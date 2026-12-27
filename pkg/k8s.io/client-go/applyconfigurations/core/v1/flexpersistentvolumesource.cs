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

partial struct FlexPersistentVolumeSourceApplyConfiguration {
    public ж<@string> Driver; /*`json:"driver,omitempty"`*/
    public ж<@string> FSType; /*`json:"fsType,omitempty"`*/
    public ж<SecretReferenceApplyConfiguration> SecretRef; /*`json:"secretRef,omitempty"`*/
    public ж<bool> ReadOnly; /*`json:"readOnly,omitempty"`*/
    public map<@string, @string> Options; /*`json:"options,omitempty"`*/
}

public static ж<FlexPersistentVolumeSourceApplyConfiguration> FlexPersistentVolumeSource() {
    return Ꮡ(new FlexPersistentVolumeSourceApplyConfiguration());
}

internal static ж<FlexPersistentVolumeSourceApplyConfiguration> WithDriver⁔(/*this*/ ж<FlexPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Driver = Ꮡvalue;
    return Ꮡb;
}

internal static ж<FlexPersistentVolumeSourceApplyConfiguration> WithFSType⁔(/*this*/ ж<FlexPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.FSType = Ꮡvalue;
    return Ꮡb;
}

internal static ж<FlexPersistentVolumeSourceApplyConfiguration> WithSecretRef⁔(/*this*/ ж<FlexPersistentVolumeSourceApplyConfiguration> Ꮡb, ж<SecretReferenceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.SecretRef = value;
    return Ꮡb;
}

internal static ж<FlexPersistentVolumeSourceApplyConfiguration> WithReadOnly⁔(/*this*/ ж<FlexPersistentVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ReadOnly = Ꮡvalue;
    return Ꮡb;
}

internal static ж<FlexPersistentVolumeSourceApplyConfiguration> WithOptions⁔(/*this*/ ж<FlexPersistentVolumeSourceApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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
