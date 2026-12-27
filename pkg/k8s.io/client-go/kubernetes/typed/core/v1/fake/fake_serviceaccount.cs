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

namespace go.k8s.io.client_go.kubernetes.typed.core.v1;

using context = context_package;
using authenticationv1 = global::go.k8s.io.api.authentication.v1_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using corev1 = global::go.k8s.io.client_go.applyconfigurations.core.v1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedcorev1 = global::go.k8s.io.client_go.kubernetes.typed.core.v1_package;
using testing = global::go.k8s.io.client_go.testing_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.client_go;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;

partial class fake_package {

partial struct fakeServiceAccounts {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.core.v1_package.ServiceAccount>, ж<k8s.io.api.core.v1_package.ServiceAccountList>, ж<k8s.io.client_go.applyconfigurations.core.v1_package.ServiceAccountApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.core.v1_package.ServiceAccount>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.core.v1_package.ServiceAccountList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.core.v1_package.ServiceAccountApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeCoreV1> Fake;
}

internal static typedcorev1.ServiceAccountInterface newFakeServiceAccounts(ж<FakeCoreV1> Ꮡfake, @string @namespace) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1.SchemeGroupVersion.WithResource("serviceaccounts");
    var evalᴛ2 = v1.SchemeGroupVersion.WithKind("ServiceAccount");
    return new fakeServiceAccountsжServiceAccountInterface(Ꮡ(new fakeServiceAccounts(
        gentype.NewFakeClientWithListAndApply<ж<v1.ServiceAccount>, ж<v1.ServiceAccountList>, ж<corev1.ServiceAccountApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1.ServiceAccount>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1.ServiceAccountList>>, gentype.namedObjectΔshapeDyn<ж<corev1.ServiceAccountApplyConfiguration>>>(
            fake.Fake,
            @namespace,
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeServiceAccounts.func1")] () => Ꮡ(new v1.ServiceAccount()),
            [GoFunc("newFakeServiceAccounts.func2")] () => Ꮡ(new v1.ServiceAccountList()),
            [GoFunc("newFakeServiceAccounts.func3")] (ж<v1.ServiceAccountList> dst, ж<v1.ServiceAccountList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeServiceAccounts.func4")] (ж<v1.ServiceAccountList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeServiceAccounts.func5")] (ж<v1.ServiceAccountList> list, slice<ж<v1.ServiceAccount>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

internal static (ж<authenticationv1.TokenRequest> result, error err) CreateToken⁔(/*this*/ ref fakeServiceAccounts c, context.Context ctx, @string serviceAccountName, ж<authenticationv1.TokenRequest> tokenRequest, metav1.CreateOptions opts) {
    error err = default;

    var emptyResult = Ꮡ(new authenticationv1.TokenRequest());
    var evalᴛ1 = c.Resource();
    var evalᴛ2 = c.Namespace();
    var evalᴛ3 = testing.NewCreateSubresourceActionWithOptions(evalᴛ1, serviceAccountName, "token", evalᴛ2, new authenticationv1.TokenRequestжObject(tokenRequest), opts);
    (var obj, err) = c.Fake.Value.Fake.Invokes(new testing_CreateActionImplᴠAction(evalᴛ3), new authenticationv1.TokenRequestжObject(emptyResult));

    if (obj == nil) {
        return (emptyResult, err);
    }
    return (obj._<runtime.Object, ж<authenticationv1.TokenRequest>>(), err);
}

} // end fake_package
