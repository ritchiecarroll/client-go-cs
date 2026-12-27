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

partial class v1_package {

partial struct KeyToPathApplyConfiguration {
    public ж<@string> Key; /*`json:"key,omitempty"`*/
    public ж<@string> Path; /*`json:"path,omitempty"`*/
    public ж<int32> Mode; /*`json:"mode,omitempty"`*/
    public ж<int64> User; /*`json:"user,omitempty"`*/
}

public static ж<KeyToPathApplyConfiguration> KeyToPath() {
    return Ꮡ(new KeyToPathApplyConfiguration());
}

internal static ж<KeyToPathApplyConfiguration> WithKey⁔(/*this*/ ж<KeyToPathApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Key = Ꮡvalue;
    return Ꮡb;
}

internal static ж<KeyToPathApplyConfiguration> WithPath⁔(/*this*/ ж<KeyToPathApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Path = Ꮡvalue;
    return Ꮡb;
}

internal static ж<KeyToPathApplyConfiguration> WithMode⁔(/*this*/ ж<KeyToPathApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Mode = Ꮡvalue;
    return Ꮡb;
}

internal static ж<KeyToPathApplyConfiguration> WithUser⁔(/*this*/ ж<KeyToPathApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.User = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
