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
using slices = slices_package;
using operation = global::go.k8s.io.apimachinery.pkg.api.operation_package;
using sets = global::go.k8s.io.apimachinery.pkg.util.sets_package;
using field = global::go.k8s.io.apimachinery.pkg.util.validation.field_package;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.util;
using global::go.k8s.io.apimachinery.pkg.util.validation;

partial class validate_package {

public static field.ErrorList Enum<T>(context.Context _Δp0, operation.Operation op, ж<field.Path> fldPath, ж<T> Ꮡvalue, ж<T> _Δp4, sets.Set<T> validValues, slice<EnumExclusion<T>> exclusions)
    where T : /* ~string */ IByteSeq<T, byte>, IAdditionOperators<T, T, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    ref var value = ref Ꮡvalue.DerefOrNull();

    if (Ꮡvalue == nil) {
        return default;
    }
    var (excluded, err) = isExcluded(op, exclusions, value);
    if (err != nil) {
        return new field.ErrorList(new ж<field.Error>[]{field.InternalError(fldPath, err)}.slice());
    }
    if (!validValues.Has(value) || excluded) {
        var (supported, errΔ1) = supportedValues(op, validValues, exclusions);
        if (errΔ1 != nil) {
            return new field.ErrorList(new ж<field.Error>[]{field.InternalError(fldPath, errΔ1)}.slice());
        }
        return new field.ErrorList(new ж<field.Error>[]{field.NotSupported<T>(fldPath, value, supported)}.slice());
    }
    return default;
}

internal static (slice<T>, error) supportedValues<T>(operation.Operation op, sets.Set<T> values, slice<EnumExclusion<T>> exclusions)
    where T : /* ~string */ IByteSeq<T, byte>, IAdditionOperators<T, T, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    var res = new slice<T>(0, len(values));
    foreach (var (key, _) in values) {
        var (excluded, err) = isExcluded(op, exclusions, key);
        if (err != nil) {
            return (default, err);
        }
        if (excluded) {
            continue;
        }
        res = append(res, key);
    }
    slices.Sort<slice<T>, T>(res);
    return (res, default);
}

partial struct EnumExclusion<T>
    where T : /* ~string */ IByteSeq<T, byte>, IAdditionOperators<T, T, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    public T Value;
    public bool ExcludeWhen;
    public @string Option;
}

internal static (bool, error) isExcluded<T>(operation.Operation op, slice<EnumExclusion<T>> exclusions, T value)
    where T : /* ~string */ IByteSeq<T, byte>, IAdditionOperators<T, T, T>, IEqualityOperators<T, T, bool>, IComparisonOperators<T, T, bool>, new()
{
    foreach (var (_, rule) in range(exclusions)) {
        var (on, defined) = op.HasOption(rule.Option);
        if (!defined) {
            return (false, fmt.Errorf("undefined validation option %q"u8, rule.Option));
        }
        if (AreEqual(rule.Value, value) && rule.ExcludeWhen == on) {
            return (true, default);
        }
    }
    return (false, default);
}

} // end validate_package
