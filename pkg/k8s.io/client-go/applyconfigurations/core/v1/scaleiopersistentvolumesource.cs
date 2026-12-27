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

partial struct ScaleIOPersistentVolumeSourceApplyConfiguration {
    public ж<@string> Gateway; /*`json:"gateway,omitempty"`*/
    public ж<@string> System; /*`json:"system,omitempty"`*/
    public ж<SecretReferenceApplyConfiguration> SecretRef; /*`json:"secretRef,omitempty"`*/
    public ж<bool> SSLEnabled; /*`json:"sslEnabled,omitempty"`*/
    public ж<@string> ProtectionDomain; /*`json:"protectionDomain,omitempty"`*/
    public ж<@string> StoragePool; /*`json:"storagePool,omitempty"`*/
    public ж<@string> StorageMode; /*`json:"storageMode,omitempty"`*/
    public ж<@string> VolumeName; /*`json:"volumeName,omitempty"`*/
    public ж<@string> FSType; /*`json:"fsType,omitempty"`*/
    public ж<bool> ReadOnly; /*`json:"readOnly,omitempty"`*/
}

public static ж<ScaleIOPersistentVolumeSourceApplyConfiguration> ScaleIOPersistentVolumeSource() {
    return Ꮡ(new ScaleIOPersistentVolumeSourceApplyConfiguration());
}

internal static ж<ScaleIOPersistentVolumeSourceApplyConfiguration> WithGateway⁔(/*this*/ ж<ScaleIOPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Gateway = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ScaleIOPersistentVolumeSourceApplyConfiguration> WithSystem⁔(/*this*/ ж<ScaleIOPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.System = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ScaleIOPersistentVolumeSourceApplyConfiguration> WithSecretRef⁔(/*this*/ ж<ScaleIOPersistentVolumeSourceApplyConfiguration> Ꮡb, ж<SecretReferenceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.SecretRef = value;
    return Ꮡb;
}

internal static ж<ScaleIOPersistentVolumeSourceApplyConfiguration> WithSSLEnabled⁔(/*this*/ ж<ScaleIOPersistentVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.SSLEnabled = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ScaleIOPersistentVolumeSourceApplyConfiguration> WithProtectionDomain⁔(/*this*/ ж<ScaleIOPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ProtectionDomain = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ScaleIOPersistentVolumeSourceApplyConfiguration> WithStoragePool⁔(/*this*/ ж<ScaleIOPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.StoragePool = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ScaleIOPersistentVolumeSourceApplyConfiguration> WithStorageMode⁔(/*this*/ ж<ScaleIOPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.StorageMode = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ScaleIOPersistentVolumeSourceApplyConfiguration> WithVolumeName⁔(/*this*/ ж<ScaleIOPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.VolumeName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ScaleIOPersistentVolumeSourceApplyConfiguration> WithFSType⁔(/*this*/ ж<ScaleIOPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.FSType = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ScaleIOPersistentVolumeSourceApplyConfiguration> WithReadOnly⁔(/*this*/ ж<ScaleIOPersistentVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ReadOnly = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
