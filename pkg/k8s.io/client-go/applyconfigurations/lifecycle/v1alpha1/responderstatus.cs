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

namespace go.k8s.io.client_go.applyconfigurations.lifecycle;

using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1alpha1_package {

partial struct ResponderStatusApplyConfiguration {
    public ж<@string> Name; /*`json:"name,omitempty"`*/
    public ж<v1.Time> StartTime; /*`json:"startTime,omitempty"`*/
    public ж<v1.Time> HeartbeatTime; /*`json:"heartbeatTime,omitempty"`*/
    public ж<v1.Time> ExpectedCompletionTime; /*`json:"expectedCompletionTime,omitempty"`*/
    public ж<v1.Time> CompletionTime; /*`json:"completionTime,omitempty"`*/
    public ж<@string> Message; /*`json:"message,omitempty"`*/
}

public static ж<ResponderStatusApplyConfiguration> ResponderStatus() {
    return Ꮡ(new ResponderStatusApplyConfiguration());
}

internal static ж<ResponderStatusApplyConfiguration> WithName⁔(/*this*/ ж<ResponderStatusApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResponderStatusApplyConfiguration> WithStartTime⁔(/*this*/ ж<ResponderStatusApplyConfiguration> Ꮡb, v1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.StartTime = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResponderStatusApplyConfiguration> WithHeartbeatTime⁔(/*this*/ ж<ResponderStatusApplyConfiguration> Ꮡb, v1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.HeartbeatTime = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResponderStatusApplyConfiguration> WithExpectedCompletionTime⁔(/*this*/ ж<ResponderStatusApplyConfiguration> Ꮡb, v1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ExpectedCompletionTime = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResponderStatusApplyConfiguration> WithCompletionTime⁔(/*this*/ ж<ResponderStatusApplyConfiguration> Ꮡb, v1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.CompletionTime = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResponderStatusApplyConfiguration> WithMessage⁔(/*this*/ ж<ResponderStatusApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Message = Ꮡvalue;
    return Ꮡb;
}

} // end v1alpha1_package
