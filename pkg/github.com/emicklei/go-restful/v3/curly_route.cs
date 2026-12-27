namespace go.github.com.emicklei.go_restful.v3;

partial class restful_package {

partial struct curlyRoute {
    internal Route route;
    internal nint paramCount;
    internal nint staticCount;
}

partial struct sortableCurlyRoutes /*[]curlyRoute*/;

internal static void add⁔(/*this*/ ref sortableCurlyRoutes s, curlyRoute route) {
    s = append(s, route);
}

internal static slice<Route> /*routes*/ routes⁔(/*this*/ sortableCurlyRoutes s) {
    slice<Route> routes = default;

    routes = new slice<Route>(0, () => new(nil), len(s));
    foreach (var (_, each) in range<curlyRoute>(s)) {
        routes = append(routes, each.route);
    }
    return routes;
}

internal static nint Len⁔(/*this*/ sortableCurlyRoutes s) {
    return len(s);
}
internal static void Swap⁔(/*this*/ sortableCurlyRoutes s, nint i, nint j) {
    (s[i], s[j]) = (s[j], s[i]);
}
internal static bool Less⁔(/*this*/ sortableCurlyRoutes s, nint i, nint j) {
    var a = s[j];
    var b = s[i];

    if (a.staticCount < b.staticCount) {
        return true;
    }
    if (a.staticCount > b.staticCount) {
        return false;
    }
    if (a.paramCount < b.paramCount) {
        return true;
    }
    if (a.paramCount > b.paramCount) {
        return false;
    }
    return a.route.Path < b.route.Path;
}

} // end restful_package
