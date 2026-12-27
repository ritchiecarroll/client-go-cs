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

namespace go.k8s.io.apimachinery.pkg.apis.meta;

using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using conversion = global::go.k8s.io.apimachinery.pkg.conversion_package;
using global::go.k8s.io.apimachinery.pkg;

partial class internalversion_package {

public static error Convert_v1_ListOptions_To_internalversion_ListOptions(ж<v1.ListOptions> @in, ж<ListOptions> @out, conversion.Scope s) {
    return autoConvert_v1_ListOptions_To_internalversion_ListOptions(@in, @out, s);
}

public static error Convert_internalversion_ListOptions_To_v1_ListOptions(ж<ListOptions> @in, ж<v1.ListOptions> @out, conversion.Scope s) {
    return autoConvert_internalversion_ListOptions_To_v1_ListOptions(@in, @out, s);
}

} // end internalversion_package
