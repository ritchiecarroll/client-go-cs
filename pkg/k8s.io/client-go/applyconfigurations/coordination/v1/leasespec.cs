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
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1_package {

partial struct LeaseSpecApplyConfiguration {
    public ж<@string> HolderIdentity; /*`json:"holderIdentity,omitempty"`*/
    public ж<int32> LeaseDurationSeconds; /*`json:"leaseDurationSeconds,omitempty"`*/
    public ж<metav1.MicroTime> AcquireTime; /*`json:"acquireTime,omitempty"`*/
    public ж<metav1.MicroTime> RenewTime; /*`json:"renewTime,omitempty"`*/
    public ж<int32> LeaseTransitions; /*`json:"leaseTransitions,omitempty"`*/
    public ж<coordinationv1.CoordinatedLeaseStrategy> Strategy; /*`json:"strategy,omitempty"`*/
    public ж<@string> PreferredHolder; /*`json:"preferredHolder,omitempty"`*/
}

public static ж<LeaseSpecApplyConfiguration> LeaseSpec() {
    return Ꮡ(new LeaseSpecApplyConfiguration());
}

internal static ж<LeaseSpecApplyConfiguration> WithHolderIdentity⁔(/*this*/ ж<LeaseSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.HolderIdentity = Ꮡvalue;
    return Ꮡb;
}

internal static ж<LeaseSpecApplyConfiguration> WithLeaseDurationSeconds⁔(/*this*/ ж<LeaseSpecApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.LeaseDurationSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<LeaseSpecApplyConfiguration> WithAcquireTime⁔(/*this*/ ж<LeaseSpecApplyConfiguration> Ꮡb, metav1.MicroTime valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.AcquireTime = Ꮡvalue;
    return Ꮡb;
}

internal static ж<LeaseSpecApplyConfiguration> WithRenewTime⁔(/*this*/ ж<LeaseSpecApplyConfiguration> Ꮡb, metav1.MicroTime valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.RenewTime = Ꮡvalue;
    return Ꮡb;
}

internal static ж<LeaseSpecApplyConfiguration> WithLeaseTransitions⁔(/*this*/ ж<LeaseSpecApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.LeaseTransitions = Ꮡvalue;
    return Ꮡb;
}

internal static ж<LeaseSpecApplyConfiguration> WithStrategy⁔(/*this*/ ж<LeaseSpecApplyConfiguration> Ꮡb, coordinationv1.CoordinatedLeaseStrategy valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Strategy = Ꮡvalue;
    return Ꮡb;
}

internal static ж<LeaseSpecApplyConfiguration> WithPreferredHolder⁔(/*this*/ ж<LeaseSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PreferredHolder = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
