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

namespace go.k8s.io.apimachinery.pkg.api;

using context = context_package;
using fmt = fmt_package;
using operation = global::go.k8s.io.apimachinery.pkg.api.operation_package;
using field = global::go.k8s.io.apimachinery.pkg.util.validation.field_package;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.util.validation;

partial class validate_package {

public static partial field.ErrorList DependentRequired<T>(context.Context _, operation.Operation op, ж<field.Path> fldPath, ж<T> obj, ж<T> oldObj, @string triggerName, ExtractorFn<ж<T>, bool> triggerIsSet, @string dependentName, ExtractorFn<ж<T>, bool> dependentIsSet) {
    if (obj == nil) {
        return default;
    }
    if (op.Type == operation.Update && oldObj != nil) {
        if (triggerIsSet(obj) == triggerIsSet(oldObj) && dependentIsSet(obj) == dependentIsSet(oldObj)) {
            return default;
        }
    }
    if (!triggerIsSet(obj)) {
        return default;
    }
    if (dependentIsSet(obj)) {
        return default;
    }
    return new field.ErrorList(new ж<field.Error>[]{
        field.Required(fldPath.Child(dependentName),
            fmt.Sprintf("must be set when %s is set"u8, triggerName)).WithOrigin("dependentRequired")
    }.slice());
}

public static partial field.ErrorList DependentForbidden<T>(context.Context _, operation.Operation op, ж<field.Path> fldPath, ж<T> obj, ж<T> oldObj, @string triggerName, ExtractorFn<ж<T>, bool> triggerIsSet, @string dependentName, ExtractorFn<ж<T>, bool> dependentIsSet) {
    if (obj == nil) {
        return default;
    }
    if (op.Type == operation.Update && oldObj != nil) {
        if (triggerIsSet(obj) == triggerIsSet(oldObj) && dependentIsSet(obj) == dependentIsSet(oldObj)) {
            return default;
        }
    }
    if (!triggerIsSet(obj)) {
        return default;
    }
    if (!dependentIsSet(obj)) {
        return default;
    }
    return new field.ErrorList(new ж<field.Error>[]{
        field.Forbidden(fldPath.Child(dependentName),
            fmt.Sprintf("may not be set when %s is set"u8, triggerName)).WithOrigin("dependentForbidden")
    }.slice());
}

} // end validate_package
