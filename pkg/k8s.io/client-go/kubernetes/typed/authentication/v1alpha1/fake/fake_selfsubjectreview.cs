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

namespace go.k8s.io.client_go.kubernetes.typed.authentication.v1alpha1;

using v1alpha1 = global::go.k8s.io.api.authentication.v1alpha1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using authenticationv1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.authentication.v1alpha1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeSelfSubjectReviews {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClient<ж<k8s.io.api.authentication.v1alpha1_package.SelfSubjectReview>>> FakeClient;
    public ж<FakeAuthenticationV1alpha1> Fake;
}

internal static authenticationv1alpha1.SelfSubjectReviewInterface newFakeSelfSubjectReviews(ж<FakeAuthenticationV1alpha1> Ꮡfake) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1alpha1.SchemeGroupVersion.WithResource("selfsubjectreviews");
    var evalᴛ2 = v1alpha1.SchemeGroupVersion.WithKind("SelfSubjectReview");
    return new fakeSelfSubjectReviewsжSelfSubjectReviewInterface(Ꮡ(new fakeSelfSubjectReviews(
        gentype.NewFakeClient<ж<v1alpha1.SelfSubjectReview>, gentype.objectWithMetaΔshapeDyn<ж<v1alpha1.SelfSubjectReview>>>(
            fake.Fake,
            "",
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeSelfSubjectReviews.func1")] () => Ꮡ(new v1alpha1.SelfSubjectReview())),
        Ꮡfake
    )));
}

} // end fake_package
