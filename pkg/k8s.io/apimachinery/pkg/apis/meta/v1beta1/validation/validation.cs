/*
Copyright 2018 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.apis.meta.v1beta1;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using field = global::go.k8s.io.apimachinery.pkg.util.validation.field_package;
using global::go.k8s.io.apimachinery.pkg.util.validation;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class validation_package {

public static field.ErrorList ValidateTableOptions(ж<metav1.TableOptions> Ꮡopts) {
    ref var opts = ref Ꮡopts.DerefOrNull();

    field.ErrorList allErrs = default;
    var exprᴛ1 = opts.IncludeObject;
    switch (ᐧ) {
    case {} when exprᴛ1 == metav1.IncludeMetadata || exprᴛ1 == metav1.IncludeNone || exprᴛ1 == metav1.IncludeObject || exprᴛ1 == (metav1.IncludeObjectPolicy)(""u8): {
        break;
    }
    default: {
        allErrs = append(allErrs, field.Invalid(field.NewPath("includeObject"), opts.IncludeObject, "must be 'Metadata', 'Object', 'None', or empty"));
        break;
    }}

    return allErrs;
}

} // end validation_package
