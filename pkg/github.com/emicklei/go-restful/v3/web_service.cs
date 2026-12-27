namespace go.github.com.emicklei.go_restful.v3;

using errors = errors_package;
using os = os_package;
using reflect = reflect_package;
using sync = sync_package;
using log = go.github.com.emicklei.go_restful.v3.log_package;
using go.github.com.emicklei.go_restful.v3;
using ꓸꓸꓸstring = variadic<@string>;

partial class restful_package {

partial struct WebService {
    internal @string rootPath;
    internal ж<pathExpression> pathExpr;
    internal slice<Route> routes;
    internal slice<@string> produces;
    internal slice<@string> consumes;
    internal slice<ж<Parameter>> pathParameters;
    internal slice<FilterFunction> filters;
    internal @string documentation;
    internal @string apiVersion;
    internal TypeNameHandleFunction typeNameHandleFunc;
    internal bool dynamicRoutes;
    internal sync.RWMutex routesLock;
}

internal static void SetDynamicRoutes⁔(/*this*/ ref WebService w, bool enable) {
    w.dynamicRoutes = enable;
}

public delegate @string TypeNameHandleFunction(any sample);

internal static ж<WebService> TypeNameHandler⁔(/*this*/ ж<WebService> Ꮡw, TypeNameHandleFunction handler) {
    ref var w = ref Ꮡw.DerefOrNull();

    w.typeNameHandleFunc = handler;
    return Ꮡw;
}

internal static partial @string reflectTypeName(any sample) {
    return reflect.TypeOf(sample).String();
}

internal static void compilePathExpression⁔(/*this*/ ref WebService w) {
    var (compiled, err) = newPathExpression(w.rootPath);
    if (err != nil) {
        log.Printf("invalid path:%s because:%v", w.rootPath, err);
        os.Exit(1);
    }
    w.pathExpr = compiled;
}

internal static ж<WebService> ApiVersion⁔(/*this*/ ж<WebService> Ꮡw, @string apiVersion) {
    ref var w = ref Ꮡw.DerefOrNull();

    w.apiVersion = apiVersion;
    return Ꮡw;
}

internal static @string Version⁔(/*this*/ ref WebService w) { return w.apiVersion; }

internal static ж<WebService> Path⁔(/*this*/ ж<WebService> Ꮡw, @string root) {
    ref var w = ref Ꮡw.DerefOrNull();

    w.rootPath = root;
    if (len(w.rootPath) == 0) {
        w.rootPath = "/";
    }
    w.compilePathExpression();
    return Ꮡw;
}

internal static ж<WebService> Param⁔(/*this*/ ж<WebService> Ꮡw, ж<Parameter> parameter) {
    ref var w = ref Ꮡw.DerefOrNull();

    if (w.pathParameters == nil) {
        w.pathParameters = [];
    }
    w.pathParameters = append(w.pathParameters, parameter);
    return Ꮡw;
}

internal static ж<Parameter> PathParameter⁔(/*this*/ ref WebService w, @string name, @string description) {
    return PathParameter(name, description);
}

public static ж<Parameter> PathParameter(@string name, @string description) {
    var p = Ꮡ(new Parameter(Ꮡ(new ParameterData(Name: name, Description: description, Required: true, DataType: "string"))));
    p.bePath();
    return p;
}

internal static ж<Parameter> QueryParameter⁔(/*this*/ ref WebService w, @string name, @string description) {
    return QueryParameter(name, description);
}

public static ж<Parameter> QueryParameter(@string name, @string description) {
    var p = Ꮡ(new Parameter(Ꮡ(new ParameterData(Name: name, Description: description, Required: false, DataType: "string", CollectionFormat: CollectionFormatCSV.String()))));
    p.beQuery();
    return p;
}

internal static ж<Parameter> BodyParameter⁔(/*this*/ ref WebService w, @string name, @string description) {
    return BodyParameter(name, description);
}

public static ж<Parameter> BodyParameter(@string name, @string description) {
    var p = Ꮡ(new Parameter(Ꮡ(new ParameterData(Name: name, Description: description, Required: true))));
    p.beBody();
    return p;
}

internal static ж<Parameter> HeaderParameter⁔(/*this*/ ref WebService w, @string name, @string description) {
    return HeaderParameter(name, description);
}

public static ж<Parameter> HeaderParameter(@string name, @string description) {
    var p = Ꮡ(new Parameter(Ꮡ(new ParameterData(Name: name, Description: description, Required: false, DataType: "string"))));
    p.beHeader();
    return p;
}

internal static ж<Parameter> FormParameter⁔(/*this*/ ref WebService w, @string name, @string description) {
    return FormParameter(name, description);
}

public static ж<Parameter> FormParameter(@string name, @string description) {
    var p = Ꮡ(new Parameter(Ꮡ(new ParameterData(Name: name, Description: description, Required: false, DataType: "string"))));
    p.beForm();
    return p;
}

internal static ж<Parameter> MultiPartFormParameter⁔(/*this*/ ref WebService w, @string name, @string description) {
    return MultiPartFormParameter(name, description);
}

public static ж<Parameter> MultiPartFormParameter(@string name, @string description) {
    var p = Ꮡ(new Parameter(Ꮡ(new ParameterData(Name: name, Description: description, Required: false, DataType: "string"))));
    p.beMultiPartForm();
    return p;
}

internal static ж<WebService> Route⁔(/*this*/ ж<WebService> Ꮡw, ж<RouteBuilder> Ꮡbuilder) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var w = ref Ꮡw.DerefOrNull();
    ref var builder = ref Ꮡbuilder.DerefOrNull();

    Ꮡw.ᏑroutesLock.Lock();
    /* defer w.routesLock.Unlock() */ ᒐd1 = true;
    builder.copyDefaults(w.produces, w.consumes);
    var evalᴛ1 = builder.Build();
    w.routes = append(w.routes, evalᴛ1);
    return Ꮡw;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡw.ᏑroutesLock.Unlock(); ᒐ.Run(); } }

internal static error RemoveRoute⁔(/*this*/ ж<WebService> Ꮡw, @string path, @string method) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var w = ref Ꮡw.DerefOrNull();

    if (!w.dynamicRoutes) {
        return errors.New("dynamic routes are not enabled.");
    }
    Ꮡw.ᏑroutesLock.Lock();
    /* defer w.routesLock.Unlock() */ ᒐd1 = true;
    var newRoutes = slice<Route>([]);
    foreach (var (_, route) in range(w.routes)) {
        if (route.Method == method && route.Path == path) {
            continue;
        }
        newRoutes = append(newRoutes, route);
    }
    w.routes = newRoutes;
    return default;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡw.ᏑroutesLock.Unlock(); ᒐ.Run(); } }

internal static ж<RouteBuilder> Method⁔(/*this*/ ref WebService w, @string httpMethod) {
    return @new<RouteBuilder>().typeNameHandler(w.typeNameHandleFunc).servicePath(w.rootPath).Method(httpMethod);
}

internal static ж<WebService> Produces⁔(/*this*/ ж<WebService> Ꮡw, params ꓸꓸꓸstring contentTypesʗp) {
    var contentTypes = contentTypesʗp.slice();
    ref var w = ref Ꮡw.DerefOrNull();

    w.produces = contentTypes;
    return Ꮡw;
}

internal static ж<WebService> Consumes⁔(/*this*/ ж<WebService> Ꮡw, params ꓸꓸꓸstring acceptsʗp) {
    var accepts = acceptsʗp.slice();
    ref var w = ref Ꮡw.DerefOrNull();

    w.consumes = accepts;
    return Ꮡw;
}

internal static slice<Route> Routes⁔(/*this*/ ж<WebService> Ꮡw) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var w = ref Ꮡw.DerefOrNull();

    if (!w.dynamicRoutes) {
        return w.routes;
    }
    Ꮡw.ᏑroutesLock.RLock();
    /* defer w.routesLock.RUnlock() */ ᒐd1 = true;
    var result = new slice<Route>(len(w.routes), () => new(nil));
    foreach (var ix in range(len(w.routes))) {
        result[ix] = w.routes[ix];
    }
    return result;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡw.ᏑroutesLock.RUnlock(); ᒐ.Run(); } }

internal static @string RootPath⁔(/*this*/ ref WebService w) {
    return w.rootPath;
}

internal static slice<ж<Parameter>> PathParameters⁔(/*this*/ ref WebService w) {
    return w.pathParameters;
}

internal static ж<WebService> Filter⁔(/*this*/ ж<WebService> Ꮡw, FilterFunction filter) {
    ref var w = ref Ꮡw.DerefOrNull();

    w.filters = append(w.filters, filter);
    return Ꮡw;
}

internal static ж<WebService> Doc⁔(/*this*/ ж<WebService> Ꮡw, @string plainText) {
    ref var w = ref Ꮡw.DerefOrNull();

    w.documentation = plainText;
    return Ꮡw;
}

internal static @string Documentation⁔(/*this*/ ref WebService w) {
    return w.documentation;
}

internal static ж<RouteBuilder> HEAD⁔(/*this*/ ref WebService w, @string subPath) {
    return @new<RouteBuilder>().typeNameHandler(w.typeNameHandleFunc).servicePath(w.rootPath).Method("HEAD").Path(subPath);
}

internal static ж<RouteBuilder> GET⁔(/*this*/ ref WebService w, @string subPath) {
    return @new<RouteBuilder>().typeNameHandler(w.typeNameHandleFunc).servicePath(w.rootPath).Method("GET").Path(subPath);
}

internal static ж<RouteBuilder> POST⁔(/*this*/ ref WebService w, @string subPath) {
    return @new<RouteBuilder>().typeNameHandler(w.typeNameHandleFunc).servicePath(w.rootPath).Method("POST").Path(subPath);
}

internal static ж<RouteBuilder> PUT⁔(/*this*/ ref WebService w, @string subPath) {
    return @new<RouteBuilder>().typeNameHandler(w.typeNameHandleFunc).servicePath(w.rootPath).Method("PUT").Path(subPath);
}

internal static ж<RouteBuilder> PATCH⁔(/*this*/ ref WebService w, @string subPath) {
    return @new<RouteBuilder>().typeNameHandler(w.typeNameHandleFunc).servicePath(w.rootPath).Method("PATCH").Path(subPath);
}

internal static ж<RouteBuilder> DELETE⁔(/*this*/ ref WebService w, @string subPath) {
    return @new<RouteBuilder>().typeNameHandler(w.typeNameHandleFunc).servicePath(w.rootPath).Method("DELETE").Path(subPath);
}

internal static ж<RouteBuilder> OPTIONS⁔(/*this*/ ref WebService w, @string subPath) {
    return @new<RouteBuilder>().typeNameHandler(w.typeNameHandleFunc).servicePath(w.rootPath).Method("OPTIONS").Path(subPath);
}

} // end restful_package
