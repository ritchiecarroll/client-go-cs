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

namespace go.k8s.io.api.coordination;

partial class v1_package {

internal static map<@string, @string> map_Lease = new map<@string, @string>{
    [""] = "Lease defines a lease concept.",
    ["metadata"] = "metadata is the standard object metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["spec"] = "spec contains the specification of the Lease. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#spec-and-status"
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ Lease _) {
    return map_Lease;
}

internal static map<@string, @string> map_LeaseList = new map<@string, @string>{
    [""] = "LeaseList is a list of Lease objects.",
    ["metadata"] = "Standard list metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["items"] = "items is a list of schema objects."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ LeaseList _) {
    return map_LeaseList;
}

[GoLazy] partial class lazyᴛmap_LeaseSpec { internal static map<@string, @string> map_LeaseSpec = new map<@string, @string>{
    [""] = "LeaseSpec is a specification of a Lease.",
    ["holderIdentity"] = "holderIdentity contains the identity of the holder of a current lease. If Coordinated Leader Election is used, the holder identity must be equal to the elected LeaseCandidate.metadata.name field.",
    ["leaseDurationSeconds"] = "leaseDurationSeconds is a duration that candidates for a lease need to wait to force acquire it. This is measured against the time of last observed renewTime.",
    ["acquireTime"] = "acquireTime is a time when the current lease was acquired.",
    ["renewTime"] = "renewTime is a time when the current holder of a lease has last updated the lease.",
    ["leaseTransitions"] = "leaseTransitions is the number of transitions of a lease between holders.",
    ["strategy"] = "strategy indicates the strategy for picking the leader for coordinated leader election. If the field is not specified, there is no active coordination for this lease. (Alpha) Using this field requires the CoordinatedLeaderElection feature gate to be enabled.",
    ["preferredHolder"] = "preferredHolder signals to a lease holder that the lease has a more optimal holder and should be given up. This field can only be set if Strategy is also set."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ LeaseSpec _) {
    return map_LeaseSpec;
}

} // end v1_package
