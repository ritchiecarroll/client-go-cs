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

using certificatesv1 = global::go.k8s.io.api.certificates.v1_package;
using apismetav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using managedfields = global::go.k8s.io.apimachinery.pkg.util.managedfields_package;
using @internal = global::go.k8s.io.client_go.applyconfigurations.internal_package;
using metav1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using sigs.k8s.io.structured_merge_diff.v6;
using typed = sigs.k8s.io.structured_merge_diff.v6.typed_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

partial class v1_package {

partial struct CertificateSigningRequestApplyConfiguration {
    /*embed*/ public global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.TypeMetaApplyConfiguration TypeMetaApplyConfiguration; /*`json:""`*/
    /*embed*/ public ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ObjectMetaApplyConfiguration> ObjectMetaApplyConfiguration; /*`json:"metadata,omitempty"`*/
    public ж<CertificateSigningRequestSpecApplyConfiguration> Spec; /*`json:"spec,omitempty"`*/
    public ж<CertificateSigningRequestStatusApplyConfiguration> Status; /*`json:"status,omitempty"`*/
}

public static ж<CertificateSigningRequestApplyConfiguration> CertificateSigningRequest(@string name) {
    var b = Ꮡ(new CertificateSigningRequestApplyConfiguration());
    b.WithName(name);
    b.WithKind("CertificateSigningRequest");
    b.WithAPIVersion("certificates.k8s.io/v1");
    return b;
}

public static (ж<CertificateSigningRequestApplyConfiguration>, error) ExtractCertificateSigningRequestFrom(ж<certificatesv1.CertificateSigningRequest> ᏑcertificateSigningRequest, @string fieldManager, @string subresource) {
    ref var certificateSigningRequest = ref ᏑcertificateSigningRequest.DerefOrNull();

    var b = Ꮡ(new CertificateSigningRequestApplyConfiguration());
    var err = managedfields.ExtractInto(new certificatesv1.CertificateSigningRequestжObject(ᏑcertificateSigningRequest), @internal.Parser().Type("io.k8s.api.certificates.v1.CertificateSigningRequest"), fieldManager, b.OrTypedNil(), subresource);
    if (err != nil) {
        return (default, err);
    }
    b.WithName(certificateSigningRequest.Name);

    b.WithKind("CertificateSigningRequest");
    b.WithAPIVersion("certificates.k8s.io/v1");
    return (b, default);
}

public static (ж<CertificateSigningRequestApplyConfiguration>, error) ExtractCertificateSigningRequest(ж<certificatesv1.CertificateSigningRequest> certificateSigningRequest, @string fieldManager) {
    return ExtractCertificateSigningRequestFrom(certificateSigningRequest, fieldManager, "");
}

public static (ж<CertificateSigningRequestApplyConfiguration>, error) ExtractCertificateSigningRequestApproval(ж<certificatesv1.CertificateSigningRequest> certificateSigningRequest, @string fieldManager) {
    return ExtractCertificateSigningRequestFrom(certificateSigningRequest, fieldManager, "approval");
}

public static (ж<CertificateSigningRequestApplyConfiguration>, error) ExtractCertificateSigningRequestStatus(ж<certificatesv1.CertificateSigningRequest> certificateSigningRequest, @string fieldManager) {
    return ExtractCertificateSigningRequestFrom(certificateSigningRequest, fieldManager, "status");
}

internal static void IsApplyConfiguration⁔(/*this*/ CertificateSigningRequestApplyConfiguration b) { }

internal static ж<CertificateSigningRequestApplyConfiguration> WithKind⁔(/*this*/ ж<CertificateSigningRequestApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.Kind = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CertificateSigningRequestApplyConfiguration> WithAPIVersion⁔(/*this*/ ж<CertificateSigningRequestApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.APIVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CertificateSigningRequestApplyConfiguration> WithName⁔(/*this*/ ж<CertificateSigningRequestApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CertificateSigningRequestApplyConfiguration> WithGenerateName⁔(/*this*/ ж<CertificateSigningRequestApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.GenerateName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CertificateSigningRequestApplyConfiguration> WithNamespace⁔(/*this*/ ж<CertificateSigningRequestApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Namespace = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CertificateSigningRequestApplyConfiguration> WithUID⁔(/*this*/ ж<CertificateSigningRequestApplyConfiguration> Ꮡb, types.UID valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.UID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CertificateSigningRequestApplyConfiguration> WithResourceVersion⁔(/*this*/ ж<CertificateSigningRequestApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.ResourceVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CertificateSigningRequestApplyConfiguration> WithGeneration⁔(/*this*/ ж<CertificateSigningRequestApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Generation = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CertificateSigningRequestApplyConfiguration> WithCreationTimestamp⁔(/*this*/ ж<CertificateSigningRequestApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.CreationTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CertificateSigningRequestApplyConfiguration> WithDeletionTimestamp⁔(/*this*/ ж<CertificateSigningRequestApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CertificateSigningRequestApplyConfiguration> WithDeletionGracePeriodSeconds⁔(/*this*/ ж<CertificateSigningRequestApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionGracePeriodSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CertificateSigningRequestApplyConfiguration> WithLabels⁔(/*this*/ ж<CertificateSigningRequestApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<CertificateSigningRequestApplyConfiguration> WithAnnotations⁔(/*this*/ ж<CertificateSigningRequestApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<CertificateSigningRequestApplyConfiguration> WithOwnerReferences⁔(/*this*/ ж<CertificateSigningRequestApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) {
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

internal static ж<CertificateSigningRequestApplyConfiguration> WithFinalizers⁔(/*this*/ ж<CertificateSigningRequestApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    b.ensureObjectMetaApplyConfigurationExists();
    foreach (var i in range(len(values))) {
        b.ObjectMetaApplyConfiguration.Finalizers = append(b.ObjectMetaApplyConfiguration.Finalizers, values[i]);
    }
    return Ꮡb;
}

internal static void ensureObjectMetaApplyConfigurationExists⁔(/*this*/ ref CertificateSigningRequestApplyConfiguration b) {
    if (b.ObjectMetaApplyConfiguration == nil) {
        b.ObjectMetaApplyConfiguration = Ꮡ(new metav1.ObjectMetaApplyConfiguration());
    }
}

internal static ж<CertificateSigningRequestApplyConfiguration> WithSpec⁔(/*this*/ ж<CertificateSigningRequestApplyConfiguration> Ꮡb, ж<CertificateSigningRequestSpecApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Spec = value;
    return Ꮡb;
}

internal static ж<CertificateSigningRequestApplyConfiguration> WithStatus⁔(/*this*/ ж<CertificateSigningRequestApplyConfiguration> Ꮡb, ж<CertificateSigningRequestStatusApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Status = value;
    return Ꮡb;
}

internal static ж<@string> GetKind⁔(/*this*/ ref CertificateSigningRequestApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.Kind;
}

internal static ж<@string> GetAPIVersion⁔(/*this*/ ref CertificateSigningRequestApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.APIVersion;
}

internal static ж<@string> GetName⁔(/*this*/ ref CertificateSigningRequestApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Name;
}

internal static ж<@string> GetNamespace⁔(/*this*/ ref CertificateSigningRequestApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Namespace;
}

} // end v1_package
