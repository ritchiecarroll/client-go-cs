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

namespace go.k8s.io.client_go.kubernetes.typed.discovery;

using context = context_package;
using discoveryv1 = global::go.k8s.io.api.discovery.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationsdiscoveryv1 = global::go.k8s.io.client_go.applyconfigurations.discovery.v1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1_package {

partial interface EndpointSlicesGetter {
    EndpointSliceInterface EndpointSlices(@string @namespace);
}

partial interface EndpointSliceInterface {
    (ж<discoveryv1.EndpointSlice>, error) Create(context.Context ctx, ж<discoveryv1.EndpointSlice> endpointSlice, metav1.CreateOptions opts);
    (ж<discoveryv1.EndpointSlice>, error) Update(context.Context ctx, ж<discoveryv1.EndpointSlice> endpointSlice, metav1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, metav1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, metav1.DeleteOptions opts, metav1.ListOptions listOpts);
    (ж<discoveryv1.EndpointSlice>, error) Get(context.Context ctx, @string name, metav1.GetOptions opts);
    (ж<discoveryv1.EndpointSliceList>, error) List(context.Context ctx, metav1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, metav1.ListOptions opts);
    (ж<discoveryv1.EndpointSlice> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, metav1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<discoveryv1.EndpointSlice> result, error err) Apply(context.Context ctx, ж<applyconfigurationsdiscoveryv1.EndpointSliceApplyConfiguration> endpointSlice, metav1.ApplyOptions opts);
}

partial struct endpointSlices {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.discovery.v1_package.EndpointSlice>, ж<k8s.io.api.discovery.v1_package.EndpointSliceList>, ж<k8s.io.client_go.applyconfigurations.discovery.v1_package.EndpointSliceApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.discovery.v1_package.EndpointSlice>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.discovery.v1_package.EndpointSliceList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.discovery.v1_package.EndpointSliceApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<endpointSlices> newEndpointSlices(ж<DiscoveryV1Client> c, @string @namespace) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<discoveryv1.EndpointSlice>, gentype.objectWithMetaΔshapeDyn<ж<discoveryv1.EndpointSlice>>>();
    return Ꮡ(new endpointSlices(
        gentype.NewClientWithListAndApply<ж<discoveryv1.EndpointSlice>, ж<discoveryv1.EndpointSliceList>, ж<applyconfigurationsdiscoveryv1.EndpointSliceApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<discoveryv1.EndpointSlice>>, gentype.runtimeꓸObjectΔshapeDyn<ж<discoveryv1.EndpointSliceList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsdiscoveryv1.EndpointSliceApplyConfiguration>>>(
            "endpointslices",
            evalᴛ1,
            scheme.ParameterCodec,
            @namespace,
            [GoFunc("newEndpointSlices.func1")] () => Ꮡ(new discoveryv1.EndpointSlice()),
            [GoFunc("newEndpointSlices.func2")] () => Ꮡ(new discoveryv1.EndpointSliceList()),
            evalᴛ2)
    ));
}

} // end v1_package
