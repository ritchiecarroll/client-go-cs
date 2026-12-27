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

namespace go.k8s.io.client_go.applyconfigurations.discovery;

using ꓸꓸꓸжForNodeApplyConfiguration = variadic<ж<v1beta1_package.ForNodeApplyConfiguration>>;
using ꓸꓸꓸжForZoneApplyConfiguration = variadic<ж<v1beta1_package.ForZoneApplyConfiguration>>;

partial class v1beta1_package {

partial struct EndpointHintsApplyConfiguration {
    public slice<ForZoneApplyConfiguration> ForZones; /*`json:"forZones,omitempty"`*/
    public slice<ForNodeApplyConfiguration> ForNodes; /*`json:"forNodes,omitempty"`*/
}

public static ж<EndpointHintsApplyConfiguration> EndpointHints() {
    return Ꮡ(new EndpointHintsApplyConfiguration());
}

internal static ж<EndpointHintsApplyConfiguration> WithForZones⁔(/*this*/ ж<EndpointHintsApplyConfiguration> Ꮡb, params ꓸꓸꓸжForZoneApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithForZones");
        }
        b.ForZones = append(b.ForZones, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<EndpointHintsApplyConfiguration> WithForNodes⁔(/*this*/ ж<EndpointHintsApplyConfiguration> Ꮡb, params ꓸꓸꓸжForNodeApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithForNodes");
        }
        b.ForNodes = append(b.ForNodes, values[i].Value);
    }
    return Ꮡb;
}

} // end v1beta1_package
