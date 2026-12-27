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

namespace go.k8s.io.client_go.applyconfigurations.discovery;

using discoveryv1beta1 = global::go.k8s.io.api.discovery.v1beta1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using managedfields = global::go.k8s.io.apimachinery.pkg.util.managedfields_package;
using @internal = global::go.k8s.io.client_go.applyconfigurations.internal_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using sigs.k8s.io.structured_merge_diff.v6;
using typed = sigs.k8s.io.structured_merge_diff.v6.typed_package;
using v1beta1 = global::go.k8s.io.api.discovery.v1beta1_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжEndpointApplyConfiguration = variadic<ж<v1beta1_package.EndpointApplyConfiguration>>;
using ꓸꓸꓸжEndpointPortApplyConfiguration = variadic<ж<v1beta1_package.EndpointPortApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

partial class v1beta1_package {

partial struct EndpointSliceApplyConfiguration {
    /*embed*/ public global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.TypeMetaApplyConfiguration TypeMetaApplyConfiguration; /*`json:""`*/
    /*embed*/ public ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ObjectMetaApplyConfiguration> ObjectMetaApplyConfiguration; /*`json:"metadata,omitempty"`*/
    public ж<discoveryv1beta1.AddressType> AddressType; /*`json:"addressType,omitempty"`*/
    public slice<EndpointApplyConfiguration> Endpoints; /*`json:"endpoints,omitempty"`*/
    public slice<EndpointPortApplyConfiguration> Ports; /*`json:"ports,omitempty"`*/
}

public static ж<EndpointSliceApplyConfiguration> EndpointSlice(@string name, @string @namespace) {
    var b = Ꮡ(new EndpointSliceApplyConfiguration());
    b.WithName(name);
    b.WithNamespace(@namespace);
    b.WithKind("EndpointSlice");
    b.WithAPIVersion("discovery.k8s.io/v1beta1");
    return b;
}

public static (ж<EndpointSliceApplyConfiguration>, error) ExtractEndpointSliceFrom(ж<discoveryv1beta1.EndpointSlice> ᏑendpointSlice, @string fieldManager, @string subresource) {
    ref var endpointSlice = ref ᏑendpointSlice.DerefOrNull();

    var b = Ꮡ(new EndpointSliceApplyConfiguration());
    var err = managedfields.ExtractInto(new discoveryv1beta1.EndpointSliceжObject(ᏑendpointSlice), @internal.Parser().Type("io.k8s.api.discovery.v1beta1.EndpointSlice"), fieldManager, b.OrTypedNil(), subresource);
    if (err != nil) {
        return (default, err);
    }
    b.WithName(endpointSlice.Name);
    b.WithNamespace(endpointSlice.Namespace);

    b.WithKind("EndpointSlice");
    b.WithAPIVersion("discovery.k8s.io/v1beta1");
    return (b, default);
}

public static (ж<EndpointSliceApplyConfiguration>, error) ExtractEndpointSlice(ж<discoveryv1beta1.EndpointSlice> endpointSlice, @string fieldManager) {
    return ExtractEndpointSliceFrom(endpointSlice, fieldManager, "");
}

internal static void IsApplyConfiguration⁔(/*this*/ EndpointSliceApplyConfiguration b) { }

internal static ж<EndpointSliceApplyConfiguration> WithKind⁔(/*this*/ ж<EndpointSliceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.Kind = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EndpointSliceApplyConfiguration> WithAPIVersion⁔(/*this*/ ж<EndpointSliceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.APIVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EndpointSliceApplyConfiguration> WithName⁔(/*this*/ ж<EndpointSliceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EndpointSliceApplyConfiguration> WithGenerateName⁔(/*this*/ ж<EndpointSliceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.GenerateName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EndpointSliceApplyConfiguration> WithNamespace⁔(/*this*/ ж<EndpointSliceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Namespace = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EndpointSliceApplyConfiguration> WithUID⁔(/*this*/ ж<EndpointSliceApplyConfiguration> Ꮡb, types.UID valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.UID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EndpointSliceApplyConfiguration> WithResourceVersion⁔(/*this*/ ж<EndpointSliceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.ResourceVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EndpointSliceApplyConfiguration> WithGeneration⁔(/*this*/ ж<EndpointSliceApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Generation = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EndpointSliceApplyConfiguration> WithCreationTimestamp⁔(/*this*/ ж<EndpointSliceApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.CreationTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EndpointSliceApplyConfiguration> WithDeletionTimestamp⁔(/*this*/ ж<EndpointSliceApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EndpointSliceApplyConfiguration> WithDeletionGracePeriodSeconds⁔(/*this*/ ж<EndpointSliceApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionGracePeriodSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EndpointSliceApplyConfiguration> WithLabels⁔(/*this*/ ж<EndpointSliceApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<EndpointSliceApplyConfiguration> WithAnnotations⁔(/*this*/ ж<EndpointSliceApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<EndpointSliceApplyConfiguration> WithOwnerReferences⁔(/*this*/ ж<EndpointSliceApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) {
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

internal static ж<EndpointSliceApplyConfiguration> WithFinalizers⁔(/*this*/ ж<EndpointSliceApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    b.ensureObjectMetaApplyConfigurationExists();
    foreach (var i in range(len(values))) {
        b.ObjectMetaApplyConfiguration.Finalizers = append(b.ObjectMetaApplyConfiguration.Finalizers, values[i]);
    }
    return Ꮡb;
}

internal static void ensureObjectMetaApplyConfigurationExists⁔(/*this*/ ref EndpointSliceApplyConfiguration b) {
    if (b.ObjectMetaApplyConfiguration == nil) {
        b.ObjectMetaApplyConfiguration = Ꮡ(new v1.ObjectMetaApplyConfiguration());
    }
}

internal static ж<EndpointSliceApplyConfiguration> WithAddressType⁔(/*this*/ ж<EndpointSliceApplyConfiguration> Ꮡb, discoveryv1beta1.AddressType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.AddressType = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EndpointSliceApplyConfiguration> WithEndpoints⁔(/*this*/ ж<EndpointSliceApplyConfiguration> Ꮡb, params ꓸꓸꓸжEndpointApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithEndpoints");
        }
        b.Endpoints = append(b.Endpoints, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<EndpointSliceApplyConfiguration> WithPorts⁔(/*this*/ ж<EndpointSliceApplyConfiguration> Ꮡb, params ꓸꓸꓸжEndpointPortApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithPorts");
        }
        b.Ports = append(b.Ports, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<@string> GetKind⁔(/*this*/ ref EndpointSliceApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.Kind;
}

internal static ж<@string> GetAPIVersion⁔(/*this*/ ref EndpointSliceApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.APIVersion;
}

internal static ж<@string> GetName⁔(/*this*/ ref EndpointSliceApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Name;
}

internal static ж<@string> GetNamespace⁔(/*this*/ ref EndpointSliceApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Namespace;
}

} // end v1beta1_package
