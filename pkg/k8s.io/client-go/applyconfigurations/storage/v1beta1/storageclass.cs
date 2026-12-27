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

using corev1 = global::go.k8s.io.api.core.v1_package;
using storagev1beta1 = global::go.k8s.io.api.storage.v1beta1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using managedfields = global::go.k8s.io.apimachinery.pkg.util.managedfields_package;
using applyconfigurationscorev1 = global::go.k8s.io.client_go.applyconfigurations.core.v1_package;
using @internal = global::go.k8s.io.client_go.applyconfigurations.internal_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using sigs.k8s.io.structured_merge_diff.v6;
using typed = sigs.k8s.io.structured_merge_diff.v6.typed_package;
using v1beta1 = global::go.k8s.io.api.storage.v1beta1_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸTopologySelectorTermApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.core.v1_package.TopologySelectorTermApplyConfiguration>>;

partial class v1beta1_package {

partial struct StorageClassApplyConfiguration {
    /*embed*/ public global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.TypeMetaApplyConfiguration TypeMetaApplyConfiguration; /*`json:""`*/
    /*embed*/ public ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ObjectMetaApplyConfiguration> ObjectMetaApplyConfiguration; /*`json:"metadata,omitempty"`*/
    public ж<@string> Provisioner; /*`json:"provisioner,omitempty"`*/
    public map<@string, @string> Parameters; /*`json:"parameters,omitempty"`*/
    public ж<corev1.PersistentVolumeReclaimPolicy> ReclaimPolicy; /*`json:"reclaimPolicy,omitempty"`*/
    public slice<@string> MountOptions; /*`json:"mountOptions,omitempty"`*/
    public ж<bool> AllowVolumeExpansion; /*`json:"allowVolumeExpansion,omitempty"`*/
    public ж<storagev1beta1.VolumeBindingMode> VolumeBindingMode; /*`json:"volumeBindingMode,omitempty"`*/
    public slice<applyconfigurationscorev1.TopologySelectorTermApplyConfiguration> AllowedTopologies; /*`json:"allowedTopologies,omitempty"`*/
}

public static ж<StorageClassApplyConfiguration> StorageClass(@string name) {
    var b = Ꮡ(new StorageClassApplyConfiguration());
    b.WithName(name);
    b.WithKind("StorageClass");
    b.WithAPIVersion("storage.k8s.io/v1beta1");
    return b;
}

public static (ж<StorageClassApplyConfiguration>, error) ExtractStorageClassFrom(ж<storagev1beta1.StorageClass> ᏑstorageClass, @string fieldManager, @string subresource) {
    ref var storageClass = ref ᏑstorageClass.DerefOrNull();

    var b = Ꮡ(new StorageClassApplyConfiguration());
    var err = managedfields.ExtractInto(new storagev1beta1.StorageClassжObject(ᏑstorageClass), @internal.Parser().Type("io.k8s.api.storage.v1beta1.StorageClass"), fieldManager, b.OrTypedNil(), subresource);
    if (err != nil) {
        return (default, err);
    }
    b.WithName(storageClass.Name);

    b.WithKind("StorageClass");
    b.WithAPIVersion("storage.k8s.io/v1beta1");
    return (b, default);
}

public static (ж<StorageClassApplyConfiguration>, error) ExtractStorageClass(ж<storagev1beta1.StorageClass> storageClass, @string fieldManager) {
    return ExtractStorageClassFrom(storageClass, fieldManager, "");
}

internal static void IsApplyConfiguration⁔(/*this*/ StorageClassApplyConfiguration b) { }

internal static ж<StorageClassApplyConfiguration> WithKind⁔(/*this*/ ж<StorageClassApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.Kind = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageClassApplyConfiguration> WithAPIVersion⁔(/*this*/ ж<StorageClassApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.APIVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageClassApplyConfiguration> WithName⁔(/*this*/ ж<StorageClassApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageClassApplyConfiguration> WithGenerateName⁔(/*this*/ ж<StorageClassApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.GenerateName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageClassApplyConfiguration> WithNamespace⁔(/*this*/ ж<StorageClassApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Namespace = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageClassApplyConfiguration> WithUID⁔(/*this*/ ж<StorageClassApplyConfiguration> Ꮡb, types.UID valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.UID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageClassApplyConfiguration> WithResourceVersion⁔(/*this*/ ж<StorageClassApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.ResourceVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageClassApplyConfiguration> WithGeneration⁔(/*this*/ ж<StorageClassApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Generation = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageClassApplyConfiguration> WithCreationTimestamp⁔(/*this*/ ж<StorageClassApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.CreationTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageClassApplyConfiguration> WithDeletionTimestamp⁔(/*this*/ ж<StorageClassApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageClassApplyConfiguration> WithDeletionGracePeriodSeconds⁔(/*this*/ ж<StorageClassApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionGracePeriodSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageClassApplyConfiguration> WithLabels⁔(/*this*/ ж<StorageClassApplyConfiguration> Ꮡb, map<@string, @string> entries) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ensureObjectMetaApplyConfigurationExists();
    if (b.ObjectMetaApplyConfiguration.Labels == nil && len(entries) > 0) {
        b.ObjectMetaApplyConfiguration.Labels = new map<@string, @string>(len(entries));
    }
    foreach (var (k, v) in entries) {
        b.ObjectMetaApplyConfiguration.Labels[k] = v;
    }
    return Ꮡb;
}

internal static ж<StorageClassApplyConfiguration> WithAnnotations⁔(/*this*/ ж<StorageClassApplyConfiguration> Ꮡb, map<@string, @string> entries) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ensureObjectMetaApplyConfigurationExists();
    if (b.ObjectMetaApplyConfiguration.Annotations == nil && len(entries) > 0) {
        b.ObjectMetaApplyConfiguration.Annotations = new map<@string, @string>(len(entries));
    }
    foreach (var (k, v) in entries) {
        b.ObjectMetaApplyConfiguration.Annotations[k] = v;
    }
    return Ꮡb;
}

internal static ж<StorageClassApplyConfiguration> WithOwnerReferences⁔(/*this*/ ж<StorageClassApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    b.ensureObjectMetaApplyConfigurationExists();
    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithOwnerReferences");
        }
        b.ObjectMetaApplyConfiguration.OwnerReferences = append(b.ObjectMetaApplyConfiguration.OwnerReferences, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<StorageClassApplyConfiguration> WithFinalizers⁔(/*this*/ ж<StorageClassApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    b.ensureObjectMetaApplyConfigurationExists();
    foreach (var i in range(len(values))) {
        b.ObjectMetaApplyConfiguration.Finalizers = append(b.ObjectMetaApplyConfiguration.Finalizers, values[i]);
    }
    return Ꮡb;
}

internal static void ensureObjectMetaApplyConfigurationExists⁔(/*this*/ ref StorageClassApplyConfiguration b) {
    if (b.ObjectMetaApplyConfiguration == nil) {
        b.ObjectMetaApplyConfiguration = Ꮡ(new v1.ObjectMetaApplyConfiguration());
    }
}

internal static ж<StorageClassApplyConfiguration> WithProvisioner⁔(/*this*/ ж<StorageClassApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Provisioner = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageClassApplyConfiguration> WithParameters⁔(/*this*/ ж<StorageClassApplyConfiguration> Ꮡb, map<@string, @string> entries) {
    ref var b = ref Ꮡb.DerefOrNull();

    if (b.Parameters == nil && len(entries) > 0) {
        b.Parameters = new map<@string, @string>(len(entries));
    }
    foreach (var (k, v) in entries) {
        b.Parameters[k] = v;
    }
    return Ꮡb;
}

internal static ж<StorageClassApplyConfiguration> WithReclaimPolicy⁔(/*this*/ ж<StorageClassApplyConfiguration> Ꮡb, corev1.PersistentVolumeReclaimPolicy valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ReclaimPolicy = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageClassApplyConfiguration> WithMountOptions⁔(/*this*/ ж<StorageClassApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.MountOptions = append(b.MountOptions, values[i]);
    }
    return Ꮡb;
}

internal static ж<StorageClassApplyConfiguration> WithAllowVolumeExpansion⁔(/*this*/ ж<StorageClassApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.AllowVolumeExpansion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageClassApplyConfiguration> WithVolumeBindingMode⁔(/*this*/ ж<StorageClassApplyConfiguration> Ꮡb, storagev1beta1.VolumeBindingMode valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.VolumeBindingMode = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageClassApplyConfiguration> WithAllowedTopologies⁔(/*this*/ ж<StorageClassApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸTopologySelectorTermApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithAllowedTopologies");
        }
        b.AllowedTopologies = append(b.AllowedTopologies, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<@string> GetKind⁔(/*this*/ ref StorageClassApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.Kind;
}

internal static ж<@string> GetAPIVersion⁔(/*this*/ ref StorageClassApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.APIVersion;
}

internal static ж<@string> GetName⁔(/*this*/ ref StorageClassApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Name;
}

internal static ж<@string> GetNamespace⁔(/*this*/ ref StorageClassApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Namespace;
}

} // end v1beta1_package
