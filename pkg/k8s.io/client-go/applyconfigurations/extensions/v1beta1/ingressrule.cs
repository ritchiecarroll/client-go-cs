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

namespace go.k8s.io.client_go.applyconfigurations.extensions;

partial class v1beta1_package {

partial struct IngressRuleApplyConfiguration {
    public ж<@string> Host; /*`json:"host,omitempty"`*/
    /*embed*/ public IngressRuleValueApplyConfiguration IngressRuleValueApplyConfiguration; /*`json:""`*/
}

public static ж<IngressRuleApplyConfiguration> IngressRule() {
    return Ꮡ(new IngressRuleApplyConfiguration());
}

internal static ж<IngressRuleApplyConfiguration> WithHost⁔(/*this*/ ж<IngressRuleApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Host = Ꮡvalue;
    return Ꮡb;
}

internal static ж<IngressRuleApplyConfiguration> WithHTTP⁔(/*this*/ ж<IngressRuleApplyConfiguration> Ꮡb, ж<HTTPIngressRuleValueApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.IngressRuleValueApplyConfiguration.HTTP = value;
    return Ꮡb;
}

} // end v1beta1_package
