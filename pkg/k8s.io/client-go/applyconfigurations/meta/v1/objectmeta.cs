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

namespace go.k8s.io.client_go.applyconfigurations.meta;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжOwnerReferenceApplyConfiguration = variadic<ж<v1_package.OwnerReferenceApplyConfiguration>>;

partial class v1_package {

partial struct ObjectMetaApplyConfiguration {
    public ж<@string> Name; /*`json:"name,omitempty"`*/
    public ж<@string> GenerateName; /*`json:"generateName,omitempty"`*/
    public ж<@string> Namespace; /*`json:"namespace,omitempty"`*/
    public ж<types.UID> UID; /*`json:"uid,omitempty"`*/
    public ж<@string> ResourceVersion; /*`json:"resourceVersion,omitempty"`*/
    public ж<int64> Generation; /*`json:"generation,omitempty"`*/
    public ж<metav1.Time> CreationTimestamp; /*`json:"creationTimestamp,omitempty"`*/
    public ж<metav1.Time> DeletionTimestamp; /*`json:"deletionTimestamp,omitempty"`*/
    public ж<int64> DeletionGracePeriodSeconds; /*`json:"deletionGracePeriodSeconds,omitempty"`*/
    public map<@string, @string> Labels; /*`json:"labels,omitempty"`*/
    public map<@string, @string> Annotations; /*`json:"annotations,omitempty"`*/
    public slice<OwnerReferenceApplyConfiguration> OwnerReferences; /*`json:"ownerReferences,omitempty"`*/
    public slice<@string> Finalizers; /*`json:"finalizers,omitempty"`*/
}

public static ж<ObjectMetaApplyConfiguration> ObjectMeta() {
    return Ꮡ(new ObjectMetaApplyConfiguration());
}

internal static ж<ObjectMetaApplyConfiguration> WithName⁔(/*this*/ ж<ObjectMetaApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ObjectMetaApplyConfiguration> WithGenerateName⁔(/*this*/ ж<ObjectMetaApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.GenerateName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ObjectMetaApplyConfiguration> WithNamespace⁔(/*this*/ ж<ObjectMetaApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Namespace = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ObjectMetaApplyConfiguration> WithUID⁔(/*this*/ ж<ObjectMetaApplyConfiguration> Ꮡb, types.UID valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.UID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ObjectMetaApplyConfiguration> WithResourceVersion⁔(/*this*/ ж<ObjectMetaApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ResourceVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ObjectMetaApplyConfiguration> WithGeneration⁔(/*this*/ ж<ObjectMetaApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Generation = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ObjectMetaApplyConfiguration> WithCreationTimestamp⁔(/*this*/ ж<ObjectMetaApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.CreationTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ObjectMetaApplyConfiguration> WithDeletionTimestamp⁔(/*this*/ ж<ObjectMetaApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.DeletionTimestamp = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ObjectMetaApplyConfiguration> WithDeletionGracePeriodSeconds⁔(/*this*/ ж<ObjectMetaApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.DeletionGracePeriodSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ObjectMetaApplyConfiguration> WithLabels⁔(/*this*/ ж<ObjectMetaApplyConfiguration> Ꮡb, map<@string, @string> entries) {
    ref var b = ref Ꮡb.DerefOrNull();

    if (b.Labels == nil && len(entries) > 0) {
        b.Labels = new map<@string, @string>(len(entries));
    }
    foreach (var (k, v) in entries) {
        b.Labels[k] = v;
    }
    return Ꮡb;
}

internal static ж<ObjectMetaApplyConfiguration> WithAnnotations⁔(/*this*/ ж<ObjectMetaApplyConfiguration> Ꮡb, map<@string, @string> entries) {
    ref var b = ref Ꮡb.DerefOrNull();

    if (b.Annotations == nil && len(entries) > 0) {
        b.Annotations = new map<@string, @string>(len(entries));
    }
    foreach (var (k, v) in entries) {
        b.Annotations[k] = v;
    }
    return Ꮡb;
}

internal static ж<ObjectMetaApplyConfiguration> WithOwnerReferences⁔(/*this*/ ж<ObjectMetaApplyConfiguration> Ꮡb, params ꓸꓸꓸжOwnerReferenceApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithOwnerReferences");
        }
        b.OwnerReferences = append(b.OwnerReferences, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<ObjectMetaApplyConfiguration> WithFinalizers⁔(/*this*/ ж<ObjectMetaApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.Finalizers = append(b.Finalizers, values[i]);
    }
    return Ꮡb;
}

internal static ж<@string> GetName⁔(/*this*/ ref ObjectMetaApplyConfiguration b) {
    return b.Name;
}

internal static ж<@string> GetNamespace⁔(/*this*/ ref ObjectMetaApplyConfiguration b) {
    return b.Namespace;
}

} // end v1_package
