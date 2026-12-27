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

namespace go.k8s.io.client_go.applyconfigurations.admissionregistration;

using admissionregistrationv1beta1 = global::go.k8s.io.api.admissionregistration.v1beta1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using managedfields = global::go.k8s.io.apimachinery.pkg.util.managedfields_package;
using @internal = global::go.k8s.io.client_go.applyconfigurations.internal_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using sigs.k8s.io.structured_merge_diff.v6;
using typed = sigs.k8s.io.structured_merge_diff.v6.typed_package;
using v1beta1 = global::go.k8s.io.api.admissionregistration.v1beta1_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжMutatingWebhookApplyConfiguration = variadic<ж<v1beta1_package.MutatingWebhookApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

partial class v1beta1_package {

partial struct MutatingWebhookConfigurationApplyConfiguration {
    /*embed*/ public global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.TypeMetaApplyConfiguration TypeMetaApplyConfiguration; /*`json:""`*/
    /*embed*/ public ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ObjectMetaApplyConfiguration> ObjectMetaApplyConfiguration; /*`json:"metadata,omitempty"`*/
    public slice<MutatingWebhookApplyConfiguration> Webhooks; /*`json:"webhooks,omitempty"`*/
}

public static ж<MutatingWebhookConfigurationApplyConfiguration> MutatingWebhookConfiguration(@string name) {
    var b = Ꮡ(new MutatingWebhookConfigurationApplyConfiguration());
    b.WithName(name);
    b.WithKind("MutatingWebhookConfiguration");
    b.WithAPIVersion("admissionregistration.k8s.io/v1beta1");
    return b;
}

public static (ж<MutatingWebhookConfigurationApplyConfiguration>, error) ExtractMutatingWebhookConfigurationFrom(ж<admissionregistrationv1beta1.MutatingWebhookConfiguration> ᏑmutatingWebhookConfiguration, @string fieldManager, @string subresource) {
    ref var mutatingWebhookConfiguration = ref ᏑmutatingWebhookConfiguration.DerefOrNull();

    var b = Ꮡ(new MutatingWebhookConfigurationApplyConfiguration());
    var err = managedfields.ExtractInto(new admissionregistrationv1beta1.MutatingWebhookConfigurationжObject(ᏑmutatingWebhookConfiguration), @internal.Parser().Type("io.k8s.api.admissionregistration.v1beta1.MutatingWebhookConfiguration"), fieldManager, b.OrTypedNil(), subresource);
    if (err != nil) {
        return (default, err);
    }
    b.WithName(mutatingWebhookConfiguration.Name);

    b.WithKind("MutatingWebhookConfiguration");
    b.WithAPIVersion("admissionregistration.k8s.io/v1beta1");
    return (b, default);
}

public static (ж<MutatingWebhookConfigurationApplyConfiguration>, error) ExtractMutatingWebhookConfiguration(ж<admissionregistrationv1beta1.MutatingWebhookConfiguration> mutatingWebhookConfiguration, @string fieldManager) {
    return ExtractMutatingWebhookConfigurationFrom(mutatingWebhookConfiguration, fieldManager, "");
}

internal static void IsApplyConfiguration⁔(/*this*/ MutatingWebhookConfigurationApplyConfiguration b) { }

internal static ж<MutatingWebhookConfigurationApplyConfiguration> WithKind⁔(/*this*/ ж<MutatingWebhookConfigurationApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.Kind = Ꮡvalue;
    return Ꮡb;
}

internal static ж<MutatingWebhookConfigurationApplyConfiguration> WithAPIVersion⁔(/*this*/ ж<MutatingWebhookConfigurationApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.APIVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<MutatingWebhookConfigurationApplyConfiguration> WithName⁔(/*this*/ ж<MutatingWebhookConfigurationApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<MutatingWebhookConfigurationApplyConfiguration> WithGenerateName⁔(/*this*/ ж<MutatingWebhookConfigurationApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.GenerateName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<MutatingWebhookConfigurationApplyConfiguration> WithNamespace⁔(/*this*/ ж<MutatingWebhookConfigurationApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Namespace = Ꮡvalue;
    return Ꮡb;
}

internal static ж<MutatingWebhookConfigurationApplyConfiguration> WithUID⁔(/*this*/ ж<MutatingWebhookConfigurationApplyConfiguration> Ꮡb, types.UID valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.UID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<MutatingWebhookConfigurationApplyConfiguration> WithResourceVersion⁔(/*this*/ ж<MutatingWebhookConfigurationApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.ResourceVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<MutatingWebhookConfigurationApplyConfiguration> WithGeneration⁔(/*this*/ ж<MutatingWebhookConfigurationApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Generation = Ꮡvalue;
    return Ꮡb;
}

internal static ж<MutatingWebhookConfigurationApplyConfiguration> WithCreationTimestamp⁔(/*this*/ ж<MutatingWebhookConfigurationApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.CreationTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<MutatingWebhookConfigurationApplyConfiguration> WithDeletionTimestamp⁔(/*this*/ ж<MutatingWebhookConfigurationApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<MutatingWebhookConfigurationApplyConfiguration> WithDeletionGracePeriodSeconds⁔(/*this*/ ж<MutatingWebhookConfigurationApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionGracePeriodSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<MutatingWebhookConfigurationApplyConfiguration> WithLabels⁔(/*this*/ ж<MutatingWebhookConfigurationApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<MutatingWebhookConfigurationApplyConfiguration> WithAnnotations⁔(/*this*/ ж<MutatingWebhookConfigurationApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<MutatingWebhookConfigurationApplyConfiguration> WithOwnerReferences⁔(/*this*/ ж<MutatingWebhookConfigurationApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) {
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

internal static ж<MutatingWebhookConfigurationApplyConfiguration> WithFinalizers⁔(/*this*/ ж<MutatingWebhookConfigurationApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    b.ensureObjectMetaApplyConfigurationExists();
    foreach (var i in range(len(values))) {
        b.ObjectMetaApplyConfiguration.Finalizers = append(b.ObjectMetaApplyConfiguration.Finalizers, values[i]);
    }
    return Ꮡb;
}

internal static void ensureObjectMetaApplyConfigurationExists⁔(/*this*/ ref MutatingWebhookConfigurationApplyConfiguration b) {
    if (b.ObjectMetaApplyConfiguration == nil) {
        b.ObjectMetaApplyConfiguration = Ꮡ(new v1.ObjectMetaApplyConfiguration());
    }
}

internal static ж<MutatingWebhookConfigurationApplyConfiguration> WithWebhooks⁔(/*this*/ ж<MutatingWebhookConfigurationApplyConfiguration> Ꮡb, params ꓸꓸꓸжMutatingWebhookApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithWebhooks");
        }
        b.Webhooks = append(b.Webhooks, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<@string> GetKind⁔(/*this*/ ref MutatingWebhookConfigurationApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.Kind;
}

internal static ж<@string> GetAPIVersion⁔(/*this*/ ref MutatingWebhookConfigurationApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.APIVersion;
}

internal static ж<@string> GetName⁔(/*this*/ ref MutatingWebhookConfigurationApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Name;
}

internal static ж<@string> GetNamespace⁔(/*this*/ ref MutatingWebhookConfigurationApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Namespace;
}

} // end v1beta1_package
