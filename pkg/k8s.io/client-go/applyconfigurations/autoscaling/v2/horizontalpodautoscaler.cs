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

namespace go.k8s.io.client_go.applyconfigurations.autoscaling;

using autoscalingv2 = global::go.k8s.io.api.autoscaling.v2_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using managedfields = global::go.k8s.io.apimachinery.pkg.util.managedfields_package;
using @internal = global::go.k8s.io.client_go.applyconfigurations.internal_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using sigs.k8s.io.structured_merge_diff.v6;
using typed = sigs.k8s.io.structured_merge_diff.v6.typed_package;
using v2 = global::go.k8s.io.api.autoscaling.v2_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

partial class v2_package {

partial struct HorizontalPodAutoscalerApplyConfiguration {
    /*embed*/ public global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.TypeMetaApplyConfiguration TypeMetaApplyConfiguration; /*`json:""`*/
    /*embed*/ public ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ObjectMetaApplyConfiguration> ObjectMetaApplyConfiguration; /*`json:"metadata,omitempty"`*/
    public ж<HorizontalPodAutoscalerSpecApplyConfiguration> Spec; /*`json:"spec,omitempty"`*/
    public ж<HorizontalPodAutoscalerStatusApplyConfiguration> Status; /*`json:"status,omitempty"`*/
}

public static ж<HorizontalPodAutoscalerApplyConfiguration> HorizontalPodAutoscaler(@string name, @string @namespace) {
    var b = Ꮡ(new HorizontalPodAutoscalerApplyConfiguration());
    b.WithName(name);
    b.WithNamespace(@namespace);
    b.WithKind("HorizontalPodAutoscaler");
    b.WithAPIVersion("autoscaling/v2");
    return b;
}

public static (ж<HorizontalPodAutoscalerApplyConfiguration>, error) ExtractHorizontalPodAutoscalerFrom(ж<autoscalingv2.HorizontalPodAutoscaler> ᏑhorizontalPodAutoscaler, @string fieldManager, @string subresource) {
    ref var horizontalPodAutoscaler = ref ᏑhorizontalPodAutoscaler.DerefOrNull();

    var b = Ꮡ(new HorizontalPodAutoscalerApplyConfiguration());
    var err = managedfields.ExtractInto(new autoscalingv2.HorizontalPodAutoscalerжObject(ᏑhorizontalPodAutoscaler), @internal.Parser().Type("io.k8s.api.autoscaling.v2.HorizontalPodAutoscaler"), fieldManager, b.OrTypedNil(), subresource);
    if (err != nil) {
        return (default, err);
    }
    b.WithName(horizontalPodAutoscaler.Name);
    b.WithNamespace(horizontalPodAutoscaler.Namespace);

    b.WithKind("HorizontalPodAutoscaler");
    b.WithAPIVersion("autoscaling/v2");
    return (b, default);
}

public static (ж<HorizontalPodAutoscalerApplyConfiguration>, error) ExtractHorizontalPodAutoscaler(ж<autoscalingv2.HorizontalPodAutoscaler> horizontalPodAutoscaler, @string fieldManager) {
    return ExtractHorizontalPodAutoscalerFrom(horizontalPodAutoscaler, fieldManager, "");
}

public static (ж<HorizontalPodAutoscalerApplyConfiguration>, error) ExtractHorizontalPodAutoscalerStatus(ж<autoscalingv2.HorizontalPodAutoscaler> horizontalPodAutoscaler, @string fieldManager) {
    return ExtractHorizontalPodAutoscalerFrom(horizontalPodAutoscaler, fieldManager, "status");
}

internal static void IsApplyConfiguration⁔(/*this*/ HorizontalPodAutoscalerApplyConfiguration b) { }

internal static ж<HorizontalPodAutoscalerApplyConfiguration> WithKind⁔(/*this*/ ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.Kind = Ꮡvalue;
    return Ꮡb;
}

internal static ж<HorizontalPodAutoscalerApplyConfiguration> WithAPIVersion⁔(/*this*/ ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.APIVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<HorizontalPodAutoscalerApplyConfiguration> WithName⁔(/*this*/ ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<HorizontalPodAutoscalerApplyConfiguration> WithGenerateName⁔(/*this*/ ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.GenerateName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<HorizontalPodAutoscalerApplyConfiguration> WithNamespace⁔(/*this*/ ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Namespace = Ꮡvalue;
    return Ꮡb;
}

internal static ж<HorizontalPodAutoscalerApplyConfiguration> WithUID⁔(/*this*/ ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, types.UID valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.UID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<HorizontalPodAutoscalerApplyConfiguration> WithResourceVersion⁔(/*this*/ ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.ResourceVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<HorizontalPodAutoscalerApplyConfiguration> WithGeneration⁔(/*this*/ ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Generation = Ꮡvalue;
    return Ꮡb;
}

internal static ж<HorizontalPodAutoscalerApplyConfiguration> WithCreationTimestamp⁔(/*this*/ ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.CreationTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<HorizontalPodAutoscalerApplyConfiguration> WithDeletionTimestamp⁔(/*this*/ ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<HorizontalPodAutoscalerApplyConfiguration> WithDeletionGracePeriodSeconds⁔(/*this*/ ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionGracePeriodSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<HorizontalPodAutoscalerApplyConfiguration> WithLabels⁔(/*this*/ ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<HorizontalPodAutoscalerApplyConfiguration> WithAnnotations⁔(/*this*/ ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<HorizontalPodAutoscalerApplyConfiguration> WithOwnerReferences⁔(/*this*/ ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) {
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

internal static ж<HorizontalPodAutoscalerApplyConfiguration> WithFinalizers⁔(/*this*/ ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    b.ensureObjectMetaApplyConfigurationExists();
    foreach (var i in range(len(values))) {
        b.ObjectMetaApplyConfiguration.Finalizers = append(b.ObjectMetaApplyConfiguration.Finalizers, values[i]);
    }
    return Ꮡb;
}

internal static void ensureObjectMetaApplyConfigurationExists⁔(/*this*/ ref HorizontalPodAutoscalerApplyConfiguration b) {
    if (b.ObjectMetaApplyConfiguration == nil) {
        b.ObjectMetaApplyConfiguration = Ꮡ(new v1.ObjectMetaApplyConfiguration());
    }
}

internal static ж<HorizontalPodAutoscalerApplyConfiguration> WithSpec⁔(/*this*/ ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, ж<HorizontalPodAutoscalerSpecApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Spec = value;
    return Ꮡb;
}

internal static ж<HorizontalPodAutoscalerApplyConfiguration> WithStatus⁔(/*this*/ ж<HorizontalPodAutoscalerApplyConfiguration> Ꮡb, ж<HorizontalPodAutoscalerStatusApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Status = value;
    return Ꮡb;
}

internal static ж<@string> GetKind⁔(/*this*/ ref HorizontalPodAutoscalerApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.Kind;
}

internal static ж<@string> GetAPIVersion⁔(/*this*/ ref HorizontalPodAutoscalerApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.APIVersion;
}

internal static ж<@string> GetName⁔(/*this*/ ref HorizontalPodAutoscalerApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Name;
}

internal static ж<@string> GetNamespace⁔(/*this*/ ref HorizontalPodAutoscalerApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Namespace;
}

} // end v2_package
