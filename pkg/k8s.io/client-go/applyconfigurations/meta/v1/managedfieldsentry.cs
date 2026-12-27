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
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1_package {

partial struct ManagedFieldsEntryApplyConfiguration {
    public ж<@string> Manager; /*`json:"manager,omitempty"`*/
    public ж<metav1.ManagedFieldsOperationType> Operation; /*`json:"operation,omitempty"`*/
    public ж<@string> APIVersion; /*`json:"apiVersion,omitempty"`*/
    public ж<metav1.Time> Time; /*`json:"time,omitempty"`*/
    public ж<@string> FieldsType; /*`json:"fieldsType,omitempty"`*/
    public ж<metav1.FieldsV1> FieldsV1; /*`json:"fieldsV1,omitempty"`*/
    public ж<@string> Subresource; /*`json:"subresource,omitempty"`*/
}

public static ж<ManagedFieldsEntryApplyConfiguration> ManagedFieldsEntry() {
    return Ꮡ(new ManagedFieldsEntryApplyConfiguration());
}

internal static ж<ManagedFieldsEntryApplyConfiguration> WithManager⁔(/*this*/ ж<ManagedFieldsEntryApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Manager = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ManagedFieldsEntryApplyConfiguration> WithOperation⁔(/*this*/ ж<ManagedFieldsEntryApplyConfiguration> Ꮡb, metav1.ManagedFieldsOperationType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Operation = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ManagedFieldsEntryApplyConfiguration> WithAPIVersion⁔(/*this*/ ж<ManagedFieldsEntryApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.APIVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ManagedFieldsEntryApplyConfiguration> WithTime⁔(/*this*/ ж<ManagedFieldsEntryApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Time = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ManagedFieldsEntryApplyConfiguration> WithFieldsType⁔(/*this*/ ж<ManagedFieldsEntryApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.FieldsType = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ManagedFieldsEntryApplyConfiguration> WithFieldsV1⁔(/*this*/ ж<ManagedFieldsEntryApplyConfiguration> Ꮡb, metav1.FieldsV1 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.FieldsV1 = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ManagedFieldsEntryApplyConfiguration> WithSubresource⁔(/*this*/ ж<ManagedFieldsEntryApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Subresource = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
