/*
Copyright 2024 The Kubernetes Authors.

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

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1beta1_package {

partial struct StorageVersionMigration {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public StorageVersionMigrationSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
    public StorageVersionMigrationStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct StorageVersionMigrationSpec {
    public metav1.GroupResource Resource; /*`json:"resource" protobuf:"bytes,1,opt,name=resource"`*/
}

partial struct MigrationConditionType /*@string*/;

public static readonly MigrationConditionType MigrationRunning = "Running"u8;
public static readonly MigrationConditionType MigrationSucceeded = "Succeeded"u8;
public static readonly MigrationConditionType MigrationFailed = "Failed"u8;

partial struct StorageVersionMigrationStatus {
    public slice<metav1.Condition> Conditions; /*`json:"conditions,omitempty" patchStrategy:"merge" patchMergeKey:"type" protobuf:"bytes,1,rep,name=conditions"`*/
    public @string ResourceVersion; /*`json:"resourceVersion,omitempty" protobuf:"bytes,2,opt,name=resourceVersion"`*/
}

partial struct StorageVersionMigrationList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<StorageVersionMigration> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

} // end v1beta1_package
