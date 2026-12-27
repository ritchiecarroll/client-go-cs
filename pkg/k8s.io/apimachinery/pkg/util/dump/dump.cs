/*
Copyright 2021 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.util;

using dump = go.k8s.io.utils.dump_package;
using go.k8s.io.utils;

partial class dump_package {

public static @string Pretty(any a) {
    return dump.Pretty(a);
}

public static @string ForHash(any a) {
    return dump.ForHash(a);
}

public static @string OneLine(any a) {
    return dump.OneLine(a);
}

} // end dump_package
