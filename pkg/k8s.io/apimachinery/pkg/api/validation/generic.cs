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

namespace go.k8s.io.apimachinery.pkg.api;

using strings = strings_package;
using validation = global::go.k8s.io.apimachinery.pkg.util.validation_package;
using field = global::go.k8s.io.apimachinery.pkg.util.validation.field_package;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.apimachinery.pkg.util.validation;

partial class validation_package {

public static readonly @string IsNegativeErrorMsg = @"must be greater than or equal to 0"u8;

public delegate slice<@string> ValidateNameFunc(@string name, bool prefix);

public delegate field.ErrorList ValidateNameFuncWithErrors(ж<field.Path> fldPath, @string name);

public static slice<@string> NameIsDNSSubdomain(@string name, bool prefix) {
    if (prefix) {
        name = maskTrailingDash(name);
    }
    return validation.IsDNS1123Subdomain(name);
}

public static slice<@string> NameIsDNSLabel(@string name, bool prefix) {
    if (prefix) {
        name = maskTrailingDash(name);
    }
    return validation.IsDNS1123Label(name);
}

public static slice<@string> NameIsDNS1035Label(@string name, bool prefix) {
    if (prefix) {
        name = maskTrailingDash(name);
    }
    return validation.IsDNS1035Label(name);
}

public static readonly ж<Func<@string, bool, slice<@string>>> ᏑValidateNamespaceName = new StaticBox<Func<@string, bool, slice<@string>>>(NameIsDNSLabel);
public static ref Func<@string, bool, slice<@string>> ValidateNamespaceName => ref ((StaticBox<Func<@string, bool, slice<@string>>>)ᏑValidateNamespaceName).ValueSlot;

public static readonly ж<Func<@string, bool, slice<@string>>> ᏑValidateServiceAccountName = new StaticBox<Func<@string, bool, slice<@string>>>(NameIsDNSSubdomain);
public static ref Func<@string, bool, slice<@string>> ValidateServiceAccountName => ref ((StaticBox<Func<@string, bool, slice<@string>>>)ᏑValidateServiceAccountName).ValueSlot;

internal static @string maskTrailingDash(@string name) {
    if (len(name) > 1 && strings.HasSuffix(name, "-")) {
        return name.slice(0, len(name) - 2) + "a";
    }
    return name;
}

public static field.ErrorList ValidateNonnegativeField(int64 value, ж<field.Path> fldPath) {
    var allErrs = new field.ErrorList(new ж<field.Error>[]{}.slice());
    if (value < 0) {
        allErrs = append(allErrs, field.Invalid(fldPath, value, IsNegativeErrorMsg).WithOrigin("minimum"));
    }
    return allErrs;
}

} // end validation_package
