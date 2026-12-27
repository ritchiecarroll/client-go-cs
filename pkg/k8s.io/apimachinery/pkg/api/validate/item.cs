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
using operation = global::go.k8s.io.apimachinery.pkg.api.operation_package;
using field = global::go.k8s.io.apimachinery.pkg.util.validation.field_package;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.util.validation;

partial class validate_package {

public delegate bool MatchItemFunc<T>(T _);

public static field.ErrorList ValSliceItem<TList, TItem>(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, TList newList, TList oldList, MatchItemFunc<ж<TItem>> match, MatchFunc<ж<TItem>> equiv, Func<context.Context, operation.Operation, ж<field.Path>, ж<TItem>, ж<TItem>, field.ErrorList> itemValidator)
    where TList : /* ~[]TItem */ ISlice<TItem>, ISupportMake<TList>, ISliceWrap<TList, TItem>, new()
{
    ж<TItem> matchedNew = default, matchedOld = default;
    nint newIndex = default;

    foreach (var i in range(len(newList))) {
        if (match(Ꮡ(newList, i))) {
            matchedNew = Ꮡ(newList, i);
            newIndex = i;
            break;
        }
    }
    if (matchedNew == nil) {
        return default;
    }

    foreach (var i in range(len(oldList))) {
        if (match(Ꮡ(oldList, i))) {
            matchedOld = Ꮡ(oldList, i);
            break;
        }
    }

    if (op.Type == operation.Update && matchedOld != nil && equiv(matchedNew, matchedOld)) {
        return default;
    }

    return itemValidator(ctx, op, fldPath.Index(newIndex), matchedNew, matchedOld);
}

public static field.ErrorList PtrSliceItem<TList, TItem>(context.Context ctx, operation.Operation op, ж<field.Path> fldPath, TList newList, TList oldList, MatchItemFunc<ж<TItem>> match, MatchFunc<ж<TItem>> equiv, Func<context.Context, operation.Operation, ж<field.Path>, ж<TItem>, ж<TItem>, field.ErrorList> itemValidator)
    where TList : /* ~[]*TItem */ ISlice<ж<TItem>>, ISupportMake<TList>, ISliceWrap<TList, ж<TItem>>, new()
{
    ж<TItem> matchedNew = default, matchedOld = default;
    nint newIndex = default;

    foreach (var i in range(len(newList))) {
        if (newList[i] == nil) {
            continue;
        }
        if (match(newList[i])) {
            matchedNew = newList[i];
            newIndex = i;
            break;
        }
    }
    if (matchedNew == nil) {
        return default;
    }

    foreach (var i in range(len(oldList))) {
        if (oldList[i] == nil) {
            continue;
        }
        if (match(oldList[i])) {
            matchedOld = oldList[i];
            break;
        }
    }

    if (op.Type == operation.Update && matchedOld != nil && equiv(matchedNew, matchedOld)) {
        return default;
    }

    return itemValidator(ctx, op, fldPath.Index(newIndex), matchedNew, matchedOld);
}

} // end validate_package
