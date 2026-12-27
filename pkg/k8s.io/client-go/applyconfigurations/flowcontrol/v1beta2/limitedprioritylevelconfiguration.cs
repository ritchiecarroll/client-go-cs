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

namespace go.k8s.io.client_go.applyconfigurations.flowcontrol;

partial class v1beta2_package {

partial struct LimitedPriorityLevelConfigurationApplyConfiguration {
    public ж<int32> AssuredConcurrencyShares; /*`json:"assuredConcurrencyShares,omitempty"`*/
    public ж<LimitResponseApplyConfiguration> LimitResponse; /*`json:"limitResponse,omitempty"`*/
    public ж<int32> LendablePercent; /*`json:"lendablePercent,omitempty"`*/
    public ж<int32> BorrowingLimitPercent; /*`json:"borrowingLimitPercent,omitempty"`*/
}

public static ж<LimitedPriorityLevelConfigurationApplyConfiguration> LimitedPriorityLevelConfiguration() {
    return Ꮡ(new LimitedPriorityLevelConfigurationApplyConfiguration());
}

internal static ж<LimitedPriorityLevelConfigurationApplyConfiguration> WithAssuredConcurrencyShares⁔(/*this*/ ж<LimitedPriorityLevelConfigurationApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.AssuredConcurrencyShares = Ꮡvalue;
    return Ꮡb;
}

internal static ж<LimitedPriorityLevelConfigurationApplyConfiguration> WithLimitResponse⁔(/*this*/ ж<LimitedPriorityLevelConfigurationApplyConfiguration> Ꮡb, ж<LimitResponseApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.LimitResponse = value;
    return Ꮡb;
}

internal static ж<LimitedPriorityLevelConfigurationApplyConfiguration> WithLendablePercent⁔(/*this*/ ж<LimitedPriorityLevelConfigurationApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.LendablePercent = Ꮡvalue;
    return Ꮡb;
}

internal static ж<LimitedPriorityLevelConfigurationApplyConfiguration> WithBorrowingLimitPercent⁔(/*this*/ ж<LimitedPriorityLevelConfigurationApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.BorrowingLimitPercent = Ꮡvalue;
    return Ꮡb;
}

} // end v1beta2_package
