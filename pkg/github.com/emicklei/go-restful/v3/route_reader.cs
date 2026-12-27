namespace go.github.com.emicklei.go_restful.v3;

partial class restful_package {

partial interface RouteReader {
    @string Method();
    slice<@string> Consumes();
    @string Path();
    @string Doc();
    @string Notes();
    @string Operation();
    slice<ж<Parameter>> ParameterDocs();
    map<@string, any> Metadata();
    bool Deprecated();
}

partial struct routeAccessor {
    internal ж<Route> route;
}

internal static @string Method⁔(/*this*/ routeAccessor r) {
    return r.route.Method;
}
internal static slice<@string> Consumes⁔(/*this*/ routeAccessor r) {
    return r.route.Consumes[..];
}
internal static @string Path⁔(/*this*/ routeAccessor r) {
    return r.route.Path;
}
internal static @string Doc⁔(/*this*/ routeAccessor r) {
    return r.route.Doc;
}
internal static @string Notes⁔(/*this*/ routeAccessor r) {
    return r.route.Notes;
}
internal static @string Operation⁔(/*this*/ routeAccessor r) {
    return r.route.Operation;
}
internal static slice<ж<Parameter>> ParameterDocs⁔(/*this*/ routeAccessor r) {
    return r.route.ParameterDocs[..];
}

internal static map<@string, any> Metadata⁔(/*this*/ routeAccessor r) {
    return copyMap(r.route.Metadata);
}
internal static bool Deprecated⁔(/*this*/ routeAccessor r) {
    return r.route.Deprecated;
}

internal static map<@string, any> copyMap(map<@string, any> m) {
    var cp = new map<@string, any>();
    foreach (var (k, v) in m) {
        var (vm, ok) = v._<map<@string, any>>(ᐧ);
        if (ok) {
            cp[k] = copyMap(vm);
        } else {
            cp[k] = v;
        }
    }
    return cp;
}

} // end restful_package
