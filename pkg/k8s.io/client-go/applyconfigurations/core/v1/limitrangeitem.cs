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

partial struct LimitRangeItemApplyConfiguration {
    public ж<corev1.LimitType> Type; /*`json:"type,omitempty"`*/
    public ж<corev1.ResourceList> Max; /*`json:"max,omitempty"`*/
    public ж<corev1.ResourceList> Min; /*`json:"min,omitempty"`*/
    public ж<corev1.ResourceList> Default; /*`json:"default,omitempty"`*/
    public ж<corev1.ResourceList> DefaultRequest; /*`json:"defaultRequest,omitempty"`*/
    public ж<corev1.ResourceList> MaxLimitRequestRatio; /*`json:"maxLimitRequestRatio,omitempty"`*/
}

public static ж<LimitRangeItemApplyConfiguration> LimitRangeItem() {
    return Ꮡ(new LimitRangeItemApplyConfiguration());
}

internal static ж<LimitRangeItemApplyConfiguration> WithType⁔(/*this*/ ж<LimitRangeItemApplyConfiguration> Ꮡb, corev1.LimitType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Type = Ꮡvalue;
    return Ꮡb;
}

internal static ж<LimitRangeItemApplyConfiguration> WithMax⁔(/*this*/ ж<LimitRangeItemApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Max = Ꮡvalue;
    return Ꮡb;
}

internal static ж<LimitRangeItemApplyConfiguration> WithMin⁔(/*this*/ ж<LimitRangeItemApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Min = Ꮡvalue;
    return Ꮡb;
}

internal static ж<LimitRangeItemApplyConfiguration> WithDefault⁔(/*this*/ ж<LimitRangeItemApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Default = Ꮡvalue;
    return Ꮡb;
}

internal static ж<LimitRangeItemApplyConfiguration> WithDefaultRequest⁔(/*this*/ ж<LimitRangeItemApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.DefaultRequest = Ꮡvalue;
    return Ꮡb;
}

internal static ж<LimitRangeItemApplyConfiguration> WithMaxLimitRequestRatio⁔(/*this*/ ж<LimitRangeItemApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.MaxLimitRequestRatio = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
