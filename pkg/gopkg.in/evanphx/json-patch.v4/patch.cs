namespace go.gopkg.@in.evanphx.json_patch.v4;

using bytes = bytes_package;
using json = encoding.json_package;
using errors = errors_package;
using fmt = fmt_package;
using strconv = strconv_package;
using strings = strings_package;
using encoding;

partial class jsonpatch_package {

internal static UntypedInt eRaw => iota;
internal static UntypedInt eDoc => 1;
internal static UntypedInt eAry => 2;

public static readonly ж<bool> ᏑSupportNegativeIndices = new StaticBox<bool>(true);
public static ref bool SupportNegativeIndices => ref ((StaticBox<bool>)ᏑSupportNegativeIndices).ValueSlot;
public static readonly ж<int64> ᏑAccumulatedCopySizeLimit = new StaticBox<int64>(0);
public static ref int64 AccumulatedCopySizeLimit => ref ((StaticBox<int64>)ᏑAccumulatedCopySizeLimit).ValueSlot;

public static error ErrTestFailed = errors.New("test failed");
public static error ErrMissing = errors.New("missing value");
public static error ErrUnknownType = errors.New("unknown object type");
public static error ErrInvalid = errors.New("invalid state detected");
public static error ErrInvalidIndex = errors.New("invalid index referenced");

partial struct lazyNode {
    internal ж<json.RawMessage> raw;
    internal partialDoc doc;
    internal partialArray ary;
    internal nint which;
}

partial struct Operation /*map[@string, ж<json.RawMessage>]*/;

partial struct Patch /*[]Operation*/;

partial struct partialDoc /*map[@string, ж<lazyNode>]*/;
partial struct partialArray /*[]ж<lazyNode>*/;

partial interface container {
    (ж<lazyNode>, error) get(@string key);
    error set(@string key, ж<lazyNode> val);
    error add(@string key, ж<lazyNode> val);
    error remove(@string key);
}

internal static ж<lazyNode> newLazyNode(ж<json.RawMessage> raw) {
    return Ꮡ(new lazyNode(raw: raw, doc: default, ary: default, which: eRaw));
}

internal static (slice<byte>, error) MarshalJSON⁔(/*this*/ ref lazyNode n) {
    switch (n.which) {
    case var ᴛ when ᴛ == eRaw: {
        return json.Marshal(n.raw.OrTypedNil());
    }
    case var ᴛ when ᴛ == eDoc: {
        return json.Marshal(n.doc);
    }
    case var ᴛ when ᴛ == eAry: {
        return json.Marshal(n.ary);
    }
    default: {
        return (default, ErrUnknownType);
    }}

}

internal static error UnmarshalJSON⁔(/*this*/ ref lazyNode n, slice<byte> data) {
    ref var dest = ref heap<json.RawMessage>(new json.RawMessage(len(data)), out var Ꮡdest);
    copy(dest, data);
    n.raw = Ꮡdest;
    n.which = eRaw;
    return default;
}

internal static (ж<lazyNode>, nint, error) deepCopy(ж<lazyNode> Ꮡsrc) {
    ref var src = ref Ꮡsrc.DerefOrNull();

    if (Ꮡsrc == nil) {
        return (default, 0, default);
    }
    var (a, err) = src.MarshalJSON();
    if (err != nil) {
        return (default, 0, err);
    }
    nint sz = len(a);
    ref var ra = ref heap<json.RawMessage>(new json.RawMessage(sz), out var Ꮡra);
    copy(ra, a);
    return (newLazyNode(Ꮡra), sz, default);
}

internal static (ж<partialDoc>, error) intoDoc⁔(/*this*/ ж<lazyNode> Ꮡn) {
    ref var n = ref Ꮡn.DerefOrNull();

    if (n.which == eDoc) {
        return (Ꮡn.Ꮡdoc, default);
    }

    if (n.raw == nil) {
        return (default, ErrInvalid);
    }

    var err = json.Unmarshal(n.raw.ValueSlot, Ꮡn.Ꮡdoc);

    if (err != nil) {
        return (default, err);
    }

    n.which = eDoc;
    return (Ꮡn.Ꮡdoc, default);
}

internal static (ж<partialArray>, error) intoAry⁔(/*this*/ ж<lazyNode> Ꮡn) {
    ref var n = ref Ꮡn.DerefOrNull();

    if (n.which == eAry) {
        return (Ꮡn.Ꮡary, default);
    }

    if (n.raw == nil) {
        return (default, ErrInvalid);
    }

    var err = json.Unmarshal(n.raw.ValueSlot, Ꮡn.Ꮡary);

    if (err != nil) {
        return (default, err);
    }

    n.which = eAry;
    return (Ꮡn.Ꮡary, default);
}

internal static slice<byte> compact⁔(/*this*/ ref lazyNode n) {
    var buf = Ꮡ(new bytes.Buffer());

    if (n.raw == nil) {
        return default;
    }

    var err = json.Compact(buf, n.raw.ValueSlot);

    if (err != nil) {
        return n.raw.ValueSlot;
    }

    return buf.Bytes();
}

internal static bool tryDoc⁔(/*this*/ ж<lazyNode> Ꮡn) {
    ref var n = ref Ꮡn.DerefOrNull();

    if (n.raw == nil) {
        return false;
    }

    var err = json.Unmarshal(n.raw.ValueSlot, Ꮡn.Ꮡdoc);

    if (err != nil) {
        return false;
    }

    n.which = eDoc;
    return true;
}

internal static bool tryAry⁔(/*this*/ ж<lazyNode> Ꮡn) {
    ref var n = ref Ꮡn.DerefOrNull();

    if (n.raw == nil) {
        return false;
    }

    var err = json.Unmarshal(n.raw.ValueSlot, Ꮡn.Ꮡary);

    if (err != nil) {
        return false;
    }

    n.which = eAry;
    return true;
}

internal static bool equal⁔(/*this*/ ж<lazyNode> Ꮡn, ж<lazyNode> Ꮡo) {
    ref var n = ref Ꮡn.DerefOrNull();
    ref var o = ref Ꮡo.DerefOrNull();

    if (n.which == eRaw) {
        if (!Ꮡn.tryDoc() && !Ꮡn.tryAry()) {
            if (o.which != eRaw) {
                return false;
            }

            return bytes.Equal(n.compact(), o.compact());
        }
    }

    if (n.which == eDoc) {
        if (o.which == eRaw) {
            if (!Ꮡo.tryDoc()) {
                return false;
            }
        }

        if (o.which != eDoc) {
            return false;
        }

        if (len(n.doc) != len(o.doc)) {
            return false;
        }

        foreach (var (k, v) in n.doc) {
            var (ov, ok) = o.doc[k, ꟷ];

            if (!ok) {
                return false;
            }

            if ((v == nil) != (ov == nil)) {
                return false;
            }

            if (v == nil && ov == nil) {
                continue;
            }

            if (!v.equal(ov)) {
                return false;
            }
        }

        return true;
    }

    if (o.which != eAry && !Ꮡo.tryAry()) {
        return false;
    }

    if (len(n.ary) != len(o.ary)) {
        return false;
    }

    foreach (var (idx, val) in range<ж<lazyNode>>(n.ary)) {
        if (!val.equal(o.ary[idx])) {
            return false;
        }
    }

    return true;
}

internal static @string Kind⁔(/*this*/ Operation o) {
    var (obj, ok) = o["op", ꟷ]; if (ok && obj != nil) {
        ref var op = ref heap(new @string(), out var Ꮡop);

        var err = json.Unmarshal(obj.ValueSlot, Ꮡop);

        if (err != nil) {
            return "unknown";
        }

        return op;
    }

    return "unknown";
}

internal static (@string, error) Path⁔(/*this*/ Operation o) {
    var (obj, ok) = o["path", ꟷ]; if (ok && obj != nil) {
        ref var op = ref heap(new @string(), out var Ꮡop);

        var err = json.Unmarshal(obj.ValueSlot, Ꮡop);

        if (err != nil) {
            return ("unknown", err);
        }

        return (op, default);
    }

    return ("unknown", fmt.Errorf("operation missing path field: %w"u8, ErrMissing));
}

internal static (@string, error) From⁔(/*this*/ Operation o) {
    var (obj, ok) = o["from", ꟷ]; if (ok && obj != nil) {
        ref var op = ref heap(new @string(), out var Ꮡop);

        var err = json.Unmarshal(obj.ValueSlot, Ꮡop);

        if (err != nil) {
            return ("unknown", err);
        }

        return (op, default);
    }

    return ("unknown", fmt.Errorf("operation, missing from field: %w"u8, ErrMissing));
}

internal static ж<lazyNode> value⁔(/*this*/ Operation o) {
    var (obj, ok) = o["value", ꟷ]; if (ok) {
        return newLazyNode(obj);
    }

    return default;
}

internal static (any, error) ValueInterface⁔(/*this*/ Operation o) {
    var (obj, ok) = o["value", ꟷ]; if (ok && obj != nil) {
        ref var v = ref heap<any>(out var Ꮡv);

        var err = json.Unmarshal(obj.ValueSlot, Ꮡv);

        if (err != nil) {
            return (default, err);
        }

        return (v, default);
    }

    return (default, fmt.Errorf("operation, missing value field: %w"u8, ErrMissing));
}

internal static bool isArray(slice<byte> buf) {
Loop:
    foreach (var (_, c) in range(buf)) {
        switch (c) {
        case (byte)' ': {
            break;
        }
        case (byte)'\n': {
            break;
        }
        case (byte)'\t': {
            continue;
            break;
        }
        case (byte)'[': {
            return true;
        }
        default: {
            goto break_Loop;
            break;
        }}

continue_Loop:;
    }
break_Loop:;

    return false;
}

internal static (container, @string) findObject(ref container pd, @string path) {
    var doc = pd;

    var split = strings.Split(path, "/");

    if (len(split) < 2) {
        return (default, "");
    }

    var parts = split.slice(1, len(split) - 1);

    @string key = split[len(split) - 1];

    error err = default;

    foreach (var (_, part) in range(parts)) {
        var (next, ok) = doc.get(decodePatchKey(part));

        if (next == nil || ok != nil || next.raw == nil) {
            return (default, "");
        }

        if (isArray(next.raw.ValueSlot)) {
            var (ᴛ1, ᴛ2) = next.intoAry();
            (doc, err) = (new partialArrayжcontainer(ᴛ1), ᴛ2);

            if (err != nil) {
                return (default, "");
            }
        } else {
            var (ᴛ3, ᴛ4) = next.intoDoc();
            (doc, err) = (new partialDocжcontainer(ᴛ3), ᴛ4);

            if (err != nil) {
                return (default, "");
            }
        }
    }

    return (doc, decodePatchKey(key));
}

internal static error set⁔(/*this*/ ref partialDoc d, @string key, ж<lazyNode> val) {
    (d)[key] = val;
    return default;
}

internal static error add⁔(/*this*/ ref partialDoc d, @string key, ж<lazyNode> val) {
    (d)[key] = val;
    return default;
}

internal static (ж<lazyNode>, error) get⁔(/*this*/ ref partialDoc d, @string key) {
    return ((d)[key], default);
}

internal static error remove⁔(/*this*/ ref partialDoc d, @string key) {
    var (_, ok) = (d)[key, ꟷ];
    if (!ok) {
        return fmt.Errorf("Unable to remove nonexistent key: %s: %w"u8, key, ErrMissing);
    }

    delete(d, key);
    return default;
}

internal static error set⁔(/*this*/ ref partialArray d, @string key, ж<lazyNode> val) {
    var (idx, err) = strconv.Atoi(key);
    if (err != nil) {
        return err;
    }

    if (idx < 0) {
        if (!SupportNegativeIndices) {
            return fmt.Errorf("Unable to access invalid index: %d: %w"u8, idx, ErrInvalidIndex);
        }
        if (idx < -len(d)) {
            return fmt.Errorf("Unable to access invalid index: %d: %w"u8, idx, ErrInvalidIndex);
        }
        idx += len(d);
    }

    (d)[idx] = val;
    return default;
}

internal static error add⁔(/*this*/ ref partialArray d, @string key, ж<lazyNode> val) {
    if (key == "-"u8) {
        d = append(d, val);
        return default;
    }

    var (idx, err) = strconv.Atoi(key);
    if (err != nil) {
        return fmt.Errorf("value was not a proper array index: '%s': %w"u8, key, err);
    }

    nint sz = len(d) + 1;

    var ary = new slice<ж<lazyNode>>(sz);

    var cur = d;

    if (idx >= len(ary)) {
        return fmt.Errorf("Unable to access invalid index: %d: %w"u8, idx, ErrInvalidIndex);
    }

    if (idx < 0) {
        if (!SupportNegativeIndices) {
            return fmt.Errorf("Unable to access invalid index: %d: %w"u8, idx, ErrInvalidIndex);
        }
        if (idx < -len(ary)) {
            return fmt.Errorf("Unable to access invalid index: %d: %w"u8, idx, ErrInvalidIndex);
        }
        idx += len(ary);
    }

    copy(ary.slice(0, idx), cur.slice(0, idx));
    ary[idx] = val;
    copy(ary.slice(idx + 1), cur.slice(idx));

    d = ary;
    return default;
}

internal static (ж<lazyNode>, error) get⁔(/*this*/ ref partialArray d, @string key) {
    var (idx, err) = strconv.Atoi(key);

    if (err != nil) {
        return (default, err);
    }

    if (idx < 0) {
        if (!SupportNegativeIndices) {
            return (default, fmt.Errorf("Unable to access invalid index: %d: %w"u8, idx, ErrInvalidIndex));
        }
        if (idx < -len(d)) {
            return (default, fmt.Errorf("Unable to access invalid index: %d: %w"u8, idx, ErrInvalidIndex));
        }
        idx += len(d);
    }

    if (idx >= len(d)) {
        return (default, fmt.Errorf("Unable to access invalid index: %d: %w"u8, idx, ErrInvalidIndex));
    }

    return ((d)[idx], default);
}

internal static error remove⁔(/*this*/ ref partialArray d, @string key) {
    var (idx, err) = strconv.Atoi(key);
    if (err != nil) {
        return err;
    }

    var cur = d;

    if (idx >= len(cur)) {
        return fmt.Errorf("Unable to access invalid index: %d: %w"u8, idx, ErrInvalidIndex);
    }

    if (idx < 0) {
        if (!SupportNegativeIndices) {
            return fmt.Errorf("Unable to access invalid index: %d: %w"u8, idx, ErrInvalidIndex);
        }
        if (idx < -len(cur)) {
            return fmt.Errorf("Unable to access invalid index: %d: %w"u8, idx, ErrInvalidIndex);
        }
        idx += len(cur);
    }

    var ary = new slice<ж<lazyNode>>(len(cur) - 1);

    copy(ary.slice(0, idx), cur.slice(0, idx));
    copy(ary.slice(idx), cur.slice(idx + 1));

    d = ary;
    return default;
}

internal static partial error add⁔(/*this*/ Patch p, ж<container> doc, Operation op) {
    var (path, err) = op.Path();
    if (err != nil) {
        return fmt.Errorf("add operation failed to decode path: %w"u8, ErrMissing);
    }

    var (con, key) = findObject(ref (doc).DerefOrNull(), path);

    if (con == nil) {
        return fmt.Errorf("add operation does not apply: doc is missing path: \"%s\": %w"u8, path, ErrMissing);
    }

    err = con.add(key, op.value());
    if (err != nil) {
        return fmt.Errorf("error in add for path: '%s': %w"u8, path, err);
    }

    return default;
}

internal static partial error remove⁔(/*this*/ Patch p, ж<container> doc, Operation op) {
    var (path, err) = op.Path();
    if (err != nil) {
        return fmt.Errorf("remove operation failed to decode path: %w"u8, ErrMissing);
    }

    var (con, key) = findObject(ref (doc).DerefOrNull(), path);

    if (con == nil) {
        return fmt.Errorf("remove operation does not apply: doc is missing path: \"%s\": %w"u8, path, ErrMissing);
    }

    err = con.remove(key);
    if (err != nil) {
        return fmt.Errorf("error in remove for path: '%s': %w"u8, path, err);
    }

    return default;
}

internal static error replace⁔(/*this*/ Patch p, ж<container> Ꮡdoc, Operation op) {
    ref var doc = ref Ꮡdoc.DerefOrNull();

    var (path, err) = op.Path();
    if (err != nil) {
        return fmt.Errorf("replace operation failed to decode path: %w"u8, err);
    }

    if (path == ""u8) {
        var val = op.value();

        if (val.which == eRaw) {
            if (!val.tryDoc()) {
                if (!val.tryAry()) {
                    return fmt.Errorf("replace operation value must be object or array: %w"u8, err);
                }
            }
        }

        switch (val.which) {
        case var ᴛ when ᴛ == eAry: {
            doc = new partialArrayжcontainer(val.Ꮡary);
            break;
        }
        case var ᴛ when ᴛ == eDoc: {
            doc = new partialDocжcontainer(val.Ꮡdoc);
            break;
        }
        case var ᴛ when ᴛ == eRaw: {
            return fmt.Errorf("replace operation hit impossible case: %w"u8, err);
        }}

        return default;
    }

    var (con, key) = findObject(ref (Ꮡdoc).DerefOrNull(), path);

    if (con == nil) {
        return fmt.Errorf("replace operation does not apply: doc is missing path: %s: %w"u8, path, ErrMissing);
    }

    var (_, ok) = con.get(key);
    if (ok != nil) {
        return fmt.Errorf("replace operation does not apply: doc is missing key: %s: %w"u8, path, ErrMissing);
    }

    err = con.set(key, op.value());
    if (err != nil) {
        return fmt.Errorf("error in remove for path: '%s': %w"u8, path, err);
    }

    return default;
}

internal static partial error move⁔(/*this*/ Patch p, ж<container> doc, Operation op) {
    var (from, err) = op.From();
    if (err != nil) {
        return fmt.Errorf("move operation failed to decode from: %w"u8, err);
    }

    var (con, key) = findObject(ref (doc).DerefOrNull(), from);

    if (con == nil) {
        return fmt.Errorf("move operation does not apply: doc is missing from path: %s: %w"u8, from, ErrMissing);
    }

    (var val, err) = con.get(key);
    if (err != nil) {
        return fmt.Errorf("error in move for path: '%s': %w"u8, key, err);
    }

    err = con.remove(key);
    if (err != nil) {
        return fmt.Errorf("error in move for path: '%s': %w"u8, key, err);
    }

    (var path, err) = op.Path();
    if (err != nil) {
        return fmt.Errorf("move operation failed to decode path: %w"u8, err);
    }

    (con, key) = findObject(ref (doc).DerefOrNull(), path);

    if (con == nil) {
        return fmt.Errorf("move operation does not apply: doc is missing destination path: %s: %w"u8, path, ErrMissing);
    }

    err = con.add(key, val);
    if (err != nil) {
        return fmt.Errorf("error in move for path: '%s': %w"u8, path, err);
    }

    return default;
}

internal static error test⁔(/*this*/ Patch p, ж<container> Ꮡdoc, Operation op) {
    ref var doc = ref Ꮡdoc.DerefOrNull();

    var (path, err) = op.Path();
    if (err != nil) {
        return fmt.Errorf("test operation failed to decode path: %w"u8, err);
    }

    if (path == ""u8) {
        ref var self = ref heap(new lazyNode(), out var Ꮡself);

        switch ((doc).type()) {
        case ж<partialDoc> sv: {
            self.doc = sv.ValueSlot;
            self.which = eDoc;
            break;
        }
        case ж<partialArray> sv: {
            self.ary = sv.ValueSlot;
            self.which = eAry;
            break;
        }}

        if (Ꮡself.equal(op.value())) {
            return default;
        }

        return fmt.Errorf("testing value %s failed: %w"u8, path, ErrTestFailed);
    }

    var (con, key) = findObject(ref (Ꮡdoc).DerefOrNull(), path);

    if (con == nil) {
        return fmt.Errorf("test operation does not apply: is missing path: %s: %w"u8, path, ErrMissing);
    }

    (var val, err) = con.get(key);
    if (err != nil) {
        return fmt.Errorf("error in test for path: '%s': %w"u8, path, err);
    }

    if (val == nil) {
        if (op.value() == nil || op.value().raw == nil) {
            return default;
        }
        return fmt.Errorf("testing value %s failed: %w"u8, path, ErrTestFailed);
    } else if (op.value() == nil) {
        return fmt.Errorf("testing value %s failed: %w"u8, path, ErrTestFailed);
    }

    if (val.equal(op.value())) {
        return default;
    }

    return fmt.Errorf("testing value %s failed: %w"u8, path, ErrTestFailed);
}

internal static partial error copy⁔(/*this*/ Patch p, ж<container> doc, Operation op, ж<int64> ᏑaccumulatedCopySize) {
    ref var accumulatedCopySize = ref ᏑaccumulatedCopySize.DerefOrNull();

    var (from, err) = op.From();
    if (err != nil) {
        return fmt.Errorf("copy operation failed to decode from: %w"u8, err);
    }

    var (con, key) = findObject(ref (doc).DerefOrNull(), from);

    if (con == nil) {
        return fmt.Errorf("copy operation does not apply: doc is missing from path: %s: %w"u8, from, ErrMissing);
    }

    (var val, err) = con.get(key);
    if (err != nil) {
        return fmt.Errorf("error in copy for from: '%s': %w"u8, from, err);
    }

    (var path, err) = op.Path();
    if (err != nil) {
        return fmt.Errorf("copy operation failed to decode path: %w"u8, ErrMissing);
    }

    (con, key) = findObject(ref (doc).DerefOrNull(), path);

    if (con == nil) {
        return fmt.Errorf("copy operation does not apply: doc is missing destination path: %s: %w"u8, path, ErrMissing);
    }

    (var valCopy, var sz, err) = deepCopy(val);
    if (err != nil) {
        return fmt.Errorf("error while performing deep copy: %w"u8, err);
    }

    accumulatedCopySize += (int64)sz;
    if (AccumulatedCopySizeLimit > 0 && accumulatedCopySize > AccumulatedCopySizeLimit) {
        return new AccumulatedCopySizeErrorжerror(NewAccumulatedCopySizeError(AccumulatedCopySizeLimit, accumulatedCopySize));
    }

    err = con.add(key, valCopy);
    if (err != nil) {
        return fmt.Errorf("error while adding value during copy: %w"u8, err);
    }

    return default;
}

public static bool Equal(slice<byte> a, slice<byte> b) {
    ref var ra = ref heap<json.RawMessage>(new json.RawMessage(len(a)), out var Ꮡra);
    copy(ra, a);
    var la = newLazyNode(Ꮡra);

    ref var rb = ref heap<json.RawMessage>(new json.RawMessage(len(b)), out var Ꮡrb);
    copy(rb, b);
    var lb = newLazyNode(Ꮡrb);

    return la.equal(lb);
}

public static (Patch, error) DecodePatch(slice<byte> buf) {
    ref var p = ref heap<Patch>(out var Ꮡp);

    var err = json.Unmarshal(buf, Ꮡp);

    if (err != nil) {
        return (default, err);
    }

    return (p, default);
}

internal static (slice<byte>, error) Apply⁔(/*this*/ Patch p, slice<byte> doc) {
    return p.ApplyIndent(doc, "");
}

internal static (slice<byte>, error) ApplyIndent⁔(/*this*/ Patch p, slice<byte> doc, @string indent) {
    if (len(doc) == 0) {
        return (doc, default);
    }

    ref var pd = ref heap<container>(out var Ꮡpd);
    if (doc[0] == '[') {
        pd = new partialArrayжcontainer(Ꮡ(new partialArray(new ж<lazyNode>[]{}.slice())));
    } else {
        pd = new partialDocжcontainer(Ꮡ(new partialDoc(new map<@string, ж<lazyNode>>{})));
    }

    var err = json.Unmarshal(doc, pd);

    if (err != nil) {
        return (default, err);
    }

    err = default;

    ref var accumulatedCopySize = ref heap(new int64(), out var ᏑaccumulatedCopySize);

    foreach (var (_, op) in range<Operation>(p)) {
        var exprᴛ1 = op.Kind();
        switch (ᐧ) {
        case {} when exprᴛ1 == "add"u8: {
            err = p.add(Ꮡpd, op);
            break;
        }
        case {} when exprᴛ1 == "remove"u8: {
            err = p.remove(Ꮡpd, op);
            break;
        }
        case {} when exprᴛ1 == "replace"u8: {
            err = p.replace(Ꮡpd, op);
            break;
        }
        case {} when exprᴛ1 == "move"u8: {
            err = p.move(Ꮡpd, op);
            break;
        }
        case {} when exprᴛ1 == "test"u8: {
            err = p.test(Ꮡpd, op);
            break;
        }
        case {} when exprᴛ1 == "copy"u8: {
            err = p.copy(Ꮡpd, op, ᏑaccumulatedCopySize);
            break;
        }
        default: {
            err = fmt.Errorf("Unexpected kind: %s"u8, op.Kind());
            break;
        }}

        if (err != nil) {
            return (default, err);
        }
    }

    if (indent != ""u8) {
        return json.MarshalIndent(pd, "", indent);
    }

    return json.Marshal(pd);
}

internal static ж<strings.Replacer> rfc6901Decoder = strings.NewReplacer("~1", "/", "~0", "~");

internal static @string decodePatchKey(@string k) {
    return rfc6901Decoder.Replace(k);
}

} // end jsonpatch_package
