// Copyright 2020 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.google.golang.org.protobuf.@internal;

using protoreflect = go.google.golang.org.protobuf.reflect.protoreflect_package;
using go.google.golang.org.protobuf.reflect;
using protowire = go.google.golang.org.protobuf.encoding.protowire_package;

partial class order_package {

public delegate bool FieldOrder(protoreflect.FieldDescriptor x, protoreflect.FieldDescriptor y);

public static readonly ж<FieldOrder> ᏑAnyFieldOrder = new StaticBox<FieldOrder>(default);
public static ref FieldOrder AnyFieldOrder => ref ((StaticBox<FieldOrder>)ᏑAnyFieldOrder).ValueSlot;
[GoLazy] partial class lazyᴛLegacyFieldOrder { public static readonly ж<FieldOrder> ᏑLegacyFieldOrder = new StaticBox<FieldOrder>([GoFunc("init.func1")] (protoreflect.FieldDescriptor x, protoreflect.FieldDescriptor y) => {
    var (ox, oy) = (x.ContainingOneof(), y.ContainingOneof());
    [GoFunc("init.func1.1")] bool inOneof(protoreflect.OneofDescriptor od) => od != nil && !od.IsSynthetic();

    if (x.IsExtension() != y.IsExtension()) {
        return x.IsExtension() && !y.IsExtension();
    }
    if (inOneof(ox) != inOneof(oy)) {
        return !inOneof(ox) && inOneof(oy);
    }
    if (inOneof(ox) && inOneof(oy) && !AreEqual(ox, oy)) {
        return ox.Index() < oy.Index();
    }
    return x.Number() < y.Number();
}); }
public static ref FieldOrder LegacyFieldOrder => ref ((StaticBox<FieldOrder>)ᏑLegacyFieldOrder).ValueSlot;
[GoLazy] partial class lazyᴛNumberFieldOrder { public static readonly ж<FieldOrder> ᏑNumberFieldOrder = new StaticBox<FieldOrder>([GoFunc("init.func2")] (protoreflect.FieldDescriptor x, protoreflect.FieldDescriptor y) => x.Number() < y.Number()); }
public static ref FieldOrder NumberFieldOrder => ref ((StaticBox<FieldOrder>)ᏑNumberFieldOrder).ValueSlot;
[GoLazy] partial class lazyᴛIndexNameFieldOrder { public static readonly ж<FieldOrder> ᏑIndexNameFieldOrder = new StaticBox<FieldOrder>([GoFunc("init.func3")] (protoreflect.FieldDescriptor x, protoreflect.FieldDescriptor y) => {
    if (x.IsExtension() != y.IsExtension()) {
        return !x.IsExtension() && y.IsExtension();
    }
    if (x.IsExtension() && y.IsExtension()) {
        return x.FullName() < y.FullName();
    }
    return x.Index() < y.Index();
}); }
public static ref FieldOrder IndexNameFieldOrder => ref ((StaticBox<FieldOrder>)ᏑIndexNameFieldOrder).ValueSlot;

public delegate bool KeyOrder(protoreflect.MapKey x, protoreflect.MapKey y);

public static readonly ж<KeyOrder> ᏑAnyKeyOrder = new StaticBox<KeyOrder>(default);
public static ref KeyOrder AnyKeyOrder => ref ((StaticBox<KeyOrder>)ᏑAnyKeyOrder).ValueSlot;
[GoLazy] partial class lazyᴛGenericKeyOrder { public static readonly ж<KeyOrder> ᏑGenericKeyOrder = new StaticBox<KeyOrder>([GoFunc("init.func4")] (protoreflect.MapKey x, protoreflect.MapKey y) => {
    switch (x.Interface().type()) {
    case bool: {
        return !x.Bool() && y.Bool();
    }
    case int32 _:
    case int64 _: {
        return x.Int() < y.Int();
    }
    case uint32 _:
    case uint64 _: {
        return x.Uint() < y.Uint();
    }
    case @string: {
        return x.String() < y.String();
    }
    default: {
        throw panic("invalid map key type");
        break;
    }}

}); }
public static ref KeyOrder GenericKeyOrder => ref ((StaticBox<KeyOrder>)ᏑGenericKeyOrder).ValueSlot;

} // end order_package
