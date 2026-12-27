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

using resourcev1alpha3 = global::go.k8s.io.api.resource.v1alpha3_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using managedfields = global::go.k8s.io.apimachinery.pkg.util.managedfields_package;
using @internal = global::go.k8s.io.client_go.applyconfigurations.internal_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using sigs.k8s.io.structured_merge_diff.v6;
using typed = sigs.k8s.io.structured_merge_diff.v6.typed_package;
using v1alpha3 = global::go.k8s.io.api.resource.v1alpha3_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

partial class v1alpha3_package {

partial struct ResourcePoolStatusRequestApplyConfiguration {
    /*embed*/ public global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.TypeMetaApplyConfiguration TypeMetaApplyConfiguration; /*`json:""`*/
    /*embed*/ public ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ObjectMetaApplyConfiguration> ObjectMetaApplyConfiguration; /*`json:"metadata,omitempty"`*/
    public ж<ResourcePoolStatusRequestSpecApplyConfiguration> Spec; /*`json:"spec,omitempty"`*/
    public ж<ResourcePoolStatusRequestStatusApplyConfiguration> Status; /*`json:"status,omitempty"`*/
}

public static ж<ResourcePoolStatusRequestApplyConfiguration> ResourcePoolStatusRequest(@string name) {
    var b = Ꮡ(new ResourcePoolStatusRequestApplyConfiguration());
    b.WithName(name);
    b.WithKind("ResourcePoolStatusRequest");
    b.WithAPIVersion("resource.k8s.io/v1alpha3");
    return b;
}

public static (ж<ResourcePoolStatusRequestApplyConfiguration>, error) ExtractResourcePoolStatusRequestFrom(ж<resourcev1alpha3.ResourcePoolStatusRequest> ᏑresourcePoolStatusRequest, @string fieldManager, @string subresource) {
    ref var resourcePoolStatusRequest = ref ᏑresourcePoolStatusRequest.DerefOrNull();

    var b = Ꮡ(new ResourcePoolStatusRequestApplyConfiguration());
    var err = managedfields.ExtractInto(new resourcev1alpha3.ResourcePoolStatusRequestжObject(ᏑresourcePoolStatusRequest), @internal.Parser().Type("io.k8s.api.resource.v1alpha3.ResourcePoolStatusRequest"), fieldManager, b.OrTypedNil(), subresource);
    if (err != nil) {
        return (default, err);
    }
    b.WithName(resourcePoolStatusRequest.Name);

    b.WithKind("ResourcePoolStatusRequest");
    b.WithAPIVersion("resource.k8s.io/v1alpha3");
    return (b, default);
}

public static (ж<ResourcePoolStatusRequestApplyConfiguration>, error) ExtractResourcePoolStatusRequest(ж<resourcev1alpha3.ResourcePoolStatusRequest> resourcePoolStatusRequest, @string fieldManager) {
    return ExtractResourcePoolStatusRequestFrom(resourcePoolStatusRequest, fieldManager, "");
}

public static (ж<ResourcePoolStatusRequestApplyConfiguration>, error) ExtractResourcePoolStatusRequestStatus(ж<resourcev1alpha3.ResourcePoolStatusRequest> resourcePoolStatusRequest, @string fieldManager) {
    return ExtractResourcePoolStatusRequestFrom(resourcePoolStatusRequest, fieldManager, "status");
}

internal static void IsApplyConfiguration⁔(/*this*/ ResourcePoolStatusRequestApplyConfiguration b) { }

internal static ж<ResourcePoolStatusRequestApplyConfiguration> WithKind⁔(/*this*/ ж<ResourcePoolStatusRequestApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.Kind = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourcePoolStatusRequestApplyConfiguration> WithAPIVersion⁔(/*this*/ ж<ResourcePoolStatusRequestApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.APIVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourcePoolStatusRequestApplyConfiguration> WithName⁔(/*this*/ ж<ResourcePoolStatusRequestApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourcePoolStatusRequestApplyConfiguration> WithGenerateName⁔(/*this*/ ж<ResourcePoolStatusRequestApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.GenerateName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourcePoolStatusRequestApplyConfiguration> WithNamespace⁔(/*this*/ ж<ResourcePoolStatusRequestApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Namespace = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourcePoolStatusRequestApplyConfiguration> WithUID⁔(/*this*/ ж<ResourcePoolStatusRequestApplyConfiguration> Ꮡb, types.UID valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.UID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourcePoolStatusRequestApplyConfiguration> WithResourceVersion⁔(/*this*/ ж<ResourcePoolStatusRequestApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.ResourceVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourcePoolStatusRequestApplyConfiguration> WithGeneration⁔(/*this*/ ж<ResourcePoolStatusRequestApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Generation = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourcePoolStatusRequestApplyConfiguration> WithCreationTimestamp⁔(/*this*/ ж<ResourcePoolStatusRequestApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.CreationTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourcePoolStatusRequestApplyConfiguration> WithDeletionTimestamp⁔(/*this*/ ж<ResourcePoolStatusRequestApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourcePoolStatusRequestApplyConfiguration> WithDeletionGracePeriodSeconds⁔(/*this*/ ж<ResourcePoolStatusRequestApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionGracePeriodSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourcePoolStatusRequestApplyConfiguration> WithLabels⁔(/*this*/ ж<ResourcePoolStatusRequestApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<ResourcePoolStatusRequestApplyConfiguration> WithAnnotations⁔(/*this*/ ж<ResourcePoolStatusRequestApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<ResourcePoolStatusRequestApplyConfiguration> WithOwnerReferences⁔(/*this*/ ж<ResourcePoolStatusRequestApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) {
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

internal static ж<ResourcePoolStatusRequestApplyConfiguration> WithFinalizers⁔(/*this*/ ж<ResourcePoolStatusRequestApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    b.ensureObjectMetaApplyConfigurationExists();
    foreach (var i in range(len(values))) {
        b.ObjectMetaApplyConfiguration.Finalizers = append(b.ObjectMetaApplyConfiguration.Finalizers, values[i]);
    }
    return Ꮡb;
}

internal static void ensureObjectMetaApplyConfigurationExists⁔(/*this*/ ref ResourcePoolStatusRequestApplyConfiguration b) {
    if (b.ObjectMetaApplyConfiguration == nil) {
        b.ObjectMetaApplyConfiguration = Ꮡ(new v1.ObjectMetaApplyConfiguration());
    }
}

internal static ж<ResourcePoolStatusRequestApplyConfiguration> WithSpec⁔(/*this*/ ж<ResourcePoolStatusRequestApplyConfiguration> Ꮡb, ж<ResourcePoolStatusRequestSpecApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Spec = value;
    return Ꮡb;
}

internal static ж<ResourcePoolStatusRequestApplyConfiguration> WithStatus⁔(/*this*/ ж<ResourcePoolStatusRequestApplyConfiguration> Ꮡb, ж<ResourcePoolStatusRequestStatusApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Status = value;
    return Ꮡb;
}

internal static ж<@string> GetKind⁔(/*this*/ ref ResourcePoolStatusRequestApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.Kind;
}

internal static ж<@string> GetAPIVersion⁔(/*this*/ ref ResourcePoolStatusRequestApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.APIVersion;
}

internal static ж<@string> GetName⁔(/*this*/ ref ResourcePoolStatusRequestApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Name;
}

internal static ж<@string> GetNamespace⁔(/*this*/ ref ResourcePoolStatusRequestApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Namespace;
}

} // end v1alpha3_package
