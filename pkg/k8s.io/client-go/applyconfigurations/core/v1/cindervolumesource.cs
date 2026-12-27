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

partial struct CinderVolumeSourceApplyConfiguration {
    public ж<@string> VolumeID; /*`json:"volumeID,omitempty"`*/
    public ж<@string> FSType; /*`json:"fsType,omitempty"`*/
    public ж<bool> ReadOnly; /*`json:"readOnly,omitempty"`*/
    public ж<LocalObjectReferenceApplyConfiguration> SecretRef; /*`json:"secretRef,omitempty"`*/
}

public static ж<CinderVolumeSourceApplyConfiguration> CinderVolumeSource() {
    return Ꮡ(new CinderVolumeSourceApplyConfiguration());
}

internal static ж<CinderVolumeSourceApplyConfiguration> WithVolumeID⁔(/*this*/ ж<CinderVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.VolumeID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CinderVolumeSourceApplyConfiguration> WithFSType⁔(/*this*/ ж<CinderVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.FSType = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CinderVolumeSourceApplyConfiguration> WithReadOnly⁔(/*this*/ ж<CinderVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ReadOnly = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CinderVolumeSourceApplyConfiguration> WithSecretRef⁔(/*this*/ ж<CinderVolumeSourceApplyConfiguration> Ꮡb, ж<LocalObjectReferenceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.SecretRef = value;
    return Ꮡb;
}

} // end v1_package
