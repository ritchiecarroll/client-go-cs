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
using resourcev1beta2 = global::go.k8s.io.api.resource.v1beta2_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationsresourcev1beta2 = global::go.k8s.io.client_go.applyconfigurations.resource.v1beta2_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1beta2_package {

partial interface ResourceSlicesGetter {
    ResourceSliceInterface ResourceSlices();
}

partial interface ResourceSliceInterface {
    (ж<resourcev1beta2.ResourceSlice>, error) Create(context.Context ctx, ж<resourcev1beta2.ResourceSlice> resourceSlice, v1.CreateOptions opts);
    (ж<resourcev1beta2.ResourceSlice>, error) Update(context.Context ctx, ж<resourcev1beta2.ResourceSlice> resourceSlice, v1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, v1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, v1.DeleteOptions opts, v1.ListOptions listOpts);
    (ж<resourcev1beta2.ResourceSlice>, error) Get(context.Context ctx, @string name, v1.GetOptions opts);
    (ж<resourcev1beta2.ResourceSliceList>, error) List(context.Context ctx, v1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, v1.ListOptions opts);
    (ж<resourcev1beta2.ResourceSlice> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, v1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<resourcev1beta2.ResourceSlice> result, error err) Apply(context.Context ctx, ж<applyconfigurationsresourcev1beta2.ResourceSliceApplyConfiguration> resourceSlice, v1.ApplyOptions opts);
}

partial struct resourceSlices {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.resource.v1beta2_package.ResourceSlice>, ж<k8s.io.api.resource.v1beta2_package.ResourceSliceList>, ж<k8s.io.client_go.applyconfigurations.resource.v1beta2_package.ResourceSliceApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.resource.v1beta2_package.ResourceSlice>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.resource.v1beta2_package.ResourceSliceList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.resource.v1beta2_package.ResourceSliceApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<resourceSlices> newResourceSlices(ж<ResourceV1beta2Client> c) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<resourcev1beta2.ResourceSlice>, gentype.objectWithMetaΔshapeDyn<ж<resourcev1beta2.ResourceSlice>>>();
    return Ꮡ(new resourceSlices(
        gentype.NewClientWithListAndApply<ж<resourcev1beta2.ResourceSlice>, ж<resourcev1beta2.ResourceSliceList>, ж<applyconfigurationsresourcev1beta2.ResourceSliceApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<resourcev1beta2.ResourceSlice>>, gentype.runtimeꓸObjectΔshapeDyn<ж<resourcev1beta2.ResourceSliceList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsresourcev1beta2.ResourceSliceApplyConfiguration>>>(
            "resourceslices",
            evalᴛ1,
            scheme.ParameterCodec,
            "",
            [GoFunc("newResourceSlices.func1")] () => Ꮡ(new resourcev1beta2.ResourceSlice()),
            [GoFunc("newResourceSlices.func2")] () => Ꮡ(new resourcev1beta2.ResourceSliceList()),
            evalᴛ2)
    ));
}

} // end v1beta2_package
