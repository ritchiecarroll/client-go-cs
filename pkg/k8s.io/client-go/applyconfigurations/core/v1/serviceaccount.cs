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

namespace go.k8s.io.client_go.applyconfigurations.core;

using corev1 = global::go.k8s.io.api.core.v1_package;
using apismetav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using managedfields = global::go.k8s.io.apimachinery.pkg.util.managedfields_package;
using @internal = global::go.k8s.io.client_go.applyconfigurations.internal_package;
using metav1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using sigs.k8s.io.structured_merge_diff.v6;
using typed = sigs.k8s.io.structured_merge_diff.v6.typed_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжLocalObjectReferenceApplyConfiguration = variadic<ж<v1_package.LocalObjectReferenceApplyConfiguration>>;
using ꓸꓸꓸжObjectReferenceApplyConfiguration = variadic<ж<v1_package.ObjectReferenceApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

partial class v1_package {

partial struct ServiceAccountApplyConfiguration {
    /*embed*/ public global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.TypeMetaApplyConfiguration TypeMetaApplyConfiguration; /*`json:""`*/
    /*embed*/ public ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ObjectMetaApplyConfiguration> ObjectMetaApplyConfiguration; /*`json:"metadata,omitempty"`*/
    public slice<ObjectReferenceApplyConfiguration> Secrets; /*`json:"secrets,omitempty"`*/
    public slice<LocalObjectReferenceApplyConfiguration> ImagePullSecrets; /*`json:"imagePullSecrets,omitempty"`*/
    public ж<bool> AutomountServiceAccountToken; /*`json:"automountServiceAccountToken,omitempty"`*/
}

public static ж<ServiceAccountApplyConfiguration> ServiceAccount(@string name, @string @namespace) {
    var b = Ꮡ(new ServiceAccountApplyConfiguration());
    b.WithName(name);
    b.WithNamespace(@namespace);
    b.WithKind("ServiceAccount");
    b.WithAPIVersion("v1");
    return b;
}

public static (ж<ServiceAccountApplyConfiguration>, error) ExtractServiceAccountFrom(ж<corev1.ServiceAccount> ᏑserviceAccount, @string fieldManager, @string subresource) {
    ref var serviceAccount = ref ᏑserviceAccount.DerefOrNull();

    var b = Ꮡ(new ServiceAccountApplyConfiguration());
    var err = managedfields.ExtractInto(new corev1.ServiceAccountжObject(ᏑserviceAccount), @internal.Parser().Type("io.k8s.api.core.v1.ServiceAccount"), fieldManager, b.OrTypedNil(), subresource);
    if (err != nil) {
        return (default, err);
    }
    b.WithName(serviceAccount.Name);
    b.WithNamespace(serviceAccount.Namespace);

    b.WithKind("ServiceAccount");
    b.WithAPIVersion("v1");
    return (b, default);
}

public static (ж<ServiceAccountApplyConfiguration>, error) ExtractServiceAccount(ж<corev1.ServiceAccount> serviceAccount, @string fieldManager) {
    return ExtractServiceAccountFrom(serviceAccount, fieldManager, "");
}

public static (ж<ServiceAccountApplyConfiguration>, error) ExtractServiceAccountToken(ж<corev1.ServiceAccount> serviceAccount, @string fieldManager) {
    return ExtractServiceAccountFrom(serviceAccount, fieldManager, "token");
}

internal static void IsApplyConfiguration⁔(/*this*/ ServiceAccountApplyConfiguration b) { }

internal static ж<ServiceAccountApplyConfiguration> WithKind⁔(/*this*/ ж<ServiceAccountApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.Kind = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ServiceAccountApplyConfiguration> WithAPIVersion⁔(/*this*/ ж<ServiceAccountApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.APIVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ServiceAccountApplyConfiguration> WithName⁔(/*this*/ ж<ServiceAccountApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ServiceAccountApplyConfiguration> WithGenerateName⁔(/*this*/ ж<ServiceAccountApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.GenerateName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ServiceAccountApplyConfiguration> WithNamespace⁔(/*this*/ ж<ServiceAccountApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Namespace = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ServiceAccountApplyConfiguration> WithUID⁔(/*this*/ ж<ServiceAccountApplyConfiguration> Ꮡb, types.UID valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.UID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ServiceAccountApplyConfiguration> WithResourceVersion⁔(/*this*/ ж<ServiceAccountApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.ResourceVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ServiceAccountApplyConfiguration> WithGeneration⁔(/*this*/ ж<ServiceAccountApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Generation = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ServiceAccountApplyConfiguration> WithCreationTimestamp⁔(/*this*/ ж<ServiceAccountApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.CreationTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ServiceAccountApplyConfiguration> WithDeletionTimestamp⁔(/*this*/ ж<ServiceAccountApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ServiceAccountApplyConfiguration> WithDeletionGracePeriodSeconds⁔(/*this*/ ж<ServiceAccountApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionGracePeriodSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ServiceAccountApplyConfiguration> WithLabels⁔(/*this*/ ж<ServiceAccountApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<ServiceAccountApplyConfiguration> WithAnnotations⁔(/*this*/ ж<ServiceAccountApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<ServiceAccountApplyConfiguration> WithOwnerReferences⁔(/*this*/ ж<ServiceAccountApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) {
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

internal static ж<ServiceAccountApplyConfiguration> WithFinalizers⁔(/*this*/ ж<ServiceAccountApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    b.ensureObjectMetaApplyConfigurationExists();
    foreach (var i in range(len(values))) {
        b.ObjectMetaApplyConfiguration.Finalizers = append(b.ObjectMetaApplyConfiguration.Finalizers, values[i]);
    }
    return Ꮡb;
}

internal static void ensureObjectMetaApplyConfigurationExists⁔(/*this*/ ref ServiceAccountApplyConfiguration b) {
    if (b.ObjectMetaApplyConfiguration == nil) {
        b.ObjectMetaApplyConfiguration = Ꮡ(new metav1.ObjectMetaApplyConfiguration());
    }
}

internal static ж<ServiceAccountApplyConfiguration> WithSecrets⁔(/*this*/ ж<ServiceAccountApplyConfiguration> Ꮡb, params ꓸꓸꓸжObjectReferenceApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithSecrets");
        }
        b.Secrets = append(b.Secrets, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<ServiceAccountApplyConfiguration> WithImagePullSecrets⁔(/*this*/ ж<ServiceAccountApplyConfiguration> Ꮡb, params ꓸꓸꓸжLocalObjectReferenceApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithImagePullSecrets");
        }
        b.ImagePullSecrets = append(b.ImagePullSecrets, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<ServiceAccountApplyConfiguration> WithAutomountServiceAccountToken⁔(/*this*/ ж<ServiceAccountApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.AutomountServiceAccountToken = Ꮡvalue;
    return Ꮡb;
}

internal static ж<@string> GetKind⁔(/*this*/ ref ServiceAccountApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.Kind;
}

internal static ж<@string> GetAPIVersion⁔(/*this*/ ref ServiceAccountApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.APIVersion;
}

internal static ж<@string> GetName⁔(/*this*/ ref ServiceAccountApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Name;
}

internal static ж<@string> GetNamespace⁔(/*this*/ ref ServiceAccountApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Namespace;
}

} // end v1_package
