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

namespace go.k8s.io.client_go.applyconfigurations.core;

using corev1 = global::go.k8s.io.api.core.v1_package;
using v1 = global::go.k8s.io.api.core.v1_package;

partial class v1_package {

partial struct TolerationApplyConfiguration {
    public ж<@string> Key; /*`json:"key,omitempty"`*/
    public ж<corev1.TolerationOperator> Operator; /*`json:"operator,omitempty"`*/
    public ж<@string> Value; /*`json:"value,omitempty"`*/
    public ж<corev1.TaintEffect> Effect; /*`json:"effect,omitempty"`*/
    public ж<int64> TolerationSeconds; /*`json:"tolerationSeconds,omitempty"`*/
}

public static ж<TolerationApplyConfiguration> Toleration() {
    return Ꮡ(new TolerationApplyConfiguration());
}

internal static ж<TolerationApplyConfiguration> WithKey⁔(/*this*/ ж<TolerationApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Key = Ꮡvalue;
    return Ꮡb;
}

internal static ж<TolerationApplyConfiguration> WithOperator⁔(/*this*/ ж<TolerationApplyConfiguration> Ꮡb, corev1.TolerationOperator valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Operator = Ꮡvalue;
    return Ꮡb;
}

internal static ж<TolerationApplyConfiguration> WithValue⁔(/*this*/ ж<TolerationApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Value = Ꮡvalue;
    return Ꮡb;
}

internal static ж<TolerationApplyConfiguration> WithEffect⁔(/*this*/ ж<TolerationApplyConfiguration> Ꮡb, corev1.TaintEffect valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Effect = Ꮡvalue;
    return Ꮡb;
}

internal static ж<TolerationApplyConfiguration> WithTolerationSeconds⁔(/*this*/ ж<TolerationApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TolerationSeconds = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
