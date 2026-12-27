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

partial struct MutatingAdmissionPolicyBindingApplyConfiguration {
    /*embed*/ public global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.TypeMetaApplyConfiguration TypeMetaApplyConfiguration; /*`json:""`*/
    /*embed*/ public ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ObjectMetaApplyConfiguration> ObjectMetaApplyConfiguration; /*`json:"metadata,omitempty"`*/
    public ж<MutatingAdmissionPolicyBindingSpecApplyConfiguration> Spec; /*`json:"spec,omitempty"`*/
}

public static ж<MutatingAdmissionPolicyBindingApplyConfiguration> MutatingAdmissionPolicyBinding(@string name) {
    var b = Ꮡ(new MutatingAdmissionPolicyBindingApplyConfiguration());
    b.WithName(name);
    b.WithKind("MutatingAdmissionPolicyBinding");
    b.WithAPIVersion("admissionregistration.k8s.io/v1alpha1");
    return b;
}

public static (ж<MutatingAdmissionPolicyBindingApplyConfiguration>, error) ExtractMutatingAdmissionPolicyBindingFrom(ж<admissionregistrationv1alpha1.MutatingAdmissionPolicyBinding> ᏑmutatingAdmissionPolicyBinding, @string fieldManager, @string subresource) {
    ref var mutatingAdmissionPolicyBinding = ref ᏑmutatingAdmissionPolicyBinding.DerefOrNull();

    var b = Ꮡ(new MutatingAdmissionPolicyBindingApplyConfiguration());
    var err = managedfields.ExtractInto(new admissionregistrationv1alpha1.MutatingAdmissionPolicyBindingжObject(ᏑmutatingAdmissionPolicyBinding), @internal.Parser().Type("io.k8s.api.admissionregistration.v1alpha1.MutatingAdmissionPolicyBinding"), fieldManager, b.OrTypedNil(), subresource);
    if (err != nil) {
        return (default, err);
    }
    b.WithName(mutatingAdmissionPolicyBinding.Name);

    b.WithKind("MutatingAdmissionPolicyBinding");
    b.WithAPIVersion("admissionregistration.k8s.io/v1alpha1");
    return (b, default);
}

public static (ж<MutatingAdmissionPolicyBindingApplyConfiguration>, error) ExtractMutatingAdmissionPolicyBinding(ж<admissionregistrationv1alpha1.MutatingAdmissionPolicyBinding> mutatingAdmissionPolicyBinding, @string fieldManager) {
    return ExtractMutatingAdmissionPolicyBindingFrom(mutatingAdmissionPolicyBinding, fieldManager, "");
}

internal static void IsApplyConfiguration⁔(/*this*/ MutatingAdmissionPolicyBindingApplyConfiguration b) { }

internal static ж<MutatingAdmissionPolicyBindingApplyConfiguration> WithKind⁔(/*this*/ ж<MutatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.Kind = Ꮡvalue;
    return Ꮡb;
}

internal static ж<MutatingAdmissionPolicyBindingApplyConfiguration> WithAPIVersion⁔(/*this*/ ж<MutatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.APIVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<MutatingAdmissionPolicyBindingApplyConfiguration> WithName⁔(/*this*/ ж<MutatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<MutatingAdmissionPolicyBindingApplyConfiguration> WithGenerateName⁔(/*this*/ ж<MutatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.GenerateName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<MutatingAdmissionPolicyBindingApplyConfiguration> WithNamespace⁔(/*this*/ ж<MutatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Namespace = Ꮡvalue;
    return Ꮡb;
}

internal static ж<MutatingAdmissionPolicyBindingApplyConfiguration> WithUID⁔(/*this*/ ж<MutatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, types.UID valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.UID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<MutatingAdmissionPolicyBindingApplyConfiguration> WithResourceVersion⁔(/*this*/ ж<MutatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.ResourceVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<MutatingAdmissionPolicyBindingApplyConfiguration> WithGeneration⁔(/*this*/ ж<MutatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Generation = Ꮡvalue;
    return Ꮡb;
}

internal static ж<MutatingAdmissionPolicyBindingApplyConfiguration> WithCreationTimestamp⁔(/*this*/ ж<MutatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.CreationTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<MutatingAdmissionPolicyBindingApplyConfiguration> WithDeletionTimestamp⁔(/*this*/ ж<MutatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<MutatingAdmissionPolicyBindingApplyConfiguration> WithDeletionGracePeriodSeconds⁔(/*this*/ ж<MutatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionGracePeriodSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<MutatingAdmissionPolicyBindingApplyConfiguration> WithLabels⁔(/*this*/ ж<MutatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<MutatingAdmissionPolicyBindingApplyConfiguration> WithAnnotations⁔(/*this*/ ж<MutatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<MutatingAdmissionPolicyBindingApplyConfiguration> WithOwnerReferences⁔(/*this*/ ж<MutatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) {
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

internal static ж<MutatingAdmissionPolicyBindingApplyConfiguration> WithFinalizers⁔(/*this*/ ж<MutatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    b.ensureObjectMetaApplyConfigurationExists();
    foreach (var i in range(len(values))) {
        b.ObjectMetaApplyConfiguration.Finalizers = append(b.ObjectMetaApplyConfiguration.Finalizers, values[i]);
    }
    return Ꮡb;
}

internal static void ensureObjectMetaApplyConfigurationExists⁔(/*this*/ ref MutatingAdmissionPolicyBindingApplyConfiguration b) {
    if (b.ObjectMetaApplyConfiguration == nil) {
        b.ObjectMetaApplyConfiguration = Ꮡ(new v1.ObjectMetaApplyConfiguration());
    }
}

internal static ж<MutatingAdmissionPolicyBindingApplyConfiguration> WithSpec⁔(/*this*/ ж<MutatingAdmissionPolicyBindingApplyConfiguration> Ꮡb, ж<MutatingAdmissionPolicyBindingSpecApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Spec = value;
    return Ꮡb;
}

internal static ж<@string> GetKind⁔(/*this*/ ref MutatingAdmissionPolicyBindingApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.Kind;
}

internal static ж<@string> GetAPIVersion⁔(/*this*/ ref MutatingAdmissionPolicyBindingApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.APIVersion;
}

internal static ж<@string> GetName⁔(/*this*/ ref MutatingAdmissionPolicyBindingApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Name;
}

internal static ж<@string> GetNamespace⁔(/*this*/ ref MutatingAdmissionPolicyBindingApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Namespace;
}

} // end v1alpha1_package
