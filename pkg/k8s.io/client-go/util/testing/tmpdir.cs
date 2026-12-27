/*
Copyright 2016 The Kubernetes Authors.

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

partial class testing_package {

public static (@string, error) MkTmpdir(@string prefix) {
    var (tmpDir, err) = os.MkdirTemp(os.TempDir(), prefix);
    if (err != nil) {
        return ("", err);
    }
    return (tmpDir, default);
}

public static @string MkTmpdirOrDie(@string prefix) {
    var (tmpDir, err) = MkTmpdir(prefix);
    if (err != nil) {
        throw panic(err);
    }
    return tmpDir;
}

} // end testing_package
