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

namespace go.k8s.io.apimachinery.pkg.util;

using fmt = fmt_package;
using reflect = reflect_package;
using sort = sort_package;
using strings = strings_package;
using unstructured = global::go.k8s.io.apimachinery.pkg.apis.meta.v1.unstructured_package;
using json = global::go.k8s.io.apimachinery.pkg.util.json_package;
using mergepatch = global::go.k8s.io.apimachinery.pkg.util.mergepatch_package;
using global::go.k8s.io.apimachinery.pkg.apis.meta.v1;
using global::go.k8s.io.apimachinery.pkg.util;
using ꓸꓸꓸJSONMap = variadic<strategicpatch_package.JSONMap>;
using ꓸꓸꓸmergepatchꓸPreconditionFunc = variadic<global::go.k8s.io.apimachinery.pkg.util.mergepatch_package.PreconditionFunc>;

partial class strategicpatch_package {

internal static readonly @string directiveMarker = "$patch"u8;
internal static readonly @string deleteDirective = "delete"u8;
internal static readonly @string replaceDirective = "replace"u8;
internal static readonly @string mergeDirective = "merge"u8;
internal static readonly @string retainKeysStrategy = "retainKeys"u8;
internal static readonly @string deleteFromPrimitiveListDirectivePrefix = "$deleteFromPrimitiveList"u8;
internal static readonly @string retainKeysDirective = "$retainKeys";
internal static readonly @string setElementOrderDirectivePrefix = "$setElementOrder"u8;

partial struct JSONMap /*map[@string, any]*/;

partial struct DiffOptions {
    public bool SetElementOrder;
    public bool IgnoreChangesAndAdditions;
    public bool IgnoreDeletions;
    public bool BuildRetainKeysDirective;
}

partial struct MergeOptions {
    public bool MergeParallelList;
    public bool IgnoreUnmatchedNulls;
}

public static (slice<byte>, error) CreateTwoWayMergePatch(slice<byte> original, slice<byte> modified, any dataStruct, params ꓸꓸꓸmergepatchꓸPreconditionFunc fnsʗp) {
    var fns = fnsʗp;

    var (schema, err) = NewPatchMetaFromStruct(dataStruct);
    if (err != nil) {
        return (default, err);
    }

    return CreateTwoWayMergePatchUsingLookupPatchMeta(original, modified, schema, fns.ꓸꓸꓸ);
}

public static (slice<byte>, error) CreateTwoWayMergePatchUsingLookupPatchMeta(slice<byte> original, slice<byte> modified, LookupPatchMeta schema, params ꓸꓸꓸmergepatchꓸPreconditionFunc fnsʗp) {
    var fns = fnsʗp;

    ref var originalMap = ref heap<map<@string, any>>(new map<@string, any>{}, out var ᏑoriginalMap);
    if (len(original) > 0) {
        var errΔ1 = json.Unmarshal(original, ᏑoriginalMap); if (errΔ1 != nil) {
            return (default, mergepatch.ErrBadJSONDoc);
        }
    }

    ref var modifiedMap = ref heap<map<@string, any>>(new map<@string, any>{}, out var ᏑmodifiedMap);
    if (len(modified) > 0) {
        var errΔ2 = json.Unmarshal(modified, ᏑmodifiedMap); if (errΔ2 != nil) {
            return (default, mergepatch.ErrBadJSONDoc);
        }
    }

    var (patchMap, err) = CreateTwoWayMergeMapPatchUsingLookupPatchMeta(originalMap, modifiedMap, schema, fns.ꓸꓸꓸ);
    if (err != nil) {
        return (default, err);
    }

    return json.Marshal(patchMap);
}

public static (JSONMap, error) CreateTwoWayMergeMapPatch(JSONMap original, JSONMap modified, any dataStruct, params ꓸꓸꓸmergepatchꓸPreconditionFunc fnsʗp) {
    var fns = fnsʗp;

    var (schema, err) = NewPatchMetaFromStruct(dataStruct);
    if (err != nil) {
        return (default, err);
    }

    return CreateTwoWayMergeMapPatchUsingLookupPatchMeta(original, modified, schema, fns.ꓸꓸꓸ);
}

public static (JSONMap, error) CreateTwoWayMergeMapPatchUsingLookupPatchMeta(JSONMap original, JSONMap modified, LookupPatchMeta schema, params ꓸꓸꓸmergepatchꓸPreconditionFunc fnsʗp) {
    var fns = fnsʗp.sslice();

    var diffOptions = new DiffOptions(
        SetElementOrder: true
    );
    var (patchMap, err) = diffMaps(original, modified, schema, diffOptions);
    if (err != nil) {
        return (default, err);
    }

    foreach (var (_, fn) in range(fns)) {
        if (!fn(patchMap)) {
            return (default, new mergepatch_ErrPreconditionFailedᴠerror(mergepatch.NewErrPreconditionFailed(patchMap)));
        }
    }

    return (patchMap, default);
}

internal static (map<@string, any>, error) diffMaps(map<@string, any> original, map<@string, any> modified, LookupPatchMeta schema, DiffOptions diffOptions) {
    var patch = new map<@string, any>{};

    var retainKeysList = new slice<any>(0, len(modified));

    foreach (var (key, modifiedValue) in modified) {
        if (diffOptions.BuildRetainKeysDirective && modifiedValue != nil) {
            retainKeysList = append(retainKeysList, (any)(key));
        }

        var (originalValue, ok) = original[key, ꟷ];
        if (!ok) {
            if (!diffOptions.IgnoreChangesAndAdditions) {
                patch[key] = modifiedValue;
            }
            continue;
        }

        var (foundDirectiveMarker, err) = handleDirectiveMarker(key, originalValue, modifiedValue, patch);
        if (err != nil) {
            return (default, err);
        }
        if (foundDirectiveMarker) {
            continue;
        }

        if (!AreEqual(reflect.TypeOf(originalValue), reflect.TypeOf(modifiedValue))) {
            if (!diffOptions.IgnoreChangesAndAdditions) {
                patch[key] = modifiedValue;
            }
            continue;
        }

        switch (originalValue.type()) {
        case map<@string, any> originalValueTyped: {
            var modifiedValueTyped = modifiedValue._<map<@string, any>>();
            err = handleMapDiff(key, originalValueTyped, modifiedValueTyped, patch, schema, diffOptions);
            break;
        }
        case slice<any> originalValueTyped: {
            var modifiedValueTyped = modifiedValue._<slice<any>>();
            err = handleSliceDiff(key, originalValueTyped, modifiedValueTyped, patch, schema, diffOptions);
            break;
        }
        default: {
            var originalValueTyped = originalValue;
            replacePatchFieldIfNotEqual(key, originalValue, modifiedValue, patch, diffOptions);
            break;
        }}
        if (err != nil) {
            return (default, err);
        }
    }

    updatePatchIfMissing(original, modified, patch, diffOptions);
    if (len(retainKeysList) > 0 && (len(patch) > 0 || hasAdditionalNewField(original, modified))) {
        patch[retainKeysDirective] = sortScalars(retainKeysList);
    }
    return (patch, default);
}

internal static (bool, error) handleDirectiveMarker(@string key, any originalValue, any modifiedValue, map<@string, any> patch) {
    if (key == directiveMarker) {
        var (originalString, ok) = originalValue._<@string>(ᐧ);
        if (!ok) {
            return (false, fmt.Errorf("invalid value for special key: %s"u8, directiveMarker));
        }
        (var modifiedString, ok) = modifiedValue._<@string>(ᐧ);
        if (!ok) {
            return (false, fmt.Errorf("invalid value for special key: %s"u8, directiveMarker));
        }
        if (modifiedString != originalString) {
            patch[directiveMarker] = modifiedValue;
        }
        return (true, default);
    }
    return (false, default);
}

internal static error handleMapDiff(@string key, map<@string, any> originalValue, map<@string, any> modifiedValue, map<@string, any> patch, LookupPatchMeta schema, DiffOptions diffOptions) {
    var (subschema, patchMeta, err) = schema.LookupPatchMetadataForStruct(key);

    if (err != nil) {
        if (reflect.DeepEqual(originalValue, modifiedValue)) {
            return default;
        }
        return err;
    }
    (var retainKeys, var patchStrategy, err) = extractRetainKeysPatchStrategy(patchMeta.GetPatchStrategies());
    if (err != nil) {
        return err;
    }
    diffOptions.BuildRetainKeysDirective = retainKeys;
    switch (ᐧ) {
    case {} when patchStrategy == replaceDirective: {
        if (!diffOptions.IgnoreChangesAndAdditions) {
            patch[key] = modifiedValue;
        }
        break;
    }
    default: {
        var (patchValue, errΔ2) = diffMaps(originalValue, modifiedValue, subschema, diffOptions);
        if (errΔ2 != nil) {
            return errΔ2;
        }
        if (len(patchValue) > 0) {
            patch[key] = patchValue;
        }
        break;
    }}

    return default;
}

internal static error handleSliceDiff(@string key, slice<any> originalValue, slice<any> modifiedValue, map<@string, any> patch, LookupPatchMeta schema, DiffOptions diffOptions) {
    var (subschema, patchMeta, err) = schema.LookupPatchMetadataForSlice(key);
    if (err != nil) {
        if (reflect.DeepEqual(originalValue, modifiedValue)) {
            return default;
        }
        return err;
    }
    (var retainKeys, var patchStrategy, err) = extractRetainKeysPatchStrategy(patchMeta.GetPatchStrategies());
    if (err != nil) {
        return err;
    }
    switch (ᐧ) {
    case {} when patchStrategy == mergeDirective: {
        diffOptions.BuildRetainKeysDirective = retainKeys;
        var (addList, deletionList, setOrderList, errΔ2) = diffLists(originalValue, modifiedValue, subschema, patchMeta.GetPatchMergeKey(), diffOptions);
        if (errΔ2 != nil) {
            return errΔ2;
        }
        if (len(addList) > 0) {
            patch[key] = addList;
        }
        if (len(deletionList) > 0) {
            @string parallelDeletionListKey = fmt.Sprintf("%s/%s"u8, deleteFromPrimitiveListDirectivePrefix, key);
            patch[parallelDeletionListKey] = deletionList;
        }
        if (len(setOrderList) > 0) {
            @string parallelSetOrderListKey = fmt.Sprintf("%s/%s"u8, setElementOrderDirectivePrefix, key);
            patch[parallelSetOrderListKey] = setOrderList;
        }
        break;
    }
    default: {
        replacePatchFieldIfNotEqual(key, originalValue, modifiedValue, patch, diffOptions);
        break;
    }}

    return default;
}

internal static void replacePatchFieldIfNotEqual(@string key, any original, any modified, map<@string, any> patch, DiffOptions diffOptions) {
    if (diffOptions.IgnoreChangesAndAdditions) {
        return;
    }
    if (reflect.DeepEqual(original, modified)) {
        return;
    }
    patch[key] = modified;
}

internal static void updatePatchIfMissing(map<@string, any> original, map<@string, any> modified, map<@string, any> patch, DiffOptions diffOptions) {
    if (diffOptions.IgnoreDeletions) {
        return;
    }
    foreach (var (key, _) in original) {
        var (_, found) = modified[key, ꟷ]; if (!found) {
            patch[key] = default;
        }
    }
}

internal static error validateMergeKeyInLists(@string mergeKey, params variadic<slice<any>> listsʗp) {
    var lists = listsʗp.sslice();

    foreach (var (_, list) in range(lists)) {
        foreach (var (_, item) in range(list)) {
            var (m, ok) = item._<map<@string, any>>(ᐧ);
            if (!ok) {
                return mergepatch.ErrBadArgType(m, item);
            }
            (_, ok) = m[mergeKey, ꟷ]; if (!ok) {
                return mergepatch.ErrNoMergeKey(m, mergeKey);
            }
        }
    }
    return default;
}

internal static (slice<any>, error) normalizeElementOrder(slice<any> patch, slice<any> serverOnly, slice<any> patchOrder, slice<any> serverOrder, @string mergeKey, reflect.Kind kind) {
    (patch, var err) = normalizeSliceOrder(patch, patchOrder, mergeKey, kind);
    if (err != nil) {
        return (default, err);
    }
    (serverOnly, err) = normalizeSliceOrder(serverOnly, serverOrder, mergeKey, kind);
    if (err != nil) {
        return (default, err);
    }
    var all = mergeSortedSlice(serverOnly, patch, serverOrder, mergeKey, kind);

    return (all, default);
}

internal static slice<any> mergeSortedSlice(slice<any> left, slice<any> right, slice<any> serverOrder, @string mergeKey, reflect.Kind kind) {
    var serverOrderʗ1 = serverOrder;
    [GoFunc("mergeSortedSlice.func1")] (bool, bool) less(any l, any r) {
        nint li = index(serverOrderʗ1, l, mergeKey, kind);
        nint ri = index(serverOrderʗ1, r, mergeKey, kind);
        if (li >= 0 && ri >= 0) {
            return (li < ri, true);
        } else {
            return (false, false);
        }
    }

    nint size = len(left) + len(right);
    nint i = 0;
    nint j = 0;
    var s = new slice<any>(size, size);

    for (nint k = 0; k < size; k++) {
        if (i >= len(left) && j < len(right)) {
            s[k] = right[j];
            j++;
        } else if (j >= len(right) && i < len(left)) {
            s[k] = left[i];
            i++;
        } else {
            var (lessΔ1, foundBoth) = less(left[i], right[j]);
            if (foundBoth && lessΔ1) {
                s[k] = left[i];
                i++;
            } else {
                s[k] = right[j];
                j++;
            }
        }
    }
    return s;
}

internal static nint index(slice<any> l, any valToLookUp, @string mergeKey, reflect.Kind kind) {
    Func<any, any> getValFn = default;
    switch (kind) {
    case var ᴛ when ᴛ == reflect.Map: {
        getValFn = [GoFunc("index.func1")] (any item) => {
            var (typedItem, ok) = item._<map<@string, any>>(ᐧ);
            if (!ok) {
                return default;
            }
            var val = typedItem[mergeKey];
            return val;
        };
        break;
    }
    default: {
        getValFn = [GoFunc("index.func2")] (any item) => item;
        break;
    }}

    foreach (var (i, v) in range(l)) {
        if (AreEqual(getValFn(valToLookUp), getValFn(v))) {
            return i;
        }
    }
    return -1;
}

internal static (slice<any>, slice<any>, error) extractToDeleteItems(slice<any> l) {
    slice<any> nonDelete = default, toDelete = default;
    foreach (var (_, v) in range(l)) {
        var (m, ok) = v._<map<@string, any>>(ᐧ);
        if (!ok) {
            return (default, default, mergepatch.ErrBadArgType(m, v));
        }

        var (directive, foundDirective) = m[directiveMarker, ꟷ];
        if (foundDirective && AreEqual(directive, deleteDirective)) {
            toDelete = append(toDelete, v);
        } else {
            nonDelete = append(nonDelete, v);
        }
    }
    return (nonDelete, toDelete, default);
}

internal static (slice<any>, error) normalizeSliceOrder(slice<any> toSort, slice<any> order, @string mergeKey, reflect.Kind kind) {
    slice<any> toDelete = default;
    if (kind == reflect.Map) {
        var err = validateMergeKeyInLists(mergeKey, toSort, order);
        if (err != nil) {
            return (default, err);
        }
        (toSort, toDelete, err) = extractToDeleteItems(toSort);
        if (err != nil) {
            return (default, err);
        }
    }

    var orderʗ1 = order;
    sort.SliceStable(toSort, [GoFunc("normalizeSliceOrder.func1")] (nint i, nint j) => {
        nint ii = index(orderʗ1, toSort[i], mergeKey, kind); if (ii >= 0) {
            nint ij = index(orderʗ1, toSort[j], mergeKey, kind); if (ij >= 0) {
                return ii < ij;
            }
        }
        return true;
    });
    toSort = appendꓸꓸꓸ(toSort, toDelete);
    return (toSort, default);
}

internal static (slice<any>, slice<any>, slice<any>, error) diffLists(slice<any> original, slice<any> modified, LookupPatchMeta schema, @string mergeKey, DiffOptions diffOptions) {
    if (len(original) == 0) {
        if (len(modified) == 0 || diffOptions.IgnoreChangesAndAdditions) {
            return (default, default, default, default);
        }

        return (modified, default, default, default);
    }

    var (elementType, err) = sliceElementType(original, modified);
    if (err != nil) {
        return (default, default, default, err);
    }

    slice<any> patchList = default, deleteList = default, setOrderList = default;
    reflect.Kind kind = elementType.Kind();
    switch (kind) {
    case var ᴛ when ᴛ == reflect.Map: {
        (patchList, deleteList, err) = diffListsOfMaps(original, modified, schema, mergeKey, diffOptions);
        if (err != nil) {
            return (default, default, default, err);
        }
        (patchList, err) = normalizeSliceOrder(patchList, modified, mergeKey, kind);
        if (err != nil) {
            return (default, default, default, err);
        }
        var (orderSame, errΔ2) = isOrderSame(original, modified, mergeKey);
        if (errΔ2 != nil) {
            return (default, default, default, errΔ2);
        }
        patchList = appendꓸꓸꓸ(patchList, deleteList);
        deleteList = default;
        if (diffOptions.SetElementOrder && ((!diffOptions.IgnoreChangesAndAdditions && (len(patchList) > 0 || !orderSame)) || (!diffOptions.IgnoreDeletions && len(patchList) > 0))) {
            setOrderList = new slice<any>(len(modified));
            foreach (var (i, v) in range(modified)) {
                var typedV = v._<map<@string, any>>();
                setOrderList[i] = new map<@string, any>{
                    [mergeKey] = typedV[mergeKey]
                };
            }
        }
        break;
    }
    case var ᴛ when ᴛ == reflect.Slice: {
        return (default, default, default, mergepatch.ErrNoListOfLists);
    }
    default: {
        (patchList, deleteList, err) = diffListsOfScalars(original, modified, diffOptions);
        if (err != nil) {
            return (default, default, default, err);
        }
        (patchList, err) = normalizeSliceOrder(patchList, modified, mergeKey, kind);
        if (diffOptions.SetElementOrder && ((!diffOptions.IgnoreDeletions && len(deleteList) > 0) || (!diffOptions.IgnoreChangesAndAdditions && !reflect.DeepEqual(original, modified)))) {
            setOrderList = modified;
        }
        break;
    }}

    return (patchList, deleteList, setOrderList, err);
}

internal static (bool, error) isOrderSame(slice<any> original, slice<any> modified, @string mergeKey) {
    if (len(original) != len(modified)) {
        return (false, default);
    }
    foreach (var (i, modifiedItem) in range(modified)) {
        var (equal, err) = mergeKeyValueEqual(original[i], modifiedItem, mergeKey);
        if (err != nil || !equal) {
            return (equal, err);
        }
    }
    return (true, default);
}

internal static (slice<any>, slice<any>, error) diffListsOfScalars(slice<any> original, slice<any> modified, DiffOptions diffOptions) {
    var modifiedCopy = new slice<any>(len(modified));
    copy(modifiedCopy, modified);
    var originalScalars = sortScalars(original);
    var modifiedScalars = sortScalars(modifiedCopy);

    nint originalIndex = 0;
    nint modifiedIndex = 0;
    var addList = slice<any>([]);
    var deletionList = slice<any>([]);

    for (;;) {
        var originalInBounds = originalIndex < len(originalScalars);
        var modifiedInBounds = modifiedIndex < len(modifiedScalars);
        if (!originalInBounds && !modifiedInBounds) {
            break;
        }
        @string originalString = default, modifiedString = default;
        any originalValue = default, modifiedValue = default;
        if (originalInBounds) {
            originalValue = originalScalars[originalIndex];
            originalString = fmt.Sprintf("%v"u8, originalValue);
        }
        if (modifiedInBounds) {
            modifiedValue = modifiedScalars[modifiedIndex];
            modifiedString = fmt.Sprintf("%v"u8, modifiedValue);
        }

        var (originalV, modifiedV) = compareListValuesAtIndex(originalInBounds, modifiedInBounds, originalString, modifiedString);
        switch (ᐧ) {
        case {} when originalV == nil && modifiedV == nil: {
            originalIndex++;
            modifiedIndex++;
            break;
        }
        case {} when originalV != nil && modifiedV == nil: {
            if (!diffOptions.IgnoreDeletions) {
                deletionList = append(deletionList, originalValue);
            }
            originalIndex++;
            break;
        }
        case {} when originalV == nil && modifiedV != nil: {
            if (!diffOptions.IgnoreChangesAndAdditions) {
                addList = append(addList, modifiedValue);
            }
            modifiedIndex++;
            break;
        }
        default: {
            return (default, default, fmt.Errorf("Unexpected returned value from compareListValuesAtIndex: %v and %v"u8, originalV, modifiedV));
        }}

    }

    return (addList, deduplicateScalars(deletionList), default);
}

internal static (any, any) compareListValuesAtIndex(bool list1Inbounds, bool list2Inbounds, @string list1Value, @string list2Value) {
    var bothInBounds = list1Inbounds && list2Inbounds;
    var matchᴛ1 = false;
    if (bothInBounds && list1Value == list2Value) { matchᴛ1 = true;
        return (default, default);
    }
    if (!list1Inbounds) { matchᴛ1 = true;
        fallthrough = true;
    }
    if (fallthrough || !matchᴛ1 && (bothInBounds && list1Value > list2Value)) { matchᴛ1 = true;
        return (default, list2Value);
    }
    if (!matchᴛ1 && (!list2Inbounds)) { matchᴛ1 = true;
        fallthrough = true;
    }
    if (fallthrough || !matchᴛ1 && (bothInBounds && list1Value < list2Value)) {
        return (list1Value, default);
    }
    if (!matchᴛ1) { /* default: */
        return (default, default);
    }
    return default;

}

internal static (slice<any>, slice<any>, error) diffListsOfMaps(slice<any> original, slice<any> modified, LookupPatchMeta schema, @string mergeKey, DiffOptions diffOptions) {
    var patch = new slice<any>(0, len(modified));
    var deletionList = new slice<any>(0, len(original));

    var (originalSorted, err) = sortMergeListsByNameArray(original, schema, mergeKey, false);
    if (err != nil) {
        return (default, default, err);
    }
    (var modifiedSorted, err) = sortMergeListsByNameArray(modified, schema, mergeKey, false);
    if (err != nil) {
        return (default, default, err);
    }

    nint originalIndex = 0;
    nint modifiedIndex = 0;
    for (;;) {
        var originalInBounds = originalIndex < len(originalSorted);
        var modifiedInBounds = modifiedIndex < len(modifiedSorted);
        var bothInBounds = originalInBounds && modifiedInBounds;
        if (!originalInBounds && !modifiedInBounds) {
            break;
        }

        @string originalElementMergeKeyValueString = default, modifiedElementMergeKeyValueString = default;
        any originalElementMergeKeyValue = default, modifiedElementMergeKeyValue = default;
        map<@string, any> originalElement = default, modifiedElement = default;
        if (originalInBounds) {
            (originalElement, originalElementMergeKeyValue, err) = getMapAndMergeKeyValueByIndex(originalIndex, mergeKey, originalSorted);
            if (err != nil) {
                return (default, default, err);
            }
            originalElementMergeKeyValueString = fmt.Sprintf("%v"u8, originalElementMergeKeyValue);
        }
        if (modifiedInBounds) {
            (modifiedElement, modifiedElementMergeKeyValue, err) = getMapAndMergeKeyValueByIndex(modifiedIndex, mergeKey, modifiedSorted);
            if (err != nil) {
                return (default, default, err);
            }
            modifiedElementMergeKeyValueString = fmt.Sprintf("%v"u8, modifiedElementMergeKeyValue);
        }

        var matchᴛ1 = false;
        if (bothInBounds && ItemMatchesOriginalAndModifiedSlice(originalElementMergeKeyValueString, modifiedElementMergeKeyValueString)) { matchᴛ1 = true;
            var (patchValue, errΔ2) = diffMaps(originalElement, modifiedElement, schema, diffOptions);
            if (errΔ2 != nil) {
                return (default, default, errΔ2);
            }
            if (len(patchValue) > 0) {
                patchValue[mergeKey] = modifiedElementMergeKeyValue;
                patch = append(patch, (any)(patchValue));
            }
            originalIndex++;
            modifiedIndex++;
        }
        else if (!originalInBounds) { matchᴛ1 = true;
            fallthrough = true;
        }
        if (fallthrough || !matchᴛ1 && (bothInBounds && ItemAddedToModifiedSlice(originalElementMergeKeyValueString, modifiedElementMergeKeyValueString))) { matchᴛ1 = true;
            if (!diffOptions.IgnoreChangesAndAdditions) {
                patch = append(patch, (any)(modifiedElement));
            }
            modifiedIndex++;
        }
        else if (!matchᴛ1 && (!modifiedInBounds)) {
            fallthrough = true;
        }
        if (fallthrough || !matchᴛ1 && (bothInBounds && ItemRemovedFromModifiedSlice(originalElementMergeKeyValueString, modifiedElementMergeKeyValueString))) { matchᴛ1 = true;
            if (!diffOptions.IgnoreDeletions) {
                deletionList = append(deletionList, (any)(CreateDeleteDirective(mergeKey, originalElementMergeKeyValue)));
            }
            originalIndex++;
        }

    }

    return (patch, deletionList, default);
}

internal static (map<@string, any>, any, error) getMapAndMergeKeyValueByIndex(nint index, @string mergeKey, slice<any> listOfMaps) {
    var (m, ok) = listOfMaps[index]._<map<@string, any>>(ᐧ);
    if (!ok) {
        return (default, default, mergepatch.ErrBadArgType(m, listOfMaps[index]));
    }

    (var val, ok) = m[mergeKey, ꟷ];
    if (!ok) {
        return (default, default, mergepatch.ErrNoMergeKey(m, mergeKey));
    }
    return (m, val, default);
}

public static (slice<byte>, error) StrategicMergePatch(slice<byte> original, slice<byte> patch, any dataStruct) {
    var (schema, err) = NewPatchMetaFromStruct(dataStruct);
    if (err != nil) {
        return (default, err);
    }

    return StrategicMergePatchUsingLookupPatchMeta(original, patch, schema);
}

public static (slice<byte>, error) StrategicMergePatchUsingLookupPatchMeta(slice<byte> original, slice<byte> patch, LookupPatchMeta schema) {
    var (originalMap, err) = handleUnmarshal(original);
    if (err != nil) {
        return (default, err);
    }
    (var patchMap, err) = handleUnmarshal(patch);
    if (err != nil) {
        return (default, err);
    }

    (var result, err) = StrategicMergeMapPatchUsingLookupPatchMeta(originalMap, patchMap, schema);
    if (err != nil) {
        return (default, err);
    }

    return json.Marshal(result);
}

internal static (map<@string, any>, error) handleUnmarshal(slice<byte> j) {
    if (j == nil) {
        j = slice<byte>("{}"u8);
    }

    ref var m = ref heap<map<@string, any>>(new map<@string, any>{}, out var Ꮡm);
    var err = json.Unmarshal(j, Ꮡm);
    if (err != nil) {
        return (default, mergepatch.ErrBadJSONDoc);
    }
    return (m, default);
}

public static (JSONMap, error) StrategicMergeMapPatch(JSONMap original, JSONMap patch, any dataStruct) {
    var (schema, err) = NewPatchMetaFromStruct(dataStruct);
    if (err != nil) {
        return (default, err);
    }

    var (_, ok) = dataStruct._<ж<unstructured.Unstructured>>(ᐧ); if (ok) {
        return (default, mergepatch.ErrUnsupportedStrategicMergePatchFormat);
    }

    return StrategicMergeMapPatchUsingLookupPatchMeta(original, patch, schema);
}

public static (JSONMap, error) StrategicMergeMapPatchUsingLookupPatchMeta(JSONMap original, JSONMap patch, LookupPatchMeta schema) {
    var mergeOptions = new MergeOptions(
        MergeParallelList: true,
        IgnoreUnmatchedNulls: true
    );
    return mergeMap(original, patch, schema, mergeOptions);
}

public static (JSONMap, error) MergeStrategicMergeMapPatchUsingLookupPatchMeta(LookupPatchMeta schema, params ꓸꓸꓸJSONMap patchesʗp) {
    var patches = patchesʗp.sslice();

    var mergeOptions = new MergeOptions(
        MergeParallelList: false,
        IgnoreUnmatchedNulls: false
    );
    var merged = new JSONMap(new map<@string, any>{});
    error err = default;
    foreach (var (_, patch) in range(patches)) {
        (merged, err) = mergeMap(merged, patch, schema, mergeOptions);
        if (err != nil) {
            return (default, err);
        }
    }
    return (merged, default);
}

internal static (map<@string, any>, error) handleDirectiveInMergeMap(any directive, map<@string, any> patch) {
    if (AreEqual(directive, replaceDirective)) {
        delete(patch, directiveMarker);
        return (patch, default);
    }

    if (AreEqual(directive, deleteDirective)) {
        return (new map<@string, any>{}, default);
    }

    return (default, mergepatch.ErrBadPatchType(directive, patch));
}

internal static bool containsDirectiveMarker(any item) {
    var (m, ok) = item._<map<@string, any>>(ᐧ);
    if (ok) {
        var (_, foundDirectiveMarker) = m[directiveMarker, ꟷ]; if (foundDirectiveMarker) {
            return true;
        }
    }
    return false;
}

internal static (bool, error) mergeKeyValueEqual(any left, any right, @string mergeKey) {
    if (len(mergeKey) == 0) {
        return (AreEqual(left, right), default);
    }
    var (typedLeft, ok) = left._<map<@string, any>>(ᐧ);
    if (!ok) {
        return (false, mergepatch.ErrBadArgType(typedLeft, left));
    }
    (var typedRight, ok) = right._<map<@string, any>>(ᐧ);
    if (!ok) {
        return (false, mergepatch.ErrBadArgType(typedRight, right));
    }
    (var mergeKeyLeft, ok) = typedLeft[mergeKey, ꟷ];
    if (!ok) {
        return (false, mergepatch.ErrNoMergeKey(typedLeft, mergeKey));
    }
    (var mergeKeyRight, ok) = typedRight[mergeKey, ꟷ];
    if (!ok) {
        return (false, mergepatch.ErrNoMergeKey(typedRight, mergeKey));
    }
    return (AreEqual(mergeKeyLeft, mergeKeyRight), default);
}

internal static (@string, error) extractKey(@string s, @string prefix) {
    var substrings = strings.SplitN(s, "/", 2);
    if (len(substrings) <= 1 || substrings[0] != prefix) {
        switch (ᐧ) {
        case {} when prefix == deleteFromPrimitiveListDirectivePrefix: {
            return ("", mergepatch.ErrBadPatchFormatForPrimitiveList);
        }
        case {} when prefix == setElementOrderDirectivePrefix: {
            return ("", mergepatch.ErrBadPatchFormatForSetElementOrderList);
        }
        default: {
            return ("", fmt.Errorf("fail to find unknown prefix %q in %s\n"u8, prefix, s));
        }}

    }
    return (substrings[1], default);
}

internal static error validatePatchWithSetOrderList(any patchList, any setOrderList, @string mergeKey) {
    var (typedSetOrderList, ok) = setOrderList._<slice<any>>(ᐧ);
    if (!ok) {
        return mergepatch.ErrBadPatchFormatForSetElementOrderList;
    }
    (var typedPatchList, ok) = patchList._<slice<any>>(ᐧ);
    if (!ok) {
        return mergepatch.ErrBadPatchFormatForSetElementOrderList;
    }
    if (len(typedSetOrderList) == 0 || len(typedPatchList) == 0) {
        return default;
    }

    slice<any> nonDeleteList = default;
    error err = default;
    if (len(mergeKey) > 0) {
        (nonDeleteList, _, err) = extractToDeleteItems(typedPatchList);
        if (err != nil) {
            return err;
        }
    } else {
        nonDeleteList = typedPatchList;
    }

    nint patchIndex = 0;
    nint setOrderIndex = 0;
    while (patchIndex < len(nonDeleteList) && setOrderIndex < len(typedSetOrderList)) {
        if (containsDirectiveMarker(nonDeleteList[patchIndex])) {
            patchIndex++;
            continue;
        }
        var (mergeKeyEqual, errΔ1) = mergeKeyValueEqual(nonDeleteList[patchIndex], typedSetOrderList[setOrderIndex], mergeKey);
        if (errΔ1 != nil) {
            return errΔ1;
        }
        if (mergeKeyEqual) {
            patchIndex++;
        }
        setOrderIndex++;
    }
    if (patchIndex < len(nonDeleteList) && setOrderIndex >= len(typedSetOrderList)) {
        return fmt.Errorf("The order in patch list:\n%v\n doesn't match %s list:\n%v\n"u8, typedPatchList, setElementOrderDirectivePrefix, setOrderList);
    }
    return default;
}

internal static (bool, bool, @string, error) preprocessDeletionListForMerging(@string key, map<@string, any> original, any patchVal, bool mergeDeletionList) {
    var foundParallelListPrefix = strings.HasPrefix(key, deleteFromPrimitiveListDirectivePrefix);
    if (foundParallelListPrefix) {
        if (!mergeDeletionList) {
            original[key] = patchVal;
            return (true, false, "", default);
        }
        var (originalKey, err) = extractKey(key, deleteFromPrimitiveListDirectivePrefix);
        return (false, true, originalKey, err);
    }
    return (false, false, "", default);
}

internal static error applyRetainKeysDirective(map<@string, any> original, map<@string, any> patch, MergeOptions options) {
    var (retainKeysInPatch, foundInPatch) = patch[retainKeysDirective, ꟷ];
    if (!foundInPatch) {
        return default;
    }
    delete(patch, retainKeysDirective);

    if (!options.MergeParallelList) {
        var (retainKeysInOriginal, foundInOriginal) = original[retainKeysDirective, ꟷ];
        if (foundInOriginal) {
            if (!reflect.DeepEqual(retainKeysInOriginal, retainKeysInPatch)) {
                return fmt.Errorf("%v and %v are not deep equal: this may happen when calculating the 3-way diff patch"u8, retainKeysInOriginal, retainKeysInPatch);
            }
        } else {
            original[retainKeysDirective] = retainKeysInPatch;
        }
        return default;
    }

    var (retainKeysList, ok) = retainKeysInPatch._<slice<any>>(ᐧ);
    if (!ok) {
        return mergepatch.ErrBadPatchFormatForRetainKeys;
    }

    var m = new map<any, EmptyStruct>{};
    foreach (var (_, v) in range(retainKeysList)) {
        m[v] = new EmptyStruct();
    }
    foreach (var (k, v) in patch) {
        if (v == nil || strings.HasPrefix(k, deleteFromPrimitiveListDirectivePrefix) || strings.HasPrefix(k, setElementOrderDirectivePrefix)) {
            continue;
        }
        var (_, found) = m[k, ꟷ]; if (!found) {
            return mergepatch.ErrBadPatchFormatForRetainKeys;
        }
    }

    foreach (var (k, _) in original) {
        var (_, found) = m[k, ꟷ]; if (!found) {
            delete(original, k);
        }
    }
    return default;
}

internal static error mergePatchIntoOriginal(map<@string, any> original, map<@string, any> patch, LookupPatchMeta schema, MergeOptions mergeOptions) {
    foreach (var (key, patchV) in patch) {
        if (!strings.HasPrefix(key, setElementOrderDirectivePrefix)) {
            continue;
        }

        var setElementOrderInPatch = patchV;
        if (!mergeOptions.MergeParallelList) {
            var (setElementOrderListInOriginal, okΔ1) = original[key, ꟷ];
            if (okΔ1) {
                if (!reflect.DeepEqual(setElementOrderListInOriginal, setElementOrderInPatch)) {
                    return mergepatch.ErrBadPatchFormatForSetElementOrderList;
                }
            } else {
                original[key] = setElementOrderInPatch;
            }
        }
        delete(patch, key);

        bool ok = default;
        slice<any> originalFieldValue = default, patchFieldValue = default, merged = default;
        @string patchStrategy = default;
        PatchMeta patchMeta = default;
        LookupPatchMeta subschema = default;
        (var typedSetElementOrderList, ok) = setElementOrderInPatch._<slice<any>>(ᐧ);
        if (!ok) {
            return mergepatch.ErrBadArgType(typedSetElementOrderList, setElementOrderInPatch);
        }
        var (originalKey, err) = extractKey(key, setElementOrderDirectivePrefix);
        if (err != nil) {
            return err;
        }
        var (originalList, foundOriginal) = original[originalKey, ꟷ];
        var (patchList, foundPatch) = patch[originalKey, ꟷ];
        if (foundOriginal) {
            (originalFieldValue, ok) = originalList._<slice<any>>(ᐧ);
            if (!ok) {
                return mergepatch.ErrBadArgType(originalFieldValue, originalList);
            }
        }
        if (foundPatch) {
            (patchFieldValue, ok) = patchList._<slice<any>>(ᐧ);
            if (!ok) {
                return mergepatch.ErrBadArgType(patchFieldValue, patchList);
            }
        }
        (subschema, patchMeta, err) = schema.LookupPatchMetadataForSlice(originalKey);
        if (err != nil) {
            return err;
        }
        (_, patchStrategy, err) = extractRetainKeysPatchStrategy(patchMeta.GetPatchStrategies());
        if (err != nil) {
            return err;
        }
        err = validatePatchWithSetOrderList(patchFieldValue, typedSetElementOrderList, patchMeta.GetPatchMergeKey());
        if (err != nil) {
            return err;
        }

        switch (ᐧ) {
        case {} when foundOriginal && !foundPatch: {
            merged = originalFieldValue;
            break;
        }
        case {} when !foundOriginal && foundPatch: {
            var (v, keep) = removeDirectives(patchFieldValue);
            if (!keep) {
                continue;
            }

            merged = v._<slice<any>>();
            break;
        }
        case {} when foundOriginal && foundPatch: {
            (merged, err) = mergeSliceHandler(originalList, patchList, subschema,
                patchStrategy, patchMeta.GetPatchMergeKey(), false, mergeOptions);
            if (err != nil) {
                return err;
            }
            break;
        }
        case {} when !foundOriginal && !foundPatch: {
            continue;
            break;
        }}

        slice<any> patchItems = default, serverOnlyItems = default;
        if (len(patchMeta.GetPatchMergeKey()) == 0) {
            (patchItems, serverOnlyItems) = partitionPrimitivesByPresentInList(merged, typedSetElementOrderList);
        } else {
            (patchItems, serverOnlyItems, err) = partitionMapsByPresentInList(merged, typedSetElementOrderList, patchMeta.GetPatchMergeKey());
            if (err != nil) {
                return err;
            }
        }

        (var elementType, err) = sliceElementType(originalFieldValue, patchFieldValue);
        if (err != nil) {
            return err;
        }
        reflect.Kind kind = elementType.Kind();
        (var both, err) = normalizeElementOrder(patchItems, serverOnlyItems, typedSetElementOrderList, originalFieldValue, patchMeta.GetPatchMergeKey(), kind);
        if (err != nil) {
            return err;
        }
        original[originalKey] = both;
        delete(patch, originalKey);
    }
    return default;
}

internal static (slice<any>, slice<any>) partitionPrimitivesByPresentInList(slice<any> original, slice<any> partitionBy) {
    var patch = new slice<any>(0, len(original));
    var serverOnly = new slice<any>(0, len(original));
    var inPatch = new map<any, bool>{};
    foreach (var (_, v) in range(partitionBy)) {
        inPatch[v] = true;
    }
    foreach (var (_, v) in range(original)) {
        if (!inPatch[v]) {
            serverOnly = append(serverOnly, v);
        } else {
            patch = append(patch, v);
        }
    }
    return (patch, serverOnly);
}

internal static (slice<any>, slice<any>, error) partitionMapsByPresentInList(slice<any> original, slice<any> partitionBy, @string mergeKey) {
    var patch = new slice<any>(0, len(original));
    var serverOnly = new slice<any>(0, len(original));
    foreach (var (_, v) in range(original)) {
        var (typedV, ok) = v._<map<@string, any>>(ᐧ);
        if (!ok) {
            return (default, default, mergepatch.ErrBadArgType(typedV, v));
        }
        var (mergeKeyValue, foundMergeKey) = typedV[mergeKey, ꟷ];
        if (!foundMergeKey) {
            return (default, default, mergepatch.ErrNoMergeKey(typedV, mergeKey));
        }
        var (_, _, found, err) = findMapInSliceBasedOnKeyValue(partitionBy, mergeKey, mergeKeyValue);
        if (err != nil) {
            return (default, default, err);
        }
        if (!found) {
            serverOnly = append(serverOnly, v);
        } else {
            patch = append(patch, v);
        }
    }
    return (patch, serverOnly, default);
}

internal static (any, bool) removeDirectives(any obj) {
    if (obj == nil) {
        return (obj, true);
    } else if (obj._<map<@string, any>>(out var typedV)) {
        var (_, hasDirective) = typedV[directiveMarker, ꟷ]; if (hasDirective) {
            return (default, false);
        }

        foreach (var (k, v) in typedV) {
            bool keep = default;
            (typedV[k], keep) = removeDirectives(v);
            if (!keep) {
                delete(typedV, k);
            }
        }
        return (typedV, true);
    } else if (obj._<slice<any>>(out var typedVΔ1)) {
        slice<any> res = default;
        if (typedVΔ1 != nil) {
            res = [];
        }
        foreach (var (_, v) in range(typedVΔ1)) {
            var (newV, keep) = removeDirectives(v); if (keep) {
                res = append(res, newV);
            }
        }
        return (res, true);
    } else {
        return (obj, true);
    }
}

internal static (map<@string, any>, error) mergeMap(map<@string, any> original, map<@string, any> patch, LookupPatchMeta schema, MergeOptions mergeOptions) {
    if (patch[directiveMarker, ꟷ] is (var v, true)) {
        return handleDirectiveInMergeMap(v, patch);
    }

    if (original == nil) {
        original = new map<@string, any>{};
    }

    var err = applyRetainKeysDirective(original, patch, mergeOptions);
    if (err != nil) {
        return (default, err);
    }

    err = mergePatchIntoOriginal(original, patch, schema, mergeOptions);
    if (err != nil) {
        return (default, err);
    }

    foreach (var (kᴛ1, patchV) in patch) {
        var k = kᴛ1;

        var (skipProcessing, isDeleteList, noPrefixKey, errΔ1) = preprocessDeletionListForMerging(k, original, patchV, mergeOptions.MergeParallelList);
        if (errΔ1 != nil) {
            return (default, errΔ1);
        }
        if (skipProcessing) {
            continue;
        }
        if (len(noPrefixKey) > 0) {
            k = noPrefixKey;
        }

        if (patchV == nil) {
            delete(original, k);
            if (mergeOptions.IgnoreUnmatchedNulls) {
                continue;
            }
        }

        var (_, ok) = original[k, ꟷ];
        if (!ok) {
            if (!isDeleteList) {
                if (mergeOptions.IgnoreUnmatchedNulls) {
                    discardNullValuesFromPatch(patchV);
                }
                (original[k], ok) = removeDirectives(patchV);
                if (!ok) {
                    delete(original, k);
                }
            }
            continue;
        }

        var originalType = reflect.TypeOf(original[k]);
        var patchType = reflect.TypeOf(patchV);
        if (!AreEqual(originalType, patchType)) {
            if (!isDeleteList) {
                if (mergeOptions.IgnoreUnmatchedNulls) {
                    discardNullValuesFromPatch(patchV);
                }
                (original[k], ok) = removeDirectives(patchV);
                if (!ok) {
                    delete(original, k);
                }
            }
            continue;
        }
        switch (originalType.Kind()) {
        case var ᴛ when ᴛ == reflect.Map: {
            var (subschema, patchMeta, err2) = schema.LookupPatchMetadataForStruct(k);
            if (err2 != nil) {
                return (default, err2);
            }
            (_, var patchStrategy, err2) = extractRetainKeysPatchStrategy(patchMeta.GetPatchStrategies());
            if (err2 != nil) {
                return (default, err2);
            }
            (original[k], errΔ1) = mergeMapHandler(original[k], patchV, subschema, patchStrategy, mergeOptions);
            break;
        }
        case var ᴛ when ᴛ == reflect.Slice: {
            var (subschema, patchMeta, err2) = schema.LookupPatchMetadataForSlice(k);
            if (err2 != nil) {
                return (default, err2);
            }
            (_, var patchStrategy, err2) = extractRetainKeysPatchStrategy(patchMeta.GetPatchStrategies());
            if (err2 != nil) {
                return (default, err2);
            }
            var evalᴛ1 = patchMeta.GetPatchMergeKey();
            (original[k], errΔ1) = mergeSliceHandler(original[k], patchV, subschema, patchStrategy, evalᴛ1, isDeleteList, mergeOptions);
            break;
        }
        default: {
            (original[k], ok) = removeDirectives(patchV);
            if (!ok) {
                delete(original, k);
            }
            break;
        }}

        if (errΔ1 != nil) {
            return (default, errΔ1);
        }
    }
    return (original, default);
}

internal static void discardNullValuesFromPatch(any patchV) {
    switch (patchV.type()) {
    case map<@string, any> patchVΔ1: {
        foreach (var (k, v) in patchVΔ1) {
            if (v == nil) {
                delete(patchVΔ1, k);
            } else {
                discardNullValuesFromPatch(v);
            }
        }
        break;
    }
    case slice<any> patchVΔ1: {
        foreach (var (_, v) in range(patchVΔ1)) {
            discardNullValuesFromPatch(v);
        }
        break;
    }}
}

internal static (map<@string, any>, error) mergeMapHandler(any original, any patch, LookupPatchMeta schema, @string fieldPatchStrategy, MergeOptions mergeOptions) {
    var (typedOriginal, typedPatch, err) = mapTypeAssertion(original, patch);
    if (err != nil) {
        return (default, err);
    }

    if (fieldPatchStrategy != replaceDirective) {
        return mergeMap(typedOriginal, typedPatch, schema, mergeOptions);
    } else {
        return (typedPatch, default);
    }
}

internal static (slice<any>, error) mergeSliceHandler(any original, any patch, LookupPatchMeta schema, @string fieldPatchStrategy, @string fieldPatchMergeKey, bool isDeleteList, MergeOptions mergeOptions) {
    var (typedOriginal, typedPatch, err) = sliceTypeAssertion(original, patch);
    if (err != nil) {
        return (default, err);
    }

    if (fieldPatchStrategy == mergeDirective || isDeleteList) {
        return mergeSlice(typedOriginal, typedPatch, schema, fieldPatchMergeKey, mergeOptions, isDeleteList);
    } else {
        return (typedPatch, default);
    }
}

internal static partial (slice<any>, error) mergeSlice(slice<any> original, slice<any> patch, LookupPatchMeta schema, @string mergeKey, MergeOptions mergeOptions, bool isDeleteList) {
    if (len(original) == 0 && len(patch) == 0) {
        return (original, default);
    }

    var (t, err) = sliceElementType(original, patch);
    if (err != nil) {
        return (default, err);
    }

    slice<any> merged = default;
    reflect.Kind kind = t.Kind();
    if (kind != reflect.Map) {
        if (mergeOptions.MergeParallelList && isDeleteList) {
            return (deleteFromSlice(original, patch), default);
        }
        var both = appendꓸꓸꓸ(original, patch);
        merged = deduplicateScalars(both);
    } else {
        if (mergeKey == ""u8) {
            return (default, fmt.Errorf("cannot merge lists without merge key for %s"u8, schema.Name()));
        }

        (original, patch, err) = mergeSliceWithSpecialElements(original, patch, mergeKey);
        if (err != nil) {
            return (default, err);
        }

        (merged, err) = mergeSliceWithoutSpecialElements(original, patch, mergeKey, schema, mergeOptions);
        if (err != nil) {
            return (default, err);
        }
    }

    slice<any> patchItems = default, serverOnlyItems = default;
    if (len(mergeKey) == 0) {
        (patchItems, serverOnlyItems) = partitionPrimitivesByPresentInList(merged, patch);
    } else {
        (patchItems, serverOnlyItems, err) = partitionMapsByPresentInList(merged, patch, mergeKey);
        if (err != nil) {
            return (default, err);
        }
    }
    return normalizeElementOrder(patchItems, serverOnlyItems, patch, original, mergeKey, kind);
}

internal static (slice<any>, slice<any>, error) mergeSliceWithSpecialElements(slice<any> original, slice<any> patch, @string mergeKey) {
    var patchWithoutSpecialElements = slice<any>([]);
    var replace = false;
    foreach (var (_, v) in range(patch)) {
        var typedV = v._<map<@string, any>>();
        var (patchType, ok) = typedV[directiveMarker, ꟷ];
        if (!ok) {
            patchWithoutSpecialElements = append(patchWithoutSpecialElements, v);
        } else {
            switch (patchType) {
            case var ᴛ when AreEqual(ᴛ, deleteDirective): {
                var (mergeValue, okΔ2) = typedV[mergeKey, ꟷ];
                if (okΔ2) {
                    error err = default;
                    (original, err) = deleteMatchingEntries(original, mergeKey, mergeValue);
                    if (err != nil) {
                        return (default, default, err);
                    }
                } else {
                    return (default, default, mergepatch.ErrNoMergeKey(typedV, mergeKey));
                }
                break;
            }
            case var ᴛ when AreEqual(ᴛ, replaceDirective): {
                replace = true;
                break;
            }
            case var ᴛ when AreEqual(ᴛ, mergeDirective): {
                return (default, default, fmt.Errorf("merging lists cannot yet be specified in the patch"u8));
            }
            default: {
                return (default, default, mergepatch.ErrBadPatchType(patchType, typedV));
            }}

        }
    }
    if (replace) {
        return (patchWithoutSpecialElements, default, default);
    }
    return (original, patchWithoutSpecialElements, default);
}

internal static (slice<any>, error) deleteMatchingEntries(slice<any> original, @string mergeKey, any mergeValue) {
    for (;;) {
        var (_, originalKey, found, err) = findMapInSliceBasedOnKeyValue(original, mergeKey, mergeValue);
        if (err != nil) {
            return (default, err);
        }

        if (!found) {
            break;
        }
        original = appendꓸꓸꓸ(original.slice(0, originalKey), original.slice(originalKey + 1));
    }
    return (original, default);
}

internal static (slice<any>, error) mergeSliceWithoutSpecialElements(slice<any> original, slice<any> patch, @string mergeKey, LookupPatchMeta schema, MergeOptions mergeOptions) {
    foreach (var (_, v) in range(patch)) {
        var typedV = v._<map<@string, any>>();
        var (mergeValue, ok) = typedV[mergeKey, ꟷ];
        if (!ok) {
            return (default, mergepatch.ErrNoMergeKey(typedV, mergeKey));
        }

        var (originalMap, originalKey, found, err) = findMapInSliceBasedOnKeyValue(original, mergeKey, mergeValue);
        if (err != nil) {
            return (default, err);
        }

        if (found) {
            any mergedMaps = default;
            error errΔ1 = default;
            (mergedMaps, errΔ1) = mergeMap(originalMap, typedV, schema, mergeOptions);
            if (errΔ1 != nil) {
                return (default, errΔ1);
            }

            original[originalKey] = mergedMaps;
        } else {
            original = append(original, v);
        }
    }
    return (original, default);
}

internal static slice<any> deleteFromSlice(slice<any> current, slice<any> toDelete) {
    var toDeleteMap = new map<any, any>{};
    var processed = new slice<any>(0, len(current));
    foreach (var (_, v) in range(toDelete)) {
        toDeleteMap[v] = true;
    }
    foreach (var (_, v) in range(current)) {
        var (_, found) = toDeleteMap[v, ꟷ]; if (!found) {
            processed = append(processed, v);
        }
    }
    return processed;
}

internal static (map<@string, any>, nint, bool, error) findMapInSliceBasedOnKeyValue(slice<any> m, @string key, any value) {
    foreach (var (k, v) in range(m)) {
        var (typedV, ok) = v._<map<@string, any>>(ᐧ);
        if (!ok) {
            return (default, 0, false, fmt.Errorf("value for key %v is not a map"u8, k));
        }

        (var valueToMatch, ok) = typedV[key, ꟷ];
        if (ok && AreEqual(valueToMatch, value)) {
            return (typedV, k, true, default);
        }
    }

    return (default, 0, false, default);
}

internal static (slice<byte>, error) sortMergeListsByName(slice<byte> mapJSON, LookupPatchMeta schema) {
    ref var m = ref heap<map<@string, any>>(out var Ꮡm);
    var err = json.Unmarshal(mapJSON, Ꮡm);
    if (err != nil) {
        return (default, mergepatch.ErrBadJSONDoc);
    }

    (var newM, err) = sortMergeListsByNameMap(m, schema);
    if (err != nil) {
        return (default, err);
    }

    return json.Marshal(newM);
}

internal static (map<@string, any>, error) sortMergeListsByNameMap(map<@string, any> s, LookupPatchMeta schema) {
    var newS = new map<@string, any>{};
    foreach (var (k, vᴛ1) in s) {
        var v = vᴛ1;

        if (k == retainKeysDirective) {
            var (typedV, ok) = v._<slice<any>>(ᐧ);
            if (!ok) {
                return (default, mergepatch.ErrBadPatchFormatForRetainKeys);
            }
            v = sortScalars(typedV);
        } else if (strings.HasPrefix(k, deleteFromPrimitiveListDirectivePrefix)) {
            var (typedV, ok) = v._<slice<any>>(ᐧ);
            if (!ok) {
                return (default, mergepatch.ErrBadPatchFormatForPrimitiveList);
            }
            v = sortScalars(typedV);
        } else if (strings.HasPrefix(k, setElementOrderDirectivePrefix)) {
            var (_, ok) = v._<slice<any>>(ᐧ);
            if (!ok) {
                return (default, mergepatch.ErrBadPatchFormatForSetElementOrderList);
            }
        } else if (k != directiveMarker) {
            switch (v.type()) {
            case map<@string, any> typedV: {
                var (subschema, _, err) = schema.LookupPatchMetadataForStruct(k);
                if (err != nil) {
                    return (default, err);
                }
                (v, err) = sortMergeListsByNameMap(typedV, subschema);
                if (err != nil) {
                    return (default, err);
                }
                break;
            }
            case slice<any> typedV: {
                var (subschema, patchMeta, err) = schema.LookupPatchMetadataForSlice(k);
                if (err != nil) {
                    return (default, err);
                }
                (_, var patchStrategy, err) = extractRetainKeysPatchStrategy(patchMeta.GetPatchStrategies());
                if (err != nil) {
                    return (default, err);
                }
                if (patchStrategy == mergeDirective) {
                    error errΔ1 = default;
                    (v, errΔ1) = sortMergeListsByNameArray(typedV, subschema, patchMeta.GetPatchMergeKey(), true);
                    if (errΔ1 != nil) {
                        return (default, errΔ1);
                    }
                }
                break;
            }}
        }

        newS[k] = v;
    }

    return (newS, default);
}

internal static (slice<any>, error) sortMergeListsByNameArray(slice<any> s, LookupPatchMeta schema, @string mergeKey, bool recurse) {
    if (len(s) == 0) {
        return (s, default);
    }

    var (t, err) = sliceElementType(s);
    if (err != nil) {
        return (default, err);
    }

    if (t.Kind() != reflect.Map) {
        return (deduplicateAndSortScalars(s), default);
    }

    var newS = slice<any>([]);
    foreach (var (_, elem) in range(s)) {
        if (recurse) {
            var typedElem = elem._<map<@string, any>>();
            var (newElem, errΔ1) = sortMergeListsByNameMap(typedElem, schema);
            if (errΔ1 != nil) {
                return (default, errΔ1);
            }

            newS = append(newS, (any)(newElem));
        } else {
            newS = append(newS, elem);
        }
    }

    newS = sortMapsBasedOnField(newS, mergeKey);
    return (newS, default);
}

internal static slice<any> sortMapsBasedOnField(slice<any> m, @string fieldName) {
    var mapM = mapSliceFromSlice(m);
    var ss = new SortableSliceOfMaps(mapM, fieldName);
    sort.Sort(ss);
    var newS = sliceFromMapSlice(ss.s);
    return newS;
}

internal static slice<map<@string, any>> mapSliceFromSlice(slice<any> m) {
    var newM = slice<map<@string, any>>([]);
    foreach (var (_, v) in range(m)) {
        var vt = v._<map<@string, any>>();
        newM = append(newM, vt);
    }

    return newM;
}

internal static slice<any> sliceFromMapSlice(slice<map<@string, any>> s) {
    var newS = slice<any>([]);
    foreach (var (_, v) in range(s)) {
        newS = append(newS, (any)(v));
    }

    return newS;
}

partial struct SortableSliceOfMaps {
    internal slice<map<@string, any>> s;
    internal @string k;
}

internal static nint Len⁔(/*this*/ SortableSliceOfMaps ss) {
    return len(ss.s);
}

internal static bool Less⁔(/*this*/ SortableSliceOfMaps ss, nint i, nint j) {
    @string iStr = fmt.Sprintf("%v"u8, ss.s[i][ss.k]);
    @string jStr = fmt.Sprintf("%v"u8, ss.s[j][ss.k]);
    return sort.StringsAreSorted([iStr, jStr]);
}

internal static void Swap⁔(/*this*/ SortableSliceOfMaps ss, nint i, nint j) {
    (ss.s[i], ss.s[j]) = (ss.s[j], ss.s[i]);
}

internal static slice<any> deduplicateAndSortScalars(slice<any> s) {
    s = deduplicateScalars(s);
    return sortScalars(s);
}

internal static slice<any> sortScalars(slice<any> s) {
    var ss = new SortableSliceOfScalars(s);
    sort.Sort(ss);
    return ss.s;
}

internal static slice<any> deduplicateScalars(slice<any> s) {
    nint length = len(s) - 1;
    for (nint i = 0; i < length; i++) {
        for (nint j = i + 1; j <= length; j++) {
            if (AreEqual(s[i], s[j])) {
                s[j] = s[length];
                s = s.slice(0, length);
                length--;
                j--;
            }
        }
    }

    return s;
}

partial struct SortableSliceOfScalars {
    internal slice<any> s;
}

internal static nint Len⁔(/*this*/ SortableSliceOfScalars ss) {
    return len(ss.s);
}

internal static bool Less⁔(/*this*/ SortableSliceOfScalars ss, nint i, nint j) {
    @string iStr = fmt.Sprintf("%v"u8, ss.s[i]);
    @string jStr = fmt.Sprintf("%v"u8, ss.s[j]);
    return sort.StringsAreSorted([iStr, jStr]);
}

internal static void Swap⁔(/*this*/ SortableSliceOfScalars ss, nint i, nint j) {
    (ss.s[i], ss.s[j]) = (ss.s[j], ss.s[i]);
}

internal static (reflect.Type, error) sliceElementType(params variadic<slice<any>> slicesʗp) {
    var slices = slicesʗp.slice();

    reflect.Type prevType = default;
    foreach (var (_, s) in range(slices)) {
        foreach (var (_, v) in range(s)) {
            var currentType = reflect.TypeOf(v);
            if (prevType == nil) {
                prevType = currentType;
                if (prevType.Kind() == reflect.Slice) {
                    return (default, mergepatch.ErrNoListOfLists);
                }
            } else {
                if (!AreEqual(prevType, currentType)) {
                    return (default, fmt.Errorf("list element types are not identical: %v"u8, fmt.Sprint(slices)));
                }
                prevType = currentType;
            }
        }
    }

    if (prevType == nil) {
        return (default, fmt.Errorf("no elements in any of the given slices"u8));
    }

    return (prevType, default);
}

public static (bool, error) MergingMapsHaveConflicts(map<@string, any> left, map<@string, any> right, LookupPatchMeta schema) {
    return mergingMapFieldsHaveConflicts(left, right, schema, "", "");
}

internal static (bool, error) mergingMapFieldsHaveConflicts(any left, any right, LookupPatchMeta schema, @string fieldPatchStrategy, @string fieldPatchMergeKey) {
    switch (left.type()) {
    case map<@string, any> leftType: {
        var (rightType, ok) = right._<map<@string, any>>(ᐧ);
        if (!ok) {
            return (true, default);
        }
        var (leftMarker, okLeft) = leftType[directiveMarker, ꟷ];
        var (rightMarker, okRight) = rightType[directiveMarker, ꟷ];
        if (okLeft || okRight) {
            if (okLeft != okRight) {
                return (true, default);
            }
            if (!AreEqual(leftMarker, rightMarker)) {
                return (true, default);
            }
        }
        if (fieldPatchStrategy == replaceDirective) {
            return (false, default);
        }
        return mapsHaveConflicts(leftType, rightType, schema);
    }
    case slice<any> leftType: {
        var (rightType, ok) = right._<slice<any>>(ᐧ);
        if (!ok) {
            return (true, default);
        }
        return slicesHaveConflicts(leftType, rightType, schema, fieldPatchStrategy, fieldPatchMergeKey);
    }
    case @string _:
    case float64 _:
    case bool _:
    case int64 _:
    case null: {
        var leftType = left;
        return (!reflect.DeepEqual(left, right), default);
    }
    default: {
        var leftType = left;
        return (true, fmt.Errorf("unknown type: %v"u8, reflect.TypeOf(left)));
    }}
}

internal static (bool, error) mapsHaveConflicts(map<@string, any> typedLeft, map<@string, any> typedRight, LookupPatchMeta schema) {
    foreach (var (key, leftValue) in typedLeft) {
        if (key != directiveMarker && key != retainKeysDirective) {
            var (rightValue, ok) = typedRight[key, ꟷ]; if (ok) {
                LookupPatchMeta subschema = default;
                PatchMeta patchMeta = default;
                @string patchStrategy = default;
                error err = default;
                switch (leftValue.type()) {
                case slice<any>: {
                    (subschema, patchMeta, err) = schema.LookupPatchMetadataForSlice(key);
                    if (err != nil) {
                        return (true, err);
                    }
                    (_, patchStrategy, err) = extractRetainKeysPatchStrategy(patchMeta.patchStrategies);
                    if (err != nil) {
                        return (true, err);
                    }
                    break;
                }
                case map<@string, any>: {
                    (subschema, patchMeta, err) = schema.LookupPatchMetadataForStruct(key);
                    if (err != nil) {
                        return (true, err);
                    }
                    (_, patchStrategy, err) = extractRetainKeysPatchStrategy(patchMeta.patchStrategies);
                    if (err != nil) {
                        return (true, err);
                    }
                    break;
                }}

                var (hasConflicts, errΔ1) = mergingMapFieldsHaveConflicts(leftValue, rightValue,
                    subschema, patchStrategy, patchMeta.GetPatchMergeKey()); if (hasConflicts) {
                    return (true, errΔ1);
                }
            }
        }
    }

    return (false, default);
}

internal static (bool, error) slicesHaveConflicts(slice<any> typedLeft, slice<any> typedRight, LookupPatchMeta schema, @string fieldPatchStrategy, @string fieldPatchMergeKey) {
    var (elementType, err) = sliceElementType(typedLeft, typedRight);
    if (err != nil) {
        return (true, err);
    }

    if (fieldPatchStrategy == mergeDirective) {
        if (elementType.Kind() != reflect.Map) {
            return (false, default);
        }

        var (leftMap, errΔ1) = sliceOfMapsToMapOfMaps(typedLeft, fieldPatchMergeKey);
        if (errΔ1 != nil) {
            return (true, errΔ1);
        }

        (var rightMap, errΔ1) = sliceOfMapsToMapOfMaps(typedRight, fieldPatchMergeKey);
        if (errΔ1 != nil) {
            return (true, errΔ1);
        }

        return mapsOfMapsHaveConflicts(leftMap, rightMap, schema);
    }

    if (len(typedLeft) != len(typedRight)) {
        return (true, default);
    }

    if (elementType.Kind() != reflect.Map) {
        typedLeft = deduplicateAndSortScalars(typedLeft);
        typedRight = deduplicateAndSortScalars(typedRight);
    }

    foreach (var i in range(len(typedLeft))) {
        var (hasConflicts, errΔ2) = mergingMapFieldsHaveConflicts(typedLeft[i], typedRight[i], schema, "", ""); if (hasConflicts) {
            return (true, errΔ2);
        }
    }

    return (false, default);
}

internal static (map<@string, any>, error) sliceOfMapsToMapOfMaps(slice<any> Δslice, @string mergeKey) {
    var result = new map<@string, any>(len(Δslice));
    foreach (var (_, value) in range(Δslice)) {
        var (typedValue, ok) = value._<map<@string, any>>(ᐧ);
        if (!ok) {
            return (default, fmt.Errorf("invalid element type in merging list:%v"u8, (any)(Δslice)));
        }

        (var mergeValue, ok) = typedValue[mergeKey, ꟷ];
        if (!ok) {
            return (default, fmt.Errorf("cannot find merge key `%s` in merging list element:%v"u8, mergeKey, typedValue));
        }

        result[fmt.Sprintf("%s"u8, mergeValue)] = typedValue;
    }

    return (result, default);
}

internal static (bool, error) mapsOfMapsHaveConflicts(map<@string, any> typedLeft, map<@string, any> typedRight, LookupPatchMeta schema) {
    foreach (var (key, leftValue) in typedLeft) {
        var (rightValue, ok) = typedRight[key, ꟷ]; if (ok) {
            var (hasConflicts, err) = mergingMapFieldsHaveConflicts(leftValue, rightValue, schema, "", ""); if (hasConflicts) {
                return (true, err);
            }
        }
    }

    return (false, default);
}

public static (slice<byte>, error) CreateThreeWayMergePatch(slice<byte> original, slice<byte> modified, slice<byte> current, LookupPatchMeta schema, bool overwrite, params ꓸꓸꓸmergepatchꓸPreconditionFunc fnsʗp) {
    var fns = fnsʗp.sslice();

    ref var originalMap = ref heap<map<@string, any>>(new map<@string, any>{}, out var ᏑoriginalMap);
    if (len(original) > 0) {
        var errΔ1 = json.Unmarshal(original, ᏑoriginalMap); if (errΔ1 != nil) {
            return (default, mergepatch.ErrBadJSONDoc);
        }
    }

    ref var modifiedMap = ref heap<map<@string, any>>(new map<@string, any>{}, out var ᏑmodifiedMap);
    if (len(modified) > 0) {
        var errΔ2 = json.Unmarshal(modified, ᏑmodifiedMap); if (errΔ2 != nil) {
            return (default, mergepatch.ErrBadJSONDoc);
        }
    }

    ref var currentMap = ref heap<map<@string, any>>(new map<@string, any>{}, out var ᏑcurrentMap);
    if (len(current) > 0) {
        var errΔ3 = json.Unmarshal(current, ᏑcurrentMap); if (errΔ3 != nil) {
            return (default, mergepatch.ErrBadJSONDoc);
        }
    }

    var deltaMapDiffOptions = new DiffOptions(
        IgnoreDeletions: true,
        SetElementOrder: true
    );
    var (deltaMap, err) = diffMaps(currentMap, modifiedMap, schema, deltaMapDiffOptions);
    if (err != nil) {
        return (default, err);
    }
    var deletionsMapDiffOptions = new DiffOptions(
        SetElementOrder: true,
        IgnoreChangesAndAdditions: true
    );
    (var deletionsMap, err) = diffMaps(originalMap, modifiedMap, schema, deletionsMapDiffOptions);
    if (err != nil) {
        return (default, err);
    }

    var mergeOptions = new MergeOptions();
    (var patchMap, err) = mergeMap(deletionsMap, deltaMap, schema, mergeOptions);
    if (err != nil) {
        return (default, err);
    }

    foreach (var (_, fn) in range(fns)) {
        if (!fn(patchMap)) {
            return (default, new mergepatch_ErrPreconditionFailedᴠerror(mergepatch.NewErrPreconditionFailed(patchMap)));
        }
    }

    if (!overwrite) {
        var changeMapDiffOptions = new DiffOptions();
        var (changedMap, errΔ4) = diffMaps(originalMap, currentMap, schema, changeMapDiffOptions);
        if (errΔ4 != nil) {
            return (default, errΔ4);
        }

        (var hasConflicts, errΔ4) = MergingMapsHaveConflicts(patchMap, changedMap, schema);
        if (errΔ4 != nil) {
            return (default, errΔ4);
        }

        if (hasConflicts) {
            return (default, new mergepatch_ErrConflictᴠerror(mergepatch.NewErrConflict(mergepatch.ToYAMLOrError(patchMap), mergepatch.ToYAMLOrError(changedMap))));
        }
    }

    return json.Marshal(patchMap);
}

public static bool ItemAddedToModifiedSlice(@string original, @string modified) { return original > modified; }

public static bool ItemRemovedFromModifiedSlice(@string original, @string modified) { return original < modified; }

public static bool ItemMatchesOriginalAndModifiedSlice(@string original, @string modified) { return original == modified; }

public static map<@string, any> CreateDeleteDirective(@string mergeKey, any mergeKeyValue) {
    return new map<@string, any>{[mergeKey] = mergeKeyValue, [directiveMarker] = deleteDirective};
}

internal static (map<@string, any>, map<@string, any>, error) mapTypeAssertion(any original, any patch) {
    var (typedOriginal, ok) = original._<map<@string, any>>(ᐧ);
    if (!ok) {
        return (default, default, mergepatch.ErrBadArgType(typedOriginal, original));
    }
    (var typedPatch, ok) = patch._<map<@string, any>>(ᐧ);
    if (!ok) {
        return (default, default, mergepatch.ErrBadArgType(typedPatch, patch));
    }
    return (typedOriginal, typedPatch, default);
}

internal static (slice<any>, slice<any>, error) sliceTypeAssertion(any original, any patch) {
    var (typedOriginal, ok) = original._<slice<any>>(ᐧ);
    if (!ok) {
        return (default, default, mergepatch.ErrBadArgType(typedOriginal, original));
    }
    (var typedPatch, ok) = patch._<slice<any>>(ᐧ);
    if (!ok) {
        return (default, default, mergepatch.ErrBadArgType(typedPatch, patch));
    }
    return (typedOriginal, typedPatch, default);
}

internal static (bool, @string, error) extractRetainKeysPatchStrategy(slice<@string> strategies) {
    switch (len(strategies)) {
    case 0: {
        return (false, "", default);
    }
    case 1: {
        @string singleStrategy = strategies[0];
        switch (ᐧ) {
        case {} when singleStrategy == retainKeysStrategy: {
            return (true, "", default);
        }
        default: {
            return (false, singleStrategy, default);
        }}

        break;
    }
    case 2: {
        switch (ᐧ) {
        case {} when strategies[0] == retainKeysStrategy: {
            return (true, strategies[1], default);
        }
        case {} when strategies[1] == retainKeysStrategy: {
            return (true, strategies[0], default);
        }
        default: {
            return (false, "", fmt.Errorf("unexpected patch strategy: %v"u8, strategies));
        }}

        break;
    }
    default: {
        return (false, "", fmt.Errorf("unexpected patch strategy: %v"u8, strategies));
    }}

}

internal static bool hasAdditionalNewField(map<@string, any> original, map<@string, any> modified) {
    foreach (var (k, v) in original) {
        if (v == nil) {
            continue;
        }
        var (_, found) = modified[k, ꟷ]; if (!found) {
            return true;
        }
    }
    return false;
}

} // end strategicpatch_package
