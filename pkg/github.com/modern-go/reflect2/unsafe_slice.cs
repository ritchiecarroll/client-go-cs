namespace go.github.com.modern_go;

using reflect = reflect_package;
using @unsafe = unsafe_package;

partial class reflect2_package {

partial struct sliceHeader {
    public @unsafe.Pointer Data;
    public nint Len;
    public nint Cap;
}

partial struct UnsafeSliceType {
    /*embed*/ internal unsafeType unsafeType;
    internal @unsafe.Pointer elemRType;
    internal @unsafe.Pointer pElemRType;
    internal uintptr elemSize;
}

internal static partial SliceType newUnsafeSliceType(ж<frozenConfig> cfg, reflect.Type type1) {
    var elemType = type1.Elem();
    var evalᴛ1 = newUnsafeType(cfg, type1);
    var evalᴛ2 = reflect.PtrTo(elemType);
    var evalᴛ3 = unpackEFace(evalᴛ2);
    var evalᴛ4 = unpackEFace(elemType);
    var evalᴛ5 = elemType.Size();
    return new UnsafeSliceTypeжSliceType(Ꮡ(new UnsafeSliceType(
        unsafeType: evalᴛ1.Value,
        pElemRType: evalᴛ3.data,
        elemRType: evalᴛ4.data,
        elemSize: evalᴛ5
    )));
}

internal static void Set⁔(/*this*/ ref UnsafeSliceType type2, any obj, any val) {
    var objEFace = unpackEFace(obj);
    assertType("Type.Set argument 1", type2.ptrRType, objEFace.rtype);
    var valEFace = unpackEFace(val);
    assertType("Type.Set argument 2", type2.ptrRType, valEFace.rtype);
    type2.UnsafeSet(objEFace.data, valEFace.data);
}

internal static void UnsafeSet⁔(/*this*/ ref UnsafeSliceType type2, @unsafe.Pointer ptr, @unsafe.Pointer val) {
    global::go.golib.HeaderStore.Copy(@unsafe.Pointer.To<sliceHeader>(ptr), @unsafe.Pointer.To<sliceHeader>(val));
}

internal static bool IsNil⁔(/*this*/ ref UnsafeSliceType type2, any obj) {
    if (obj == nil) {
        return true;
    }
    var objEFace = unpackEFace(obj);
    assertType("Type.IsNil argument 1", type2.ptrRType, objEFace.rtype);
    return type2.UnsafeIsNil(objEFace.data);
}

internal static bool UnsafeIsNil⁔(/*this*/ ref UnsafeSliceType type2, @unsafe.Pointer ptr) {
    if (ptr == nil) {
        return true;
    }
    return (@unsafe.Pointer.To<sliceHeader>(ptr)).Value.Data == nil;
}

internal static void SetNil⁔(/*this*/ ref UnsafeSliceType type2, any obj) {
    var objEFace = unpackEFace(obj);
    assertType("SliceType.SetNil argument 1", type2.ptrRType, objEFace.rtype);
    type2.UnsafeSetNil(objEFace.data);
}

internal static void UnsafeSetNil⁔(/*this*/ ref UnsafeSliceType type2, @unsafe.Pointer ptr) {
    var header = @unsafe.Pointer.To<sliceHeader>(ptr);
    header.Len = 0;
    header.Cap = 0;
    header.Data = default;
}

internal static any MakeSlice⁔(/*this*/ ref UnsafeSliceType type2, nint length, nint cap) {
    var evalᴛ1 = type2.UnsafeMakeSlice(length, cap);
    return packEFace(type2.ptrRType, evalᴛ1);
}

internal static @unsafe.Pointer UnsafeMakeSlice⁔(/*this*/ ref UnsafeSliceType type2, nint length, nint cap) {
    var header = Ꮡ(new sliceHeader(unsafe_NewArray(type2.elemRType, cap), length, cap));
    return @unsafe.Pointer.FromPinnedBox(header);
}

internal static nint LengthOf⁔(/*this*/ ref UnsafeSliceType type2, any obj) {
    var objEFace = unpackEFace(obj);
    assertType("SliceType.Len argument 1", type2.ptrRType, objEFace.rtype);
    return type2.UnsafeLengthOf(objEFace.data);
}

internal static nint UnsafeLengthOf⁔(/*this*/ ref UnsafeSliceType type2, @unsafe.Pointer obj) {
    var header = @unsafe.Pointer.To<sliceHeader>(obj);
    return header.Len;
}

internal static void SetIndex⁔(/*this*/ ref UnsafeSliceType type2, any obj, nint index, any elem) {
    var objEFace = unpackEFace(obj);
    assertType("SliceType.SetIndex argument 1", type2.ptrRType, objEFace.rtype);
    var elemEFace = unpackEFace(elem);
    assertType("SliceType.SetIndex argument 3", type2.pElemRType, elemEFace.rtype);
    type2.UnsafeSetIndex(objEFace.data, index, elemEFace.data);
}

internal static void UnsafeSetIndex⁔(/*this*/ ref UnsafeSliceType type2, @unsafe.Pointer obj, nint index, @unsafe.Pointer elem) {
    var header = @unsafe.Pointer.To<sliceHeader>(obj);
    @unsafe.Pointer elemPtr = arrayAt(header.Data, index, type2.elemSize, "i < s.Len");
    typedmemmove(type2.elemRType, elemPtr, elem);
}

internal static any GetIndex⁔(/*this*/ ref UnsafeSliceType type2, any obj, nint index) {
    var objEFace = unpackEFace(obj);
    assertType("SliceType.GetIndex argument 1", type2.ptrRType, objEFace.rtype);
    @unsafe.Pointer elemPtr = type2.UnsafeGetIndex(objEFace.data, index);
    return packEFace(type2.pElemRType, elemPtr);
}

internal static @unsafe.Pointer UnsafeGetIndex⁔(/*this*/ ref UnsafeSliceType type2, @unsafe.Pointer obj, nint index) {
    var header = @unsafe.Pointer.To<sliceHeader>(obj);
    return arrayAt(header.Data, index, type2.elemSize, "i < s.Len");
}

internal static void Append⁔(/*this*/ ref UnsafeSliceType type2, any obj, any elem) {
    var objEFace = unpackEFace(obj);
    assertType("SliceType.Append argument 1", type2.ptrRType, objEFace.rtype);
    var elemEFace = unpackEFace(elem);
    assertType("SliceType.Append argument 2", type2.pElemRType, elemEFace.rtype);
    type2.UnsafeAppend(objEFace.data, elemEFace.data);
}

internal static void UnsafeAppend⁔(/*this*/ ref UnsafeSliceType type2, @unsafe.Pointer obj, @unsafe.Pointer elem) {
    var header = @unsafe.Pointer.To<sliceHeader>(obj);
    nint oldLen = header.Len;
    type2.UnsafeGrow(obj, oldLen + 1);
    type2.UnsafeSetIndex(obj, oldLen, elem);
}

internal static nint Cap⁔(/*this*/ ref UnsafeSliceType type2, any obj) {
    var objEFace = unpackEFace(obj);
    assertType("SliceType.Cap argument 1", type2.ptrRType, objEFace.rtype);
    return type2.UnsafeCap(objEFace.data);
}

internal static nint UnsafeCap⁔(/*this*/ ref UnsafeSliceType type2, @unsafe.Pointer ptr) {
    return (@unsafe.Pointer.To<sliceHeader>(ptr)).Value.Cap;
}

internal static void Grow⁔(/*this*/ ref UnsafeSliceType type2, any obj, nint newLength) {
    var objEFace = unpackEFace(obj);
    assertType("SliceType.Grow argument 1", type2.ptrRType, objEFace.rtype);
    type2.UnsafeGrow(objEFace.data, newLength);
}

internal static void UnsafeGrow⁔(/*this*/ ref UnsafeSliceType type2, @unsafe.Pointer obj, nint newLength) {
    var header = @unsafe.Pointer.To<sliceHeader>(obj);
    if (newLength <= header.Cap) {
        header.Len = newLength;
        return;
    }
    nint newCap = calcNewCap(header.Cap, newLength);
    var newHeader = @unsafe.Pointer.To<sliceHeader>(type2.UnsafeMakeSlice(header.Len, newCap));
    typedslicecopy(type2.elemRType, newHeader.Value, header.Value);
    header.Data = newHeader.Data;
    header.Cap = newHeader.Cap;
    header.Len = newLength;
}

internal static nint calcNewCap(nint cap, nint expectedCap) {
    if (cap == 0) {
        cap = expectedCap;
    } else {
        while (cap < expectedCap) {
            if (cap < 1024) {
                cap += cap;
            } else {
                cap += cap / 4;
            }
        }
    }
    return cap;
}

} // end reflect2_package
