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

partial struct ResourcePoolStatusRequestSpecApplyConfiguration {
    public ж<@string> Driver; /*`json:"driver,omitempty"`*/
    public ж<@string> PoolName; /*`json:"poolName,omitempty"`*/
    public ж<int32> Limit; /*`json:"limit,omitempty"`*/
    public ж<@string> DefaultPartitionTypeAttribute; /*`json:"defaultPartitionTypeAttribute,omitempty"`*/
}

public static ж<ResourcePoolStatusRequestSpecApplyConfiguration> ResourcePoolStatusRequestSpec() {
    return Ꮡ(new ResourcePoolStatusRequestSpecApplyConfiguration());
}

internal static ж<ResourcePoolStatusRequestSpecApplyConfiguration> WithDriver⁔(/*this*/ ж<ResourcePoolStatusRequestSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Driver = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourcePoolStatusRequestSpecApplyConfiguration> WithPoolName⁔(/*this*/ ж<ResourcePoolStatusRequestSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PoolName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourcePoolStatusRequestSpecApplyConfiguration> WithLimit⁔(/*this*/ ж<ResourcePoolStatusRequestSpecApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Limit = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourcePoolStatusRequestSpecApplyConfiguration> WithDefaultPartitionTypeAttribute⁔(/*this*/ ж<ResourcePoolStatusRequestSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.DefaultPartitionTypeAttribute = Ꮡvalue;
    return Ꮡb;
}

} // end v1alpha3_package
