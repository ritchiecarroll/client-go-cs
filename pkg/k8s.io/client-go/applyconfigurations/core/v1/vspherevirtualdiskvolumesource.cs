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

partial struct VsphereVirtualDiskVolumeSourceApplyConfiguration {
    public ж<@string> VolumePath; /*`json:"volumePath,omitempty"`*/
    public ж<@string> FSType; /*`json:"fsType,omitempty"`*/
    public ж<@string> StoragePolicyName; /*`json:"storagePolicyName,omitempty"`*/
    public ж<@string> StoragePolicyID; /*`json:"storagePolicyID,omitempty"`*/
}

public static ж<VsphereVirtualDiskVolumeSourceApplyConfiguration> VsphereVirtualDiskVolumeSource() {
    return Ꮡ(new VsphereVirtualDiskVolumeSourceApplyConfiguration());
}

internal static ж<VsphereVirtualDiskVolumeSourceApplyConfiguration> WithVolumePath⁔(/*this*/ ж<VsphereVirtualDiskVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.VolumePath = Ꮡvalue;
    return Ꮡb;
}

internal static ж<VsphereVirtualDiskVolumeSourceApplyConfiguration> WithFSType⁔(/*this*/ ж<VsphereVirtualDiskVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.FSType = Ꮡvalue;
    return Ꮡb;
}

internal static ж<VsphereVirtualDiskVolumeSourceApplyConfiguration> WithStoragePolicyName⁔(/*this*/ ж<VsphereVirtualDiskVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.StoragePolicyName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<VsphereVirtualDiskVolumeSourceApplyConfiguration> WithStoragePolicyID⁔(/*this*/ ж<VsphereVirtualDiskVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.StoragePolicyID = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
