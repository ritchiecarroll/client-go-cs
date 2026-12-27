namespace go.k8s.io.client_go.third_party.forked.golang;

using fmt = fmt_package;
using reflect = reflect_package;

partial class template_package {

internal static reflect.Type errorType = reflect.TypeOf((ж<error>)nil).Elem();
internal static reflect.Type fmtStringerType = reflect.TypeOf((ж<fmt.Stringer>)nil).Elem();

public static (reflect.Value rv, bool isNil) Indirect(reflect.Value v) {
    for (; v.Kind() == reflect.Pointer || v.Kind() == reflect.Interface; v = v.Elem()) {
        if (v.IsNil()) {
            return (v, true);
        }
        if (v.Kind() == reflect.Interface && v.NumMethod() > 0) {
            break;
        }
    }
    return (v, false);
}

// Hoisted @string literals (single allocation; Go keeps these in RODATA)
private static readonly object noValueˢ = (@string)"<no value>"u8;

public static (any, bool) PrintableValue(reflect.Value v) {
    if (v.Kind() == reflect.Pointer) {
        (v, _) = Indirect(v);
    }
    if (!v.IsValid()) {
        return (noValueˢ, true);
    }

    if (!v.Type().Implements(errorType) && !v.Type().Implements(fmtStringerType)) {
        if (v.CanAddr() && (reflect.PointerTo(v.Type()).Implements(errorType) || reflect.PointerTo(v.Type()).Implements(fmtStringerType))) {
            v = v.Addr();
        } else {
            switch (v.Kind()) {
            case var ᴛ when ᴛ == reflect.Chan || ᴛ == reflect.Func: {
                return (default, false);
            }}

        }
    }
    return (v.Interface(), true);
}

} // end template_package
