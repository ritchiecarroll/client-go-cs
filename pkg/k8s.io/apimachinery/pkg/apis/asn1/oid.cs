/*
Copyright 2024 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.apis;

using asn1 = encoding.asn1_package;
using encoding;

partial class asn1_package {

internal static UntypedInt x509UIDSuffix => 2;

internal static asn1.ObjectIdentifier makeOID(nint suffix) {
    return new asn1.ObjectIdentifier(new nint[]{1, 3, 6, 1, 4, 1, 57683, suffix}.slice());
}

public static asn1.ObjectIdentifier X509UID() {
    return makeOID(x509UIDSuffix);
}

} // end asn1_package
