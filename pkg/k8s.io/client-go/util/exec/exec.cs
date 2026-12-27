/*
Copyright 2014 The Kubernetes Authors.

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

namespace go.k8s.io.client_go.util;

partial class exec_package {

partial interface ExitError {
    @string String();
    @string Error();
    bool Exited();
    nint ExitStatus();
}

partial struct CodeExitError {
    public error Err;
    public nint Code;
}

internal static ExitError _ᴛ1ʗ = new CodeExitError();

internal static partial @string Error⁔(/*this*/ CodeExitError e) {
    return e.Err.Error();
}

internal static partial @string String⁔(/*this*/ CodeExitError e) {
    return e.Err.Error();
}

internal static bool Exited⁔(/*this*/ CodeExitError e) {
    return true;
}

internal static nint ExitStatus⁔(/*this*/ CodeExitError e) {
    return e.Code;
}

} // end exec_package
