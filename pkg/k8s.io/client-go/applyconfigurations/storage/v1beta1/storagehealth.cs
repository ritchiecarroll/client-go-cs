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

namespace go.k8s.io.client_go.applyconfigurations.storage;

using ꓸꓸꓸжStorageHealthConditionApplyConfiguration = variadic<ж<v1beta1_package.StorageHealthConditionApplyConfiguration>>;

partial class v1beta1_package {

partial struct StorageHealthApplyConfiguration {
    public ж<@string> Name; /*`json:"name,omitempty"`*/
    public slice<StorageHealthConditionApplyConfiguration> HealthConditions; /*`json:"healthConditions,omitempty"`*/
}

public static ж<StorageHealthApplyConfiguration> StorageHealth() {
    return Ꮡ(new StorageHealthApplyConfiguration());
}

internal static ж<StorageHealthApplyConfiguration> WithName⁔(/*this*/ ж<StorageHealthApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageHealthApplyConfiguration> WithHealthConditions⁔(/*this*/ ж<StorageHealthApplyConfiguration> Ꮡb, params ꓸꓸꓸжStorageHealthConditionApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithHealthConditions");
        }
        b.HealthConditions = append(b.HealthConditions, values[i].Value);
    }
    return Ꮡb;
}

} // end v1beta1_package
