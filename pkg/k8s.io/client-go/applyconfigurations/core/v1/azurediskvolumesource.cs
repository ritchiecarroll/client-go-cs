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

using corev1 = global::go.k8s.io.api.core.v1_package;
using v1 = global::go.k8s.io.api.core.v1_package;

partial class v1_package {

partial struct AzureDiskVolumeSourceApplyConfiguration {
    public ж<@string> DiskName; /*`json:"diskName,omitempty"`*/
    public ж<@string> DataDiskURI; /*`json:"diskURI,omitempty"`*/
    public ж<corev1.AzureDataDiskCachingMode> CachingMode; /*`json:"cachingMode,omitempty"`*/
    public ж<@string> FSType; /*`json:"fsType,omitempty"`*/
    public ж<bool> ReadOnly; /*`json:"readOnly,omitempty"`*/
    public ж<corev1.AzureDataDiskKind> Kind; /*`json:"kind,omitempty"`*/
}

public static ж<AzureDiskVolumeSourceApplyConfiguration> AzureDiskVolumeSource() {
    return Ꮡ(new AzureDiskVolumeSourceApplyConfiguration());
}

internal static ж<AzureDiskVolumeSourceApplyConfiguration> WithDiskName⁔(/*this*/ ж<AzureDiskVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.DiskName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<AzureDiskVolumeSourceApplyConfiguration> WithDataDiskURI⁔(/*this*/ ж<AzureDiskVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.DataDiskURI = Ꮡvalue;
    return Ꮡb;
}

internal static ж<AzureDiskVolumeSourceApplyConfiguration> WithCachingMode⁔(/*this*/ ж<AzureDiskVolumeSourceApplyConfiguration> Ꮡb, corev1.AzureDataDiskCachingMode valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.CachingMode = Ꮡvalue;
    return Ꮡb;
}

internal static ж<AzureDiskVolumeSourceApplyConfiguration> WithFSType⁔(/*this*/ ж<AzureDiskVolumeSourceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.FSType = Ꮡvalue;
    return Ꮡb;
}

internal static ж<AzureDiskVolumeSourceApplyConfiguration> WithReadOnly⁔(/*this*/ ж<AzureDiskVolumeSourceApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ReadOnly = Ꮡvalue;
    return Ꮡb;
}

internal static ж<AzureDiskVolumeSourceApplyConfiguration> WithKind⁔(/*this*/ ж<AzureDiskVolumeSourceApplyConfiguration> Ꮡb, corev1.AzureDataDiskKind valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Kind = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
