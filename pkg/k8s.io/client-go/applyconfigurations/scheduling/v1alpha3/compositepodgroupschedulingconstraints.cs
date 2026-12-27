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

namespace go.k8s.io.client_go.applyconfigurations.scheduling;

using ꓸꓸꓸжTopologyConstraintApplyConfiguration = variadic<ж<v1alpha3_package.TopologyConstraintApplyConfiguration>>;

partial class v1alpha3_package {

partial struct CompositePodGroupSchedulingConstraintsApplyConfiguration {
    public slice<TopologyConstraintApplyConfiguration> Topology; /*`json:"topology,omitempty"`*/
}

public static ж<CompositePodGroupSchedulingConstraintsApplyConfiguration> CompositePodGroupSchedulingConstraints() {
    return Ꮡ(new CompositePodGroupSchedulingConstraintsApplyConfiguration());
}

internal static ж<CompositePodGroupSchedulingConstraintsApplyConfiguration> WithTopology⁔(/*this*/ ж<CompositePodGroupSchedulingConstraintsApplyConfiguration> Ꮡb, params ꓸꓸꓸжTopologyConstraintApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithTopology");
        }
        b.Topology = append(b.Topology, values[i].Value);
    }
    return Ꮡb;
}

} // end v1alpha3_package
