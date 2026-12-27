namespace go.gopkg.@in.evanphx.json_patch.v4;

using bytes = bytes_package;
using json = encoding.json_package;
using fmt = fmt_package;
using reflect = reflect_package;
using encoding;

partial class jsonpatch_package {

internal static ж<lazyNode> merge(ж<lazyNode> cur, ж<lazyNode> patch, bool mergeMerge) {
    var (curDoc, err) = cur.intoDoc();

    if (err != nil) {
        pruneNulls(patch);
        return patch;
    }

    (var patchDoc, err) = patch.intoDoc();

    if (err != nil) {
        return patch;
    }

    mergeDocs(ref (curDoc).DerefOrNull(), ref (patchDoc).DerefOrNull(), mergeMerge);

    return cur;
}

internal static void mergeDocs(ref partialDoc doc, ref partialDoc patch, bool mergeMerge) {
    foreach (var (k, v) in patch) {
        if (v == nil) {
            if (mergeMerge) {
                (doc)[k] = default;
            } else {
                delete(doc, k);
            }
        } else {
            var (cur, ok) = (doc)[k, ꟷ];

            if (!ok || cur == nil) {
                if (!mergeMerge) {
                    pruneNulls(v);
                }

                (doc)[k] = v;
            } else {
                var evalᴛ1 = merge(cur, v, mergeMerge);
                (doc)[k] = evalᴛ1;
            }
        }
    }
}

internal static void pruneNulls(ж<lazyNode> n) {
    var (sub, err) = n.intoDoc();

    if (err == nil) {
        pruneDocNulls(sub);
    } else {
        var (ary, errΔ1) = n.intoAry();

        if (errΔ1 == nil) {
            pruneAryNulls(ary);
        }
    }
}

internal static ж<partialDoc> pruneDocNulls(ж<partialDoc> Ꮡdoc) {
    ref var doc = ref Ꮡdoc.DerefOrNull();

    foreach (var (k, v) in doc) {
        if (v == nil) {
            delete(doc, k);
        } else {
            pruneNulls(v);
        }
    }

    return Ꮡdoc;
}

internal static ж<partialArray> pruneAryNulls(ж<partialArray> Ꮡary) {
    ref var ary = ref Ꮡary.DerefOrNull();

    var newAry = slice<ж<lazyNode>>([]);

    foreach (var (_, v) in range<ж<lazyNode>>(ary)) {
        if (v != nil) {
            pruneNulls(v);
        }
        newAry = append(newAry, v);
    }

    ary = newAry;

    return Ꮡary;
}

public static error ErrBadJSONDoc = fmt.Errorf("Invalid JSON Document"u8);
public static error ErrBadJSONPatch = fmt.Errorf("Invalid JSON Patch"u8);
internal static error errBadMergeTypes = fmt.Errorf("Mismatched JSON Documents"u8);

public static (slice<byte>, error) MergeMergePatches(slice<byte> patch1Data, slice<byte> patch2Data) {
    return doMergePatch(patch1Data, patch2Data, true);
}

public static (slice<byte>, error) MergePatch(slice<byte> docData, slice<byte> patchData) {
    return doMergePatch(docData, patchData, false);
}

internal static (slice<byte>, error) doMergePatch(slice<byte> docData, slice<byte> patchData, bool mergeMerge) {
    var doc = Ꮡ(new partialDoc(new map<@string, ж<lazyNode>>{}));

    var docErr = json.Unmarshal(docData, doc.OrTypedNil());

    var patch = Ꮡ(new partialDoc(new map<@string, ж<lazyNode>>{}));

    var patchErr = json.Unmarshal(patchData, patch.OrTypedNil());

    if (docErr._<ж<json.SyntaxError>>(out _)) {
        return (default, ErrBadJSONDoc);
    }

    if (patchErr._<ж<json.SyntaxError>>(out _)) {
        return (default, ErrBadJSONPatch);
    }

    if (docErr == nil && doc.ValueSlot == nil) {
        return (default, ErrBadJSONDoc);
    }

    if (patchErr == nil && patch.ValueSlot == nil) {
        return (default, ErrBadJSONPatch);
    }

    if (docErr != nil || patchErr != nil) {
        if (patchErr == nil) {
            if (mergeMerge) {
                doc = patch;
            } else {
                doc = pruneDocNulls(patch);
            }
        } else {
            var patchAry = Ꮡ(new partialArray(new ж<lazyNode>[]{}.slice()));
            patchErr = json.Unmarshal(patchData, patchAry.OrTypedNil());

            if (patchErr != nil) {
                return (default, ErrBadJSONPatch);
            }

            pruneAryNulls(patchAry);

            var (@out, patchErrΔ1) = json.Marshal(patchAry.OrTypedNil());

            if (patchErrΔ1 != nil) {
                return (default, ErrBadJSONPatch);
            }

            return (@out, default);
        }
    } else {
        mergeDocs(ref (doc).DerefOrNull(), ref (patch).DerefOrNull(), mergeMerge);
    }

    return json.Marshal(doc.OrTypedNil());
}

internal static bool resemblesJSONArray(slice<byte> input) {
    input = bytes.TrimSpace(input);

    var hasPrefix = bytes.HasPrefix(input, slice<byte>("["u8));
    var hasSuffix = bytes.HasSuffix(input, slice<byte>("]"u8));

    return hasPrefix && hasSuffix;
}

public static (slice<byte>, error) CreateMergePatch(slice<byte> originalJSON, slice<byte> modifiedJSON) {
    var originalResemblesArray = resemblesJSONArray(originalJSON);
    var modifiedResemblesArray = resemblesJSONArray(modifiedJSON);

    if (originalResemblesArray && modifiedResemblesArray) {
        return createArrayMergePatch(originalJSON, modifiedJSON);
    }

    if (!originalResemblesArray && !modifiedResemblesArray) {
        return createObjectMergePatch(originalJSON, modifiedJSON);
    }

    return (default, errBadMergeTypes);
}

internal static (slice<byte>, error) createObjectMergePatch(slice<byte> originalJSON, slice<byte> modifiedJSON) {
    ref var originalDoc = ref heap<map<@string, any>>(new map<@string, any>{}, out var ᏑoriginalDoc);
    ref var modifiedDoc = ref heap<map<@string, any>>(new map<@string, any>{}, out var ᏑmodifiedDoc);

    var err = json.Unmarshal(originalJSON, ᏑoriginalDoc);
    if (err != nil) {
        return (default, ErrBadJSONDoc);
    }

    err = json.Unmarshal(modifiedJSON, ᏑmodifiedDoc);
    if (err != nil) {
        return (default, ErrBadJSONDoc);
    }

    (var dest, err) = getDiff(originalDoc, modifiedDoc);
    if (err != nil) {
        return (default, err);
    }

    return json.Marshal(dest);
}

internal static (slice<byte>, error) createArrayMergePatch(slice<byte> originalJSON, slice<byte> modifiedJSON) {
    ref var originalDocs = ref heap<slice<json.RawMessage>>(slice<json.RawMessage>([]), out var ᏑoriginalDocs);
    ref var modifiedDocs = ref heap<slice<json.RawMessage>>(slice<json.RawMessage>([]), out var ᏑmodifiedDocs);

    var err = json.Unmarshal(originalJSON, ᏑoriginalDocs);
    if (err != nil) {
        return (default, ErrBadJSONDoc);
    }

    err = json.Unmarshal(modifiedJSON, ᏑmodifiedDocs);
    if (err != nil) {
        return (default, ErrBadJSONDoc);
    }

    nint total = len(originalDocs);
    if (len(modifiedDocs) != total) {
        return (default, ErrBadJSONDoc);
    }

    var result = slice<json.RawMessage>([]);
    for (nint i = 0; i < len(originalDocs); i++) {
        var original = originalDocs[i];
        var modified = modifiedDocs[i];

        var (patch, errΔ1) = createObjectMergePatch(original, modified);
        if (errΔ1 != nil) {
            return (default, errΔ1);
        }

        result = append(result, (json.RawMessage)patch);
    }

    return json.Marshal(result);
}

internal static bool matchesArray(slice<any> a, slice<any> b) {
    if (len(a) != len(b)) {
        return false;
    }
    if ((a == nil && b != nil) || (a != nil && b == nil)) {
        return false;
    }
    foreach (var i in range(len(a))) {
        if (!matchesValue(a[i], b[i])) {
            return false;
        }
    }
    return true;
}

internal static bool matchesValue(any av, any bv) {
    if (!AreEqual(reflect.TypeOf(av), reflect.TypeOf(bv))) {
        return false;
    }
    switch (av.type()) {
    case @string at: {
        @string bt = bv._<@string>();
        if (bt == at) {
            return true;
        }
        break;
    }
    case float64 at: {
        var bt = bv._<float64>();
        if (bt == at) {
            return true;
        }
        break;
    }
    case bool at: {
        var bt = bv._<bool>();
        if (bt == at) {
            return true;
        }
        break;
    }
    case null: {
        return true;
    }
    case map<@string, any> at: {
        var bt = bv._<map<@string, any>>();
        if (len(bt) != len(at)) {
            return false;
        }
        foreach (var (key, _) in bt) {
            var (avΔ1, aOK) = at[key, ꟷ];
            var (bvΔ1, bOK) = bt[key, ꟷ];
            if (aOK != bOK) {
                return false;
            }
            if (!matchesValue(avΔ1, bvΔ1)) {
                return false;
            }
        }
        return true;
    }
    case slice<any> at: {
        var bt = bv._<slice<any>>();
        return matchesArray(at, bt);
    }}
    return false;
}

internal static (map<@string, any>, error) getDiff(map<@string, any> a, map<@string, any> b) {
    var into = new map<@string, any>{};
    foreach (var (key, bv) in b) {
        var (av, ok) = a[key, ꟷ];
        if (!ok) {
            into[key] = bv;
            continue;
        }
        if (!AreEqual(reflect.TypeOf(av), reflect.TypeOf(bv))) {
            into[key] = bv;
            continue;
        }
        switch (av.type()) {
        case map<@string, any> at: {
            var bt = bv._<map<@string, any>>();
            var dst = new map<@string, any>(len(bt));
            (dst, var err) = getDiff(at, bt);
            if (err != nil) {
                return (default, err);
            }
            if (len(dst) > 0) {
                into[key] = dst;
            }
            break;
        }
        case @string _:
        case float64 _:
        case bool _: {
            var at = av;
            if (!matchesValue(av, bv)) {
                into[key] = bv;
            }
            break;
        }
        case slice<any> at: {
            var bt = bv._<slice<any>>();
            if (!matchesArray(at, bt)) {
                into[key] = bv;
            }
            break;
        }
        case null: {
            switch (bv.type()) {
            case null: {
                break;
            }
            default: {
                into[key] = bv;
                break;
            }}

            break;
        }
        default: {
            var at = av;
            throw panic(fmt.Sprintf("Unknown type:%T in key %s"u8, av, key));
            break;
        }}
    }
    foreach (var (key, _) in a) {
        var (_, found) = b[key, ꟷ];
        if (!found) {
            into[key] = default;
        }
    }
    return (into, default);
}

} // end jsonpatch_package
