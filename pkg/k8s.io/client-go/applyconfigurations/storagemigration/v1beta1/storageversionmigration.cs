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

namespace go.k8s.io.client_go.applyconfigurations.storagemigration;

using storagemigrationv1beta1 = global::go.k8s.io.api.storagemigration.v1beta1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using managedfields = global::go.k8s.io.apimachinery.pkg.util.managedfields_package;
using @internal = global::go.k8s.io.client_go.applyconfigurations.internal_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using sigs.k8s.io.structured_merge_diff.v6;
using typed = sigs.k8s.io.structured_merge_diff.v6.typed_package;
using v1beta1 = global::go.k8s.io.api.storagemigration.v1beta1_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

partial class v1beta1_package {

partial struct StorageVersionMigrationApplyConfiguration {
    /*embed*/ public global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.TypeMetaApplyConfiguration TypeMetaApplyConfiguration; /*`json:""`*/
    /*embed*/ public ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ObjectMetaApplyConfiguration> ObjectMetaApplyConfiguration; /*`json:"metadata,omitempty"`*/
    public ж<StorageVersionMigrationSpecApplyConfiguration> Spec; /*`json:"spec,omitempty"`*/
    public ж<StorageVersionMigrationStatusApplyConfiguration> Status; /*`json:"status,omitempty"`*/
}

public static ж<StorageVersionMigrationApplyConfiguration> StorageVersionMigration(@string name) {
    var b = Ꮡ(new StorageVersionMigrationApplyConfiguration());
    b.WithName(name);
    b.WithKind("StorageVersionMigration");
    b.WithAPIVersion("storagemigration.k8s.io/v1beta1");
    return b;
}

public static (ж<StorageVersionMigrationApplyConfiguration>, error) ExtractStorageVersionMigrationFrom(ж<storagemigrationv1beta1.StorageVersionMigration> ᏑstorageVersionMigration, @string fieldManager, @string subresource) {
    ref var storageVersionMigration = ref ᏑstorageVersionMigration.DerefOrNull();

    var b = Ꮡ(new StorageVersionMigrationApplyConfiguration());
    var err = managedfields.ExtractInto(new storagemigrationv1beta1.StorageVersionMigrationжObject(ᏑstorageVersionMigration), @internal.Parser().Type("io.k8s.api.storagemigration.v1beta1.StorageVersionMigration"), fieldManager, b.OrTypedNil(), subresource);
    if (err != nil) {
        return (default, err);
    }
    b.WithName(storageVersionMigration.Name);

    b.WithKind("StorageVersionMigration");
    b.WithAPIVersion("storagemigration.k8s.io/v1beta1");
    return (b, default);
}

public static (ж<StorageVersionMigrationApplyConfiguration>, error) ExtractStorageVersionMigration(ж<storagemigrationv1beta1.StorageVersionMigration> storageVersionMigration, @string fieldManager) {
    return ExtractStorageVersionMigrationFrom(storageVersionMigration, fieldManager, "");
}

public static (ж<StorageVersionMigrationApplyConfiguration>, error) ExtractStorageVersionMigrationStatus(ж<storagemigrationv1beta1.StorageVersionMigration> storageVersionMigration, @string fieldManager) {
    return ExtractStorageVersionMigrationFrom(storageVersionMigration, fieldManager, "status");
}

internal static void IsApplyConfiguration⁔(/*this*/ StorageVersionMigrationApplyConfiguration b) { }

internal static ж<StorageVersionMigrationApplyConfiguration> WithKind⁔(/*this*/ ж<StorageVersionMigrationApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.Kind = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageVersionMigrationApplyConfiguration> WithAPIVersion⁔(/*this*/ ж<StorageVersionMigrationApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.APIVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageVersionMigrationApplyConfiguration> WithName⁔(/*this*/ ж<StorageVersionMigrationApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageVersionMigrationApplyConfiguration> WithGenerateName⁔(/*this*/ ж<StorageVersionMigrationApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.GenerateName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageVersionMigrationApplyConfiguration> WithNamespace⁔(/*this*/ ж<StorageVersionMigrationApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Namespace = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageVersionMigrationApplyConfiguration> WithUID⁔(/*this*/ ж<StorageVersionMigrationApplyConfiguration> Ꮡb, types.UID valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.UID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageVersionMigrationApplyConfiguration> WithResourceVersion⁔(/*this*/ ж<StorageVersionMigrationApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.ResourceVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageVersionMigrationApplyConfiguration> WithGeneration⁔(/*this*/ ж<StorageVersionMigrationApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Generation = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageVersionMigrationApplyConfiguration> WithCreationTimestamp⁔(/*this*/ ж<StorageVersionMigrationApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.CreationTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageVersionMigrationApplyConfiguration> WithDeletionTimestamp⁔(/*this*/ ж<StorageVersionMigrationApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageVersionMigrationApplyConfiguration> WithDeletionGracePeriodSeconds⁔(/*this*/ ж<StorageVersionMigrationApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionGracePeriodSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageVersionMigrationApplyConfiguration> WithLabels⁔(/*this*/ ж<StorageVersionMigrationApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<StorageVersionMigrationApplyConfiguration> WithAnnotations⁔(/*this*/ ж<StorageVersionMigrationApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<StorageVersionMigrationApplyConfiguration> WithOwnerReferences⁔(/*this*/ ж<StorageVersionMigrationApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) {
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

internal static ж<StorageVersionMigrationApplyConfiguration> WithFinalizers⁔(/*this*/ ж<StorageVersionMigrationApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    b.ensureObjectMetaApplyConfigurationExists();
    foreach (var i in range(len(values))) {
        b.ObjectMetaApplyConfiguration.Finalizers = append(b.ObjectMetaApplyConfiguration.Finalizers, values[i]);
    }
    return Ꮡb;
}

internal static void ensureObjectMetaApplyConfigurationExists⁔(/*this*/ ref StorageVersionMigrationApplyConfiguration b) {
    if (b.ObjectMetaApplyConfiguration == nil) {
        b.ObjectMetaApplyConfiguration = Ꮡ(new v1.ObjectMetaApplyConfiguration());
    }
}

internal static ж<StorageVersionMigrationApplyConfiguration> WithSpec⁔(/*this*/ ж<StorageVersionMigrationApplyConfiguration> Ꮡb, ж<StorageVersionMigrationSpecApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Spec = value;
    return Ꮡb;
}

internal static ж<StorageVersionMigrationApplyConfiguration> WithStatus⁔(/*this*/ ж<StorageVersionMigrationApplyConfiguration> Ꮡb, ж<StorageVersionMigrationStatusApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Status = value;
    return Ꮡb;
}

internal static ж<@string> GetKind⁔(/*this*/ ref StorageVersionMigrationApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.Kind;
}

internal static ж<@string> GetAPIVersion⁔(/*this*/ ref StorageVersionMigrationApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.APIVersion;
}

internal static ж<@string> GetName⁔(/*this*/ ref StorageVersionMigrationApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Name;
}

internal static ж<@string> GetNamespace⁔(/*this*/ ref StorageVersionMigrationApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Namespace;
}

} // end v1beta1_package
