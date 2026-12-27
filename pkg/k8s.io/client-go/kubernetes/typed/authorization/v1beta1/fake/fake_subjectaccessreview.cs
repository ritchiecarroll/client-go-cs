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

namespace go.k8s.io.client_go.kubernetes.typed.authorization.v1beta1;

using v1beta1 = global::go.k8s.io.api.authorization.v1beta1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using authorizationv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.authorization.v1beta1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeSubjectAccessReviews {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClient<ж<k8s.io.api.authorization.v1beta1_package.SubjectAccessReview>>> FakeClient;
    public ж<FakeAuthorizationV1beta1> Fake;
}

internal static authorizationv1beta1.SubjectAccessReviewInterface newFakeSubjectAccessReviews(ж<FakeAuthorizationV1beta1> Ꮡfake) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1beta1.SchemeGroupVersion.WithResource("subjectaccessreviews");
    var evalᴛ2 = v1beta1.SchemeGroupVersion.WithKind("SubjectAccessReview");
    return new fakeSubjectAccessReviewsжSubjectAccessReviewInterface(Ꮡ(new fakeSubjectAccessReviews(
        gentype.NewFakeClient<ж<v1beta1.SubjectAccessReview>, gentype.objectWithMetaΔshapeDyn<ж<v1beta1.SubjectAccessReview>>>(
            fake.Fake,
            "",
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeSubjectAccessReviews.func1")] () => Ꮡ(new v1beta1.SubjectAccessReview())),
        Ꮡfake
    )));
}

} // end fake_package
