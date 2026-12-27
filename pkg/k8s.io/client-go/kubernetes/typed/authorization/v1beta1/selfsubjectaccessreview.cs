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

namespace go.k8s.io.client_go.kubernetes.typed.authorization;

using context = context_package;
using authorizationv1beta1 = global::go.k8s.io.api.authorization.v1beta1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using v1beta1 = global::go.k8s.io.api.authorization.v1beta1_package;

partial class v1beta1_package {

partial interface SelfSubjectAccessReviewsGetter {
    SelfSubjectAccessReviewInterface SelfSubjectAccessReviews();
}

partial interface SelfSubjectAccessReviewInterface {
    (ж<authorizationv1beta1.SelfSubjectAccessReview>, error) Create(context.Context ctx, ж<authorizationv1beta1.SelfSubjectAccessReview> selfSubjectAccessReview, v1.CreateOptions opts);
}

partial struct selfSubjectAccessReviews {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.Client<ж<k8s.io.api.authorization.v1beta1_package.SelfSubjectAccessReview>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.authorization.v1beta1_package.SelfSubjectAccessReview>>>> Client;
}

internal static ж<selfSubjectAccessReviews> newSelfSubjectAccessReviews(ж<AuthorizationV1beta1Client> c) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<authorizationv1beta1.SelfSubjectAccessReview>, gentype.objectWithMetaΔshapeDyn<ж<authorizationv1beta1.SelfSubjectAccessReview>>>();
    return Ꮡ(new selfSubjectAccessReviews(
        gentype.NewClient<ж<authorizationv1beta1.SelfSubjectAccessReview>, gentype.objectWithMetaΔshapeDyn<ж<authorizationv1beta1.SelfSubjectAccessReview>>>(
            "selfsubjectaccessreviews",
            evalᴛ1,
            scheme.ParameterCodec,
            "",
            [GoFunc("newSelfSubjectAccessReviews.func1")] () => Ꮡ(new authorizationv1beta1.SelfSubjectAccessReview()),
            evalᴛ2)
    ));
}

} // end v1beta1_package
