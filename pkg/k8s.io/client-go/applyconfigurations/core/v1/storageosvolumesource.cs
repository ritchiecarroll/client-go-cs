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

partial struct StorageOSVolumeSourceApplyConfiguration {
    public ж<@string> VolumeName; /*`json:"volumeName,omitempty"`*/
    public ж<@string> VolumeNamespace; /*`json:"volumeNamespace,omitempty"`*/
    public ж<@string> FSType; /*`json:"fsType,omitempty"`*/
    public ж<bool> ReadOnly; /*`json:"readOnly,omitempty"`*/
    public ж<LocalObjectReferenceApplyConfiguration> SecretRef; /*`json:"secretRef,omitempty"`*/
}

public static ж<StorageOSVolumeSourceApplyConfiguration> StorageOSVolumeSource() {
    return Ꮡ(new StorageOSVolumeSourceApplyConfiguration());
}

internal static ж<StorageOSVolumeSourceApplyConfiguration> WithVolumeName⁔(/*this*/ ж<StorageOSVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.VolumeName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageOSVolumeSourceApplyConfiguration> WithVolumeNamespace⁔(/*this*/ ж<StorageOSVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.VolumeNamespace = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageOSVolumeSourceApplyConfiguration> WithFSType⁔(/*this*/ ж<StorageOSVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.FSType = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageOSVolumeSourceApplyConfiguration> WithReadOnly⁔(/*this*/ ж<StorageOSVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ReadOnly = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageOSVolumeSourceApplyConfiguration> WithSecretRef⁔(/*this*/ ж<StorageOSVolumeSourceApplyConfiguration> Ꮡb, ж<LocalObjectReferenceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.SecretRef = value;
    return Ꮡb;
}

} // end v1_package
