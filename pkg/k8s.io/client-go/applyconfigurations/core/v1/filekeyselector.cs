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

partial struct FileKeySelectorApplyConfiguration {
    public ж<@string> VolumeName; /*`json:"volumeName,omitempty"`*/
    public ж<@string> Path; /*`json:"path,omitempty"`*/
    public ж<@string> Key; /*`json:"key,omitempty"`*/
    public ж<bool> Optional; /*`json:"optional,omitempty"`*/
}

public static ж<FileKeySelectorApplyConfiguration> FileKeySelector() {
    return Ꮡ(new FileKeySelectorApplyConfiguration());
}

internal static ж<FileKeySelectorApplyConfiguration> WithVolumeName⁔(/*this*/ ж<FileKeySelectorApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.VolumeName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<FileKeySelectorApplyConfiguration> WithPath⁔(/*this*/ ж<FileKeySelectorApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Path = Ꮡvalue;
    return Ꮡb;
}

internal static ж<FileKeySelectorApplyConfiguration> WithKey⁔(/*this*/ ж<FileKeySelectorApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Key = Ꮡvalue;
    return Ꮡb;
}

internal static ж<FileKeySelectorApplyConfiguration> WithOptional⁔(/*this*/ ж<FileKeySelectorApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Optional = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
