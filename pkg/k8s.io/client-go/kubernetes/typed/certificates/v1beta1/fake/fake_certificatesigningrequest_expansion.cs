/*
Copyright 2017 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.kubernetes.typed.certificates.v1beta1;

using context = context_package;
using certificates = global::go.k8s.io.api.certificates.v1beta1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using core = global::go.k8s.io.client_go.testing_package;
using global::go.k8s.io.client_go;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1beta1 = global::go.k8s.io.api.certificates.v1beta1_package;

partial class fake_package {

internal static (ж<certificates.CertificateSigningRequest> result, error err) UpdateApproval⁔(/*this*/ ref fakeCertificateSigningRequests c, context.Context ctx, ж<certificates.CertificateSigningRequest> certificateSigningRequest, metav1.UpdateOptions opts) {
    error err = default;

    var evalᴛ1 = c.Resource();
    var evalᴛ2 = core.NewRootUpdateSubresourceAction(evalᴛ1, "approval", new certificates.CertificateSigningRequestжObject(certificateSigningRequest));
    (var obj, err) = c.Fake.Value.Fake.Invokes(new testing_UpdateActionImplᴠAction(evalᴛ2), new certificates.CertificateSigningRequestжObject(Ꮡ(new certificates.CertificateSigningRequest())));
    if (obj == nil) {
        return (default, err);
    }
    return (obj._<runtime.Object, ж<certificates.CertificateSigningRequest>>(), err);
}

} // end fake_package
