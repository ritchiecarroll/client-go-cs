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

namespace go.k8s.io.client_go.applyconfigurations.storagemigration;

using metav1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;

partial class v1_package {

partial struct StorageVersionMigrationSpecApplyConfiguration {
    public ж<metav1.GroupResourceApplyConfiguration> Resource; /*`json:"resource,omitempty"`*/
}

public static ж<StorageVersionMigrationSpecApplyConfiguration> StorageVersionMigrationSpec() {
    return Ꮡ(new StorageVersionMigrationSpecApplyConfiguration());
}

internal static ж<StorageVersionMigrationSpecApplyConfiguration> WithResource⁔(/*this*/ ж<StorageVersionMigrationSpecApplyConfiguration> Ꮡb, ж<metav1.GroupResourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Resource = value;
    return Ꮡb;
}

} // end v1_package
