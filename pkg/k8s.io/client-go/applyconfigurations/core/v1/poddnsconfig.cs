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
using ꓸꓸꓸжPodDNSConfigOptionApplyConfiguration = variadic<ж<v1_package.PodDNSConfigOptionApplyConfiguration>>;

partial class v1_package {

partial struct PodDNSConfigApplyConfiguration {
    public slice<@string> Nameservers; /*`json:"nameservers,omitempty"`*/
    public slice<@string> Searches; /*`json:"searches,omitempty"`*/
    public slice<PodDNSConfigOptionApplyConfiguration> Options; /*`json:"options,omitempty"`*/
}

public static ж<PodDNSConfigApplyConfiguration> PodDNSConfig() {
    return Ꮡ(new PodDNSConfigApplyConfiguration());
}

internal static ж<PodDNSConfigApplyConfiguration> WithNameservers⁔(/*this*/ ж<PodDNSConfigApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.Nameservers = append(b.Nameservers, values[i]);
    }
    return Ꮡb;
}

internal static ж<PodDNSConfigApplyConfiguration> WithSearches⁔(/*this*/ ж<PodDNSConfigApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.Searches = append(b.Searches, values[i]);
    }
    return Ꮡb;
}

internal static ж<PodDNSConfigApplyConfiguration> WithOptions⁔(/*this*/ ж<PodDNSConfigApplyConfiguration> Ꮡb, params ꓸꓸꓸжPodDNSConfigOptionApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithOptions");
        }
        b.Options = append(b.Options, values[i].Value);
    }
    return Ꮡb;
}

} // end v1_package
