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

namespace go.k8s.io.client_go.kubernetes.typed.resource;

using context = context_package;
using resourcev1 = global::go.k8s.io.api.resource.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationsresourcev1 = global::go.k8s.io.client_go.applyconfigurations.resource.v1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1_package {

partial interface ResourceClaimsGetter {
    ResourceClaimInterface ResourceClaims(@string @namespace);
}

partial interface ResourceClaimInterface {
    (ж<resourcev1.ResourceClaim>, error) Create(context.Context ctx, ж<resourcev1.ResourceClaim> resourceClaim, metav1.CreateOptions opts);
    (ж<resourcev1.ResourceClaim>, error) Update(context.Context ctx, ж<resourcev1.ResourceClaim> resourceClaim, metav1.UpdateOptions opts);
    (ж<resourcev1.ResourceClaim>, error) UpdateStatus(context.Context ctx, ж<resourcev1.ResourceClaim> resourceClaim, metav1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, metav1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, metav1.DeleteOptions opts, metav1.ListOptions listOpts);
    (ж<resourcev1.ResourceClaim>, error) Get(context.Context ctx, @string name, metav1.GetOptions opts);
    (ж<resourcev1.ResourceClaimList>, error) List(context.Context ctx, metav1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, metav1.ListOptions opts);
    (ж<resourcev1.ResourceClaim> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, metav1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<resourcev1.ResourceClaim> result, error err) Apply(context.Context ctx, ж<applyconfigurationsresourcev1.ResourceClaimApplyConfiguration> resourceClaim, metav1.ApplyOptions opts);
    (ж<resourcev1.ResourceClaim> result, error err) ApplyStatus(context.Context ctx, ж<applyconfigurationsresourcev1.ResourceClaimApplyConfiguration> resourceClaim, metav1.ApplyOptions opts);
}

partial struct resourceClaims {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.resource.v1_package.ResourceClaim>, ж<k8s.io.api.resource.v1_package.ResourceClaimList>, ж<k8s.io.client_go.applyconfigurations.resource.v1_package.ResourceClaimApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.resource.v1_package.ResourceClaim>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.resource.v1_package.ResourceClaimList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.resource.v1_package.ResourceClaimApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<resourceClaims> newResourceClaims(ж<ResourceV1Client> c, @string @namespace) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<resourcev1.ResourceClaim>, gentype.objectWithMetaΔshapeDyn<ж<resourcev1.ResourceClaim>>>();
    return Ꮡ(new resourceClaims(
        gentype.NewClientWithListAndApply<ж<resourcev1.ResourceClaim>, ж<resourcev1.ResourceClaimList>, ж<applyconfigurationsresourcev1.ResourceClaimApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<resourcev1.ResourceClaim>>, gentype.runtimeꓸObjectΔshapeDyn<ж<resourcev1.ResourceClaimList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsresourcev1.ResourceClaimApplyConfiguration>>>(
            "resourceclaims",
            evalᴛ1,
            scheme.ParameterCodec,
            @namespace,
            [GoFunc("newResourceClaims.func1")] () => Ꮡ(new resourcev1.ResourceClaim()),
            [GoFunc("newResourceClaims.func2")] () => Ꮡ(new resourcev1.ResourceClaimList()),
            evalᴛ2)
    ));
}

} // end v1_package
