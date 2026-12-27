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
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1_package {

partial struct TaintApplyConfiguration {
    public ж<@string> Key; /*`json:"key,omitempty"`*/
    public ж<@string> Value; /*`json:"value,omitempty"`*/
    public ж<corev1.TaintEffect> Effect; /*`json:"effect,omitempty"`*/
    public ж<metav1.Time> TimeAdded; /*`json:"timeAdded,omitempty"`*/
}

public static ж<TaintApplyConfiguration> Taint() {
    return Ꮡ(new TaintApplyConfiguration());
}

internal static ж<TaintApplyConfiguration> WithKey⁔(/*this*/ ж<TaintApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Key = Ꮡvalue;
    return Ꮡb;
}

internal static ж<TaintApplyConfiguration> WithValue⁔(/*this*/ ж<TaintApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Value = Ꮡvalue;
    return Ꮡb;
}

internal static ж<TaintApplyConfiguration> WithEffect⁔(/*this*/ ж<TaintApplyConfiguration> Ꮡb, corev1.TaintEffect valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Effect = Ꮡvalue;
    return Ꮡb;
}

internal static ж<TaintApplyConfiguration> WithTimeAdded⁔(/*this*/ ж<TaintApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TimeAdded = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
