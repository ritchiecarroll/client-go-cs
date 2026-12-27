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

namespace go.k8s.io.client_go.applyconfigurations.resource;

using resourcev1beta2 = global::go.k8s.io.api.resource.v1beta2_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using managedfields = global::go.k8s.io.apimachinery.pkg.util.managedfields_package;
using @internal = global::go.k8s.io.client_go.applyconfigurations.internal_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using sigs.k8s.io.structured_merge_diff.v6;
using typed = sigs.k8s.io.structured_merge_diff.v6.typed_package;
using v1beta2 = global::go.k8s.io.api.resource.v1beta2_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

partial class v1beta2_package {

partial struct ResourceClaimTemplateApplyConfiguration {
    /*embed*/ public global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.TypeMetaApplyConfiguration TypeMetaApplyConfiguration; /*`json:""`*/
    /*embed*/ public ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ObjectMetaApplyConfiguration> ObjectMetaApplyConfiguration; /*`json:"metadata,omitempty"`*/
    public ж<ResourceClaimTemplateSpecApplyConfiguration> Spec; /*`json:"spec,omitempty"`*/
}

public static ж<ResourceClaimTemplateApplyConfiguration> ResourceClaimTemplate(@string name, @string @namespace) {
    var b = Ꮡ(new ResourceClaimTemplateApplyConfiguration());
    b.WithName(name);
    b.WithNamespace(@namespace);
    b.WithKind("ResourceClaimTemplate");
    b.WithAPIVersion("resource.k8s.io/v1beta2");
    return b;
}

public static (ж<ResourceClaimTemplateApplyConfiguration>, error) ExtractResourceClaimTemplateFrom(ж<resourcev1beta2.ResourceClaimTemplate> ᏑresourceClaimTemplate, @string fieldManager, @string subresource) {
    ref var resourceClaimTemplate = ref ᏑresourceClaimTemplate.DerefOrNull();

    var b = Ꮡ(new ResourceClaimTemplateApplyConfiguration());
    var err = managedfields.ExtractInto(new resourcev1beta2.ResourceClaimTemplateжObject(ᏑresourceClaimTemplate), @internal.Parser().Type("io.k8s.api.resource.v1beta2.ResourceClaimTemplate"), fieldManager, b.OrTypedNil(), subresource);
    if (err != nil) {
        return (default, err);
    }
    b.WithName(resourceClaimTemplate.Name);
    b.WithNamespace(resourceClaimTemplate.Namespace);

    b.WithKind("ResourceClaimTemplate");
    b.WithAPIVersion("resource.k8s.io/v1beta2");
    return (b, default);
}

public static (ж<ResourceClaimTemplateApplyConfiguration>, error) ExtractResourceClaimTemplate(ж<resourcev1beta2.ResourceClaimTemplate> resourceClaimTemplate, @string fieldManager) {
    return ExtractResourceClaimTemplateFrom(resourceClaimTemplate, fieldManager, "");
}

internal static void IsApplyConfiguration⁔(/*this*/ ResourceClaimTemplateApplyConfiguration b) { }

internal static ж<ResourceClaimTemplateApplyConfiguration> WithKind⁔(/*this*/ ж<ResourceClaimTemplateApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.Kind = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourceClaimTemplateApplyConfiguration> WithAPIVersion⁔(/*this*/ ж<ResourceClaimTemplateApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.APIVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourceClaimTemplateApplyConfiguration> WithName⁔(/*this*/ ж<ResourceClaimTemplateApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourceClaimTemplateApplyConfiguration> WithGenerateName⁔(/*this*/ ж<ResourceClaimTemplateApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.GenerateName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourceClaimTemplateApplyConfiguration> WithNamespace⁔(/*this*/ ж<ResourceClaimTemplateApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Namespace = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourceClaimTemplateApplyConfiguration> WithUID⁔(/*this*/ ж<ResourceClaimTemplateApplyConfiguration> Ꮡb, types.UID valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.UID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourceClaimTemplateApplyConfiguration> WithResourceVersion⁔(/*this*/ ж<ResourceClaimTemplateApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.ResourceVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourceClaimTemplateApplyConfiguration> WithGeneration⁔(/*this*/ ж<ResourceClaimTemplateApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Generation = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourceClaimTemplateApplyConfiguration> WithCreationTimestamp⁔(/*this*/ ж<ResourceClaimTemplateApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.CreationTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourceClaimTemplateApplyConfiguration> WithDeletionTimestamp⁔(/*this*/ ж<ResourceClaimTemplateApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourceClaimTemplateApplyConfiguration> WithDeletionGracePeriodSeconds⁔(/*this*/ ж<ResourceClaimTemplateApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionGracePeriodSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourceClaimTemplateApplyConfiguration> WithLabels⁔(/*this*/ ж<ResourceClaimTemplateApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<ResourceClaimTemplateApplyConfiguration> WithAnnotations⁔(/*this*/ ж<ResourceClaimTemplateApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<ResourceClaimTemplateApplyConfiguration> WithOwnerReferences⁔(/*this*/ ж<ResourceClaimTemplateApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) {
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

internal static ж<ResourceClaimTemplateApplyConfiguration> WithFinalizers⁔(/*this*/ ж<ResourceClaimTemplateApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    b.ensureObjectMetaApplyConfigurationExists();
    foreach (var i in range(len(values))) {
        b.ObjectMetaApplyConfiguration.Finalizers = append(b.ObjectMetaApplyConfiguration.Finalizers, values[i]);
    }
    return Ꮡb;
}

internal static void ensureObjectMetaApplyConfigurationExists⁔(/*this*/ ref ResourceClaimTemplateApplyConfiguration b) {
    if (b.ObjectMetaApplyConfiguration == nil) {
        b.ObjectMetaApplyConfiguration = Ꮡ(new v1.ObjectMetaApplyConfiguration());
    }
}

internal static ж<ResourceClaimTemplateApplyConfiguration> WithSpec⁔(/*this*/ ж<ResourceClaimTemplateApplyConfiguration> Ꮡb, ж<ResourceClaimTemplateSpecApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Spec = value;
    return Ꮡb;
}

internal static ж<@string> GetKind⁔(/*this*/ ref ResourceClaimTemplateApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.Kind;
}

internal static ж<@string> GetAPIVersion⁔(/*this*/ ref ResourceClaimTemplateApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.APIVersion;
}

internal static ж<@string> GetName⁔(/*this*/ ref ResourceClaimTemplateApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Name;
}

internal static ж<@string> GetNamespace⁔(/*this*/ ref ResourceClaimTemplateApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Namespace;
}

} // end v1beta2_package
