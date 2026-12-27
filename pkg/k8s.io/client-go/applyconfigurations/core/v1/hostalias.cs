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

using ꓸꓸꓸstring = variadic<@string>;

partial class v1_package {

partial struct HostAliasApplyConfiguration {
    public ж<@string> IP; /*`json:"ip,omitempty"`*/
    public slice<@string> Hostnames; /*`json:"hostnames,omitempty"`*/
}

public static ж<HostAliasApplyConfiguration> HostAlias() {
    return Ꮡ(new HostAliasApplyConfiguration());
}

internal static ж<HostAliasApplyConfiguration> WithIP⁔(/*this*/ ж<HostAliasApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.IP = Ꮡvalue;
    return Ꮡb;
}

internal static ж<HostAliasApplyConfiguration> WithHostnames⁔(/*this*/ ж<HostAliasApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.Hostnames = append(b.Hostnames, values[i]);
    }
    return Ꮡb;
}

} // end v1_package
