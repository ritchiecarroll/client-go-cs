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

using storagev1alpha1 = global::go.k8s.io.api.storage.v1alpha1_package;
using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using managedfields = global::go.k8s.io.apimachinery.pkg.util.managedfields_package;
using @internal = global::go.k8s.io.client_go.applyconfigurations.internal_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using sigs.k8s.io.structured_merge_diff.v6;
using typed = sigs.k8s.io.structured_merge_diff.v6.typed_package;
using v1alpha1 = global::go.k8s.io.api.storage.v1alpha1_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

partial class v1alpha1_package {

partial struct CSIStorageCapacityApplyConfiguration {
    /*embed*/ public global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.TypeMetaApplyConfiguration TypeMetaApplyConfiguration; /*`json:""`*/
    /*embed*/ public ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ObjectMetaApplyConfiguration> ObjectMetaApplyConfiguration; /*`json:"metadata,omitempty"`*/
    public ж<v1.LabelSelectorApplyConfiguration> NodeTopology; /*`json:"nodeTopology,omitempty"`*/
    public ж<@string> StorageClassName; /*`json:"storageClassName,omitempty"`*/
    public ж<resource.Quantity> Capacity; /*`json:"capacity,omitempty"`*/
    public ж<resource.Quantity> MaximumVolumeSize; /*`json:"maximumVolumeSize,omitempty"`*/
}

public static ж<CSIStorageCapacityApplyConfiguration> CSIStorageCapacity(@string name, @string @namespace) {
    var b = Ꮡ(new CSIStorageCapacityApplyConfiguration());
    b.WithName(name);
    b.WithNamespace(@namespace);
    b.WithKind("CSIStorageCapacity");
    b.WithAPIVersion("storage.k8s.io/v1alpha1");
    return b;
}

public static (ж<CSIStorageCapacityApplyConfiguration>, error) ExtractCSIStorageCapacityFrom(ж<storagev1alpha1.CSIStorageCapacity> ᏑcSIStorageCapacity, @string fieldManager, @string subresource) {
    ref var cSIStorageCapacity = ref ᏑcSIStorageCapacity.DerefOrNull();

    var b = Ꮡ(new CSIStorageCapacityApplyConfiguration());
    var err = managedfields.ExtractInto(new storagev1alpha1.CSIStorageCapacityжObject(ᏑcSIStorageCapacity), @internal.Parser().Type("io.k8s.api.storage.v1alpha1.CSIStorageCapacity"), fieldManager, b.OrTypedNil(), subresource);
    if (err != nil) {
        return (default, err);
    }
    b.WithName(cSIStorageCapacity.Name);
    b.WithNamespace(cSIStorageCapacity.Namespace);

    b.WithKind("CSIStorageCapacity");
    b.WithAPIVersion("storage.k8s.io/v1alpha1");
    return (b, default);
}

public static (ж<CSIStorageCapacityApplyConfiguration>, error) ExtractCSIStorageCapacity(ж<storagev1alpha1.CSIStorageCapacity> cSIStorageCapacity, @string fieldManager) {
    return ExtractCSIStorageCapacityFrom(cSIStorageCapacity, fieldManager, "");
}

internal static void IsApplyConfiguration⁔(/*this*/ CSIStorageCapacityApplyConfiguration b) { }

internal static ж<CSIStorageCapacityApplyConfiguration> WithKind⁔(/*this*/ ж<CSIStorageCapacityApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.Kind = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CSIStorageCapacityApplyConfiguration> WithAPIVersion⁔(/*this*/ ж<CSIStorageCapacityApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.APIVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CSIStorageCapacityApplyConfiguration> WithName⁔(/*this*/ ж<CSIStorageCapacityApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CSIStorageCapacityApplyConfiguration> WithGenerateName⁔(/*this*/ ж<CSIStorageCapacityApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.GenerateName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CSIStorageCapacityApplyConfiguration> WithNamespace⁔(/*this*/ ж<CSIStorageCapacityApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Namespace = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CSIStorageCapacityApplyConfiguration> WithUID⁔(/*this*/ ж<CSIStorageCapacityApplyConfiguration> Ꮡb, types.UID valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.UID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CSIStorageCapacityApplyConfiguration> WithResourceVersion⁔(/*this*/ ж<CSIStorageCapacityApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.ResourceVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CSIStorageCapacityApplyConfiguration> WithGeneration⁔(/*this*/ ж<CSIStorageCapacityApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Generation = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CSIStorageCapacityApplyConfiguration> WithCreationTimestamp⁔(/*this*/ ж<CSIStorageCapacityApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.CreationTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CSIStorageCapacityApplyConfiguration> WithDeletionTimestamp⁔(/*this*/ ж<CSIStorageCapacityApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CSIStorageCapacityApplyConfiguration> WithDeletionGracePeriodSeconds⁔(/*this*/ ж<CSIStorageCapacityApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionGracePeriodSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CSIStorageCapacityApplyConfiguration> WithLabels⁔(/*this*/ ж<CSIStorageCapacityApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<CSIStorageCapacityApplyConfiguration> WithAnnotations⁔(/*this*/ ж<CSIStorageCapacityApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<CSIStorageCapacityApplyConfiguration> WithOwnerReferences⁔(/*this*/ ж<CSIStorageCapacityApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) {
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

internal static ж<CSIStorageCapacityApplyConfiguration> WithFinalizers⁔(/*this*/ ж<CSIStorageCapacityApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    b.ensureObjectMetaApplyConfigurationExists();
    foreach (var i in range(len(values))) {
        b.ObjectMetaApplyConfiguration.Finalizers = append(b.ObjectMetaApplyConfiguration.Finalizers, values[i]);
    }
    return Ꮡb;
}

internal static void ensureObjectMetaApplyConfigurationExists⁔(/*this*/ ref CSIStorageCapacityApplyConfiguration b) {
    if (b.ObjectMetaApplyConfiguration == nil) {
        b.ObjectMetaApplyConfiguration = Ꮡ(new v1.ObjectMetaApplyConfiguration());
    }
}

internal static ж<CSIStorageCapacityApplyConfiguration> WithNodeTopology⁔(/*this*/ ж<CSIStorageCapacityApplyConfiguration> Ꮡb, ж<v1.LabelSelectorApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.NodeTopology = value;
    return Ꮡb;
}

internal static ж<CSIStorageCapacityApplyConfiguration> WithStorageClassName⁔(/*this*/ ж<CSIStorageCapacityApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.StorageClassName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CSIStorageCapacityApplyConfiguration> WithCapacity⁔(/*this*/ ж<CSIStorageCapacityApplyConfiguration> Ꮡb, resource.Quantity valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Capacity = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CSIStorageCapacityApplyConfiguration> WithMaximumVolumeSize⁔(/*this*/ ж<CSIStorageCapacityApplyConfiguration> Ꮡb, resource.Quantity valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.MaximumVolumeSize = Ꮡvalue;
    return Ꮡb;
}

internal static ж<@string> GetKind⁔(/*this*/ ref CSIStorageCapacityApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.Kind;
}

internal static ж<@string> GetAPIVersion⁔(/*this*/ ref CSIStorageCapacityApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.APIVersion;
}

internal static ж<@string> GetName⁔(/*this*/ ref CSIStorageCapacityApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Name;
}

internal static ж<@string> GetNamespace⁔(/*this*/ ref CSIStorageCapacityApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Namespace;
}

} // end v1alpha1_package
