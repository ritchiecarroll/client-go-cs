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

namespace go.k8s.io.client_go.applyconfigurations.meta;

using ꓸꓸꓸжLabelSelectorRequirementApplyConfiguration = variadic<ж<v1_package.LabelSelectorRequirementApplyConfiguration>>;

partial class v1_package {

partial struct LabelSelectorApplyConfiguration {
    public map<@string, @string> MatchLabels; /*`json:"matchLabels,omitempty"`*/
    public slice<LabelSelectorRequirementApplyConfiguration> MatchExpressions; /*`json:"matchExpressions,omitempty"`*/
}

public static ж<LabelSelectorApplyConfiguration> LabelSelector() {
    return Ꮡ(new LabelSelectorApplyConfiguration());
}

internal static ж<LabelSelectorApplyConfiguration> WithMatchLabels⁔(/*this*/ ж<LabelSelectorApplyConfiguration> Ꮡb, map<@string, @string> entries) {
    ref var b = ref Ꮡb.DerefOrNull();

    if (b.MatchLabels == nil && len(entries) > 0) {
        b.MatchLabels = new map<@string, @string>(len(entries));
    }
    foreach (var (k, v) in entries) {
        b.MatchLabels[k] = v;
    }
    return Ꮡb;
}

internal static ж<LabelSelectorApplyConfiguration> WithMatchExpressions⁔(/*this*/ ж<LabelSelectorApplyConfiguration> Ꮡb, params ꓸꓸꓸжLabelSelectorRequirementApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithMatchExpressions");
        }
        b.MatchExpressions = append(b.MatchExpressions, values[i].Value);
    }
    return Ꮡb;
}

} // end v1_package
