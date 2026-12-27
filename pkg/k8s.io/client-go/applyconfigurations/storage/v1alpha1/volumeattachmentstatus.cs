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

partial class v1alpha1_package {

partial struct VolumeAttachmentStatusApplyConfiguration {
    public ж<bool> Attached; /*`json:"attached,omitempty"`*/
    public map<@string, @string> AttachmentMetadata; /*`json:"attachmentMetadata,omitempty"`*/
    public ж<VolumeErrorApplyConfiguration> AttachError; /*`json:"attachError,omitempty"`*/
    public ж<VolumeErrorApplyConfiguration> DetachError; /*`json:"detachError,omitempty"`*/
}

public static ж<VolumeAttachmentStatusApplyConfiguration> VolumeAttachmentStatus() {
    return Ꮡ(new VolumeAttachmentStatusApplyConfiguration());
}

internal static ж<VolumeAttachmentStatusApplyConfiguration> WithAttached⁔(/*this*/ ж<VolumeAttachmentStatusApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Attached = Ꮡvalue;
    return Ꮡb;
}

internal static ж<VolumeAttachmentStatusApplyConfiguration> WithAttachmentMetadata⁔(/*this*/ ж<VolumeAttachmentStatusApplyConfiguration> Ꮡb, map<@string, @string> entries) {
    ref var b = ref Ꮡb.DerefOrNull();

    if (b.AttachmentMetadata == nil && len(entries) > 0) {
        b.AttachmentMetadata = new map<@string, @string>(len(entries));
    }
    foreach (var (k, v) in entries) {
        b.AttachmentMetadata[k] = v;
    }
    return Ꮡb;
}

internal static ж<VolumeAttachmentStatusApplyConfiguration> WithAttachError⁔(/*this*/ ж<VolumeAttachmentStatusApplyConfiguration> Ꮡb, ж<VolumeErrorApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.AttachError = value;
    return Ꮡb;
}

internal static ж<VolumeAttachmentStatusApplyConfiguration> WithDetachError⁔(/*this*/ ж<VolumeAttachmentStatusApplyConfiguration> Ꮡb, ж<VolumeErrorApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.DetachError = value;
    return Ꮡb;
}

} // end v1alpha1_package
