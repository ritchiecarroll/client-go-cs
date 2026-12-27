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

namespace go.k8s.io.apimachinery.pkg.util.net.testing;

using os = os_package;
using goruntime = runtime_package;
using testing = go.testing_package;
using go;

partial class nettesting_package {

public static @string MakeSocketNameForTest(testing.TB t, @string name) {
    @string sockname = name;
    var exprᴛ1 = goruntime.GOOS;
    switch (ᐧ) {
    case {} when exprᴛ1 == "darwin"u8 || exprᴛ1 == "windows"u8: {
        t.Cleanup([GoFunc("MakeSocketNameForTest.func1")] () => {
            _ = os.Remove(sockname);
        });
        break;
    }
    default: {
        sockname = "@"u8 + name;
        break;
    }}

    return sockname;
}

} // end nettesting_package
