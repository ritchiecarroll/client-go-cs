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

namespace go.k8s.io.apimachinery.pkg.util.validation;

using json = encoding.json_package;
using fmt = fmt_package;
using strconv = strconv_package;
using strings = strings_package;
using utilerrors = go.k8s.io.apimachinery.pkg.util.errors_package;
using sets = go.k8s.io.apimachinery.pkg.util.sets_package;
using encoding;
using errors = go.k8s.io.apimachinery.pkg.util.errors_package;
using go.k8s.io.apimachinery.pkg.util;
using ꓸꓸꓸerrorsꓸMatcher = variadic<go.k8s.io.apimachinery.pkg.util.errors_package.Matcher>;

partial class field_package {

partial struct Error {
    public ErrorType Type;
    public @string Field;
    public any BadValue;
    public @string Detail;
    public @string Origin;
    public bool CoveredByDeclarative;
    public bool FromImperative;
    public bool ShortCircuit;
    public bool ShortCircuitedInDeclarative;
    public ValidationStabilityLevel ValidationStabilityLevel;
}

partial struct ValidationStabilityLevel /*num:nint*/;

internal static ValidationStabilityLevel stabilityLevelUnknown => /* iota */ 0;
internal static ValidationStabilityLevel stabilityLevelAlpha => 1;
internal static ValidationStabilityLevel stabilityLevelBeta => 2;

internal static @string String⁔(/*this*/ ValidationStabilityLevel v) {
    switch (v) {
    case var ᴛ when ᴛ == stabilityLevelAlpha: {
        return "alpha";
    }
    case var ᴛ when ᴛ == stabilityLevelBeta: {
        return "beta";
    }
    default: {
        return "unknown";
    }}

}

internal static error _ᴛ1ʗ = new Errorжerror(Ꮡ(new Error()));

internal static bool IsAlpha⁔(/*this*/ ref Error e) {
    return e.ValidationStabilityLevel == stabilityLevelAlpha;
}

internal static bool IsBeta⁔(/*this*/ ref Error e) {
    return e.ValidationStabilityLevel == stabilityLevelBeta;
}

internal static @string Error⁔(/*this*/ ref Error e) {
    var evalᴛ1 = e.ErrorBody();
    return fmt.Sprintf("%s: %s"u8, e.Field, evalᴛ1);
}

partial struct OmitValueType {
}

internal static OmitValueType omitValue = new OmitValueType();

internal static @string ErrorBody⁔(/*this*/ ref Error e) {
    @string s = default;
    var exprᴛ1 = e.Type;
    switch (ᐧ) {
    case {} when exprᴛ1 == ErrorTypeRequired || exprᴛ1 == ErrorTypeForbidden || exprᴛ1 == ErrorTypeTooLong || exprᴛ1 == ErrorTypeTooShort || exprᴛ1 == ErrorTypeInternal: {
        s = e.Type.String();
        break;
    }
    case {} when exprᴛ1 == ErrorTypeInvalid || exprᴛ1 == ErrorTypeTypeInvalid || exprᴛ1 == ErrorTypeNotSupported || exprᴛ1 == ErrorTypeNotFound || exprᴛ1 == ErrorTypeDuplicate || exprᴛ1 == ErrorTypeTooMany || exprᴛ1 == ErrorTypeTooFew: {
        if (AreEqual(e.BadValue, omitValue)) {
            s = e.Type.String();
            break;
        }
        switch (e.BadValue.type()) {
        case int64 _:
        case int32 _:
        case float64 _:
        case float32 _:
        case bool _: {
            var t = e.BadValue;
            s = fmt.Sprintf("%s: %v"u8, e.Type, t);
            break;
        }
        case @string t: {
            s = fmt.Sprintf("%s: %q"u8, e.Type, t);
            break;
        }
        default: {
            var t = e.BadValue;
            @string valstr = "";
            var (jb, err) = json.Marshal(e.BadValue);
            if (err == nil) {
                valstr = (@string)jb;
            } else if (e.BadValue._<fmt.Stringer>(out var stringer)) {
                valstr = stringer.String();
            } else {
                valstr = fmt.Sprintf("%#v"u8, e.BadValue);
            }
            s = fmt.Sprintf("%s: %s"u8, e.Type, valstr);
            break;
        }}
        break;
    }
    default: {
        var @internal = InternalError(nil, fmt.Errorf("unhandled error code: %s: please report this"u8, e.Type));
        s = @internal.ErrorBody();
        break;
    }}

    if (len(e.Detail) != 0) {
        s += fmt.Sprintf(": %s"u8, e.Detail);
    }

    return s;
}

internal static ж<Error> WithOrigin⁔(/*this*/ ж<Error> Ꮡe, @string o) {
    ref var e = ref Ꮡe.DerefOrNull();

    e.Origin = o;
    return Ꮡe;
}

internal static ж<Error> MarkCoveredByDeclarative⁔(/*this*/ ж<Error> Ꮡe) {
    ref var e = ref Ꮡe.DerefOrNull();

    e.CoveredByDeclarative = true;
    return Ꮡe;
}

partial struct ErrorType /*@string*/;

public static readonly ErrorType ErrorTypeNotFound = "FieldValueNotFound"u8;
public static readonly ErrorType ErrorTypeRequired = "FieldValueRequired"u8;
public static readonly ErrorType ErrorTypeDuplicate = "FieldValueDuplicate"u8;
public static readonly ErrorType ErrorTypeInvalid = "FieldValueInvalid"u8;
public static readonly ErrorType ErrorTypeNotSupported = "FieldValueNotSupported"u8;
public static readonly ErrorType ErrorTypeForbidden = "FieldValueForbidden"u8;
public static readonly ErrorType ErrorTypeTooLong = "FieldValueTooLong"u8;
public static readonly ErrorType ErrorTypeTooMany = "FieldValueTooMany"u8;
public static readonly ErrorType ErrorTypeTooFew = "FieldValueTooFew"u8;
public static readonly ErrorType ErrorTypeInternal = "InternalError"u8;
public static readonly ErrorType ErrorTypeTypeInvalid = "FieldValueTypeInvalid"u8;
public static readonly ErrorType ErrorTypeTooShort = "FieldValueTooShort"u8;

internal static @string String⁔(/*this*/ ErrorType t) {
    switch (ᐧ) {
    case {} when t == ErrorTypeNotFound: {
        return "Not found";
    }
    case {} when t == ErrorTypeRequired: {
        return "Required value";
    }
    case {} when t == ErrorTypeDuplicate: {
        return "Duplicate value";
    }
    case {} when t == ErrorTypeInvalid: {
        return "Invalid value";
    }
    case {} when t == ErrorTypeNotSupported: {
        return "Unsupported value";
    }
    case {} when t == ErrorTypeForbidden: {
        return "Forbidden";
    }
    case {} when t == ErrorTypeTooLong: {
        return "Too long";
    }
    case {} when t == ErrorTypeTooMany: {
        return "Too many";
    }
    case {} when t == ErrorTypeTooFew: {
        return "Too few";
    }
    case {} when t == ErrorTypeInternal: {
        return "Internal error";
    }
    case {} when t == ErrorTypeTypeInvalid: {
        return "Invalid value";
    }
    case {} when t == ErrorTypeTooShort: {
        return "Too short";
    }
    default: {
        return fmt.Sprintf("<unknown error %q>"u8, (@string)t);
    }}

}

public static ж<Error> TypeInvalid(ж<Path> field, any value, @string detail) {
    return Ꮡ(new Error(
        Type: ErrorTypeTypeInvalid,
        Field: field.String(),
        BadValue: value,
        Detail: detail
    ));
}

public static ж<Error> NotFound(ж<Path> field, any value) {
    return Ꮡ(new Error(
        Type: ErrorTypeNotFound,
        Field: field.String(),
        BadValue: value
    ));
}

public static ж<Error> Required(ж<Path> field, @string detail) {
    return Ꮡ(new Error(
        Type: ErrorTypeRequired,
        Field: field.String(),
        Detail: detail,
        BadValue: (@string)""u8
    ));
}

public static ж<Error> Duplicate(ж<Path> field, any value) {
    return Ꮡ(new Error(
        Type: ErrorTypeDuplicate,
        Field: field.String(),
        BadValue: value
    ));
}

public static ж<Error> Invalid(ж<Path> field, any value, @string detail) {
    return Ꮡ(new Error(
        Type: ErrorTypeInvalid,
        Field: field.String(),
        BadValue: value,
        Detail: detail
    ));
}

public static ж<Error> NotSupported<T>(ж<Path> field, any value, slice<T> validValues)
    where T : /* ~string */ IByteSeq<T, byte>, IAdditionOperators<T, T, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    ref var detail = ref heap<@string>("", out var Ꮡdetail);
    if (len(validValues) > 0) {
        var quotedValues = new slice<@string>(len(validValues));
        foreach (var (i, v) in range(validValues)) {
            quotedValues[i] = strconv.Quote(fmt.Sprint(v));
        }
        detail = "supported values: "u8 + strings.Join(quotedValues, ", ");
    }
    return Ꮡ(new Error(
        Type: ErrorTypeNotSupported,
        Field: field.String(),
        BadValue: value,
        Detail: detail
    ));
}

public static ж<Error> Forbidden(ж<Path> field, @string detail) {
    return Ꮡ(new Error(
        Type: ErrorTypeForbidden,
        Field: field.String(),
        Detail: detail,
        BadValue: (@string)""u8
    ));
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
internal static readonly object valueOmittedˢ = (@string)"<value omitted>"u8;

public static ж<Error> TooLong(ж<Path> field, any _, nint maxLength) {
    ref var msg = ref heap(new @string(), out var Ꮡmsg);
    if (maxLength >= 0) {
        @string bs = "bytes";
        if (maxLength == 1) {
            bs = "byte";
        }
        msg = fmt.Sprintf("may not be more than %d %s"u8, maxLength, bs);
    } else {
        msg = "value is too long";
    }
    return Ꮡ(new Error(
        Type: ErrorTypeTooLong,
        Field: field.String(),
        BadValue: valueOmittedˢ,
        Detail: msg
    ));
}

public static ж<Error> TooLongCharacters<T>(ж<Path> field, T _, nint maxLength)
    where T : /* ~string */ IByteSeq<T, byte>, IAdditionOperators<T, T, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    ref var msg = ref heap(new @string(), out var Ꮡmsg);
    if (maxLength >= 0) {
        @string bs = "characters";
        if (maxLength == 1) {
            bs = "character";
        }
        msg = fmt.Sprintf("may not be more than %d %s"u8, maxLength, bs);
    } else {
        msg = "value is too long";
    }
    return Ꮡ(new Error(
        Type: ErrorTypeTooLong,
        Field: field.String(),
        BadValue: valueOmittedˢ,
        Detail: msg
    ));
}

public static ж<Error> TooLongMaxLength(ж<Path> field, any value, nint maxLength) {
    return TooLong(field, "", maxLength);
}

public static ж<Error> TooMany(ж<Path> field, nint actualQuantity, nint maxQuantity) {
    ref var msg = ref heap(new @string(), out var Ꮡmsg);

    if (maxQuantity >= 0) {
        @string @is = "items";
        if (maxQuantity == 1) {
            @is = "item";
        }
        msg = fmt.Sprintf("must have at most %d %s"u8, maxQuantity, @is);
    } else {
        msg = "has too many items";
    }

    any actual = default;
    if (actualQuantity >= 0) {
        actual = actualQuantity;
    } else {
        actual = omitValue;
    }

    return Ꮡ(new Error(
        Type: ErrorTypeTooMany,
        Field: field.String(),
        BadValue: actual,
        Detail: msg
    ));
}

public static partial ж<Error> InternalError(ж<Path> field, error err) {
    return Ꮡ(new Error(
        Type: ErrorTypeInternal,
        Field: field.String(),
        BadValue: err,
        Detail: err.Error()
    ));
}

public static ж<Error> TooShort<T>(ж<Path> field, T value, nint minLength)
    where T : /* ~string */ IByteSeq<T, byte>, IAdditionOperators<T, T, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    ref var msg = ref heap(new @string(), out var Ꮡmsg);
    if (minLength >= 0) {
        @string bs = "characters";
        if (minLength == 1) {
            bs = "character";
        }
        msg = fmt.Sprintf("must be at least %d %s"u8, minLength, bs);
    } else {
        msg = "value is too short";
    }
    return Ꮡ(new Error(
        Type: ErrorTypeTooShort,
        Field: field.String(),
        BadValue: value,
        Detail: msg
    ));
}

partial struct ErrorList /*[]ж<Error>*/;

public static utilerrors.Matcher NewErrorTypeMatcher(ErrorType t) {
    return [GoFunc("NewErrorTypeMatcher.func1")] (error err) => {
        var (e, ok) = err._<ж<Error>>(ᐧ); if (ok) {
            return e.Type == t;
        }
        return false;
    };
}

internal static ErrorList WithOrigin⁔(/*this*/ ErrorList list, @string origin) {
    foreach (var (_, err) in range<ж<Error>>(list)) {
        err.Origin = origin;
    }
    return list;
}

internal static ErrorList MarkCoveredByDeclarative⁔(/*this*/ ErrorList list) {
    foreach (var (_, err) in range<ж<Error>>(list)) {
        err.CoveredByDeclarative = true;
    }
    return list;
}

internal static ErrorList PrefixDetail⁔(/*this*/ ErrorList list, @string prefix) {
    foreach (var (_, err) in range<ж<Error>>(list)) {
        err.Detail = prefix + err.Detail;
    }
    return list;
}

internal static utilerrors.Aggregate ToAggregate⁔(/*this*/ ErrorList list) {
    if (len(list) == 0) {
        return default;
    }
    var errs = new slice<error>(0, len(list));
    var errorMsgs = sets.NewString();
    foreach (var (_, err) in range<ж<Error>>(list)) {
        @string msg = fmt.Sprintf("%v"u8, err.OrTypedNil());
        if (errorMsgs.Has(msg)) {
            continue;
        }
        errorMsgs.Insert(msg);
        errs = append(errs, (error)(new Errorжerror(err)));
    }
    return utilerrors.NewAggregate(errs);
}

internal static ErrorList fromAggregate(utilerrors.Aggregate agg) {
    var errs = agg.Errors();
    var list = new ErrorList(len(errs));
    foreach (var i in range(len(errs))) {
        list[i] = errs[i]._<ж<Error>>();
    }
    return list;
}

internal static ErrorList Filter⁔(/*this*/ ErrorList list, params ꓸꓸꓸerrorsꓸMatcher fnsʗp) {
    var fns = fnsʗp;

    var err = utilerrors.FilterOut(list.ToAggregate(), fns.ꓸꓸꓸ);
    if (err == nil) {
        return default;
    }
    return fromAggregate(err._<utilerrors.Aggregate>());
}

internal static ErrorList ExtractCoveredByDeclarative⁔(/*this*/ ErrorList list) {
    var newList = new ErrorList(new ж<Error>[]{}.slice());
    foreach (var (_, err) in range<ж<Error>>(list)) {
        if (err.CoveredByDeclarative) {
            newList = append(newList, err);
        }
    }
    return newList;
}

internal static ж<Error> MarkAlpha⁔(/*this*/ ж<Error> Ꮡe) {
    ref var e = ref Ꮡe.DerefOrNull();

    e.ValidationStabilityLevel = stabilityLevelAlpha;
    return Ꮡe;
}

internal static ж<Error> MarkShortCircuitedInDV⁔(/*this*/ ж<Error> Ꮡe) {
    ref var e = ref Ꮡe.DerefOrNull();

    e.ShortCircuitedInDeclarative = true;
    return Ꮡe;
}

internal static ErrorList MarkAlpha⁔(/*this*/ ErrorList list) {
    foreach (var (_, err) in range<ж<Error>>(list)) {
        err.ValidationStabilityLevel = stabilityLevelAlpha;
    }
    return list;
}

internal static ж<Error> MarkBeta⁔(/*this*/ ж<Error> Ꮡe) {
    ref var e = ref Ꮡe.DerefOrNull();

    e.ValidationStabilityLevel = stabilityLevelBeta;
    return Ꮡe;
}

internal static ErrorList MarkBeta⁔(/*this*/ ErrorList list) {
    foreach (var (_, err) in range<ж<Error>>(list)) {
        err.ValidationStabilityLevel = stabilityLevelBeta;
    }
    return list;
}

internal static ж<Error> MarkFromImperative⁔(/*this*/ ж<Error> Ꮡe) {
    ref var e = ref Ꮡe.DerefOrNull();

    e.FromImperative = true;
    return Ꮡe;
}

internal static ErrorList MarkFromImperative⁔(/*this*/ ErrorList list) {
    foreach (var (_, err) in range<ж<Error>>(list)) {
        err.FromImperative = true;
    }
    return list;
}

internal static ErrorList MarkShortCircuit⁔(/*this*/ ErrorList list) {
    foreach (var (_, err) in range<ж<Error>>(list)) {
        err.ShortCircuit = true;
    }
    return list;
}

internal static ErrorList RemoveCoveredByDeclarative⁔(/*this*/ ErrorList list) {
    var newList = new ErrorList(new ж<Error>[]{}.slice());
    foreach (var (_, err) in range<ж<Error>>(list)) {
        if (!err.CoveredByDeclarative) {
            newList = append(newList, err);
        }
    }
    return newList;
}

public static ж<Error> TooFew(ж<Path> field, nint actualQuantity, nint minQuantity) {
    ref var msg = ref heap(new @string(), out var Ꮡmsg);

    if (minQuantity >= 0) {
        @string @is = "items";
        if (minQuantity == 1) {
            @is = "item";
        }
        msg = fmt.Sprintf("must have at least %d %s"u8, minQuantity, @is);
    } else {
        msg = "has too few items";
    }

    return Ꮡ(new Error(
        Type: ErrorTypeTooFew,
        Field: field.String(),
        BadValue: actualQuantity,
        Detail: msg
    ));
}

} // end field_package
