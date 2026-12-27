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

using resourcev1beta1 = global::go.k8s.io.api.resource.v1beta1_package;
using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;
using v1beta1 = global::go.k8s.io.api.resource.v1beta1_package;

partial class v1beta1_package {

partial struct CapacityRequirementsApplyConfiguration {
    public map<resourcev1beta1.QualifiedName, resource.Quantity> Requests; /*`json:"requests,omitempty"`*/
}

public static ж<CapacityRequirementsApplyConfiguration> CapacityRequirements() {
    return Ꮡ(new CapacityRequirementsApplyConfiguration());
}

internal static ж<CapacityRequirementsApplyConfiguration> WithRequests⁔(/*this*/ ж<CapacityRequirementsApplyConfiguration> Ꮡb, map<resourcev1beta1.QualifiedName, resource.Quantity> entries) {
    ref var b = ref Ꮡb.DerefOrNull();

    if (b.Requests == nil && len(entries) > 0) {
        b.Requests = new map<resourcev1beta1.QualifiedName, resource.Quantity>(len(entries));
    }
    foreach (var (k, v) in entries) {
        b.Requests[k] = v;
    }
    return Ꮡb;
}

} // end v1beta1_package
