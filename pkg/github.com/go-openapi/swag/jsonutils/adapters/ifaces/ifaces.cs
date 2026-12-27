// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag.jsonutils.adapters;

// import _ "encoding/json" (init forced in ImportInitializers)
using iter = iter_package;

partial class ifaces_package {

partial interface Ordered {
    iter.Seq2<@string, any> OrderedItems();
}

partial interface SetOrdered {
    void SetOrderedItems(iter.Seq2<@string, any> _);
}

partial interface OrderedMap :
    Ordered,
    SetOrdered
{
    (slice<byte>, error) OrderedMarshalJSON();
    error OrderedUnmarshalJSON(slice<byte> _);
}

partial interface MarshalAdapter :
    Poolable
{
    (slice<byte>, error) Marshal(any _);
}

partial interface OrderedMarshalAdapter :
    Poolable
{
    (slice<byte>, error) OrderedMarshal(Ordered _);
}

partial interface UnmarshalAdapter :
    Poolable
{
    error Unmarshal(slice<byte> _Δp0, any _Δp1);
}

partial interface OrderedUnmarshalAdapter :
    Poolable
{
    error OrderedUnmarshal(slice<byte> _Δp0, SetOrdered _Δp1);
}

partial interface Adapter :
    MarshalAdapter,
    UnmarshalAdapter,
    OrderedAdapter
{
}

partial interface OrderedAdapter :
    OrderedMarshalAdapter,
    OrderedUnmarshalAdapter
{
    OrderedMap NewOrderedMap(nint capacity);
}

partial interface Poolable {
    void Redeem();
    void Reset();
}

} // end ifaces_package
