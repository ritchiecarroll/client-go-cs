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

namespace go.k8s.io.apimachinery.pkg.api;

using context = context_package;
using fmt = fmt_package;
using strings = strings_package;
using operation = global::go.k8s.io.apimachinery.pkg.api.operation_package;
using field = global::go.k8s.io.apimachinery.pkg.util.validation.field_package;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.util.validation;

partial class validate_package {

public static field.ErrorList ZeroOrOneOfUnion<T>(context.Context _, operation.Operation op, ж<field.Path> fldPath, T obj, T oldObj, ж<UnionMembership> union, params variadic<ExtractorFn<T, bool>> isSetFnsʗp) {
    var isSetFns = isSetFnsʗp;

    var options = new UnionValidationOptions(
        ErrorForEmpty: default,
        ErrorForMultiple: [GoFunc("ZeroOrOneOfUnion[...].func1")] (ж<field.Path> fldPathΔ1, slice<@string> specifiedFields, slice<@string> allFields) => field.Invalid(fldPathΔ1, fmt.Sprintf("{%s}"u8, strings.Join(specifiedFields, ", ")),
                fmt.Sprintf("must specify at most one of: %s"u8, strings.Join(allFields, ", "))).WithOrigin("zeroOrOneOf")
    );

    var errs = unionValidate(op, fldPath, obj, oldObj, union, options, isSetFns.ꓸꓸꓸ);
    return errs;
}

} // end validate_package
