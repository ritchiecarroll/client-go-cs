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

namespace go.k8s.io.client_go.applyconfigurations.admissionregistration;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1_package {

partial struct ValidationApplyConfiguration {
    public ж<@string> Expression; /*`json:"expression,omitempty"`*/
    public ж<@string> Message; /*`json:"message,omitempty"`*/
    public ж<metav1.StatusReason> Reason; /*`json:"reason,omitempty"`*/
    public ж<@string> MessageExpression; /*`json:"messageExpression,omitempty"`*/
}

public static ж<ValidationApplyConfiguration> Validation() {
    return Ꮡ(new ValidationApplyConfiguration());
}

internal static ж<ValidationApplyConfiguration> WithExpression⁔(/*this*/ ж<ValidationApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Expression = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ValidationApplyConfiguration> WithMessage⁔(/*this*/ ж<ValidationApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Message = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ValidationApplyConfiguration> WithReason⁔(/*this*/ ж<ValidationApplyConfiguration> Ꮡb, metav1.StatusReason valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Reason = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ValidationApplyConfiguration> WithMessageExpression⁔(/*this*/ ж<ValidationApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.MessageExpression = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
