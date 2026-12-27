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

partial struct VolumeAttachmentApplyConfiguration {
    /*embed*/ public global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.TypeMetaApplyConfiguration TypeMetaApplyConfiguration; /*`json:""`*/
    /*embed*/ public ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ObjectMetaApplyConfiguration> ObjectMetaApplyConfiguration; /*`json:"metadata,omitempty"`*/
    public ж<VolumeAttachmentSpecApplyConfiguration> Spec; /*`json:"spec,omitempty"`*/
    public ж<VolumeAttachmentStatusApplyConfiguration> Status; /*`json:"status,omitempty"`*/
}

public static ж<VolumeAttachmentApplyConfiguration> VolumeAttachment(@string name) {
    var b = Ꮡ(new VolumeAttachmentApplyConfiguration());
    b.WithName(name);
    b.WithKind("VolumeAttachment");
    b.WithAPIVersion("storage.k8s.io/v1alpha1");
    return b;
}

public static (ж<VolumeAttachmentApplyConfiguration>, error) ExtractVolumeAttachmentFrom(ж<storagev1alpha1.VolumeAttachment> ᏑvolumeAttachment, @string fieldManager, @string subresource) {
    ref var volumeAttachment = ref ᏑvolumeAttachment.DerefOrNull();

    var b = Ꮡ(new VolumeAttachmentApplyConfiguration());
    var err = managedfields.ExtractInto(new storagev1alpha1.VolumeAttachmentжObject(ᏑvolumeAttachment), @internal.Parser().Type("io.k8s.api.storage.v1alpha1.VolumeAttachment"), fieldManager, b.OrTypedNil(), subresource);
    if (err != nil) {
        return (default, err);
    }
    b.WithName(volumeAttachment.Name);

    b.WithKind("VolumeAttachment");
    b.WithAPIVersion("storage.k8s.io/v1alpha1");
    return (b, default);
}

public static (ж<VolumeAttachmentApplyConfiguration>, error) ExtractVolumeAttachment(ж<storagev1alpha1.VolumeAttachment> volumeAttachment, @string fieldManager) {
    return ExtractVolumeAttachmentFrom(volumeAttachment, fieldManager, "");
}

public static (ж<VolumeAttachmentApplyConfiguration>, error) ExtractVolumeAttachmentStatus(ж<storagev1alpha1.VolumeAttachment> volumeAttachment, @string fieldManager) {
    return ExtractVolumeAttachmentFrom(volumeAttachment, fieldManager, "status");
}

internal static void IsApplyConfiguration⁔(/*this*/ VolumeAttachmentApplyConfiguration b) { }

internal static ж<VolumeAttachmentApplyConfiguration> WithKind⁔(/*this*/ ж<VolumeAttachmentApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.Kind = Ꮡvalue;
    return Ꮡb;
}

internal static ж<VolumeAttachmentApplyConfiguration> WithAPIVersion⁔(/*this*/ ж<VolumeAttachmentApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.APIVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<VolumeAttachmentApplyConfiguration> WithName⁔(/*this*/ ж<VolumeAttachmentApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<VolumeAttachmentApplyConfiguration> WithGenerateName⁔(/*this*/ ж<VolumeAttachmentApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.GenerateName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<VolumeAttachmentApplyConfiguration> WithNamespace⁔(/*this*/ ж<VolumeAttachmentApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Namespace = Ꮡvalue;
    return Ꮡb;
}

internal static ж<VolumeAttachmentApplyConfiguration> WithUID⁔(/*this*/ ж<VolumeAttachmentApplyConfiguration> Ꮡb, types.UID valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.UID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<VolumeAttachmentApplyConfiguration> WithResourceVersion⁔(/*this*/ ж<VolumeAttachmentApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.ResourceVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<VolumeAttachmentApplyConfiguration> WithGeneration⁔(/*this*/ ж<VolumeAttachmentApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Generation = Ꮡvalue;
    return Ꮡb;
}

internal static ж<VolumeAttachmentApplyConfiguration> WithCreationTimestamp⁔(/*this*/ ж<VolumeAttachmentApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.CreationTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<VolumeAttachmentApplyConfiguration> WithDeletionTimestamp⁔(/*this*/ ж<VolumeAttachmentApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<VolumeAttachmentApplyConfiguration> WithDeletionGracePeriodSeconds⁔(/*this*/ ж<VolumeAttachmentApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionGracePeriodSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<VolumeAttachmentApplyConfiguration> WithLabels⁔(/*this*/ ж<VolumeAttachmentApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<VolumeAttachmentApplyConfiguration> WithAnnotations⁔(/*this*/ ж<VolumeAttachmentApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<VolumeAttachmentApplyConfiguration> WithOwnerReferences⁔(/*this*/ ж<VolumeAttachmentApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) {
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

internal static ж<VolumeAttachmentApplyConfiguration> WithFinalizers⁔(/*this*/ ж<VolumeAttachmentApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    b.ensureObjectMetaApplyConfigurationExists();
    foreach (var i in range(len(values))) {
        b.ObjectMetaApplyConfiguration.Finalizers = append(b.ObjectMetaApplyConfiguration.Finalizers, values[i]);
    }
    return Ꮡb;
}

internal static void ensureObjectMetaApplyConfigurationExists⁔(/*this*/ ref VolumeAttachmentApplyConfiguration b) {
    if (b.ObjectMetaApplyConfiguration == nil) {
        b.ObjectMetaApplyConfiguration = Ꮡ(new v1.ObjectMetaApplyConfiguration());
    }
}

internal static ж<VolumeAttachmentApplyConfiguration> WithSpec⁔(/*this*/ ж<VolumeAttachmentApplyConfiguration> Ꮡb, ж<VolumeAttachmentSpecApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Spec = value;
    return Ꮡb;
}

internal static ж<VolumeAttachmentApplyConfiguration> WithStatus⁔(/*this*/ ж<VolumeAttachmentApplyConfiguration> Ꮡb, ж<VolumeAttachmentStatusApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Status = value;
    return Ꮡb;
}

internal static ж<@string> GetKind⁔(/*this*/ ref VolumeAttachmentApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.Kind;
}

internal static ж<@string> GetAPIVersion⁔(/*this*/ ref VolumeAttachmentApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.APIVersion;
}

internal static ж<@string> GetName⁔(/*this*/ ref VolumeAttachmentApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Name;
}

internal static ж<@string> GetNamespace⁔(/*this*/ ref VolumeAttachmentApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Namespace;
}

} // end v1alpha1_package
