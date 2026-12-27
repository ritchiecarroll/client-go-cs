// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag.jsonutils.adapters.stdlib;

using ifaces = go.github.com.go_openapi.swag.jsonutils.adapters.ifaces_package;
using pools = go.github.com.go_openapi.swag.pools_package;
using go.github.com.go_openapi.swag;
using go.github.com.go_openapi.swag.jsonutils.adapters;

partial class json_package {

internal static ж<pools.Pool<Adapter>> poolOfAdapters = pools.New<Adapter>();
internal static ж<pools.PoolRedeemable<jwriter>> poolOfWriters = pools.NewRedeemable<jwriter>();
internal static ж<pools.PoolRedeemable<jlexer>> poolOfLexers = pools.NewRedeemable<jlexer>();
internal static ж<pools.PoolRedeemable<bytesReader>> poolOfReaders = pools.NewRedeemable<bytesReader>();

public static ж<Adapter> BorrowAdapter() {
    return poolOfAdapters.Borrow();
}

public static ifaces.Adapter BorrowAdapterIface() {
    return new AdapterжAdapter(poolOfAdapters.Borrow());
}

public static void RedeemAdapter(ж<Adapter> a) {
    poolOfAdapters.Redeem(a);
}

public static void RedeemAdapterIface(ifaces.Adapter a) {
    var (concrete, ok) = a._<ж<Adapter>>(ᐧ);
    if (ok) {
        poolOfAdapters.Redeem(concrete);
    }
}

} // end json_package
