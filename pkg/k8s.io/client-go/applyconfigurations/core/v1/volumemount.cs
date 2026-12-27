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
using ꓸꓸꓸstring = variadic<@string>;

partial class v1_package {

partial struct VolumeMountApplyConfiguration {
    public ж<@string> Name; /*`json:"name,omitempty"`*/
    public ж<bool> ReadOnly; /*`json:"readOnly,omitempty"`*/
    public ж<corev1.RecursiveReadOnlyMode> RecursiveReadOnly; /*`json:"recursiveReadOnly,omitempty"`*/
    public ж<@string> MountPath; /*`json:"mountPath,omitempty"`*/
    public ж<@string> SubPath; /*`json:"subPath,omitempty"`*/
    public ж<corev1.MountPropagationMode> MountPropagation; /*`json:"mountPropagation,omitempty"`*/
    public ж<@string> SubPathExpr; /*`json:"subPathExpr,omitempty"`*/
    public slice<@string> BindMountOptions; /*`json:"bindMountOptions,omitempty"`*/
}

public static ж<VolumeMountApplyConfiguration> VolumeMount() {
    return Ꮡ(new VolumeMountApplyConfiguration());
}

internal static ж<VolumeMountApplyConfiguration> WithName⁔(/*this*/ ж<VolumeMountApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<VolumeMountApplyConfiguration> WithReadOnly⁔(/*this*/ ж<VolumeMountApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ReadOnly = Ꮡvalue;
    return Ꮡb;
}

internal static ж<VolumeMountApplyConfiguration> WithRecursiveReadOnly⁔(/*this*/ ж<VolumeMountApplyConfiguration> Ꮡb, corev1.RecursiveReadOnlyMode valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.RecursiveReadOnly = Ꮡvalue;
    return Ꮡb;
}

internal static ж<VolumeMountApplyConfiguration> WithMountPath⁔(/*this*/ ж<VolumeMountApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.MountPath = Ꮡvalue;
    return Ꮡb;
}

internal static ж<VolumeMountApplyConfiguration> WithSubPath⁔(/*this*/ ж<VolumeMountApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.SubPath = Ꮡvalue;
    return Ꮡb;
}

internal static ж<VolumeMountApplyConfiguration> WithMountPropagation⁔(/*this*/ ж<VolumeMountApplyConfiguration> Ꮡb, corev1.MountPropagationMode valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.MountPropagation = Ꮡvalue;
    return Ꮡb;
}

internal static ж<VolumeMountApplyConfiguration> WithSubPathExpr⁔(/*this*/ ж<VolumeMountApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.SubPathExpr = Ꮡvalue;
    return Ꮡb;
}

internal static ж<VolumeMountApplyConfiguration> WithBindMountOptions⁔(/*this*/ ж<VolumeMountApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.BindMountOptions = append(b.BindMountOptions, values[i]);
    }
    return Ꮡb;
}

} // end v1_package
