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

namespace go.k8s.io.client_go.applyconfigurations.scheduling;

using schedulingv1alpha3 = global::go.k8s.io.api.scheduling.v1alpha3_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using managedfields = global::go.k8s.io.apimachinery.pkg.util.managedfields_package;
using @internal = global::go.k8s.io.client_go.applyconfigurations.internal_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using sigs.k8s.io.structured_merge_diff.v6;
using typed = sigs.k8s.io.structured_merge_diff.v6.typed_package;
using v1alpha3 = global::go.k8s.io.api.scheduling.v1alpha3_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

partial class v1alpha3_package {

partial struct CompositePodGroupApplyConfiguration {
    /*embed*/ public global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.TypeMetaApplyConfiguration TypeMetaApplyConfiguration; /*`json:""`*/
    /*embed*/ public ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ObjectMetaApplyConfiguration> ObjectMetaApplyConfiguration; /*`json:"metadata,omitempty"`*/
    public ж<CompositePodGroupSpecApplyConfiguration> Spec; /*`json:"spec,omitempty"`*/
    public ж<CompositePodGroupStatusApplyConfiguration> Status; /*`json:"status,omitempty"`*/
}

public static ж<CompositePodGroupApplyConfiguration> CompositePodGroup(@string name, @string @namespace) {
    var b = Ꮡ(new CompositePodGroupApplyConfiguration());
    b.WithName(name);
    b.WithNamespace(@namespace);
    b.WithKind("CompositePodGroup");
    b.WithAPIVersion("scheduling.k8s.io/v1alpha3");
    return b;
}

public static (ж<CompositePodGroupApplyConfiguration>, error) ExtractCompositePodGroupFrom(ж<schedulingv1alpha3.CompositePodGroup> ᏑcompositePodGroup, @string fieldManager, @string subresource) {
    ref var compositePodGroup = ref ᏑcompositePodGroup.DerefOrNull();

    var b = Ꮡ(new CompositePodGroupApplyConfiguration());
    var err = managedfields.ExtractInto(new schedulingv1alpha3.CompositePodGroupжObject(ᏑcompositePodGroup), @internal.Parser().Type("io.k8s.api.scheduling.v1alpha3.CompositePodGroup"), fieldManager, b.OrTypedNil(), subresource);
    if (err != nil) {
        return (default, err);
    }
    b.WithName(compositePodGroup.Name);
    b.WithNamespace(compositePodGroup.Namespace);

    b.WithKind("CompositePodGroup");
    b.WithAPIVersion("scheduling.k8s.io/v1alpha3");
    return (b, default);
}

public static (ж<CompositePodGroupApplyConfiguration>, error) ExtractCompositePodGroup(ж<schedulingv1alpha3.CompositePodGroup> compositePodGroup, @string fieldManager) {
    return ExtractCompositePodGroupFrom(compositePodGroup, fieldManager, "");
}

public static (ж<CompositePodGroupApplyConfiguration>, error) ExtractCompositePodGroupStatus(ж<schedulingv1alpha3.CompositePodGroup> compositePodGroup, @string fieldManager) {
    return ExtractCompositePodGroupFrom(compositePodGroup, fieldManager, "status");
}

internal static void IsApplyConfiguration⁔(/*this*/ CompositePodGroupApplyConfiguration b) { }

internal static ж<CompositePodGroupApplyConfiguration> WithKind⁔(/*this*/ ж<CompositePodGroupApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.Kind = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CompositePodGroupApplyConfiguration> WithAPIVersion⁔(/*this*/ ж<CompositePodGroupApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.APIVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CompositePodGroupApplyConfiguration> WithName⁔(/*this*/ ж<CompositePodGroupApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CompositePodGroupApplyConfiguration> WithGenerateName⁔(/*this*/ ж<CompositePodGroupApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.GenerateName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CompositePodGroupApplyConfiguration> WithNamespace⁔(/*this*/ ж<CompositePodGroupApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Namespace = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CompositePodGroupApplyConfiguration> WithUID⁔(/*this*/ ж<CompositePodGroupApplyConfiguration> Ꮡb, types.UID valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.UID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CompositePodGroupApplyConfiguration> WithResourceVersion⁔(/*this*/ ж<CompositePodGroupApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.ResourceVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CompositePodGroupApplyConfiguration> WithGeneration⁔(/*this*/ ж<CompositePodGroupApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Generation = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CompositePodGroupApplyConfiguration> WithCreationTimestamp⁔(/*this*/ ж<CompositePodGroupApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.CreationTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CompositePodGroupApplyConfiguration> WithDeletionTimestamp⁔(/*this*/ ж<CompositePodGroupApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CompositePodGroupApplyConfiguration> WithDeletionGracePeriodSeconds⁔(/*this*/ ж<CompositePodGroupApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionGracePeriodSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CompositePodGroupApplyConfiguration> WithLabels⁔(/*this*/ ж<CompositePodGroupApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<CompositePodGroupApplyConfiguration> WithAnnotations⁔(/*this*/ ж<CompositePodGroupApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<CompositePodGroupApplyConfiguration> WithOwnerReferences⁔(/*this*/ ж<CompositePodGroupApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) {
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

internal static ж<CompositePodGroupApplyConfiguration> WithFinalizers⁔(/*this*/ ж<CompositePodGroupApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    b.ensureObjectMetaApplyConfigurationExists();
    foreach (var i in range(len(values))) {
        b.ObjectMetaApplyConfiguration.Finalizers = append(b.ObjectMetaApplyConfiguration.Finalizers, values[i]);
    }
    return Ꮡb;
}

internal static void ensureObjectMetaApplyConfigurationExists⁔(/*this*/ ref CompositePodGroupApplyConfiguration b) {
    if (b.ObjectMetaApplyConfiguration == nil) {
        b.ObjectMetaApplyConfiguration = Ꮡ(new v1.ObjectMetaApplyConfiguration());
    }
}

internal static ж<CompositePodGroupApplyConfiguration> WithSpec⁔(/*this*/ ж<CompositePodGroupApplyConfiguration> Ꮡb, ж<CompositePodGroupSpecApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Spec = value;
    return Ꮡb;
}

internal static ж<CompositePodGroupApplyConfiguration> WithStatus⁔(/*this*/ ж<CompositePodGroupApplyConfiguration> Ꮡb, ж<CompositePodGroupStatusApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Status = value;
    return Ꮡb;
}

internal static ж<@string> GetKind⁔(/*this*/ ref CompositePodGroupApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.Kind;
}

internal static ж<@string> GetAPIVersion⁔(/*this*/ ref CompositePodGroupApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.APIVersion;
}

internal static ж<@string> GetName⁔(/*this*/ ref CompositePodGroupApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Name;
}

internal static ж<@string> GetNamespace⁔(/*this*/ ref CompositePodGroupApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Namespace;
}

} // end v1alpha3_package
