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

namespace go.k8s.io.client_go.applyconfigurations.apps;

using appsv1beta2 = global::go.k8s.io.api.apps.v1beta2_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using managedfields = global::go.k8s.io.apimachinery.pkg.util.managedfields_package;
using @internal = global::go.k8s.io.client_go.applyconfigurations.internal_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using sigs.k8s.io.structured_merge_diff.v6;
using typed = sigs.k8s.io.structured_merge_diff.v6.typed_package;
using v1beta2 = global::go.k8s.io.api.apps.v1beta2_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

partial class v1beta2_package {

partial struct StatefulSetApplyConfiguration {
    /*embed*/ public global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.TypeMetaApplyConfiguration TypeMetaApplyConfiguration; /*`json:""`*/
    /*embed*/ public ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ObjectMetaApplyConfiguration> ObjectMetaApplyConfiguration; /*`json:"metadata,omitempty"`*/
    public ж<StatefulSetSpecApplyConfiguration> Spec; /*`json:"spec,omitempty"`*/
    public ж<StatefulSetStatusApplyConfiguration> Status; /*`json:"status,omitempty"`*/
}

public static ж<StatefulSetApplyConfiguration> StatefulSet(@string name, @string @namespace) {
    var b = Ꮡ(new StatefulSetApplyConfiguration());
    b.WithName(name);
    b.WithNamespace(@namespace);
    b.WithKind("StatefulSet");
    b.WithAPIVersion("apps/v1beta2");
    return b;
}

public static (ж<StatefulSetApplyConfiguration>, error) ExtractStatefulSetFrom(ж<appsv1beta2.StatefulSet> ᏑstatefulSet, @string fieldManager, @string subresource) {
    ref var statefulSet = ref ᏑstatefulSet.DerefOrNull();

    var b = Ꮡ(new StatefulSetApplyConfiguration());
    var err = managedfields.ExtractInto(new appsv1beta2.StatefulSetжObject(ᏑstatefulSet), @internal.Parser().Type("io.k8s.api.apps.v1beta2.StatefulSet"), fieldManager, b.OrTypedNil(), subresource);
    if (err != nil) {
        return (default, err);
    }
    b.WithName(statefulSet.Name);
    b.WithNamespace(statefulSet.Namespace);

    b.WithKind("StatefulSet");
    b.WithAPIVersion("apps/v1beta2");
    return (b, default);
}

public static (ж<StatefulSetApplyConfiguration>, error) ExtractStatefulSet(ж<appsv1beta2.StatefulSet> statefulSet, @string fieldManager) {
    return ExtractStatefulSetFrom(statefulSet, fieldManager, "");
}

public static (ж<StatefulSetApplyConfiguration>, error) ExtractStatefulSetScale(ж<appsv1beta2.StatefulSet> statefulSet, @string fieldManager) {
    return ExtractStatefulSetFrom(statefulSet, fieldManager, "scale");
}

public static (ж<StatefulSetApplyConfiguration>, error) ExtractStatefulSetStatus(ж<appsv1beta2.StatefulSet> statefulSet, @string fieldManager) {
    return ExtractStatefulSetFrom(statefulSet, fieldManager, "status");
}

internal static void IsApplyConfiguration⁔(/*this*/ StatefulSetApplyConfiguration b) { }

internal static ж<StatefulSetApplyConfiguration> WithKind⁔(/*this*/ ж<StatefulSetApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.Kind = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StatefulSetApplyConfiguration> WithAPIVersion⁔(/*this*/ ж<StatefulSetApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.APIVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StatefulSetApplyConfiguration> WithName⁔(/*this*/ ж<StatefulSetApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StatefulSetApplyConfiguration> WithGenerateName⁔(/*this*/ ж<StatefulSetApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.GenerateName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StatefulSetApplyConfiguration> WithNamespace⁔(/*this*/ ж<StatefulSetApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Namespace = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StatefulSetApplyConfiguration> WithUID⁔(/*this*/ ж<StatefulSetApplyConfiguration> Ꮡb, types.UID valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.UID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StatefulSetApplyConfiguration> WithResourceVersion⁔(/*this*/ ж<StatefulSetApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.ResourceVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StatefulSetApplyConfiguration> WithGeneration⁔(/*this*/ ж<StatefulSetApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Generation = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StatefulSetApplyConfiguration> WithCreationTimestamp⁔(/*this*/ ж<StatefulSetApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.CreationTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StatefulSetApplyConfiguration> WithDeletionTimestamp⁔(/*this*/ ж<StatefulSetApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StatefulSetApplyConfiguration> WithDeletionGracePeriodSeconds⁔(/*this*/ ж<StatefulSetApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionGracePeriodSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StatefulSetApplyConfiguration> WithLabels⁔(/*this*/ ж<StatefulSetApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<StatefulSetApplyConfiguration> WithAnnotations⁔(/*this*/ ж<StatefulSetApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<StatefulSetApplyConfiguration> WithOwnerReferences⁔(/*this*/ ж<StatefulSetApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) {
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

internal static ж<StatefulSetApplyConfiguration> WithFinalizers⁔(/*this*/ ж<StatefulSetApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    b.ensureObjectMetaApplyConfigurationExists();
    foreach (var i in range(len(values))) {
        b.ObjectMetaApplyConfiguration.Finalizers = append(b.ObjectMetaApplyConfiguration.Finalizers, values[i]);
    }
    return Ꮡb;
}

internal static void ensureObjectMetaApplyConfigurationExists⁔(/*this*/ ref StatefulSetApplyConfiguration b) {
    if (b.ObjectMetaApplyConfiguration == nil) {
        b.ObjectMetaApplyConfiguration = Ꮡ(new v1.ObjectMetaApplyConfiguration());
    }
}

internal static ж<StatefulSetApplyConfiguration> WithSpec⁔(/*this*/ ж<StatefulSetApplyConfiguration> Ꮡb, ж<StatefulSetSpecApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Spec = value;
    return Ꮡb;
}

internal static ж<StatefulSetApplyConfiguration> WithStatus⁔(/*this*/ ж<StatefulSetApplyConfiguration> Ꮡb, ж<StatefulSetStatusApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Status = value;
    return Ꮡb;
}

internal static ж<@string> GetKind⁔(/*this*/ ref StatefulSetApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.Kind;
}

internal static ж<@string> GetAPIVersion⁔(/*this*/ ref StatefulSetApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.APIVersion;
}

internal static ж<@string> GetName⁔(/*this*/ ref StatefulSetApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Name;
}

internal static ж<@string> GetNamespace⁔(/*this*/ ref StatefulSetApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Namespace;
}

} // end v1beta2_package
