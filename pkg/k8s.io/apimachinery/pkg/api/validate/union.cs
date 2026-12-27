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
using reflect = reflect_package;
using strings = strings_package;
using operation = global::go.k8s.io.apimachinery.pkg.api.operation_package;
using field = global::go.k8s.io.apimachinery.pkg.util.validation.field_package;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.util.validation;
using ꓸꓸꓸUnionMember = variadic<validate_package.UnionMember>;

partial class validate_package {

public delegate V ExtractorFn<T, V>(T obj);

partial struct UnionValidationOptions {
    public Func<ж<field.Path>, slice<@string>, ж<field.Error>> ErrorForEmpty;
    public Func<ж<field.Path>, slice<@string>, slice<@string>, ж<field.Error>> ErrorForMultiple;
}

public static field.ErrorList Union<T>(context.Context _, operation.Operation op, ж<field.Path> fldPath, T obj, T oldObj, ж<UnionMembership> union, params variadic<ExtractorFn<T, bool>> isSetFnsʗp) {
    var isSetFns = isSetFnsʗp;

    var options = new UnionValidationOptions(
        ErrorForEmpty: [GoFunc("Union[...].func1")] (ж<field.Path> fldPathΔ1, slice<@string> allFields) => field.Invalid(fldPathΔ1, "",
                fmt.Sprintf("must specify one of: %s"u8, strings.Join(allFields, ", "))),
        ErrorForMultiple: [GoFunc("Union[...].func2")] (ж<field.Path> fldPathΔ2, slice<@string> specifiedFields, slice<@string> allFields) => field.Invalid(fldPathΔ2, fmt.Sprintf("{%s}"u8, strings.Join(specifiedFields, ", ")),
                fmt.Sprintf("must specify exactly one of: %s"u8, strings.Join(allFields, ", ")))
    );

    return unionValidate(op, fldPath, obj, oldObj, union, options, isSetFns.ꓸꓸꓸ).WithOrigin("union");
}

public static field.ErrorList /*errs*/ DiscriminatedUnion<T, D>(context.Context _, operation.Operation op, ж<field.Path> fldPath, T obj, T oldObj, ж<UnionMembership> Ꮡunion, ExtractorFn<T, D> discriminatorExtractor, params variadic<ExtractorFn<T, bool>> isSetFnsʗp)
    where D : /* ~string */ IByteSeq<D, byte>, IAdditionOperators<D, D, D>, IEqualityOperators<D, D, bool>, IComparisonOperators<D, D, bool>, new()
{
    field.ErrorList errs = default;
    var isSetFns = isSetFnsʗp.sslice();
    obj = obj.ΔCopy();
    oldObj = oldObj.ΔCopy();
    ref var union = ref Ꮡunion.DerefOrNull();

    if (len(union.members) != len(isSetFns)) {
        return new field.ErrorList(new ж<field.Error>[]{
            field.InternalError(fldPath,
                fmt.Errorf("number of extractors (%d) does not match number of union members (%d)"u8,
                    len(isSetFns), len(union.members)))
        }.slice());
    }
    var hasOldValue = !reflect.ValueOf((oldObj.ΔCopy()).OrTypedNilOf()).IsZero();
    bool changed = default;
    var discriminatorValue = discriminatorExtractor(obj);
    if (op.Type == operation.Update) {
        var oldDiscriminatorValue = discriminatorExtractor(oldObj);
        changed = !AreEqual(discriminatorValue, oldDiscriminatorValue);
    }

    foreach (var (i, fieldIsSet) in range(isSetFns)) {
        var member = union.members[i];
        var isDiscriminatedMember = discriminatorValue.ToGoString() == member.discriminatorValue;
        var newIsSet = fieldIsSet(obj);
        if (op.Type == operation.Update && !changed) {
            var oldIsSet = fieldIsSet(oldObj);
            changed = changed || newIsSet != oldIsSet;
        }
        if (newIsSet && !isDiscriminatedMember) {
            errs = append(errs, field.Invalid(fldPath.Child(member.fieldName), "",
                fmt.Sprintf("may only be specified when `%s` is %q"u8, union.discriminatorName, member.discriminatorValue)));
        } else if (!newIsSet && isDiscriminatedMember) {
            errs = append(errs, field.Invalid(fldPath.Child(member.fieldName), "",
                fmt.Sprintf("must be specified when `%s` is %q"u8, union.discriminatorName, discriminatorValue)));
        }
    }
    if (op.Type == operation.Update && hasOldValue && !changed) {
        return default;
    }
    return errs.WithOrigin("union");
}

partial struct UnionMember {
    internal @string fieldName;
    internal @string discriminatorValue;
}

public static UnionMember NewUnionMember(@string fieldName) {
    return new UnionMember(fieldName: fieldName);
}

public static UnionMember NewDiscriminatedUnionMember(@string fieldName, @string discriminatorValue) {
    return new UnionMember(fieldName: fieldName, discriminatorValue: discriminatorValue);
}

partial struct UnionMembership {
    internal @string discriminatorName;
    internal slice<UnionMember> members;
}

public static ж<UnionMembership> NewUnionMembership(params ꓸꓸꓸUnionMember memberʗp) {
    var member = memberʗp;

    return NewDiscriminatedUnionMembership(""u8, member.ꓸꓸꓸ);
}

public static ж<UnionMembership> NewDiscriminatedUnionMembership(@string discriminatorFieldName, params ꓸꓸꓸUnionMember membersʗp) {
    var members = membersʗp.slice();

    return Ꮡ(new UnionMembership(
        discriminatorName: discriminatorFieldName,
        members: members
    ));
}

internal static slice<@string> allFields⁔(/*this*/ UnionMembership u) {
    var memberNames = new slice<@string>(0, len(u.members));
    foreach (var (_, f) in range(u.members)) {
        memberNames = append(memberNames, fmt.Sprintf("`%s`"u8, f.fieldName));
    }
    return memberNames;
}

internal static field.ErrorList unionValidate<T>(operation.Operation op, ж<field.Path> fldPath, T obj, T oldObj, ж<UnionMembership> Ꮡunion, UnionValidationOptions options, params variadic<ExtractorFn<T, bool>> isSetFnsʗp) {
    var isSetFns = isSetFnsʗp.sslice();
    obj = obj.ΔCopy();
    oldObj = oldObj.ΔCopy();
    ref var union = ref Ꮡunion.DerefOrNull();

    if (len(union.members) != len(isSetFns)) {
        return new field.ErrorList(new ж<field.Error>[]{
            field.InternalError(fldPath,
                fmt.Errorf("number of extractors (%d) does not match number of union members (%d)"u8,
                    len(isSetFns), len(union.members)))
        }.slice());
    }

    var hasOldValue = !reflect.ValueOf((oldObj.ΔCopy()).OrTypedNilOf()).IsZero();
    slice<@string> specifiedFields = default;
    bool changed = default;
    foreach (var (i, fieldIsSet) in range(isSetFns)) {
        var newIsSet = fieldIsSet(obj);
        if (op.Type == operation.Update && !changed) {
            var oldIsSet = fieldIsSet(oldObj);
            changed = changed || newIsSet != oldIsSet;
        }
        if (newIsSet) {
            specifiedFields = append(specifiedFields, union.members[i].fieldName);
        }
    }

    if (op.Type == operation.Update && hasOldValue && !changed) {
        return default;
    }

    field.ErrorList errs = default;

    if (len(specifiedFields) > 1 && options.ErrorForMultiple != nil) {
        errs = append(errs, options.ErrorForMultiple(fldPath, specifiedFields, Ꮡunion.allFields()));
    }

    if (len(specifiedFields) == 0 && options.ErrorForEmpty != nil) {
        errs = append(errs, options.ErrorForEmpty(fldPath, Ꮡunion.allFields()));
    }

    return errs;
}

} // end validate_package
