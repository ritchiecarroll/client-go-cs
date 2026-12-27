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

namespace go.k8s.io.client_go.applyconfigurations.storage;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1_package {

partial struct VolumeErrorApplyConfiguration {
    public ж<metav1.Time> Time; /*`json:"time,omitempty"`*/
    public ж<@string> Message; /*`json:"message,omitempty"`*/
    public ж<int32> ErrorCode; /*`json:"errorCode,omitempty"`*/
}

public static ж<VolumeErrorApplyConfiguration> VolumeError() {
    return Ꮡ(new VolumeErrorApplyConfiguration());
}

internal static ж<VolumeErrorApplyConfiguration> WithTime⁔(/*this*/ ж<VolumeErrorApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Time = Ꮡvalue;
    return Ꮡb;
}

internal static ж<VolumeErrorApplyConfiguration> WithMessage⁔(/*this*/ ж<VolumeErrorApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Message = Ꮡvalue;
    return Ꮡb;
}

internal static ж<VolumeErrorApplyConfiguration> WithErrorCode⁔(/*this*/ ж<VolumeErrorApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ErrorCode = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
