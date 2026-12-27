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
using coordinationv1alpha2 = global::go.k8s.io.api.coordination.v1alpha2_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationscoordinationv1alpha2 = global::go.k8s.io.client_go.applyconfigurations.coordination.v1alpha2_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1alpha2_package {

partial interface LeaseCandidatesGetter {
    LeaseCandidateInterface LeaseCandidates(@string @namespace);
}

partial interface LeaseCandidateInterface {
    (ж<coordinationv1alpha2.LeaseCandidate>, error) Create(context.Context ctx, ж<coordinationv1alpha2.LeaseCandidate> leaseCandidate, v1.CreateOptions opts);
    (ж<coordinationv1alpha2.LeaseCandidate>, error) Update(context.Context ctx, ж<coordinationv1alpha2.LeaseCandidate> leaseCandidate, v1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, v1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, v1.DeleteOptions opts, v1.ListOptions listOpts);
    (ж<coordinationv1alpha2.LeaseCandidate>, error) Get(context.Context ctx, @string name, v1.GetOptions opts);
    (ж<coordinationv1alpha2.LeaseCandidateList>, error) List(context.Context ctx, v1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, v1.ListOptions opts);
    (ж<coordinationv1alpha2.LeaseCandidate> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, v1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<coordinationv1alpha2.LeaseCandidate> result, error err) Apply(context.Context ctx, ж<applyconfigurationscoordinationv1alpha2.LeaseCandidateApplyConfiguration> leaseCandidate, v1.ApplyOptions opts);
}

partial struct leaseCandidates {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.coordination.v1alpha2_package.LeaseCandidate>, ж<k8s.io.api.coordination.v1alpha2_package.LeaseCandidateList>, ж<k8s.io.client_go.applyconfigurations.coordination.v1alpha2_package.LeaseCandidateApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.coordination.v1alpha2_package.LeaseCandidate>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.coordination.v1alpha2_package.LeaseCandidateList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.coordination.v1alpha2_package.LeaseCandidateApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<leaseCandidates> newLeaseCandidates(ж<CoordinationV1alpha2Client> c, @string @namespace) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<coordinationv1alpha2.LeaseCandidate>, gentype.objectWithMetaΔshapeDyn<ж<coordinationv1alpha2.LeaseCandidate>>>();
    return Ꮡ(new leaseCandidates(
        gentype.NewClientWithListAndApply<ж<coordinationv1alpha2.LeaseCandidate>, ж<coordinationv1alpha2.LeaseCandidateList>, ж<applyconfigurationscoordinationv1alpha2.LeaseCandidateApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<coordinationv1alpha2.LeaseCandidate>>, gentype.runtimeꓸObjectΔshapeDyn<ж<coordinationv1alpha2.LeaseCandidateList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationscoordinationv1alpha2.LeaseCandidateApplyConfiguration>>>(
            "leasecandidates",
            evalᴛ1,
            scheme.ParameterCodec,
            @namespace,
            [GoFunc("newLeaseCandidates.func1")] () => Ꮡ(new coordinationv1alpha2.LeaseCandidate()),
            [GoFunc("newLeaseCandidates.func2")] () => Ꮡ(new coordinationv1alpha2.LeaseCandidateList()),
            evalᴛ2)
    ));
}

} // end v1alpha2_package
