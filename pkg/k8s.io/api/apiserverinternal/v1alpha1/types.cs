/*
Copyright 2019 The Kubernetes Authors.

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

namespace go.k8s.io.api.apiserverinternal;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1alpha1_package {

partial struct StorageVersion {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public StorageVersionSpec Spec; /*`json:"spec" protobuf:"bytes,2,opt,name=spec"`*/
    public StorageVersionStatus Status; /*`json:"status" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct StorageVersionSpec {
}

partial struct StorageVersionStatus {
    public slice<ServerStorageVersion> StorageVersions; /*`json:"storageVersions,omitempty" protobuf:"bytes,1,opt,name=storageVersions"`*/
    public ж<@string> CommonEncodingVersion; /*`json:"commonEncodingVersion,omitempty" protobuf:"bytes,2,opt,name=commonEncodingVersion"`*/
    public slice<StorageVersionCondition> Conditions; /*`json:"conditions,omitempty" protobuf:"bytes,3,opt,name=conditions"`*/
}

partial struct ServerStorageVersion {
    public @string APIServerID; /*`json:"apiServerID,omitempty" protobuf:"bytes,1,opt,name=apiServerID"`*/
    public @string EncodingVersion; /*`json:"encodingVersion,omitempty" protobuf:"bytes,2,opt,name=encodingVersion"`*/
    public slice<@string> DecodableVersions; /*`json:"decodableVersions,omitempty" protobuf:"bytes,3,opt,name=decodableVersions"`*/
    public slice<@string> ServedVersions; /*`json:"servedVersions,omitempty" protobuf:"bytes,4,opt,name=servedVersions"`*/
}

partial struct StorageVersionConditionType /*@string*/;

public static readonly StorageVersionConditionType AllEncodingVersionsEqual = "AllEncodingVersionsEqual"u8;

partial struct ConditionStatus /*@string*/;

public static readonly ConditionStatus ConditionTrue = "True"u8;
public static readonly ConditionStatus ConditionFalse = "False"u8;
public static readonly ConditionStatus ConditionUnknown = "Unknown"u8;

partial struct StorageVersionCondition {
    public StorageVersionConditionType Type; /*`json:"type" protobuf:"bytes,1,opt,name=type"`*/
    public ConditionStatus Status; /*`json:"status" protobuf:"bytes,2,opt,name=status"`*/
    public int64 ObservedGeneration; /*`json:"observedGeneration,omitempty" protobuf:"varint,3,opt,name=observedGeneration"`*/
    public metav1.Time LastTransitionTime; /*`json:"lastTransitionTime,omitempty" protobuf:"bytes,4,opt,name=lastTransitionTime"`*/
    public @string Reason; /*`json:"reason" protobuf:"bytes,5,opt,name=reason"`*/
    public @string Message; /*`json:"message,omitempty" protobuf:"bytes,6,opt,name=message"`*/
}

partial struct StorageVersionList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<StorageVersion> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

} // end v1alpha1_package
