// Copyright (c) Faye Amacker. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace go.github.com.fxamacker.cbor.v2;

using errors = errors_package;
using fmt = fmt_package;
using reflect = reflect_package;
using sync = sync_package;
using bytes = bytes_package;
using ꓸꓸꓸuint64 = variadic<uint64>;

partial class cbor_package {

partial struct Tag {
    public uint64 Number;
    public any Content;
}

partial struct RawTag {
    public uint64 Number;
    public RawMessage Content;
}

internal static error UnmarshalCBOR⁔(/*this*/ ж<RawTag> Ꮡt, slice<byte> data) {
    if (Ꮡt == nil) {
        return errors.New("cbor.RawTag: UnmarshalCBOR on nil pointer");
    }

    var d = new decoder(data: data, dm: defaultDecMode);

    var err = d.wellformed(false, false);
    if (err != nil) {
        return err;
    }

    return Ꮡt.unmarshalCBOR(data);
}

internal static partial error unmarshalCBOR⁔(/*this*/ ж<RawTag> Ꮡt, slice<byte> data) {
    ref var t = ref Ꮡt.DerefOrNull();

    if (Ꮡt == nil) {
        return errors.New("cbor.RawTag: UnmarshalCBOR on nil pointer");
    }

    if (len(data) == 1 && (data[0] == 0xf6 || data[0] == 0xf7)) {
        return default;
    }

    var d = new decoder(data: data, dm: defaultDecMode);

    var (typ, _, num) = d.getHead();
    if (typ != cborTypeTag) {
        return new UnmarshalTypeErrorжerror(Ꮡ(new UnmarshalTypeError(CBORType: typ.String(), ΔGoType: typeRawTag.String())));
    }
    t.Number = num;

    var c = d.data.slice(d.off);
    t.Content = new slice<byte>(len(c));
    copy(t.Content, c);
    return default;
}

internal static (slice<byte>, error) MarshalCBOR⁔(/*this*/ RawTag t) {
    if (t.Number == 0 && len(t.Content) == 0) {
        var b = new slice<byte>(len(cborNil));
        copy(b, cborNil);
        return (b, default);
    }

    var e = getEncodeBuffer();

    encodeHead(e, (byte)cborTypeTag, t.Number);

    var content = t.Content;
    if (len(content) == 0) {
        content = cborNil;
    }

    var buf = new slice<byte>(len(e.Bytes()) + len(content));
    nint n = copy(buf, e.Bytes());
    copy(buf.slice(n), content);

    putEncodeBuffer(e);
    return (buf, default);
}

partial struct DecTagMode /*num:nint*/;

public static DecTagMode DecTagIgnored => /* iota */ 0;
public static DecTagMode DecTagOptional => 1;
public static DecTagMode DecTagRequired => 2;
internal static DecTagMode maxDecTagMode => 3;

internal static bool valid⁔(/*this*/ DecTagMode dtm) {
    return dtm >= 0 && dtm < maxDecTagMode;
}

partial struct EncTagMode /*num:nint*/;

public static EncTagMode EncTagNone => /* iota */ 0;
public static EncTagMode EncTagRequired => 1;
internal static EncTagMode maxEncTagMode => 2;

internal static bool valid⁔(/*this*/ EncTagMode etm) {
    return etm >= 0 && etm < maxEncTagMode;
}

partial struct TagOptions {
    public DecTagMode DecTag;
    public EncTagMode EncTag;
}

partial interface TagSet :
    tagProvider
{
    error Add(TagOptions opts, reflect.Type contentType, uint64 num, params ꓸꓸꓸuint64 nestedNumʗp);
    void Remove(reflect.Type contentType);
}

public partial interface tagProvider {
    ж<tagItem> getTagItemFromType(reflect.Type t);
    reflect.Type getTypeFromTagNum(slice<uint64> num);
}

public partial struct tagItem {
    internal slice<uint64> num;
    internal slice<byte> cborTagNum;
    internal reflect.Type contentType;
    internal TagOptions opts;
}

internal static bool equalTagNum⁔(/*this*/ ref tagItem t, slice<uint64> num) {
    if (len(t.num) == 1 && len(num) == 1 && t.num[0] == num[0]) {
        return true;
    }

    if (len(t.num) != len(num)) {
        return false;
    }

    for (nint i = 0; i < len(t.num); i++) {
        if (t.num[i] != num[i]) {
            return false;
        }
    }

    return true;
}

partial struct tagSet /*map[reflect.Type, ж<tagItem>]*/;

partial struct syncTagSet {
    /*embed*/ public sync_package.RWMutex RWMutex;
    internal tagSet t;
}

internal static ж<tagItem> getTagItemFromType⁔(/*this*/ tagSet t, reflect.Type typ) {
    return t[typ];
}

internal static reflect.Type getTypeFromTagNum⁔(/*this*/ tagSet t, slice<uint64> num) {
    foreach (var (typ, tag) in t) {
        if (tag.equalTagNum(num)) {
            return typ;
        }
    }
    return default;
}

public static TagSet NewTagSet() {
    return new syncTagSetжTagSet(Ꮡ(new syncTagSet(t: new map<reflect.Type, ж<tagItem>>())));
}

internal static error Add⁔(/*this*/ ж<syncTagSet> Ꮡt, TagOptions opts, reflect.Type contentType, uint64 num, params ꓸꓸꓸuint64 nestedNumʗp) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    var nestedNum = nestedNumʗp;
    ref var t = ref Ꮡt.DerefOrNull();

    if (contentType == nil) {
        return errors.New("cbor: cannot add nil content type to TagSet");
    }
    while (contentType.Kind() == reflect.Pointer) {
        contentType = contentType.Elem();
    }
    var (tag, err) = newTagItem(opts, contentType, num, nestedNum.ꓸꓸꓸ);
    if (err != nil) {
        return err;
    }
    Ꮡt.of(syncTagSet.ᏑRWMutex).Lock();
    /* defer t.Unlock() */ ᒐd1 = true;
    foreach (var (typ, ti) in t.t) {
        if (AreEqual(typ, contentType)) {
            return errors.New("cbor: content type "u8 + contentType.String() + " already exists in TagSet"u8);
        }
        if (ti.equalTagNum(tag.num)) {
            return fmt.Errorf("cbor: tag number %v already exists in TagSet"u8, tag.num);
        }
    }
    t.t[contentType] = tag;
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡt.of(syncTagSet.ᏑRWMutex).Unlock(); ᒐ.Run(); } }

internal static void Remove⁔(/*this*/ ж<syncTagSet> Ꮡt, reflect.Type contentType) {
    ref var t = ref Ꮡt.DerefOrNull();

    while (contentType.Kind() == reflect.Pointer) {
        contentType = contentType.Elem();
    }
    Ꮡt.of(syncTagSet.ᏑRWMutex).Lock();
    delete(t.t, contentType);
    Ꮡt.of(syncTagSet.ᏑRWMutex).Unlock();
}

internal static ж<tagItem> getTagItemFromType⁔(/*this*/ ж<syncTagSet> Ꮡt, reflect.Type typ) {
    ref var t = ref Ꮡt.DerefOrNull();

    Ꮡt.of(syncTagSet.ᏑRWMutex).RLock();
    var ti = t.t[typ];
    Ꮡt.of(syncTagSet.ᏑRWMutex).RUnlock();
    return ti;
}

internal static reflect.Type getTypeFromTagNum⁔(/*this*/ ж<syncTagSet> Ꮡt, slice<uint64> num) {
    ref var t = ref Ꮡt.DerefOrNull();

    Ꮡt.of(syncTagSet.ᏑRWMutex).RLock();
    var rt = t.t.getTypeFromTagNum(num);
    Ꮡt.of(syncTagSet.ᏑRWMutex).RUnlock();
    return rt;
}

internal static (ж<tagItem>, error) newTagItem(TagOptions opts, reflect.Type contentType, uint64 num, params ꓸꓸꓸuint64 nestedNumʗp) {
    var nestedNum = nestedNumʗp.sslice();

    if (opts.DecTag == DecTagIgnored && opts.EncTag == EncTagNone) {
        return (default, errors.New("cbor: cannot add tag with DecTagIgnored and EncTagNone options to TagSet"));
    }
    if (contentType.PkgPath() == ""u8 || contentType.Kind() == reflect.Interface) {
        return (default, errors.New("cbor: can only add named types to TagSet, got "u8 + contentType.String()));
    }
    if (AreEqual(contentType, typeTime)) {
        return (default, errors.New("cbor: cannot add time.Time to TagSet, use EncOptions.TimeTag and DecOptions.TimeTag instead"));
    }
    if (AreEqual(contentType, typeBigInt)) {
        return (default, errors.New("cbor: cannot add big.Int to TagSet, it's built-in and supported automatically"));
    }
    if (AreEqual(contentType, typeTag)) {
        return (default, errors.New("cbor: cannot add cbor.Tag to TagSet"));
    }
    if (AreEqual(contentType, typeRawTag)) {
        return (default, errors.New("cbor: cannot add cbor.RawTag to TagSet"));
    }
    if (num == 0 || num == 1) {
        return (default, errors.New("cbor: cannot add tag number 0 or 1 to TagSet, use EncOptions.TimeTag and DecOptions.TimeTag instead"));
    }
    if (num == 2 || num == 3) {
        return (default, errors.New("cbor: cannot add tag number 2 or 3 to TagSet, it's built-in and supported automatically"));
    }
    if (num == tagNumSelfDescribedCBOR) {
        return (default, errors.New("cbor: cannot add tag number 55799 to TagSet, it's built-in and ignored automatically"));
    }

    ref var te = ref heap<tagItem>(new tagItem(num: [num], opts: opts, contentType: contentType), out var Ꮡte);
    te.num = appendꓸꓸꓸ(te.num, nestedNum);

    var e = getEncodeBuffer();
    foreach (var (_, n) in range(te.num)) {
        encodeHead(e, (byte)cborTypeTag, n);
    }
    te.cborTagNum = new slice<byte>(e.Len());
    var evalᴛ1 = e.Bytes();
    copy(te.cborTagNum, evalᴛ1);
    putEncodeBuffer(e);

    return (Ꮡte, default);
}

internal static reflect.Type typeTag;
internal static void initᴛtypeTag() { typeTag = reflect.TypeOf(new Tag()); }
internal static reflect.Type typeRawTag;
internal static void initᴛtypeRawTag() { typeRawTag = reflect.TypeOf(new RawTag()); }

partial struct WrongTagError {
    public reflect.Type RegisteredType;
    public slice<uint64> RegisteredTagNum;
    public slice<uint64> TagNum;
}

internal static partial @string Error⁔(/*this*/ ref WrongTagError e) {
    return fmt.Sprintf("cbor: wrong tag number for %s, got %v, expected %v"u8, e.RegisteredType.String(), e.TagNum, e.RegisteredTagNum);
}

} // end cbor_package
