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
using apismetav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using managedfields = global::go.k8s.io.apimachinery.pkg.util.managedfields_package;
using @internal = global::go.k8s.io.client_go.applyconfigurations.internal_package;
using metav1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using sigs.k8s.io.structured_merge_diff.v6;
using typed = sigs.k8s.io.structured_merge_diff.v6.typed_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

partial class v1_package {

partial struct PersistentVolumeClaimApplyConfiguration {
    /*embed*/ public global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.TypeMetaApplyConfiguration TypeMetaApplyConfiguration; /*`json:""`*/
    /*embed*/ public ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ObjectMetaApplyConfiguration> ObjectMetaApplyConfiguration; /*`json:"metadata,omitempty"`*/
    public ж<PersistentVolumeClaimSpecApplyConfiguration> Spec; /*`json:"spec,omitempty"`*/
    public ж<PersistentVolumeClaimStatusApplyConfiguration> Status; /*`json:"status,omitempty"`*/
}

public static ж<PersistentVolumeClaimApplyConfiguration> PersistentVolumeClaim(@string name, @string @namespace) {
    var b = Ꮡ(new PersistentVolumeClaimApplyConfiguration());
    b.WithName(name);
    b.WithNamespace(@namespace);
    b.WithKind("PersistentVolumeClaim");
    b.WithAPIVersion("v1");
    return b;
}

public static (ж<PersistentVolumeClaimApplyConfiguration>, error) ExtractPersistentVolumeClaimFrom(ж<corev1.PersistentVolumeClaim> ᏑpersistentVolumeClaim, @string fieldManager, @string subresource) {
    ref var persistentVolumeClaim = ref ᏑpersistentVolumeClaim.DerefOrNull();

    var b = Ꮡ(new PersistentVolumeClaimApplyConfiguration());
    var err = managedfields.ExtractInto(new corev1.PersistentVolumeClaimжObject(ᏑpersistentVolumeClaim), @internal.Parser().Type("io.k8s.api.core.v1.PersistentVolumeClaim"), fieldManager, b.OrTypedNil(), subresource);
    if (err != nil) {
        return (default, err);
    }
    b.WithName(persistentVolumeClaim.Name);
    b.WithNamespace(persistentVolumeClaim.Namespace);

    b.WithKind("PersistentVolumeClaim");
    b.WithAPIVersion("v1");
    return (b, default);
}

public static (ж<PersistentVolumeClaimApplyConfiguration>, error) ExtractPersistentVolumeClaim(ж<corev1.PersistentVolumeClaim> persistentVolumeClaim, @string fieldManager) {
    return ExtractPersistentVolumeClaimFrom(persistentVolumeClaim, fieldManager, "");
}

public static (ж<PersistentVolumeClaimApplyConfiguration>, error) ExtractPersistentVolumeClaimStatus(ж<corev1.PersistentVolumeClaim> persistentVolumeClaim, @string fieldManager) {
    return ExtractPersistentVolumeClaimFrom(persistentVolumeClaim, fieldManager, "status");
}

internal static void IsApplyConfiguration⁔(/*this*/ PersistentVolumeClaimApplyConfiguration b) { }

internal static ж<PersistentVolumeClaimApplyConfiguration> WithKind⁔(/*this*/ ж<PersistentVolumeClaimApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.Kind = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PersistentVolumeClaimApplyConfiguration> WithAPIVersion⁔(/*this*/ ж<PersistentVolumeClaimApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.APIVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PersistentVolumeClaimApplyConfiguration> WithName⁔(/*this*/ ж<PersistentVolumeClaimApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PersistentVolumeClaimApplyConfiguration> WithGenerateName⁔(/*this*/ ж<PersistentVolumeClaimApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.GenerateName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PersistentVolumeClaimApplyConfiguration> WithNamespace⁔(/*this*/ ж<PersistentVolumeClaimApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Namespace = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PersistentVolumeClaimApplyConfiguration> WithUID⁔(/*this*/ ж<PersistentVolumeClaimApplyConfiguration> Ꮡb, types.UID valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.UID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PersistentVolumeClaimApplyConfiguration> WithResourceVersion⁔(/*this*/ ж<PersistentVolumeClaimApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.ResourceVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PersistentVolumeClaimApplyConfiguration> WithGeneration⁔(/*this*/ ж<PersistentVolumeClaimApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Generation = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PersistentVolumeClaimApplyConfiguration> WithCreationTimestamp⁔(/*this*/ ж<PersistentVolumeClaimApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.CreationTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PersistentVolumeClaimApplyConfiguration> WithDeletionTimestamp⁔(/*this*/ ж<PersistentVolumeClaimApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PersistentVolumeClaimApplyConfiguration> WithDeletionGracePeriodSeconds⁔(/*this*/ ж<PersistentVolumeClaimApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionGracePeriodSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PersistentVolumeClaimApplyConfiguration> WithLabels⁔(/*this*/ ж<PersistentVolumeClaimApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<PersistentVolumeClaimApplyConfiguration> WithAnnotations⁔(/*this*/ ж<PersistentVolumeClaimApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<PersistentVolumeClaimApplyConfiguration> WithOwnerReferences⁔(/*this*/ ж<PersistentVolumeClaimApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) {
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

internal static ж<PersistentVolumeClaimApplyConfiguration> WithFinalizers⁔(/*this*/ ж<PersistentVolumeClaimApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    b.ensureObjectMetaApplyConfigurationExists();
    foreach (var i in range(len(values))) {
        b.ObjectMetaApplyConfiguration.Finalizers = append(b.ObjectMetaApplyConfiguration.Finalizers, values[i]);
    }
    return Ꮡb;
}

internal static void ensureObjectMetaApplyConfigurationExists⁔(/*this*/ ref PersistentVolumeClaimApplyConfiguration b) {
    if (b.ObjectMetaApplyConfiguration == nil) {
        b.ObjectMetaApplyConfiguration = Ꮡ(new metav1.ObjectMetaApplyConfiguration());
    }
}

internal static ж<PersistentVolumeClaimApplyConfiguration> WithSpec⁔(/*this*/ ж<PersistentVolumeClaimApplyConfiguration> Ꮡb, ж<PersistentVolumeClaimSpecApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Spec = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeClaimApplyConfiguration> WithStatus⁔(/*this*/ ж<PersistentVolumeClaimApplyConfiguration> Ꮡb, ж<PersistentVolumeClaimStatusApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Status = value;
    return Ꮡb;
}

internal static ж<@string> GetKind⁔(/*this*/ ref PersistentVolumeClaimApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.Kind;
}

internal static ж<@string> GetAPIVersion⁔(/*this*/ ref PersistentVolumeClaimApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.APIVersion;
}

internal static ж<@string> GetName⁔(/*this*/ ref PersistentVolumeClaimApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Name;
}

internal static ж<@string> GetNamespace⁔(/*this*/ ref PersistentVolumeClaimApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Namespace;
}

} // end v1_package
