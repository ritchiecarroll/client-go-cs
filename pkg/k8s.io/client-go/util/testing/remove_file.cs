/*
Copyright 2023 The Kubernetes Authors.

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

using os = os_package;
using testing = global::go.testing_package;
using global::go;
using ꓸꓸꓸжosꓸFile = variadic<ж<os_package.File>>;

partial class testing_package {

public static void CloseAndRemove(ж<testing.T> t, params ꓸꓸꓸжosꓸFile filesʗp) {
    var files = filesʗp.sslice();

    t.Helper();
    foreach (var (_, f) in range(files)) {
        if (f == nil) {
            continue;
        }
        {
            var err = f.Close(); if (err != nil) {
                t.Fatalf("Error closing %s: %v", f.Name(), err);
            }
        }
        {
            var err = os.Remove(f.Name()); if (err != nil) {
                t.Fatalf("Error removing %s: %v", f.Name(), err);
            }
        }
    }
}

} // end testing_package
