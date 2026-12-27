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

namespace go.k8s.io.client_go.kubernetes.typed.core;

using context = context_package;
using authenticationv1 = global::go.k8s.io.api.authentication.v1_package;
using corev1 = global::go.k8s.io.api.core.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationscorev1 = global::go.k8s.io.client_go.applyconfigurations.core.v1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using global::go.k8s.io.client_go;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1_package {

partial interface ServiceAccountsGetter {
    ServiceAccountInterface ServiceAccounts(@string @namespace);
}

partial interface ServiceAccountInterface {
    (ж<corev1.ServiceAccount>, error) Create(context.Context ctx, ж<corev1.ServiceAccount> serviceAccount, metav1.CreateOptions opts);
    (ж<corev1.ServiceAccount>, error) Update(context.Context ctx, ж<corev1.ServiceAccount> serviceAccount, metav1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, metav1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, metav1.DeleteOptions opts, metav1.ListOptions listOpts);
    (ж<corev1.ServiceAccount>, error) Get(context.Context ctx, @string name, metav1.GetOptions opts);
    (ж<corev1.ServiceAccountList>, error) List(context.Context ctx, metav1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, metav1.ListOptions opts);
    (ж<corev1.ServiceAccount> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, metav1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<corev1.ServiceAccount> result, error err) Apply(context.Context ctx, ж<applyconfigurationscorev1.ServiceAccountApplyConfiguration> serviceAccount, metav1.ApplyOptions opts);
    (ж<authenticationv1.TokenRequest>, error) CreateToken(context.Context ctx, @string serviceAccountName, ж<authenticationv1.TokenRequest> tokenRequest, metav1.CreateOptions opts);
}

partial struct serviceAccounts {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.core.v1_package.ServiceAccount>, ж<k8s.io.api.core.v1_package.ServiceAccountList>, ж<k8s.io.client_go.applyconfigurations.core.v1_package.ServiceAccountApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.core.v1_package.ServiceAccount>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.core.v1_package.ServiceAccountList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.core.v1_package.ServiceAccountApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<serviceAccounts> newServiceAccounts(ж<CoreV1Client> c, @string @namespace) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<corev1.ServiceAccount>, gentype.objectWithMetaΔshapeDyn<ж<corev1.ServiceAccount>>>();
    return Ꮡ(new serviceAccounts(
        gentype.NewClientWithListAndApply<ж<corev1.ServiceAccount>, ж<corev1.ServiceAccountList>, ж<applyconfigurationscorev1.ServiceAccountApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<corev1.ServiceAccount>>, gentype.runtimeꓸObjectΔshapeDyn<ж<corev1.ServiceAccountList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationscorev1.ServiceAccountApplyConfiguration>>>(
            "serviceaccounts",
            evalᴛ1,
            scheme.ParameterCodec,
            @namespace,
            [GoFunc("newServiceAccounts.func1")] () => Ꮡ(new corev1.ServiceAccount()),
            [GoFunc("newServiceAccounts.func2")] () => Ꮡ(new corev1.ServiceAccountList()),
            evalᴛ2)
    ));
}

internal static partial (ж<authenticationv1.TokenRequest> result, error err) CreateToken⁔(/*this*/ ref serviceAccounts c, context.Context ctx, @string serviceAccountName, ж<authenticationv1.TokenRequest> tokenRequest, metav1.CreateOptions optsʗp) {
    ж<authenticationv1.TokenRequest> result = default;
    error err = default;
    ref var opts = ref heap(optsʗp, out var Ꮡopts);

    result = Ꮡ(new authenticationv1.TokenRequest());
    err = c.GetClient().Post().UseProtobufAsDefault().Namespace(c.GetNamespace()).Resource("serviceaccounts").Name(serviceAccountName).SubResource("token").VersionedParams(new metav1.CreateOptionsжObject(Ꮡopts), scheme.ParameterCodec).Body(tokenRequest.OrTypedNil()).Do(ctx).Into(new authenticationv1.TokenRequestжObject(result));
    return (result, err);
}

} // end v1_package
