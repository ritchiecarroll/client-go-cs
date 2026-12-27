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

namespace go.k8s.io.client_go.applyconfigurations.apps;

partial class v1beta2_package {

partial struct StatefulSetOrdinalsApplyConfiguration {
    public ж<int32> Start; /*`json:"start,omitempty"`*/
}

public static ж<StatefulSetOrdinalsApplyConfiguration> StatefulSetOrdinals() {
    return Ꮡ(new StatefulSetOrdinalsApplyConfiguration());
}

internal static ж<StatefulSetOrdinalsApplyConfiguration> WithStart⁔(/*this*/ ж<StatefulSetOrdinalsApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Start = Ꮡvalue;
    return Ꮡb;
}

} // end v1beta2_package
