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

namespace go.k8s.io.client_go.applyconfigurations.coordination;

using coordinationv1 = global::go.k8s.io.api.coordination.v1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1alpha2_package {

partial struct LeaseCandidateSpecApplyConfiguration {
    public ж<@string> LeaseName; /*`json:"leaseName,omitempty"`*/
    public ж<v1.MicroTime> PingTime; /*`json:"pingTime,omitempty"`*/
    public ж<v1.MicroTime> RenewTime; /*`json:"renewTime,omitempty"`*/
    public ж<@string> BinaryVersion; /*`json:"binaryVersion,omitempty"`*/
    public ж<@string> EmulationVersion; /*`json:"emulationVersion,omitempty"`*/
    public ж<coordinationv1.CoordinatedLeaseStrategy> Strategy; /*`json:"strategy,omitempty"`*/
}

public static ж<LeaseCandidateSpecApplyConfiguration> LeaseCandidateSpec() {
    return Ꮡ(new LeaseCandidateSpecApplyConfiguration());
}

internal static ж<LeaseCandidateSpecApplyConfiguration> WithLeaseName⁔(/*this*/ ж<LeaseCandidateSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.LeaseName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<LeaseCandidateSpecApplyConfiguration> WithPingTime⁔(/*this*/ ж<LeaseCandidateSpecApplyConfiguration> Ꮡb, v1.MicroTime valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PingTime = Ꮡvalue;
    return Ꮡb;
}

internal static ж<LeaseCandidateSpecApplyConfiguration> WithRenewTime⁔(/*this*/ ж<LeaseCandidateSpecApplyConfiguration> Ꮡb, v1.MicroTime valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.RenewTime = Ꮡvalue;
    return Ꮡb;
}

internal static ж<LeaseCandidateSpecApplyConfiguration> WithBinaryVersion⁔(/*this*/ ж<LeaseCandidateSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.BinaryVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<LeaseCandidateSpecApplyConfiguration> WithEmulationVersion⁔(/*this*/ ж<LeaseCandidateSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.EmulationVersion = Ꮡvalue;
    return Ꮡb;
}

internal static ж<LeaseCandidateSpecApplyConfiguration> WithStrategy⁔(/*this*/ ж<LeaseCandidateSpecApplyConfiguration> Ꮡb, coordinationv1.CoordinatedLeaseStrategy valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Strategy = Ꮡvalue;
    return Ꮡb;
}

} // end v1alpha2_package
