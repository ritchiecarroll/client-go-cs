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

using context = context_package;
using fmt = fmt_package;
using operation = global::go.k8s.io.apimachinery.pkg.api.operation_package;
using field = global::go.k8s.io.apimachinery.pkg.util.validation.field_package;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.util.validation;

partial class validate_package {

public static partial field.ErrorList IfOption<T>(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, T value, T oldValue, @string optionName, bool enabled, Func<context.Context, operation.Operation, ж<field.Path>, T, T, field.ErrorList> validator) {
    value = value.ΔCopy();
    oldValue = oldValue.ΔCopy();

    var (on, defined) = op.HasOption(optionName);
    if (!defined) {
        return new field.ErrorList(new ж<field.Error>[]{field.InternalError(fldPath, fmt.Errorf("undefined validation option %q"u8, optionName))}.slice());
    }
    if (on == enabled) {
        return validator(ctx, op, fldPath, value, oldValue);
    }
    return default;
}

} // end validate_package
