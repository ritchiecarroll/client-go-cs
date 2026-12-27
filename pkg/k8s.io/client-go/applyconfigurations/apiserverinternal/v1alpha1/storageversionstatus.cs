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

namespace go.k8s.io.client_go.applyconfigurations.apiserverinternal;

using ꓸꓸꓸжServerStorageVersionApplyConfiguration = variadic<ж<v1alpha1_package.ServerStorageVersionApplyConfiguration>>;
using ꓸꓸꓸжStorageVersionConditionApplyConfiguration = variadic<ж<v1alpha1_package.StorageVersionConditionApplyConfiguration>>;

partial class v1alpha1_package {

partial struct StorageVersionStatusApplyConfiguration {
    public slice<ServerStorageVersionApplyConfiguration> StorageVersions; /*`json:"storageVersions,omitempty"`*/
    public ж<@string> CommonEncodingVersion; /*`json:"commonEncodingVersion,omitempty"`*/
    public slice<StorageVersionConditionApplyConfiguration> Conditions; /*`json:"conditions,omitempty"`*/
}

public static ж<StorageVersionStatusApplyConfiguration> StorageVersionStatus() {
    return Ꮡ(new StorageVersionStatusApplyConfiguration());
}

internal static ж<StorageVersionStatusApplyConfiguration> WithStorageVersions⁔(/*this*/ ж<StorageVersionStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжServerStorageVersionApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithStorageVersions");
        }
        b.StorageVersions = append(b.StorageVersions, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<StorageVersionStatusApplyConfiguration> WithCommonEncodingVersion⁔(/*this*/ ж<StorageVersionStatusApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.CommonEncodingVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageVersionStatusApplyConfiguration> WithConditions⁔(/*this*/ ж<StorageVersionStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжStorageVersionConditionApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithConditions");
        }
        b.Conditions = append(b.Conditions, values[i].Value);
    }
    return Ꮡb;
}

} // end v1alpha1_package
