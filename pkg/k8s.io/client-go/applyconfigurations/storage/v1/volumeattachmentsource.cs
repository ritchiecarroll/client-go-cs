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

namespace go.k8s.io.client_go.applyconfigurations.storage;

using corev1 = global::go.k8s.io.client_go.applyconfigurations.core.v1_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.core.v1_package;

partial class v1_package {

partial struct VolumeAttachmentSourceApplyConfiguration {
    public ж<@string> PersistentVolumeName; /*`json:"persistentVolumeName,omitempty"`*/
    public ж<corev1.PersistentVolumeSpecApplyConfiguration> InlineVolumeSpec; /*`json:"inlineVolumeSpec,omitempty"`*/
}

public static ж<VolumeAttachmentSourceApplyConfiguration> VolumeAttachmentSource() {
    return Ꮡ(new VolumeAttachmentSourceApplyConfiguration());
}

internal static ж<VolumeAttachmentSourceApplyConfiguration> WithPersistentVolumeName⁔(/*this*/ ж<VolumeAttachmentSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PersistentVolumeName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<VolumeAttachmentSourceApplyConfiguration> WithInlineVolumeSpec⁔(/*this*/ ж<VolumeAttachmentSourceApplyConfiguration> Ꮡb, ж<corev1.PersistentVolumeSpecApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.InlineVolumeSpec = value;
    return Ꮡb;
}

} // end v1_package
