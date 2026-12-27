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

namespace go.k8s.io.client_go.applyconfigurations.certificates;

using certificatesv1beta1 = global::go.k8s.io.api.certificates.v1beta1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using managedfields = global::go.k8s.io.apimachinery.pkg.util.managedfields_package;
using @internal = global::go.k8s.io.client_go.applyconfigurations.internal_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using sigs.k8s.io.structured_merge_diff.v6;
using typed = sigs.k8s.io.structured_merge_diff.v6.typed_package;
using v1beta1 = global::go.k8s.io.api.certificates.v1beta1_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

partial class v1beta1_package {

partial struct PodCertificateRequestApplyConfiguration {
    /*embed*/ public global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.TypeMetaApplyConfiguration TypeMetaApplyConfiguration; /*`json:""`*/
    /*embed*/ public ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ObjectMetaApplyConfiguration> ObjectMetaApplyConfiguration; /*`json:"metadata,omitempty"`*/
    public ж<PodCertificateRequestSpecApplyConfiguration> Spec; /*`json:"spec,omitempty"`*/
    public ж<PodCertificateRequestStatusApplyConfiguration> Status; /*`json:"status,omitempty"`*/
}

public static ж<PodCertificateRequestApplyConfiguration> PodCertificateRequest(@string name, @string @namespace) {
    var b = Ꮡ(new PodCertificateRequestApplyConfiguration());
    b.WithName(name);
    b.WithNamespace(@namespace);
    b.WithKind("PodCertificateRequest");
    b.WithAPIVersion("certificates.k8s.io/v1beta1");
    return b;
}

public static (ж<PodCertificateRequestApplyConfiguration>, error) ExtractPodCertificateRequestFrom(ж<certificatesv1beta1.PodCertificateRequest> ᏑpodCertificateRequest, @string fieldManager, @string subresource) {
    ref var podCertificateRequest = ref ᏑpodCertificateRequest.DerefOrNull();

    var b = Ꮡ(new PodCertificateRequestApplyConfiguration());
    var err = managedfields.ExtractInto(new certificatesv1beta1.PodCertificateRequestжObject(ᏑpodCertificateRequest), @internal.Parser().Type("io.k8s.api.certificates.v1beta1.PodCertificateRequest"), fieldManager, b.OrTypedNil(), subresource);
    if (err != nil) {
        return (default, err);
    }
    b.WithName(podCertificateRequest.Name);
    b.WithNamespace(podCertificateRequest.Namespace);

    b.WithKind("PodCertificateRequest");
    b.WithAPIVersion("certificates.k8s.io/v1beta1");
    return (b, default);
}

public static (ж<PodCertificateRequestApplyConfiguration>, error) ExtractPodCertificateRequest(ж<certificatesv1beta1.PodCertificateRequest> podCertificateRequest, @string fieldManager) {
    return ExtractPodCertificateRequestFrom(podCertificateRequest, fieldManager, "");
}

public static (ж<PodCertificateRequestApplyConfiguration>, error) ExtractPodCertificateRequestStatus(ж<certificatesv1beta1.PodCertificateRequest> podCertificateRequest, @string fieldManager) {
    return ExtractPodCertificateRequestFrom(podCertificateRequest, fieldManager, "status");
}

internal static void IsApplyConfiguration⁔(/*this*/ PodCertificateRequestApplyConfiguration b) { }

internal static ж<PodCertificateRequestApplyConfiguration> WithKind⁔(/*this*/ ж<PodCertificateRequestApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.Kind = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodCertificateRequestApplyConfiguration> WithAPIVersion⁔(/*this*/ ж<PodCertificateRequestApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.APIVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodCertificateRequestApplyConfiguration> WithName⁔(/*this*/ ж<PodCertificateRequestApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodCertificateRequestApplyConfiguration> WithGenerateName⁔(/*this*/ ж<PodCertificateRequestApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.GenerateName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodCertificateRequestApplyConfiguration> WithNamespace⁔(/*this*/ ж<PodCertificateRequestApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Namespace = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodCertificateRequestApplyConfiguration> WithUID⁔(/*this*/ ж<PodCertificateRequestApplyConfiguration> Ꮡb, types.UID valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.UID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodCertificateRequestApplyConfiguration> WithResourceVersion⁔(/*this*/ ж<PodCertificateRequestApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.ResourceVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodCertificateRequestApplyConfiguration> WithGeneration⁔(/*this*/ ж<PodCertificateRequestApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Generation = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodCertificateRequestApplyConfiguration> WithCreationTimestamp⁔(/*this*/ ж<PodCertificateRequestApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.CreationTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodCertificateRequestApplyConfiguration> WithDeletionTimestamp⁔(/*this*/ ж<PodCertificateRequestApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodCertificateRequestApplyConfiguration> WithDeletionGracePeriodSeconds⁔(/*this*/ ж<PodCertificateRequestApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionGracePeriodSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodCertificateRequestApplyConfiguration> WithLabels⁔(/*this*/ ж<PodCertificateRequestApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<PodCertificateRequestApplyConfiguration> WithAnnotations⁔(/*this*/ ж<PodCertificateRequestApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<PodCertificateRequestApplyConfiguration> WithOwnerReferences⁔(/*this*/ ж<PodCertificateRequestApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) {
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

internal static ж<PodCertificateRequestApplyConfiguration> WithFinalizers⁔(/*this*/ ж<PodCertificateRequestApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    b.ensureObjectMetaApplyConfigurationExists();
    foreach (var i in range(len(values))) {
        b.ObjectMetaApplyConfiguration.Finalizers = append(b.ObjectMetaApplyConfiguration.Finalizers, values[i]);
    }
    return Ꮡb;
}

internal static void ensureObjectMetaApplyConfigurationExists⁔(/*this*/ ref PodCertificateRequestApplyConfiguration b) {
    if (b.ObjectMetaApplyConfiguration == nil) {
        b.ObjectMetaApplyConfiguration = Ꮡ(new v1.ObjectMetaApplyConfiguration());
    }
}

internal static ж<PodCertificateRequestApplyConfiguration> WithSpec⁔(/*this*/ ж<PodCertificateRequestApplyConfiguration> Ꮡb, ж<PodCertificateRequestSpecApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Spec = value;
    return Ꮡb;
}

internal static ж<PodCertificateRequestApplyConfiguration> WithStatus⁔(/*this*/ ж<PodCertificateRequestApplyConfiguration> Ꮡb, ж<PodCertificateRequestStatusApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Status = value;
    return Ꮡb;
}

internal static ж<@string> GetKind⁔(/*this*/ ref PodCertificateRequestApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.Kind;
}

internal static ж<@string> GetAPIVersion⁔(/*this*/ ref PodCertificateRequestApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.APIVersion;
}

internal static ж<@string> GetName⁔(/*this*/ ref PodCertificateRequestApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Name;
}

internal static ж<@string> GetNamespace⁔(/*this*/ ref PodCertificateRequestApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Namespace;
}

} // end v1beta1_package
