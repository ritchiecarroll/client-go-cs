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
using strings = strings_package;
using operation = global::go.k8s.io.apimachinery.pkg.api.operation_package;
using content = global::go.k8s.io.apimachinery.pkg.api.validate.content_package;
using field = global::go.k8s.io.apimachinery.pkg.util.validation.field_package;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.api.validate;
using global::go.k8s.io.apimachinery.pkg.util.validation;

partial class validate_package {

internal static readonly @string uuidErrorMessage = "must be a lowercase UUID in 8-4-4-4-12 format"u8;
internal static readonly @string defaultResourceRequestsPrefix = "requests."u8;
internal static readonly @string resourceDefaultNamespacePrefix = "kubernetes.io/"u8;
internal static UntypedInt resourceDeviceMaxLength => 32;

public static field.ErrorList ShortName<T>(context.Context _Δp0, operation.Operation op, ж<field.Path> fldPath, ж<T> Ꮡvalue, ж<T> _Δp4)
    where T : /* ~string */ IByteSeq<T, byte>, IAdditionOperators<T, T, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    ref var value = ref Ꮡvalue.DerefOrNull();

    if (Ꮡvalue == nil) {
        return default;
    }
    field.ErrorList allErrs = default;
    foreach (var (_, msg) in range(content.IsDNS1123Label(value.ToGoString()))) {
        allErrs = append(allErrs, field.Invalid(fldPath, value, msg).WithOrigin("format=k8s-short-name"));
    }
    return allErrs;
}

public static field.ErrorList LongName<T>(context.Context _Δp0, operation.Operation op, ж<field.Path> fldPath, ж<T> Ꮡvalue, ж<T> _Δp4)
    where T : /* ~string */ IByteSeq<T, byte>, IAdditionOperators<T, T, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    ref var value = ref Ꮡvalue.DerefOrNull();

    if (Ꮡvalue == nil) {
        return default;
    }
    field.ErrorList allErrs = default;
    foreach (var (_, msg) in range(content.IsDNS1123Subdomain(value.ToGoString()))) {
        allErrs = append(allErrs, field.Invalid(fldPath, value, msg).WithOrigin("format=k8s-long-name"));
    }
    return allErrs;
}

public static field.ErrorList LabelKey<T>(context.Context _Δp0, operation.Operation op, ж<field.Path> fldPath, ж<T> Ꮡvalue, ж<T> _Δp4)
    where T : /* ~string */ IByteSeq<T, byte>, IAdditionOperators<T, T, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    ref var value = ref Ꮡvalue.DerefOrNull();

    if (Ꮡvalue == nil) {
        return default;
    }
    field.ErrorList allErrs = default;
    foreach (var (_, msg) in range(content.IsLabelKey(value.ToGoString()))) {
        allErrs = append(allErrs, field.Invalid(fldPath, value, msg).WithOrigin("format=k8s-label-key"));
    }
    return allErrs;
}

public static field.ErrorList PrefixedLabelKey<T>(context.Context _Δp0, operation.Operation op, ж<field.Path> fldPath, ж<T> Ꮡvalue, ж<T> _Δp4)
    where T : /* ~string */ IByteSeq<T, byte>, IAdditionOperators<T, T, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    ref var value = ref Ꮡvalue.DerefOrNull();

    if (Ꮡvalue == nil) {
        return default;
    }
    field.ErrorList allErrs = default;
    foreach (var (_, msg) in range(content.IsPrefixedLabelKey(value.ToGoString()))) {
        allErrs = append(allErrs, field.Invalid(fldPath, value, msg).WithOrigin("format=k8s-prefixed-label-key"));
    }
    return allErrs;
}

public static field.ErrorList LongNameCaseless<T>(context.Context _Δp0, operation.Operation op, ж<field.Path> fldPath, ж<T> Ꮡvalue, ж<T> _Δp4)
    where T : /* ~string */ IByteSeq<T, byte>, IAdditionOperators<T, T, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    ref var value = ref Ꮡvalue.DerefOrNull();

    if (Ꮡvalue == nil) {
        return default;
    }
    field.ErrorList allErrs = default;
    foreach (var (_, msg) in range(content.IsDNS1123SubdomainCaseless(value.ToGoString()))) {
        allErrs = append(allErrs, field.Invalid(fldPath, value, msg).WithOrigin("format=k8s-long-name-caseless"));
    }
    return allErrs;
}

public static field.ErrorList LabelValue<T>(context.Context _Δp0, operation.Operation op, ж<field.Path> fldPath, ж<T> Ꮡvalue, ж<T> _Δp4)
    where T : /* ~string */ IByteSeq<T, byte>, IAdditionOperators<T, T, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    ref var value = ref Ꮡvalue.DerefOrNull();

    if (Ꮡvalue == nil) {
        return default;
    }
    field.ErrorList allErrs = default;
    foreach (var (_, msg) in range(content.IsLabelValue(value.ToGoString()))) {
        allErrs = append(allErrs, field.Invalid(fldPath, value, msg).WithOrigin("format=k8s-label-value"));
    }
    return allErrs;
}

public static field.ErrorList PathSegmentName<T>(context.Context _Δp0, operation.Operation op, ж<field.Path> fldPath, ж<T> Ꮡvalue, ж<T> _Δp4)
    where T : /* ~string */ IByteSeq<T, byte>, IAdditionOperators<T, T, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    ref var value = ref Ꮡvalue.DerefOrNull();

    if (Ꮡvalue == nil) {
        return default;
    }
    field.ErrorList allErrs = default;
    foreach (var (_, msg) in range(content.IsPathSegmentName(value.ToGoString()))) {
        allErrs = append(allErrs, field.Invalid(fldPath, value, msg).WithOrigin("format=k8s-path-segment-name"));
    }
    return allErrs;
}

public static field.ErrorList UUID<T>(context.Context _Δp0, operation.Operation op, ж<field.Path> fldPath, ж<T> Ꮡvalue, ж<T> _Δp4)
    where T : /* ~string */ IByteSeq<T, byte>, IAdditionOperators<T, T, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    ref var value = ref Ꮡvalue.DerefOrNull();

    if (Ꮡvalue == nil) {
        return default;
    }
    @string val = value.ToGoString();
    if (len(val) != 36) {
        return new field.ErrorList(new ж<field.Error>[]{field.Invalid(fldPath, val, uuidErrorMessage).WithOrigin("format=k8s-uuid")}.slice());
    }
    for (nint idx = 0; idx < len(val); idx++) {
        var character = val[idx];
        switch (idx) {
        case 8 or 13 or 18 or 23: {
            if (character != '-') {
                return new field.ErrorList(new ж<field.Error>[]{field.Invalid(fldPath, val, uuidErrorMessage).WithOrigin("format=k8s-uuid")}.slice());
            }
            break;
        }
        default: {
            if ((character < '0' || character > '9') && (character < 'a' || character > 'f')) {
                return new field.ErrorList(new ж<field.Error>[]{field.Invalid(fldPath, val, uuidErrorMessage).WithOrigin("format=k8s-uuid")}.slice());
            }
            break;
        }}

    }
    return default;
}

public static field.ErrorList ResourcePoolName<T>(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<T> Ꮡvalue, ж<T> _)
    where T : /* ~string */ IByteSeq<T, byte>, IAdditionOperators<T, T, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    ref var value = ref Ꮡvalue.DerefOrNull();

    if (Ꮡvalue == nil) {
        return default;
    }
    @string val = value.ToGoString();
    field.ErrorList allErrs = default;
    if (len(val) > 253) {
        allErrs = append(allErrs, field.TooLong(fldPath, val, 253));
    }
    var parts = strings.Split(val, "/");
    foreach (var (i, vᴛ1) in range(parts)) {
        ref var part = ref heap(new @string(), out var Ꮡpart);
        part = vᴛ1;

        if (len(part) == 0) {
            allErrs = append(allErrs, field.Invalid(fldPath, val, fmt.Sprintf("segment %d: must not be empty"u8, i)));
            continue;
        }
        allErrs = appendꓸꓸꓸ(allErrs, LongName(ctx, op, fldPath, Ꮡpart, nil).PrefixDetail(fmt.Sprintf("segment %d: "u8, i)));
    }
    return allErrs.WithOrigin("format=k8s-resource-pool-name");
}

public static field.ErrorList ExtendedResourceName<T>(context.Context _Δp0, operation.Operation op, ж<field.Path> fldPath, ж<T> Ꮡvalue, ж<T> _Δp4)
    where T : /* ~string */ IByteSeq<T, byte>, IAdditionOperators<T, T, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    ref var value = ref Ꮡvalue.DerefOrNull();

    if (Ꮡvalue == nil) {
        return default;
    }
    @string val = value.ToGoString();
    var allErrs = new field.ErrorList(new ж<field.Error>[]{}.slice());
    if (!strings.Contains(val, "/")) {
        allErrs = append(allErrs, field.Invalid(fldPath, val, "a name must be a domain-prefixed path, such as 'example.com/my-prop'"));
    } else if (strings.Contains(val, resourceDefaultNamespacePrefix)) {
        allErrs = append(allErrs, field.Invalid(fldPath, val, fmt.Sprintf("must not have %q domain"u8, resourceDefaultNamespacePrefix)));
    }
    if (strings.HasPrefix(val, defaultResourceRequestsPrefix)) {
        allErrs = append(allErrs, field.Invalid(fldPath, val, fmt.Sprintf("must not have %q prefix"u8, defaultResourceRequestsPrefix)));
    }

    @string nameForQuota = fmt.Sprintf("%s%s"u8, defaultResourceRequestsPrefix, val);
    foreach (var (_, msg) in range(content.IsLabelKey(nameForQuota))) {
        allErrs = append(allErrs, field.Invalid(fldPath, val, msg));
    }
    return allErrs.WithOrigin("format=k8s-extended-resource-name");
}

internal static field.ErrorList resourcesQualifiedName<T>(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<T> Ꮡvalue, ж<T> _)
    where T : /* ~string */ IByteSeq<T, byte>, IAdditionOperators<T, T, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    ref var value = ref Ꮡvalue.DerefOrNull();

    if (Ꮡvalue == nil) {
        return default;
    }
    field.ErrorList allErrs = default;
    @string s = value.ToGoString();
    var parts = strings.Split(s, "/");
    switch (len(parts)) {
    case 1: {
        allErrs = appendꓸꓸꓸ(allErrs, validateCIdentifier(parts[0], resourceDeviceMaxLength, fldPath));
        break;
    }
    case 2: {
        if (len(parts[0]) == 0) {
            allErrs = append(allErrs, field.Invalid(fldPath, "", "prefix must not be empty"));
        } else {
            if (len(parts[0]) > 63) {
                allErrs = append(allErrs, field.TooLong(fldPath, parts[0], 63));
            }
            allErrs = appendꓸꓸꓸ(allErrs, LongName(ctx, op, fldPath, Ꮡ(parts, 0), nil).PrefixDetail("prefix: "));
        }
        if (len(parts[1]) == 0) {
            allErrs = append(allErrs, field.Invalid(fldPath, "", "name must not be empty"));
        } else {
            allErrs = appendꓸꓸꓸ(allErrs, validateCIdentifier(parts[1], resourceDeviceMaxLength, fldPath));
        }
        break;
    }}

    return allErrs;
}

public static field.ErrorList ResourceFullyQualifiedName<T>(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, ж<T> Ꮡvalue, ж<T> _)
    where T : /* ~string */ IByteSeq<T, byte>, IAdditionOperators<T, T, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    ref var value = ref Ꮡvalue.DerefOrNull();

    if (Ꮡvalue == nil) {
        return default;
    }
    field.ErrorList allErrs = default;
    ref var s = ref heap<@string>(value.ToGoString(), out var Ꮡs);
    allErrs = appendꓸꓸꓸ(allErrs, resourcesQualifiedName(ctx, op, fldPath, Ꮡs, nil));
    if (!strings.Contains(s, "/")) {
        allErrs = append(allErrs, field.Invalid(fldPath, s, "a fully qualified name must be a domain and a name separated by a slash"));
    }
    return allErrs.WithOrigin("format=k8s-resource-fully-qualified-name");
}

internal static field.ErrorList validateCIdentifier(@string id, nint length, ж<field.Path> fldPath) {
    field.ErrorList allErrs = default;
    if (len(id) > length) {
        allErrs = append(allErrs, field.TooLong(fldPath, id, length));
    }
    foreach (var (_, msg) in range(content.IsCIdentifier(id))) {
        allErrs = append(allErrs, field.Invalid(fldPath, id, msg));
    }
    return allErrs;
}

} // end validate_package
