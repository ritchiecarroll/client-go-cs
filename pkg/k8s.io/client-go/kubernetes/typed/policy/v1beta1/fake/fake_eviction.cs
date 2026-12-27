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

namespace go.k8s.io.client_go.kubernetes.typed.policy.v1beta1;

using v1beta1 = global::go.k8s.io.api.policy.v1beta1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using policyv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.policy.v1beta1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeEvictions {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClient<ж<k8s.io.api.policy.v1beta1_package.Eviction>>> FakeClient;
    public ж<FakePolicyV1beta1> Fake;
}

internal static policyv1beta1.EvictionInterface newFakeEvictions(ж<FakePolicyV1beta1> Ꮡfake, @string @namespace) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1beta1.SchemeGroupVersion.WithResource("evictions");
    var evalᴛ2 = v1beta1.SchemeGroupVersion.WithKind("Eviction");
    return new fakeEvictionsжEvictionInterface(Ꮡ(new fakeEvictions(
        gentype.NewFakeClient<ж<v1beta1.Eviction>, gentype.objectWithMetaΔshapeDyn<ж<v1beta1.Eviction>>>(
            fake.Fake,
            @namespace,
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeEvictions.func1")] () => Ꮡ(new v1beta1.Eviction())),
        Ꮡfake
    )));
}

} // end fake_package
