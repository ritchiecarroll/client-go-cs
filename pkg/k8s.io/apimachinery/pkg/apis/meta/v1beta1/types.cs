/*
Copyright 2017 The Kubernetes Authors.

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

global using Table = go.k8s.io.apimachinery.pkg.apis.meta.v1_package.Table;
global using TableColumnDefinition = go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TableColumnDefinition;
global using TableRow = go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TableRow;
global using TableRowCondition = go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TableRowCondition;
global using RowConditionType = go.k8s.io.apimachinery.pkg.apis.meta.v1_package.RowConditionType;
global using ConditionStatus = go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ConditionStatus;
global using IncludeObjectPolicy = go.k8s.io.apimachinery.pkg.apis.meta.v1_package.IncludeObjectPolicy;
global using TableOptions = go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TableOptions;
global using PartialObjectMetadata = go.k8s.io.apimachinery.pkg.apis.meta.v1_package.PartialObjectMetadata;

namespace go.k8s.io.apimachinery.pkg.apis.meta;

using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1beta1_package {

partial struct PartialObjectMetadataList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,2,opt,name=metadata"`*/
    public slice<v1.PartialObjectMetadata> Items; /*`json:"items" protobuf:"bytes,1,rep,name=items"`*/
}

public static readonly v1.RowConditionType RowCompleted = "Completed"u8;
public static readonly v1.ConditionStatus ConditionTrue = "True"u8;
public static readonly v1.ConditionStatus ConditionFalse = "False"u8;
public static readonly v1.ConditionStatus ConditionUnknown = "Unknown"u8;
public static readonly v1.IncludeObjectPolicy IncludeNone = "None"u8;
public static readonly v1.IncludeObjectPolicy IncludeMetadata = "Metadata"u8;
public static readonly v1.IncludeObjectPolicy IncludeObject = "Object"u8;

} // end v1beta1_package
