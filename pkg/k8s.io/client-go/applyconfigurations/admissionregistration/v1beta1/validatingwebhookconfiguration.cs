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
using ꓸꓸꓸжValidatingWebhookApplyConfiguration = variadic<ж<v1beta1_package.ValidatingWebhookApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

partial class v1beta1_package {

partial struct ValidatingWebhookConfigurationApplyConfiguration {
    /*embed*/ public global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.TypeMetaApplyConfiguration TypeMetaApplyConfiguration; /*`json:""`*/
    /*embed*/ public ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ObjectMetaApplyConfiguration> ObjectMetaApplyConfiguration; /*`json:"metadata,omitempty"`*/
    public slice<ValidatingWebhookApplyConfiguration> Webhooks; /*`json:"webhooks,omitempty"`*/
}

public static ж<ValidatingWebhookConfigurationApplyConfiguration> ValidatingWebhookConfiguration(@string name) {
    var b = Ꮡ(new ValidatingWebhookConfigurationApplyConfiguration());
    b.WithName(name);
    b.WithKind("ValidatingWebhookConfiguration");
    b.WithAPIVersion("admissionregistration.k8s.io/v1beta1");
    return b;
}

public static (ж<ValidatingWebhookConfigurationApplyConfiguration>, error) ExtractValidatingWebhookConfigurationFrom(ж<admissionregistrationv1beta1.ValidatingWebhookConfiguration> ᏑvalidatingWebhookConfiguration, @string fieldManager, @string subresource) {
    ref var validatingWebhookConfiguration = ref ᏑvalidatingWebhookConfiguration.DerefOrNull();

    var b = Ꮡ(new ValidatingWebhookConfigurationApplyConfiguration());
    var err = managedfields.ExtractInto(new admissionregistrationv1beta1.ValidatingWebhookConfigurationжObject(ᏑvalidatingWebhookConfiguration), @internal.Parser().Type("io.k8s.api.admissionregistration.v1beta1.ValidatingWebhookConfiguration"), fieldManager, b.OrTypedNil(), subresource);
    if (err != nil) {
        return (default, err);
    }
    b.WithName(validatingWebhookConfiguration.Name);

    b.WithKind("ValidatingWebhookConfiguration");
    b.WithAPIVersion("admissionregistration.k8s.io/v1beta1");
    return (b, default);
}

public static (ж<ValidatingWebhookConfigurationApplyConfiguration>, error) ExtractValidatingWebhookConfiguration(ж<admissionregistrationv1beta1.ValidatingWebhookConfiguration> validatingWebhookConfiguration, @string fieldManager) {
    return ExtractValidatingWebhookConfigurationFrom(validatingWebhookConfiguration, fieldManager, "");
}

internal static void IsApplyConfiguration⁔(/*this*/ ValidatingWebhookConfigurationApplyConfiguration b) { }

internal static ж<ValidatingWebhookConfigurationApplyConfiguration> WithKind⁔(/*this*/ ж<ValidatingWebhookConfigurationApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.Kind = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ValidatingWebhookConfigurationApplyConfiguration> WithAPIVersion⁔(/*this*/ ж<ValidatingWebhookConfigurationApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.APIVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ValidatingWebhookConfigurationApplyConfiguration> WithName⁔(/*this*/ ж<ValidatingWebhookConfigurationApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ValidatingWebhookConfigurationApplyConfiguration> WithGenerateName⁔(/*this*/ ж<ValidatingWebhookConfigurationApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.GenerateName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ValidatingWebhookConfigurationApplyConfiguration> WithNamespace⁔(/*this*/ ж<ValidatingWebhookConfigurationApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Namespace = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ValidatingWebhookConfigurationApplyConfiguration> WithUID⁔(/*this*/ ж<ValidatingWebhookConfigurationApplyConfiguration> Ꮡb, types.UID valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.UID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ValidatingWebhookConfigurationApplyConfiguration> WithResourceVersion⁔(/*this*/ ж<ValidatingWebhookConfigurationApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.ResourceVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ValidatingWebhookConfigurationApplyConfiguration> WithGeneration⁔(/*this*/ ж<ValidatingWebhookConfigurationApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Generation = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ValidatingWebhookConfigurationApplyConfiguration> WithCreationTimestamp⁔(/*this*/ ж<ValidatingWebhookConfigurationApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.CreationTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ValidatingWebhookConfigurationApplyConfiguration> WithDeletionTimestamp⁔(/*this*/ ж<ValidatingWebhookConfigurationApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ValidatingWebhookConfigurationApplyConfiguration> WithDeletionGracePeriodSeconds⁔(/*this*/ ж<ValidatingWebhookConfigurationApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionGracePeriodSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ValidatingWebhookConfigurationApplyConfiguration> WithLabels⁔(/*this*/ ж<ValidatingWebhookConfigurationApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<ValidatingWebhookConfigurationApplyConfiguration> WithAnnotations⁔(/*this*/ ж<ValidatingWebhookConfigurationApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<ValidatingWebhookConfigurationApplyConfiguration> WithOwnerReferences⁔(/*this*/ ж<ValidatingWebhookConfigurationApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) {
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

internal static ж<ValidatingWebhookConfigurationApplyConfiguration> WithFinalizers⁔(/*this*/ ж<ValidatingWebhookConfigurationApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    b.ensureObjectMetaApplyConfigurationExists();
    foreach (var i in range(len(values))) {
        b.ObjectMetaApplyConfiguration.Finalizers = append(b.ObjectMetaApplyConfiguration.Finalizers, values[i]);
    }
    return Ꮡb;
}

internal static void ensureObjectMetaApplyConfigurationExists⁔(/*this*/ ref ValidatingWebhookConfigurationApplyConfiguration b) {
    if (b.ObjectMetaApplyConfiguration == nil) {
        b.ObjectMetaApplyConfiguration = Ꮡ(new v1.ObjectMetaApplyConfiguration());
    }
}

internal static ж<ValidatingWebhookConfigurationApplyConfiguration> WithWebhooks⁔(/*this*/ ж<ValidatingWebhookConfigurationApplyConfiguration> Ꮡb, params ꓸꓸꓸжValidatingWebhookApplyConfiguration valuesʗp) {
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

internal static ж<@string> GetKind⁔(/*this*/ ref ValidatingWebhookConfigurationApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.Kind;
}

internal static ж<@string> GetAPIVersion⁔(/*this*/ ref ValidatingWebhookConfigurationApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.APIVersion;
}

internal static ж<@string> GetName⁔(/*this*/ ref ValidatingWebhookConfigurationApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Name;
}

internal static ж<@string> GetNamespace⁔(/*this*/ ref ValidatingWebhookConfigurationApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Namespace;
}

} // end v1beta1_package
