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

namespace go.k8s.io.client_go.kubernetes.typed.coordination;

using context = context_package;
using coordinationv1 = global::go.k8s.io.api.coordination.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationscoordinationv1 = global::go.k8s.io.client_go.applyconfigurations.coordination.v1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1_package {

partial interface LeasesGetter {
    LeaseInterface Leases(@string @namespace);
}

partial interface LeaseInterface {
    (ж<coordinationv1.Lease>, error) Create(context.Context ctx, ж<coordinationv1.Lease> lease, metav1.CreateOptions opts);
    (ж<coordinationv1.Lease>, error) Update(context.Context ctx, ж<coordinationv1.Lease> lease, metav1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, metav1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, metav1.DeleteOptions opts, metav1.ListOptions listOpts);
    (ж<coordinationv1.Lease>, error) Get(context.Context ctx, @string name, metav1.GetOptions opts);
    (ж<coordinationv1.LeaseList>, error) List(context.Context ctx, metav1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, metav1.ListOptions opts);
    (ж<coordinationv1.Lease> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, metav1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<coordinationv1.Lease> result, error err) Apply(context.Context ctx, ж<applyconfigurationscoordinationv1.LeaseApplyConfiguration> lease, metav1.ApplyOptions opts);
}

partial struct leases {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.coordination.v1_package.Lease>, ж<k8s.io.api.coordination.v1_package.LeaseList>, ж<k8s.io.client_go.applyconfigurations.coordination.v1_package.LeaseApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.coordination.v1_package.Lease>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.coordination.v1_package.LeaseList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.coordination.v1_package.LeaseApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<leases> newLeases(ж<CoordinationV1Client> c, @string @namespace) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<coordinationv1.Lease>, gentype.objectWithMetaΔshapeDyn<ж<coordinationv1.Lease>>>();
    return Ꮡ(new leases(
        gentype.NewClientWithListAndApply<ж<coordinationv1.Lease>, ж<coordinationv1.LeaseList>, ж<applyconfigurationscoordinationv1.LeaseApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<coordinationv1.Lease>>, gentype.runtimeꓸObjectΔshapeDyn<ж<coordinationv1.LeaseList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationscoordinationv1.LeaseApplyConfiguration>>>(
            "leases",
            evalᴛ1,
            scheme.ParameterCodec,
            @namespace,
            [GoFunc("newLeases.func1")] () => Ꮡ(new coordinationv1.Lease()),
            [GoFunc("newLeases.func2")] () => Ꮡ(new coordinationv1.LeaseList()),
            evalᴛ2)
    ));
}

} // end v1_package
