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

partial class v1alpha3_package {

partial struct PartitionTypeStatusApplyConfiguration {
    public ж<@string> Attribute; /*`json:"attribute,omitempty"`*/
    public ж<@string> Type; /*`json:"type,omitempty"`*/
    public ж<int32> Total; /*`json:"total,omitempty"`*/
    public ж<int32> Allocatable; /*`json:"allocatable,omitempty"`*/
}

public static ж<PartitionTypeStatusApplyConfiguration> PartitionTypeStatus() {
    return Ꮡ(new PartitionTypeStatusApplyConfiguration());
}

internal static ж<PartitionTypeStatusApplyConfiguration> WithAttribute⁔(/*this*/ ж<PartitionTypeStatusApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Attribute = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PartitionTypeStatusApplyConfiguration> WithType⁔(/*this*/ ж<PartitionTypeStatusApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Type = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PartitionTypeStatusApplyConfiguration> WithTotal⁔(/*this*/ ж<PartitionTypeStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Total = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PartitionTypeStatusApplyConfiguration> WithAllocatable⁔(/*this*/ ж<PartitionTypeStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Allocatable = Ꮡvalue;
    return Ꮡb;
}

} // end v1alpha3_package
