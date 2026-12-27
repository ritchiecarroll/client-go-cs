// SPDX-FileCopyrightText: Copyright 2015-2025 go-swagger maintainers
// SPDX-License-Identifier: Apache-2.0

namespace go.github.com.go_openapi.swag.jsonutils.adapters.stdlib;

using fmt = fmt_package;
using reflect = reflect_package;
using ifaces = go.github.com.go_openapi.swag.jsonutils.adapters.ifaces_package;
using go.github.com.go_openapi.swag.jsonutils.adapters;
using ꓸꓸꓸOption = variadic<json_package.Option>;

partial class json_package {

public static void Register(ifaces.Registrar dispatcher, params ꓸꓸꓸOption optsʗp) {
    var opts = optsʗp.slice();

    var t = reflect.TypeOf(new Adapter());
    ref var o = ref heap(new options(), out var Ꮡo);
    o = buildOptions(o, opts);

            var oʗ1 = o;
    dispatcher.RegisterFor(
        new ifaces.RegistryEntry(
            Who: fmt.Sprintf("%s.%s"u8, t.PkgPath(), t.Name()),
            What: ifaces.AllCapabilities,
            Constructor: [GoFunc("Register.func1")] () => {
                var a = BorrowAdapter();
                a.options = oʗ1;

                return new AdapterжAdapter(a);
            },
            Support: support
        ));
}

internal static bool support(ifaces.Capability _Δp0, any _Δp1) {
    return true;
}

} // end json_package
