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

partial struct VolumeAttachmentSpecApplyConfiguration {
    public ж<@string> Attacher; /*`json:"attacher,omitempty"`*/
    public ж<VolumeAttachmentSourceApplyConfiguration> Source; /*`json:"source,omitempty"`*/
    public ж<@string> NodeName; /*`json:"nodeName,omitempty"`*/
}

public static ж<VolumeAttachmentSpecApplyConfiguration> VolumeAttachmentSpec() {
    return Ꮡ(new VolumeAttachmentSpecApplyConfiguration());
}

internal static ж<VolumeAttachmentSpecApplyConfiguration> WithAttacher⁔(/*this*/ ж<VolumeAttachmentSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Attacher = Ꮡvalue;
    return Ꮡb;
}

internal static ж<VolumeAttachmentSpecApplyConfiguration> WithSource⁔(/*this*/ ж<VolumeAttachmentSpecApplyConfiguration> Ꮡb, ж<VolumeAttachmentSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Source = value;
    return Ꮡb;
}

internal static ж<VolumeAttachmentSpecApplyConfiguration> WithNodeName⁔(/*this*/ ж<VolumeAttachmentSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.NodeName = Ꮡvalue;
    return Ꮡb;
}

} // end v1alpha1_package
