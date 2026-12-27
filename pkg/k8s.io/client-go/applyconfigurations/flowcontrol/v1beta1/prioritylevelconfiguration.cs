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

namespace go.k8s.io.client_go.applyconfigurations.flowcontrol;

using flowcontrolv1beta1 = global::go.k8s.io.api.flowcontrol.v1beta1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using managedfields = global::go.k8s.io.apimachinery.pkg.util.managedfields_package;
using @internal = global::go.k8s.io.client_go.applyconfigurations.internal_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using sigs.k8s.io.structured_merge_diff.v6;
using typed = sigs.k8s.io.structured_merge_diff.v6.typed_package;
using v1beta1 = global::go.k8s.io.api.flowcontrol.v1beta1_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

partial class v1beta1_package {

partial struct PriorityLevelConfigurationApplyConfiguration {
    /*embed*/ public global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.TypeMetaApplyConfiguration TypeMetaApplyConfiguration; /*`json:""`*/
    /*embed*/ public ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ObjectMetaApplyConfiguration> ObjectMetaApplyConfiguration; /*`json:"metadata,omitempty"`*/
    public ж<PriorityLevelConfigurationSpecApplyConfiguration> Spec; /*`json:"spec,omitempty"`*/
    public ж<PriorityLevelConfigurationStatusApplyConfiguration> Status; /*`json:"status,omitempty"`*/
}

public static ж<PriorityLevelConfigurationApplyConfiguration> PriorityLevelConfiguration(@string name) {
    var b = Ꮡ(new PriorityLevelConfigurationApplyConfiguration());
    b.WithName(name);
    b.WithKind("PriorityLevelConfiguration");
    b.WithAPIVersion("flowcontrol.apiserver.k8s.io/v1beta1");
    return b;
}

public static (ж<PriorityLevelConfigurationApplyConfiguration>, error) ExtractPriorityLevelConfigurationFrom(ж<flowcontrolv1beta1.PriorityLevelConfiguration> ᏑpriorityLevelConfiguration, @string fieldManager, @string subresource) {
    ref var priorityLevelConfiguration = ref ᏑpriorityLevelConfiguration.DerefOrNull();

    var b = Ꮡ(new PriorityLevelConfigurationApplyConfiguration());
    var err = managedfields.ExtractInto(new flowcontrolv1beta1.PriorityLevelConfigurationжObject(ᏑpriorityLevelConfiguration), @internal.Parser().Type("io.k8s.api.flowcontrol.v1beta1.PriorityLevelConfiguration"), fieldManager, b.OrTypedNil(), subresource);
    if (err != nil) {
        return (default, err);
    }
    b.WithName(priorityLevelConfiguration.Name);

    b.WithKind("PriorityLevelConfiguration");
    b.WithAPIVersion("flowcontrol.apiserver.k8s.io/v1beta1");
    return (b, default);
}

public static (ж<PriorityLevelConfigurationApplyConfiguration>, error) ExtractPriorityLevelConfiguration(ж<flowcontrolv1beta1.PriorityLevelConfiguration> priorityLevelConfiguration, @string fieldManager) {
    return ExtractPriorityLevelConfigurationFrom(priorityLevelConfiguration, fieldManager, "");
}

public static (ж<PriorityLevelConfigurationApplyConfiguration>, error) ExtractPriorityLevelConfigurationStatus(ж<flowcontrolv1beta1.PriorityLevelConfiguration> priorityLevelConfiguration, @string fieldManager) {
    return ExtractPriorityLevelConfigurationFrom(priorityLevelConfiguration, fieldManager, "status");
}

internal static void IsApplyConfiguration⁔(/*this*/ PriorityLevelConfigurationApplyConfiguration b) { }

internal static ж<PriorityLevelConfigurationApplyConfiguration> WithKind⁔(/*this*/ ж<PriorityLevelConfigurationApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.Kind = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PriorityLevelConfigurationApplyConfiguration> WithAPIVersion⁔(/*this*/ ж<PriorityLevelConfigurationApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.APIVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PriorityLevelConfigurationApplyConfiguration> WithName⁔(/*this*/ ж<PriorityLevelConfigurationApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PriorityLevelConfigurationApplyConfiguration> WithGenerateName⁔(/*this*/ ж<PriorityLevelConfigurationApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.GenerateName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PriorityLevelConfigurationApplyConfiguration> WithNamespace⁔(/*this*/ ж<PriorityLevelConfigurationApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Namespace = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PriorityLevelConfigurationApplyConfiguration> WithUID⁔(/*this*/ ж<PriorityLevelConfigurationApplyConfiguration> Ꮡb, types.UID valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.UID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PriorityLevelConfigurationApplyConfiguration> WithResourceVersion⁔(/*this*/ ж<PriorityLevelConfigurationApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.ResourceVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PriorityLevelConfigurationApplyConfiguration> WithGeneration⁔(/*this*/ ж<PriorityLevelConfigurationApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Generation = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PriorityLevelConfigurationApplyConfiguration> WithCreationTimestamp⁔(/*this*/ ж<PriorityLevelConfigurationApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.CreationTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PriorityLevelConfigurationApplyConfiguration> WithDeletionTimestamp⁔(/*this*/ ж<PriorityLevelConfigurationApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PriorityLevelConfigurationApplyConfiguration> WithDeletionGracePeriodSeconds⁔(/*this*/ ж<PriorityLevelConfigurationApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionGracePeriodSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PriorityLevelConfigurationApplyConfiguration> WithLabels⁔(/*this*/ ж<PriorityLevelConfigurationApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<PriorityLevelConfigurationApplyConfiguration> WithAnnotations⁔(/*this*/ ж<PriorityLevelConfigurationApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<PriorityLevelConfigurationApplyConfiguration> WithOwnerReferences⁔(/*this*/ ж<PriorityLevelConfigurationApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) {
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

internal static ж<PriorityLevelConfigurationApplyConfiguration> WithFinalizers⁔(/*this*/ ж<PriorityLevelConfigurationApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    b.ensureObjectMetaApplyConfigurationExists();
    foreach (var i in range(len(values))) {
        b.ObjectMetaApplyConfiguration.Finalizers = append(b.ObjectMetaApplyConfiguration.Finalizers, values[i]);
    }
    return Ꮡb;
}

internal static void ensureObjectMetaApplyConfigurationExists⁔(/*this*/ ref PriorityLevelConfigurationApplyConfiguration b) {
    if (b.ObjectMetaApplyConfiguration == nil) {
        b.ObjectMetaApplyConfiguration = Ꮡ(new v1.ObjectMetaApplyConfiguration());
    }
}

internal static ж<PriorityLevelConfigurationApplyConfiguration> WithSpec⁔(/*this*/ ж<PriorityLevelConfigurationApplyConfiguration> Ꮡb, ж<PriorityLevelConfigurationSpecApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Spec = value;
    return Ꮡb;
}

internal static ж<PriorityLevelConfigurationApplyConfiguration> WithStatus⁔(/*this*/ ж<PriorityLevelConfigurationApplyConfiguration> Ꮡb, ж<PriorityLevelConfigurationStatusApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Status = value;
    return Ꮡb;
}

internal static ж<@string> GetKind⁔(/*this*/ ref PriorityLevelConfigurationApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.Kind;
}

internal static ж<@string> GetAPIVersion⁔(/*this*/ ref PriorityLevelConfigurationApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.APIVersion;
}

internal static ж<@string> GetName⁔(/*this*/ ref PriorityLevelConfigurationApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Name;
}

internal static ж<@string> GetNamespace⁔(/*this*/ ref PriorityLevelConfigurationApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Namespace;
}

} // end v1beta1_package
