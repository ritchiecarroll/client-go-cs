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

namespace go.k8s.io.client_go.kubernetes.typed.policy;

using policyv1beta1 = global::go.k8s.io.api.policy.v1beta1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using v1beta1 = global::go.k8s.io.api.policy.v1beta1_package;

partial class v1beta1_package {

partial interface EvictionsGetter {
    EvictionInterface Evictions(@string @namespace);
}

partial interface EvictionInterface :
    EvictionExpansion
{
}

partial struct evictions {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.Client<ж<k8s.io.api.policy.v1beta1_package.Eviction>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.policy.v1beta1_package.Eviction>>>> Client;
}

internal static ж<evictions> newEvictions(ж<PolicyV1beta1Client> c, @string @namespace) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<policyv1beta1.Eviction>, gentype.objectWithMetaΔshapeDyn<ж<policyv1beta1.Eviction>>>();
    return Ꮡ(new evictions(
        gentype.NewClient<ж<policyv1beta1.Eviction>, gentype.objectWithMetaΔshapeDyn<ж<policyv1beta1.Eviction>>>(
            "evictions",
            evalᴛ1,
            scheme.ParameterCodec,
            @namespace,
            [GoFunc("newEvictions.func1")] () => Ꮡ(new policyv1beta1.Eviction()),
            evalᴛ2)
    ));
}

} // end v1beta1_package
