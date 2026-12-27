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

using admissionregistrationv1alpha1 = global::go.k8s.io.api.admissionregistration.v1alpha1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using managedfields = global::go.k8s.io.apimachinery.pkg.util.managedfields_package;
using @internal = global::go.k8s.io.client_go.applyconfigurations.internal_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using sigs.k8s.io.structured_merge_diff.v6;
using typed = sigs.k8s.io.structured_merge_diff.v6.typed_package;
using v1alpha1 = global::go.k8s.io.api.admissionregistration.v1alpha1_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

partial class v1alpha1_package {

partial struct ValidatingAdmissionPolicyApplyConfiguration {
    /*embed*/ public global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.TypeMetaApplyConfiguration TypeMetaApplyConfiguration; /*`json:""`*/
    /*embed*/ public ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ObjectMetaApplyConfiguration> ObjectMetaApplyConfiguration; /*`json:"metadata,omitempty"`*/
    public ж<ValidatingAdmissionPolicySpecApplyConfiguration> Spec; /*`json:"spec,omitempty"`*/
    public ж<ValidatingAdmissionPolicyStatusApplyConfiguration> Status; /*`json:"status,omitempty"`*/
}

public static ж<ValidatingAdmissionPolicyApplyConfiguration> ValidatingAdmissionPolicy(@string name) {
    var b = Ꮡ(new ValidatingAdmissionPolicyApplyConfiguration());
    b.WithName(name);
    b.WithKind("ValidatingAdmissionPolicy");
    b.WithAPIVersion("admissionregistration.k8s.io/v1alpha1");
    return b;
}

public static (ж<ValidatingAdmissionPolicyApplyConfiguration>, error) ExtractValidatingAdmissionPolicyFrom(ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicy> ᏑvalidatingAdmissionPolicy, @string fieldManager, @string subresource) {
    ref var validatingAdmissionPolicy = ref ᏑvalidatingAdmissionPolicy.DerefOrNull();

    var b = Ꮡ(new ValidatingAdmissionPolicyApplyConfiguration());
    var err = managedfields.ExtractInto(new admissionregistrationv1alpha1.ValidatingAdmissionPolicyжObject(ᏑvalidatingAdmissionPolicy), @internal.Parser().Type("io.k8s.api.admissionregistration.v1alpha1.ValidatingAdmissionPolicy"), fieldManager, b.OrTypedNil(), subresource);
    if (err != nil) {
        return (default, err);
    }
    b.WithName(validatingAdmissionPolicy.Name);

    b.WithKind("ValidatingAdmissionPolicy");
    b.WithAPIVersion("admissionregistration.k8s.io/v1alpha1");
    return (b, default);
}

public static (ж<ValidatingAdmissionPolicyApplyConfiguration>, error) ExtractValidatingAdmissionPolicy(ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicy> validatingAdmissionPolicy, @string fieldManager) {
    return ExtractValidatingAdmissionPolicyFrom(validatingAdmissionPolicy, fieldManager, "");
}

public static (ж<ValidatingAdmissionPolicyApplyConfiguration>, error) ExtractValidatingAdmissionPolicyStatus(ж<admissionregistrationv1alpha1.ValidatingAdmissionPolicy> validatingAdmissionPolicy, @string fieldManager) {
    return ExtractValidatingAdmissionPolicyFrom(validatingAdmissionPolicy, fieldManager, "status");
}

internal static void IsApplyConfiguration⁔(/*this*/ ValidatingAdmissionPolicyApplyConfiguration b) { }

internal static ж<ValidatingAdmissionPolicyApplyConfiguration> WithKind⁔(/*this*/ ж<ValidatingAdmissionPolicyApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.Kind = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ValidatingAdmissionPolicyApplyConfiguration> WithAPIVersion⁔(/*this*/ ж<ValidatingAdmissionPolicyApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.APIVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ValidatingAdmissionPolicyApplyConfiguration> WithName⁔(/*this*/ ж<ValidatingAdmissionPolicyApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ValidatingAdmissionPolicyApplyConfiguration> WithGenerateName⁔(/*this*/ ж<ValidatingAdmissionPolicyApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.GenerateName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ValidatingAdmissionPolicyApplyConfiguration> WithNamespace⁔(/*this*/ ж<ValidatingAdmissionPolicyApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Namespace = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ValidatingAdmissionPolicyApplyConfiguration> WithUID⁔(/*this*/ ж<ValidatingAdmissionPolicyApplyConfiguration> Ꮡb, types.UID valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.UID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ValidatingAdmissionPolicyApplyConfiguration> WithResourceVersion⁔(/*this*/ ж<ValidatingAdmissionPolicyApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.ResourceVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ValidatingAdmissionPolicyApplyConfiguration> WithGeneration⁔(/*this*/ ж<ValidatingAdmissionPolicyApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Generation = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ValidatingAdmissionPolicyApplyConfiguration> WithCreationTimestamp⁔(/*this*/ ж<ValidatingAdmissionPolicyApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.CreationTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ValidatingAdmissionPolicyApplyConfiguration> WithDeletionTimestamp⁔(/*this*/ ж<ValidatingAdmissionPolicyApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ValidatingAdmissionPolicyApplyConfiguration> WithDeletionGracePeriodSeconds⁔(/*this*/ ж<ValidatingAdmissionPolicyApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionGracePeriodSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ValidatingAdmissionPolicyApplyConfiguration> WithLabels⁔(/*this*/ ж<ValidatingAdmissionPolicyApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<ValidatingAdmissionPolicyApplyConfiguration> WithAnnotations⁔(/*this*/ ж<ValidatingAdmissionPolicyApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<ValidatingAdmissionPolicyApplyConfiguration> WithOwnerReferences⁔(/*this*/ ж<ValidatingAdmissionPolicyApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) {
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

internal static ж<ValidatingAdmissionPolicyApplyConfiguration> WithFinalizers⁔(/*this*/ ж<ValidatingAdmissionPolicyApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    b.ensureObjectMetaApplyConfigurationExists();
    foreach (var i in range(len(values))) {
        b.ObjectMetaApplyConfiguration.Finalizers = append(b.ObjectMetaApplyConfiguration.Finalizers, values[i]);
    }
    return Ꮡb;
}

internal static void ensureObjectMetaApplyConfigurationExists⁔(/*this*/ ref ValidatingAdmissionPolicyApplyConfiguration b) {
    if (b.ObjectMetaApplyConfiguration == nil) {
        b.ObjectMetaApplyConfiguration = Ꮡ(new v1.ObjectMetaApplyConfiguration());
    }
}

internal static ж<ValidatingAdmissionPolicyApplyConfiguration> WithSpec⁔(/*this*/ ж<ValidatingAdmissionPolicyApplyConfiguration> Ꮡb, ж<ValidatingAdmissionPolicySpecApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Spec = value;
    return Ꮡb;
}

internal static ж<ValidatingAdmissionPolicyApplyConfiguration> WithStatus⁔(/*this*/ ж<ValidatingAdmissionPolicyApplyConfiguration> Ꮡb, ж<ValidatingAdmissionPolicyStatusApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Status = value;
    return Ꮡb;
}

internal static ж<@string> GetKind⁔(/*this*/ ref ValidatingAdmissionPolicyApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.Kind;
}

internal static ж<@string> GetAPIVersion⁔(/*this*/ ref ValidatingAdmissionPolicyApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.APIVersion;
}

internal static ж<@string> GetName⁔(/*this*/ ref ValidatingAdmissionPolicyApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Name;
}

internal static ж<@string> GetNamespace⁔(/*this*/ ref ValidatingAdmissionPolicyApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Namespace;
}

} // end v1alpha1_package
