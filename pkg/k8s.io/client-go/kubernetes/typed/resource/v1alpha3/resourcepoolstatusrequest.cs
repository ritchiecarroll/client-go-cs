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
using resourcev1alpha3 = global::go.k8s.io.api.resource.v1alpha3_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationsresourcev1alpha3 = global::go.k8s.io.client_go.applyconfigurations.resource.v1alpha3_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1alpha3_package {

partial interface ResourcePoolStatusRequestsGetter {
    ResourcePoolStatusRequestInterface ResourcePoolStatusRequests();
}

partial interface ResourcePoolStatusRequestInterface {
    (ж<resourcev1alpha3.ResourcePoolStatusRequest>, error) Create(context.Context ctx, ж<resourcev1alpha3.ResourcePoolStatusRequest> resourcePoolStatusRequest, v1.CreateOptions opts);
    (ж<resourcev1alpha3.ResourcePoolStatusRequest>, error) Update(context.Context ctx, ж<resourcev1alpha3.ResourcePoolStatusRequest> resourcePoolStatusRequest, v1.UpdateOptions opts);
    (ж<resourcev1alpha3.ResourcePoolStatusRequest>, error) UpdateStatus(context.Context ctx, ж<resourcev1alpha3.ResourcePoolStatusRequest> resourcePoolStatusRequest, v1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, v1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, v1.DeleteOptions opts, v1.ListOptions listOpts);
    (ж<resourcev1alpha3.ResourcePoolStatusRequest>, error) Get(context.Context ctx, @string name, v1.GetOptions opts);
    (ж<resourcev1alpha3.ResourcePoolStatusRequestList>, error) List(context.Context ctx, v1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, v1.ListOptions opts);
    (ж<resourcev1alpha3.ResourcePoolStatusRequest> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, v1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<resourcev1alpha3.ResourcePoolStatusRequest> result, error err) Apply(context.Context ctx, ж<applyconfigurationsresourcev1alpha3.ResourcePoolStatusRequestApplyConfiguration> resourcePoolStatusRequest, v1.ApplyOptions opts);
    (ж<resourcev1alpha3.ResourcePoolStatusRequest> result, error err) ApplyStatus(context.Context ctx, ж<applyconfigurationsresourcev1alpha3.ResourcePoolStatusRequestApplyConfiguration> resourcePoolStatusRequest, v1.ApplyOptions opts);
}

partial struct resourcePoolStatusRequests {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.resource.v1alpha3_package.ResourcePoolStatusRequest>, ж<k8s.io.api.resource.v1alpha3_package.ResourcePoolStatusRequestList>, ж<k8s.io.client_go.applyconfigurations.resource.v1alpha3_package.ResourcePoolStatusRequestApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.resource.v1alpha3_package.ResourcePoolStatusRequest>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.resource.v1alpha3_package.ResourcePoolStatusRequestList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.resource.v1alpha3_package.ResourcePoolStatusRequestApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<resourcePoolStatusRequests> newResourcePoolStatusRequests(ж<ResourceV1alpha3Client> c) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<resourcev1alpha3.ResourcePoolStatusRequest>, gentype.objectWithMetaΔshapeDyn<ж<resourcev1alpha3.ResourcePoolStatusRequest>>>();
    return Ꮡ(new resourcePoolStatusRequests(
        gentype.NewClientWithListAndApply<ж<resourcev1alpha3.ResourcePoolStatusRequest>, ж<resourcev1alpha3.ResourcePoolStatusRequestList>, ж<applyconfigurationsresourcev1alpha3.ResourcePoolStatusRequestApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<resourcev1alpha3.ResourcePoolStatusRequest>>, gentype.runtimeꓸObjectΔshapeDyn<ж<resourcev1alpha3.ResourcePoolStatusRequestList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsresourcev1alpha3.ResourcePoolStatusRequestApplyConfiguration>>>(
            "resourcepoolstatusrequests",
            evalᴛ1,
            scheme.ParameterCodec,
            "",
            [GoFunc("newResourcePoolStatusRequests.func1")] () => Ꮡ(new resourcev1alpha3.ResourcePoolStatusRequest()),
            [GoFunc("newResourcePoolStatusRequests.func2")] () => Ꮡ(new resourcev1alpha3.ResourcePoolStatusRequestList()),
            evalᴛ2)
    ));
}

} // end v1alpha3_package
