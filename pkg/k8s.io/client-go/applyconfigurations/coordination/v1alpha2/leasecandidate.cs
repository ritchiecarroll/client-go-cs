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

namespace go.k8s.io.client_go.applyconfigurations.coordination;

using coordinationv1alpha2 = global::go.k8s.io.api.coordination.v1alpha2_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using managedfields = global::go.k8s.io.apimachinery.pkg.util.managedfields_package;
using @internal = global::go.k8s.io.client_go.applyconfigurations.internal_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using sigs.k8s.io.structured_merge_diff.v6;
using typed = sigs.k8s.io.structured_merge_diff.v6.typed_package;
using v1alpha2 = global::go.k8s.io.api.coordination.v1alpha2_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

partial class v1alpha2_package {

partial struct LeaseCandidateApplyConfiguration {
    /*embed*/ public global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.TypeMetaApplyConfiguration TypeMetaApplyConfiguration; /*`json:""`*/
    /*embed*/ public ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ObjectMetaApplyConfiguration> ObjectMetaApplyConfiguration; /*`json:"metadata,omitempty"`*/
    public ж<LeaseCandidateSpecApplyConfiguration> Spec; /*`json:"spec,omitempty"`*/
}

public static ж<LeaseCandidateApplyConfiguration> LeaseCandidate(@string name, @string @namespace) {
    var b = Ꮡ(new LeaseCandidateApplyConfiguration());
    b.WithName(name);
    b.WithNamespace(@namespace);
    b.WithKind("LeaseCandidate");
    b.WithAPIVersion("coordination.k8s.io/v1alpha2");
    return b;
}

public static (ж<LeaseCandidateApplyConfiguration>, error) ExtractLeaseCandidateFrom(ж<coordinationv1alpha2.LeaseCandidate> ᏑleaseCandidate, @string fieldManager, @string subresource) {
    ref var leaseCandidate = ref ᏑleaseCandidate.DerefOrNull();

    var b = Ꮡ(new LeaseCandidateApplyConfiguration());
    var err = managedfields.ExtractInto(new coordinationv1alpha2.LeaseCandidateжObject(ᏑleaseCandidate), @internal.Parser().Type("io.k8s.api.coordination.v1alpha2.LeaseCandidate"), fieldManager, b.OrTypedNil(), subresource);
    if (err != nil) {
        return (default, err);
    }
    b.WithName(leaseCandidate.Name);
    b.WithNamespace(leaseCandidate.Namespace);

    b.WithKind("LeaseCandidate");
    b.WithAPIVersion("coordination.k8s.io/v1alpha2");
    return (b, default);
}

public static (ж<LeaseCandidateApplyConfiguration>, error) ExtractLeaseCandidate(ж<coordinationv1alpha2.LeaseCandidate> leaseCandidate, @string fieldManager) {
    return ExtractLeaseCandidateFrom(leaseCandidate, fieldManager, "");
}

internal static void IsApplyConfiguration⁔(/*this*/ LeaseCandidateApplyConfiguration b) { }

internal static ж<LeaseCandidateApplyConfiguration> WithKind⁔(/*this*/ ж<LeaseCandidateApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.Kind = Ꮡvalue;
    return Ꮡb;
}

internal static ж<LeaseCandidateApplyConfiguration> WithAPIVersion⁔(/*this*/ ж<LeaseCandidateApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.APIVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<LeaseCandidateApplyConfiguration> WithName⁔(/*this*/ ж<LeaseCandidateApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<LeaseCandidateApplyConfiguration> WithGenerateName⁔(/*this*/ ж<LeaseCandidateApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.GenerateName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<LeaseCandidateApplyConfiguration> WithNamespace⁔(/*this*/ ж<LeaseCandidateApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Namespace = Ꮡvalue;
    return Ꮡb;
}

internal static ж<LeaseCandidateApplyConfiguration> WithUID⁔(/*this*/ ж<LeaseCandidateApplyConfiguration> Ꮡb, types.UID valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.UID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<LeaseCandidateApplyConfiguration> WithResourceVersion⁔(/*this*/ ж<LeaseCandidateApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.ResourceVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<LeaseCandidateApplyConfiguration> WithGeneration⁔(/*this*/ ж<LeaseCandidateApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Generation = Ꮡvalue;
    return Ꮡb;
}

internal static ж<LeaseCandidateApplyConfiguration> WithCreationTimestamp⁔(/*this*/ ж<LeaseCandidateApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.CreationTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<LeaseCandidateApplyConfiguration> WithDeletionTimestamp⁔(/*this*/ ж<LeaseCandidateApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<LeaseCandidateApplyConfiguration> WithDeletionGracePeriodSeconds⁔(/*this*/ ж<LeaseCandidateApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionGracePeriodSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<LeaseCandidateApplyConfiguration> WithLabels⁔(/*this*/ ж<LeaseCandidateApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<LeaseCandidateApplyConfiguration> WithAnnotations⁔(/*this*/ ж<LeaseCandidateApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<LeaseCandidateApplyConfiguration> WithOwnerReferences⁔(/*this*/ ж<LeaseCandidateApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) {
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

internal static ж<LeaseCandidateApplyConfiguration> WithFinalizers⁔(/*this*/ ж<LeaseCandidateApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    b.ensureObjectMetaApplyConfigurationExists();
    foreach (var i in range(len(values))) {
        b.ObjectMetaApplyConfiguration.Finalizers = append(b.ObjectMetaApplyConfiguration.Finalizers, values[i]);
    }
    return Ꮡb;
}

internal static void ensureObjectMetaApplyConfigurationExists⁔(/*this*/ ref LeaseCandidateApplyConfiguration b) {
    if (b.ObjectMetaApplyConfiguration == nil) {
        b.ObjectMetaApplyConfiguration = Ꮡ(new v1.ObjectMetaApplyConfiguration());
    }
}

internal static ж<LeaseCandidateApplyConfiguration> WithSpec⁔(/*this*/ ж<LeaseCandidateApplyConfiguration> Ꮡb, ж<LeaseCandidateSpecApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Spec = value;
    return Ꮡb;
}

internal static ж<@string> GetKind⁔(/*this*/ ref LeaseCandidateApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.Kind;
}

internal static ж<@string> GetAPIVersion⁔(/*this*/ ref LeaseCandidateApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.APIVersion;
}

internal static ж<@string> GetName⁔(/*this*/ ref LeaseCandidateApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Name;
}

internal static ж<@string> GetNamespace⁔(/*this*/ ref LeaseCandidateApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Namespace;
}

} // end v1alpha2_package
