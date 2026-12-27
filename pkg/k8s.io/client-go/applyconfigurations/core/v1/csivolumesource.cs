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

partial struct CSIVolumeSourceApplyConfiguration {
    public ж<@string> Driver; /*`json:"driver,omitempty"`*/
    public ж<bool> ReadOnly; /*`json:"readOnly,omitempty"`*/
    public ж<@string> FSType; /*`json:"fsType,omitempty"`*/
    public map<@string, @string> VolumeAttributes; /*`json:"volumeAttributes,omitempty"`*/
    public ж<LocalObjectReferenceApplyConfiguration> NodePublishSecretRef; /*`json:"nodePublishSecretRef,omitempty"`*/
}

public static ж<CSIVolumeSourceApplyConfiguration> CSIVolumeSource() {
    return Ꮡ(new CSIVolumeSourceApplyConfiguration());
}

internal static ж<CSIVolumeSourceApplyConfiguration> WithDriver⁔(/*this*/ ж<CSIVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Driver = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CSIVolumeSourceApplyConfiguration> WithReadOnly⁔(/*this*/ ж<CSIVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ReadOnly = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CSIVolumeSourceApplyConfiguration> WithFSType⁔(/*this*/ ж<CSIVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.FSType = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CSIVolumeSourceApplyConfiguration> WithVolumeAttributes⁔(/*this*/ ж<CSIVolumeSourceApplyConfiguration> Ꮡb, map<@string, @string> entries) {
    ref var b = ref Ꮡb.DerefOrNull();

    if (b.VolumeAttributes == nil && len(entries) > 0) {
        b.VolumeAttributes = new map<@string, @string>(len(entries));
    }
    foreach (var (k, v) in entries) {
        b.VolumeAttributes[k] = v;
    }
    return Ꮡb;
}

internal static ж<CSIVolumeSourceApplyConfiguration> WithNodePublishSecretRef⁔(/*this*/ ж<CSIVolumeSourceApplyConfiguration> Ꮡb, ж<LocalObjectReferenceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.NodePublishSecretRef = value;
    return Ꮡb;
}

} // end v1_package
