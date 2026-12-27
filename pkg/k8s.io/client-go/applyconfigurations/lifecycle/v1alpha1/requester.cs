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

using lifecyclev1alpha1 = global::go.k8s.io.api.lifecycle.v1alpha1_package;
using v1alpha1 = global::go.k8s.io.api.lifecycle.v1alpha1_package;

partial class v1alpha1_package {

partial struct RequesterApplyConfiguration {
    public ж<@string> Name; /*`json:"name,omitempty"`*/
    public ж<lifecyclev1alpha1.RequesterIntent> Intent; /*`json:"intent,omitempty"`*/
}

public static ж<RequesterApplyConfiguration> Requester() {
    return Ꮡ(new RequesterApplyConfiguration());
}

internal static ж<RequesterApplyConfiguration> WithName⁔(/*this*/ ж<RequesterApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<RequesterApplyConfiguration> WithIntent⁔(/*this*/ ж<RequesterApplyConfiguration> Ꮡb, lifecyclev1alpha1.RequesterIntent valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Intent = Ꮡvalue;
    return Ꮡb;
}

} // end v1alpha1_package
