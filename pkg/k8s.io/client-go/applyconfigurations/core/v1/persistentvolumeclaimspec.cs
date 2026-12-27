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
using metav1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using ꓸꓸꓸv1ꓸPersistentVolumeAccessMode = variadic<global::go.k8s.io.api.core.v1_package.PersistentVolumeAccessMode>;

partial class v1_package {

partial struct PersistentVolumeClaimSpecApplyConfiguration {
    public slice<corev1.PersistentVolumeAccessMode> AccessModes; /*`json:"accessModes,omitempty"`*/
    public ж<metav1.LabelSelectorApplyConfiguration> Selector; /*`json:"selector,omitempty"`*/
    public ж<VolumeResourceRequirementsApplyConfiguration> Resources; /*`json:"resources,omitempty"`*/
    public ж<@string> VolumeName; /*`json:"volumeName,omitempty"`*/
    public ж<@string> StorageClassName; /*`json:"storageClassName,omitempty"`*/
    public ж<corev1.PersistentVolumeMode> VolumeMode; /*`json:"volumeMode,omitempty"`*/
    public ж<TypedLocalObjectReferenceApplyConfiguration> DataSource; /*`json:"dataSource,omitempty"`*/
    public ж<TypedObjectReferenceApplyConfiguration> DataSourceRef; /*`json:"dataSourceRef,omitempty"`*/
    public ж<@string> VolumeAttributesClassName; /*`json:"volumeAttributesClassName,omitempty"`*/
}

public static ж<PersistentVolumeClaimSpecApplyConfiguration> PersistentVolumeClaimSpec() {
    return Ꮡ(new PersistentVolumeClaimSpecApplyConfiguration());
}

internal static ж<PersistentVolumeClaimSpecApplyConfiguration> WithAccessModes⁔(/*this*/ ж<PersistentVolumeClaimSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸv1ꓸPersistentVolumeAccessMode valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.AccessModes = append(b.AccessModes, values[i]);
    }
    return Ꮡb;
}

internal static ж<PersistentVolumeClaimSpecApplyConfiguration> WithSelector⁔(/*this*/ ж<PersistentVolumeClaimSpecApplyConfiguration> Ꮡb, ж<metav1.LabelSelectorApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Selector = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeClaimSpecApplyConfiguration> WithResources⁔(/*this*/ ж<PersistentVolumeClaimSpecApplyConfiguration> Ꮡb, ж<VolumeResourceRequirementsApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Resources = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeClaimSpecApplyConfiguration> WithVolumeName⁔(/*this*/ ж<PersistentVolumeClaimSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.VolumeName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PersistentVolumeClaimSpecApplyConfiguration> WithStorageClassName⁔(/*this*/ ж<PersistentVolumeClaimSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.StorageClassName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PersistentVolumeClaimSpecApplyConfiguration> WithVolumeMode⁔(/*this*/ ж<PersistentVolumeClaimSpecApplyConfiguration> Ꮡb, corev1.PersistentVolumeMode valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.VolumeMode = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PersistentVolumeClaimSpecApplyConfiguration> WithDataSource⁔(/*this*/ ж<PersistentVolumeClaimSpecApplyConfiguration> Ꮡb, ж<TypedLocalObjectReferenceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.DataSource = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeClaimSpecApplyConfiguration> WithDataSourceRef⁔(/*this*/ ж<PersistentVolumeClaimSpecApplyConfiguration> Ꮡb, ж<TypedObjectReferenceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.DataSourceRef = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeClaimSpecApplyConfiguration> WithVolumeAttributesClassName⁔(/*this*/ ж<PersistentVolumeClaimSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.VolumeAttributesClassName = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
