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

using types = global::go.k8s.io.apimachinery.pkg.types_package;

partial class v1_package {

partial struct OwnerReferenceApplyConfiguration {
    public ж<@string> APIVersion; /*`json:"apiVersion,omitempty"`*/
    public ж<@string> Kind; /*`json:"kind,omitempty"`*/
    public ж<@string> Name; /*`json:"name,omitempty"`*/
    public ж<types.UID> UID; /*`json:"uid,omitempty"`*/
    public ж<bool> Controller; /*`json:"controller,omitempty"`*/
    public ж<bool> BlockOwnerDeletion; /*`json:"blockOwnerDeletion,omitempty"`*/
}

public static ж<OwnerReferenceApplyConfiguration> OwnerReference() {
    return Ꮡ(new OwnerReferenceApplyConfiguration());
}

internal static ж<OwnerReferenceApplyConfiguration> WithAPIVersion⁔(/*this*/ ж<OwnerReferenceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.APIVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<OwnerReferenceApplyConfiguration> WithKind⁔(/*this*/ ж<OwnerReferenceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Kind = Ꮡvalue;
    return Ꮡb;
}

internal static ж<OwnerReferenceApplyConfiguration> WithName⁔(/*this*/ ж<OwnerReferenceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<OwnerReferenceApplyConfiguration> WithUID⁔(/*this*/ ж<OwnerReferenceApplyConfiguration> Ꮡb, types.UID valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.UID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<OwnerReferenceApplyConfiguration> WithController⁔(/*this*/ ж<OwnerReferenceApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Controller = Ꮡvalue;
    return Ꮡb;
}

internal static ж<OwnerReferenceApplyConfiguration> WithBlockOwnerDeletion⁔(/*this*/ ж<OwnerReferenceApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.BlockOwnerDeletion = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
