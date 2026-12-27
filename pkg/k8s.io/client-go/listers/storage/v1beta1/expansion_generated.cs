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

global using CSIDriverListerExpansion = object;
global using CSINodeListerExpansion = object;
global using CSIStorageCapacityListerExpansion = object;
global using CSIStorageCapacityNamespaceListerExpansion = object;
global using StorageClassListerExpansion = object;
global using VolumeAttachmentListerExpansion = object;
global using VolumeAttributesClassListerExpansion = object;

namespace go.k8s.io.client_go.listers.storage;

partial class v1beta1_package {

} // end v1beta1_package
