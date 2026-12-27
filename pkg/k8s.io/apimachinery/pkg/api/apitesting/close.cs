/*
Copyright 2025 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.api;

using io = io_package;
using testing = testing_package;
using ꓸꓸꓸany = variadic<any>;

partial class apitesting_package {

public static partial void Close(TestingT t, io.Closer c) {
    t.Helper();
    assertNoError(t, c.Close());
}

public static void CloseNoOp(TestingT _Δp0, io.Closer _Δp1) { }

partial interface TestingT {
    void Errorf(@string format, params ꓸꓸꓸany argsʗp);
    void Helper();
}

internal static TestingT _ᴛ1ʗ = new testing_TжTestingT(Ꮡ(new testing.T()));
internal static TestingT _ᴛ2ʗ = new testing_BжTestingT(Ꮡ(new testing.B()));

internal static partial void assertNoError(TestingT t, error err) {
    t.Helper();
    if (err != nil) {
        t.Errorf("Received unexpected error:\n%+v", err);
    }
}

} // end apitesting_package
