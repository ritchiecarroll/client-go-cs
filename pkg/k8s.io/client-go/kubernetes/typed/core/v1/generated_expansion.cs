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

global using ComponentStatusExpansion = object;
global using ConfigMapExpansion = object;
global using EndpointsExpansion = object;
global using LimitRangeExpansion = object;
global using PersistentVolumeExpansion = object;
global using PersistentVolumeClaimExpansion = object;
global using PodTemplateExpansion = object;
global using ReplicationControllerExpansion = object;
global using ResourceQuotaExpansion = object;
global using SecretExpansion = object;
global using ServiceAccountExpansion = object;

namespace go.k8s.io.client_go.kubernetes.typed.core;

partial class v1_package {

} // end v1_package
