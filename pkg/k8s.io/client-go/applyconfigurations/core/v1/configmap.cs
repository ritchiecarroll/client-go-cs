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
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

partial class v1_package {

partial struct ConfigMapApplyConfiguration {
    /*embed*/ public global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.TypeMetaApplyConfiguration TypeMetaApplyConfiguration; /*`json:""`*/
    /*embed*/ public ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ObjectMetaApplyConfiguration> ObjectMetaApplyConfiguration; /*`json:"metadata,omitempty"`*/
    public ж<bool> Immutable; /*`json:"immutable,omitempty"`*/
    public map<@string, @string> Data; /*`json:"data,omitempty"`*/
    public map<@string, slice<byte>> BinaryData; /*`json:"binaryData,omitempty"`*/
}

public static ж<ConfigMapApplyConfiguration> ConfigMap(@string name, @string @namespace) {
    var b = Ꮡ(new ConfigMapApplyConfiguration());
    b.WithName(name);
    b.WithNamespace(@namespace);
    b.WithKind("ConfigMap");
    b.WithAPIVersion("v1");
    return b;
}

public static (ж<ConfigMapApplyConfiguration>, error) ExtractConfigMapFrom(ж<corev1.ConfigMap> ᏑconfigMap, @string fieldManager, @string subresource) {
    ref var configMap = ref ᏑconfigMap.DerefOrNull();

    var b = Ꮡ(new ConfigMapApplyConfiguration());
    var err = managedfields.ExtractInto(new corev1.ConfigMapжObject(ᏑconfigMap), @internal.Parser().Type("io.k8s.api.core.v1.ConfigMap"), fieldManager, b.OrTypedNil(), subresource);
    if (err != nil) {
        return (default, err);
    }
    b.WithName(configMap.Name);
    b.WithNamespace(configMap.Namespace);

    b.WithKind("ConfigMap");
    b.WithAPIVersion("v1");
    return (b, default);
}

public static (ж<ConfigMapApplyConfiguration>, error) ExtractConfigMap(ж<corev1.ConfigMap> configMap, @string fieldManager) {
    return ExtractConfigMapFrom(configMap, fieldManager, "");
}

internal static void IsApplyConfiguration⁔(/*this*/ ConfigMapApplyConfiguration b) { }

internal static ж<ConfigMapApplyConfiguration> WithKind⁔(/*this*/ ж<ConfigMapApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.Kind = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ConfigMapApplyConfiguration> WithAPIVersion⁔(/*this*/ ж<ConfigMapApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.APIVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ConfigMapApplyConfiguration> WithName⁔(/*this*/ ж<ConfigMapApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ConfigMapApplyConfiguration> WithGenerateName⁔(/*this*/ ж<ConfigMapApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.GenerateName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ConfigMapApplyConfiguration> WithNamespace⁔(/*this*/ ж<ConfigMapApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Namespace = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ConfigMapApplyConfiguration> WithUID⁔(/*this*/ ж<ConfigMapApplyConfiguration> Ꮡb, types.UID valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.UID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ConfigMapApplyConfiguration> WithResourceVersion⁔(/*this*/ ж<ConfigMapApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.ResourceVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ConfigMapApplyConfiguration> WithGeneration⁔(/*this*/ ж<ConfigMapApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Generation = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ConfigMapApplyConfiguration> WithCreationTimestamp⁔(/*this*/ ж<ConfigMapApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.CreationTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ConfigMapApplyConfiguration> WithDeletionTimestamp⁔(/*this*/ ж<ConfigMapApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ConfigMapApplyConfiguration> WithDeletionGracePeriodSeconds⁔(/*this*/ ж<ConfigMapApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionGracePeriodSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ConfigMapApplyConfiguration> WithLabels⁔(/*this*/ ж<ConfigMapApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<ConfigMapApplyConfiguration> WithAnnotations⁔(/*this*/ ж<ConfigMapApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<ConfigMapApplyConfiguration> WithOwnerReferences⁔(/*this*/ ж<ConfigMapApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) {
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

internal static ж<ConfigMapApplyConfiguration> WithFinalizers⁔(/*this*/ ж<ConfigMapApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    b.ensureObjectMetaApplyConfigurationExists();
    foreach (var i in range(len(values))) {
        b.ObjectMetaApplyConfiguration.Finalizers = append(b.ObjectMetaApplyConfiguration.Finalizers, values[i]);
    }
    return Ꮡb;
}

internal static void ensureObjectMetaApplyConfigurationExists⁔(/*this*/ ref ConfigMapApplyConfiguration b) {
    if (b.ObjectMetaApplyConfiguration == nil) {
        b.ObjectMetaApplyConfiguration = Ꮡ(new metav1.ObjectMetaApplyConfiguration());
    }
}

internal static ж<ConfigMapApplyConfiguration> WithImmutable⁔(/*this*/ ж<ConfigMapApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Immutable = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ConfigMapApplyConfiguration> WithData⁔(/*this*/ ж<ConfigMapApplyConfiguration> Ꮡb, map<@string, @string> entries) {
    ref var b = ref Ꮡb.DerefOrNull();

    if (b.Data == nil && len(entries) > 0) {
        b.Data = new map<@string, @string>(len(entries));
    }
    foreach (var (k, v) in entries) {
        b.Data[k] = v;
    }
    return Ꮡb;
}

internal static ж<ConfigMapApplyConfiguration> WithBinaryData⁔(/*this*/ ж<ConfigMapApplyConfiguration> Ꮡb, map<@string, slice<byte>> entries) {
    ref var b = ref Ꮡb.DerefOrNull();

    if (b.BinaryData == nil && len(entries) > 0) {
        b.BinaryData = new map<@string, slice<byte>>(len(entries));
    }
    foreach (var (k, v) in entries) {
        b.BinaryData[k] = v;
    }
    return Ꮡb;
}

internal static ж<@string> GetKind⁔(/*this*/ ref ConfigMapApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.Kind;
}

internal static ж<@string> GetAPIVersion⁔(/*this*/ ref ConfigMapApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.APIVersion;
}

internal static ж<@string> GetName⁔(/*this*/ ref ConfigMapApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Name;
}

internal static ж<@string> GetNamespace⁔(/*this*/ ref ConfigMapApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Namespace;
}

} // end v1_package
