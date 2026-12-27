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

partial class v1beta1_package {

partial struct QueuingConfigurationApplyConfiguration {
    public ж<int32> Queues; /*`json:"queues,omitempty"`*/
    public ж<int32> HandSize; /*`json:"handSize,omitempty"`*/
    public ж<int32> QueueLengthLimit; /*`json:"queueLengthLimit,omitempty"`*/
}

public static ж<QueuingConfigurationApplyConfiguration> QueuingConfiguration() {
    return Ꮡ(new QueuingConfigurationApplyConfiguration());
}

internal static ж<QueuingConfigurationApplyConfiguration> WithQueues⁔(/*this*/ ж<QueuingConfigurationApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Queues = Ꮡvalue;
    return Ꮡb;
}

internal static ж<QueuingConfigurationApplyConfiguration> WithHandSize⁔(/*this*/ ж<QueuingConfigurationApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.HandSize = Ꮡvalue;
    return Ꮡb;
}

internal static ж<QueuingConfigurationApplyConfiguration> WithQueueLengthLimit⁔(/*this*/ ж<QueuingConfigurationApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.QueueLengthLimit = Ꮡvalue;
    return Ꮡb;
}

} // end v1beta1_package
