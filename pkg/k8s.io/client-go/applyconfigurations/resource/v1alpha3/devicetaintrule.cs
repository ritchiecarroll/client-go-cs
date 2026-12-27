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

namespace go.k8s.io.client_go.applyconfigurations.resource;

using resourcev1alpha3 = global::go.k8s.io.api.resource.v1alpha3_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using managedfields = global::go.k8s.io.apimachinery.pkg.util.managedfields_package;
using @internal = global::go.k8s.io.client_go.applyconfigurations.internal_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using sigs.k8s.io.structured_merge_diff.v6;
using typed = sigs.k8s.io.structured_merge_diff.v6.typed_package;
using v1alpha3 = global::go.k8s.io.api.resource.v1alpha3_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.OwnerReferenceApplyConfiguration>>;

partial class v1alpha3_package {

partial struct DeviceTaintRuleApplyConfiguration {
    /*embed*/ public global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.TypeMetaApplyConfiguration TypeMetaApplyConfiguration; /*`json:""`*/
    /*embed*/ public ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ObjectMetaApplyConfiguration> ObjectMetaApplyConfiguration; /*`json:"metadata,omitempty"`*/
    public ж<DeviceTaintRuleSpecApplyConfiguration> Spec; /*`json:"spec,omitempty"`*/
    public ж<DeviceTaintRuleStatusApplyConfiguration> Status; /*`json:"status,omitempty"`*/
}

public static ж<DeviceTaintRuleApplyConfiguration> DeviceTaintRule(@string name) {
    var b = Ꮡ(new DeviceTaintRuleApplyConfiguration());
    b.WithName(name);
    b.WithKind("DeviceTaintRule");
    b.WithAPIVersion("resource.k8s.io/v1alpha3");
    return b;
}

public static (ж<DeviceTaintRuleApplyConfiguration>, error) ExtractDeviceTaintRuleFrom(ж<resourcev1alpha3.DeviceTaintRule> ᏑdeviceTaintRule, @string fieldManager, @string subresource) {
    ref var deviceTaintRule = ref ᏑdeviceTaintRule.DerefOrNull();

    var b = Ꮡ(new DeviceTaintRuleApplyConfiguration());
    var err = managedfields.ExtractInto(new resourcev1alpha3.DeviceTaintRuleжObject(ᏑdeviceTaintRule), @internal.Parser().Type("io.k8s.api.resource.v1alpha3.DeviceTaintRule"), fieldManager, b.OrTypedNil(), subresource);
    if (err != nil) {
        return (default, err);
    }
    b.WithName(deviceTaintRule.Name);

    b.WithKind("DeviceTaintRule");
    b.WithAPIVersion("resource.k8s.io/v1alpha3");
    return (b, default);
}

public static (ж<DeviceTaintRuleApplyConfiguration>, error) ExtractDeviceTaintRule(ж<resourcev1alpha3.DeviceTaintRule> deviceTaintRule, @string fieldManager) {
    return ExtractDeviceTaintRuleFrom(deviceTaintRule, fieldManager, "");
}

public static (ж<DeviceTaintRuleApplyConfiguration>, error) ExtractDeviceTaintRuleStatus(ж<resourcev1alpha3.DeviceTaintRule> deviceTaintRule, @string fieldManager) {
    return ExtractDeviceTaintRuleFrom(deviceTaintRule, fieldManager, "status");
}

internal static void IsApplyConfiguration⁔(/*this*/ DeviceTaintRuleApplyConfiguration b) { }

internal static ж<DeviceTaintRuleApplyConfiguration> WithKind⁔(/*this*/ ж<DeviceTaintRuleApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.Kind = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeviceTaintRuleApplyConfiguration> WithAPIVersion⁔(/*this*/ ж<DeviceTaintRuleApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TypeMetaApplyConfiguration.APIVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeviceTaintRuleApplyConfiguration> WithName⁔(/*this*/ ж<DeviceTaintRuleApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeviceTaintRuleApplyConfiguration> WithGenerateName⁔(/*this*/ ж<DeviceTaintRuleApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.GenerateName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeviceTaintRuleApplyConfiguration> WithNamespace⁔(/*this*/ ж<DeviceTaintRuleApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Namespace = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeviceTaintRuleApplyConfiguration> WithUID⁔(/*this*/ ж<DeviceTaintRuleApplyConfiguration> Ꮡb, types.UID valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.UID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeviceTaintRuleApplyConfiguration> WithResourceVersion⁔(/*this*/ ж<DeviceTaintRuleApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.ResourceVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeviceTaintRuleApplyConfiguration> WithGeneration⁔(/*this*/ ж<DeviceTaintRuleApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.Generation = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeviceTaintRuleApplyConfiguration> WithCreationTimestamp⁔(/*this*/ ж<DeviceTaintRuleApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.CreationTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeviceTaintRuleApplyConfiguration> WithDeletionTimestamp⁔(/*this*/ ж<DeviceTaintRuleApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeviceTaintRuleApplyConfiguration> WithDeletionGracePeriodSeconds⁔(/*this*/ ж<DeviceTaintRuleApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ensureObjectMetaApplyConfigurationExists();
    b.ObjectMetaApplyConfiguration.DeletionGracePeriodSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeviceTaintRuleApplyConfiguration> WithLabels⁔(/*this*/ ж<DeviceTaintRuleApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<DeviceTaintRuleApplyConfiguration> WithAnnotations⁔(/*this*/ ж<DeviceTaintRuleApplyConfiguration> Ꮡb, map<@string, @string> entries) {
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

internal static ж<DeviceTaintRuleApplyConfiguration> WithOwnerReferences⁔(/*this*/ ж<DeviceTaintRuleApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸOwnerReferenceApplyConfiguration valuesʗp) {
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

internal static ж<DeviceTaintRuleApplyConfiguration> WithFinalizers⁔(/*this*/ ж<DeviceTaintRuleApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    b.ensureObjectMetaApplyConfigurationExists();
    foreach (var i in range(len(values))) {
        b.ObjectMetaApplyConfiguration.Finalizers = append(b.ObjectMetaApplyConfiguration.Finalizers, values[i]);
    }
    return Ꮡb;
}

internal static void ensureObjectMetaApplyConfigurationExists⁔(/*this*/ ref DeviceTaintRuleApplyConfiguration b) {
    if (b.ObjectMetaApplyConfiguration == nil) {
        b.ObjectMetaApplyConfiguration = Ꮡ(new v1.ObjectMetaApplyConfiguration());
    }
}

internal static ж<DeviceTaintRuleApplyConfiguration> WithSpec⁔(/*this*/ ж<DeviceTaintRuleApplyConfiguration> Ꮡb, ж<DeviceTaintRuleSpecApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Spec = value;
    return Ꮡb;
}

internal static ж<DeviceTaintRuleApplyConfiguration> WithStatus⁔(/*this*/ ж<DeviceTaintRuleApplyConfiguration> Ꮡb, ж<DeviceTaintRuleStatusApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Status = value;
    return Ꮡb;
}

internal static ж<@string> GetKind⁔(/*this*/ ref DeviceTaintRuleApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.Kind;
}

internal static ж<@string> GetAPIVersion⁔(/*this*/ ref DeviceTaintRuleApplyConfiguration b) {
    return b.TypeMetaApplyConfiguration.APIVersion;
}

internal static ж<@string> GetName⁔(/*this*/ ref DeviceTaintRuleApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Name;
}

internal static ж<@string> GetNamespace⁔(/*this*/ ref DeviceTaintRuleApplyConfiguration b) {
    b.ensureObjectMetaApplyConfigurationExists();
    return b.ObjectMetaApplyConfiguration.Namespace;
}

} // end v1alpha3_package
