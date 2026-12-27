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

namespace go.k8s.io.api.storagemigration;

partial class v1beta1_package {

internal static map<@string, @string> map_StorageVersionMigration = new map<@string, @string>{
    [""] = "StorageVersionMigration represents a migration of stored data to the latest storage version.",
    ["metadata"] = "Standard object metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["spec"] = "Specification of the migration.",
    ["status"] = "Status of the migration."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ StorageVersionMigration _) {
    return map_StorageVersionMigration;
}

internal static map<@string, @string> map_StorageVersionMigrationList = new map<@string, @string>{
    [""] = "StorageVersionMigrationList is a collection of storage version migrations.",
    ["metadata"] = "Standard list metadata More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["items"] = "Items is the list of StorageVersionMigration"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ StorageVersionMigrationList _) {
    return map_StorageVersionMigrationList;
}

internal static map<@string, @string> map_StorageVersionMigrationSpec = new map<@string, @string>{
    [""] = "Spec of the storage version migration.",
    ["resource"] = "The resource that is being migrated. The migrator sends requests to the endpoint serving the resource. Immutable."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ StorageVersionMigrationSpec _) {
    return map_StorageVersionMigrationSpec;
}

internal static map<@string, @string> map_StorageVersionMigrationStatus = new map<@string, @string>{
    [""] = "Status of the storage version migration.",
    ["conditions"] = "The latest available observations of the migration's current state.",
    ["resourceVersion"] = "ResourceVersion to compare with the GC cache for performing the migration. This is the current resource version of given group, version and resource when kube-controller-manager first observes this StorageVersionMigration resource."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ StorageVersionMigrationStatus _) {
    return map_StorageVersionMigrationStatus;
}

} // end v1beta1_package
