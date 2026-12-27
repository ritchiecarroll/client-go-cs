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

namespace go.k8s.io.client_go.kubernetes.typed.authentication;

using context = context_package;
using authenticationv1alpha1 = global::go.k8s.io.api.authentication.v1alpha1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using v1alpha1 = global::go.k8s.io.api.authentication.v1alpha1_package;

partial class v1alpha1_package {

partial interface SelfSubjectReviewsGetter {
    SelfSubjectReviewInterface SelfSubjectReviews();
}

partial interface SelfSubjectReviewInterface {
    (ж<authenticationv1alpha1.SelfSubjectReview>, error) Create(context.Context ctx, ж<authenticationv1alpha1.SelfSubjectReview> selfSubjectReview, v1.CreateOptions opts);
}

partial struct selfSubjectReviews {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.Client<ж<k8s.io.api.authentication.v1alpha1_package.SelfSubjectReview>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.authentication.v1alpha1_package.SelfSubjectReview>>>> Client;
}

internal static ж<selfSubjectReviews> newSelfSubjectReviews(ж<AuthenticationV1alpha1Client> c) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<authenticationv1alpha1.SelfSubjectReview>, gentype.objectWithMetaΔshapeDyn<ж<authenticationv1alpha1.SelfSubjectReview>>>();
    return Ꮡ(new selfSubjectReviews(
        gentype.NewClient<ж<authenticationv1alpha1.SelfSubjectReview>, gentype.objectWithMetaΔshapeDyn<ж<authenticationv1alpha1.SelfSubjectReview>>>(
            "selfsubjectreviews",
            evalᴛ1,
            scheme.ParameterCodec,
            "",
            [GoFunc("newSelfSubjectReviews.func1")] () => Ꮡ(new authenticationv1alpha1.SelfSubjectReview()),
            evalᴛ2)
    ));
}

} // end v1alpha1_package
