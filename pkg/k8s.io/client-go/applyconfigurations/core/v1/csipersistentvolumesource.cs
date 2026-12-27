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

partial struct CSIPersistentVolumeSourceApplyConfiguration {
    public ж<@string> Driver; /*`json:"driver,omitempty"`*/
    public ж<@string> VolumeHandle; /*`json:"volumeHandle,omitempty"`*/
    public ж<bool> ReadOnly; /*`json:"readOnly,omitempty"`*/
    public ж<@string> FSType; /*`json:"fsType,omitempty"`*/
    public map<@string, @string> VolumeAttributes; /*`json:"volumeAttributes,omitempty"`*/
    public ж<SecretReferenceApplyConfiguration> ControllerPublishSecretRef; /*`json:"controllerPublishSecretRef,omitempty"`*/
    public ж<SecretReferenceApplyConfiguration> NodeStageSecretRef; /*`json:"nodeStageSecretRef,omitempty"`*/
    public ж<SecretReferenceApplyConfiguration> NodePublishSecretRef; /*`json:"nodePublishSecretRef,omitempty"`*/
    public ж<SecretReferenceApplyConfiguration> ControllerExpandSecretRef; /*`json:"controllerExpandSecretRef,omitempty"`*/
    public ж<SecretReferenceApplyConfiguration> NodeExpandSecretRef; /*`json:"nodeExpandSecretRef,omitempty"`*/
}

public static ж<CSIPersistentVolumeSourceApplyConfiguration> CSIPersistentVolumeSource() {
    return Ꮡ(new CSIPersistentVolumeSourceApplyConfiguration());
}

internal static ж<CSIPersistentVolumeSourceApplyConfiguration> WithDriver⁔(/*this*/ ж<CSIPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Driver = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CSIPersistentVolumeSourceApplyConfiguration> WithVolumeHandle⁔(/*this*/ ж<CSIPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.VolumeHandle = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CSIPersistentVolumeSourceApplyConfiguration> WithReadOnly⁔(/*this*/ ж<CSIPersistentVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ReadOnly = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CSIPersistentVolumeSourceApplyConfiguration> WithFSType⁔(/*this*/ ж<CSIPersistentVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.FSType = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CSIPersistentVolumeSourceApplyConfiguration> WithVolumeAttributes⁔(/*this*/ ж<CSIPersistentVolumeSourceApplyConfiguration> Ꮡb, map<@string, @string> entries) {
    ref var b = ref Ꮡb.DerefOrNull();

    if (b.VolumeAttributes == nil && len(entries) > 0) {
        b.VolumeAttributes = new map<@string, @string>(len(entries));
    }
    foreach (var (k, v) in entries) {
        b.VolumeAttributes[k] = v;
    }
    return Ꮡb;
}

internal static ж<CSIPersistentVolumeSourceApplyConfiguration> WithControllerPublishSecretRef⁔(/*this*/ ж<CSIPersistentVolumeSourceApplyConfiguration> Ꮡb, ж<SecretReferenceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ControllerPublishSecretRef = value;
    return Ꮡb;
}

internal static ж<CSIPersistentVolumeSourceApplyConfiguration> WithNodeStageSecretRef⁔(/*this*/ ж<CSIPersistentVolumeSourceApplyConfiguration> Ꮡb, ж<SecretReferenceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.NodeStageSecretRef = value;
    return Ꮡb;
}

internal static ж<CSIPersistentVolumeSourceApplyConfiguration> WithNodePublishSecretRef⁔(/*this*/ ж<CSIPersistentVolumeSourceApplyConfiguration> Ꮡb, ж<SecretReferenceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.NodePublishSecretRef = value;
    return Ꮡb;
}

internal static ж<CSIPersistentVolumeSourceApplyConfiguration> WithControllerExpandSecretRef⁔(/*this*/ ж<CSIPersistentVolumeSourceApplyConfiguration> Ꮡb, ж<SecretReferenceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ControllerExpandSecretRef = value;
    return Ꮡb;
}

internal static ж<CSIPersistentVolumeSourceApplyConfiguration> WithNodeExpandSecretRef⁔(/*this*/ ж<CSIPersistentVolumeSourceApplyConfiguration> Ꮡb, ж<SecretReferenceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.NodeExpandSecretRef = value;
    return Ꮡb;
}

} // end v1_package
