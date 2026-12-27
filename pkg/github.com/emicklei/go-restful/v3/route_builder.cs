namespace go.github.com.emicklei.go_restful.v3;

using fmt = fmt_package;
using os = os_package;
using path = path_package;
using reflect = reflect_package;
using runtime = runtime_package;
using strings = strings_package;
using atomic = go.sync.atomic_package;
using log = go.github.com.emicklei.go_restful.v3.log_package;
using go.github.com.emicklei.go_restful.v3;
using go.sync;
using ꓸꓸꓸany = variadic<any>;
using ꓸꓸꓸstring = variadic<@string>;

partial class restful_package {

partial struct RouteBuilder {
    internal @string rootPath;
    internal @string currentPath;
    internal slice<@string> produces;
    internal slice<@string> consumes;
    internal @string httpMethod;
    internal RouteFunction function;
    internal slice<FilterFunction> filters;
    internal slice<RouteSelectionConditionFunction> conditions;
    internal slice<@string> allowedMethodsWithoutContentType;
    internal TypeNameHandleFunction typeNameHandleFunc;
    internal @string doc;
    internal @string notes;
    internal @string operation;
    internal any readSample;
    internal slice<any> writeSamples;
    internal slice<ж<Parameter>> parameters;
    internal map<nint, ResponseError> errorMap;
    internal ж<ResponseError> defaultResponse;
    internal map<@string, any> metadata;
    internal map<@string, any> extensions;
    internal bool deprecated;
    internal ж<bool> contentEncodingEnabled;
}

internal static ж<RouteBuilder> Do⁔(/*this*/ ж<RouteBuilder> Ꮡb, params variadic<Action<ж<RouteBuilder>>> oneArgBlocksʗp) {
    var oneArgBlocks = oneArgBlocksʗp.sslice();

    foreach (var (_, each) in range(oneArgBlocks)) {
        each(Ꮡb);
    }
    return Ꮡb;
}

internal static ж<RouteBuilder> To⁔(/*this*/ ж<RouteBuilder> Ꮡb, RouteFunction function) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.function = function;
    return Ꮡb;
}

internal static ж<RouteBuilder> Method⁔(/*this*/ ж<RouteBuilder> Ꮡb, @string method) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.httpMethod = method;
    return Ꮡb;
}

internal static ж<RouteBuilder> Produces⁔(/*this*/ ж<RouteBuilder> Ꮡb, params ꓸꓸꓸstring mimeTypesʗp) {
    var mimeTypes = mimeTypesʗp.slice();
    ref var b = ref Ꮡb.DerefOrNull();

    b.produces = mimeTypes;
    return Ꮡb;
}

internal static ж<RouteBuilder> Consumes⁔(/*this*/ ж<RouteBuilder> Ꮡb, params ꓸꓸꓸstring mimeTypesʗp) {
    var mimeTypes = mimeTypesʗp.slice();
    ref var b = ref Ꮡb.DerefOrNull();

    b.consumes = mimeTypes;
    return Ꮡb;
}

internal static ж<RouteBuilder> Path⁔(/*this*/ ж<RouteBuilder> Ꮡb, @string subPath) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.currentPath = subPath;
    return Ꮡb;
}

internal static ж<RouteBuilder> Doc⁔(/*this*/ ж<RouteBuilder> Ꮡb, @string documentation) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.doc = documentation;
    return Ꮡb;
}

internal static ж<RouteBuilder> Notes⁔(/*this*/ ж<RouteBuilder> Ꮡb, @string notes) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.notes = notes;
    return Ꮡb;
}

internal static partial ж<RouteBuilder> Reads⁔(/*this*/ ж<RouteBuilder> Ꮡb, any sample, params ꓸꓸꓸstring optionalDescriptionʗp) {
    var optionalDescription = optionalDescriptionʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    var fn = b.typeNameHandleFunc;
    if (fn == nil) {
        fn = reflectTypeName;
    }
    @string typeAsName = fn(sample);
    ref var description = ref heap<@string>("", out var Ꮡdescription);
    if (len(optionalDescription) > 0) {
        description = optionalDescription[0];
    }
    b.readSample = sample;
    var bodyParameter = Ꮡ(new Parameter(Ꮡ(new ParameterData(Name: "body", Description: description))));
    bodyParameter.beBody();
    bodyParameter.Required(true);
    bodyParameter.DataType(typeAsName);
    Ꮡb.Param(bodyParameter);
    return Ꮡb;
}

internal static ж<Parameter> /*p*/ ParameterNamed⁔(/*this*/ RouteBuilder b, @string name) {
    ж<Parameter> p = default;

    foreach (var (_, each) in range(b.parameters)) {
        if (each.Data().Name == name) {
            return each;
        }
    }
    return p;
}

internal static ж<RouteBuilder> Writes⁔(/*this*/ ж<RouteBuilder> Ꮡb, params ꓸꓸꓸany samplesʗp) {
    var samples = samplesʗp.slice();
    ref var b = ref Ꮡb.DerefOrNull();

    b.writeSamples = samples;
    return Ꮡb;
}

internal static ж<RouteBuilder> Param⁔(/*this*/ ж<RouteBuilder> Ꮡb, ж<Parameter> parameter) {
    ref var b = ref Ꮡb.DerefOrNull();

    if (b.parameters == nil) {
        b.parameters = [];
    }
    b.parameters = append(b.parameters, parameter);
    return Ꮡb;
}

internal static ж<RouteBuilder> Operation⁔(/*this*/ ж<RouteBuilder> Ꮡb, @string name) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.operation = name;
    return Ꮡb;
}

internal static ж<RouteBuilder> ReturnsError⁔(/*this*/ ж<RouteBuilder> Ꮡb, nint code, @string message, any model) {
    log.Print("ReturnsError is deprecated, use Returns instead.");
    return Ꮡb.Returns(code, message, model);
}

internal static ж<RouteBuilder> Returns⁔(/*this*/ ж<RouteBuilder> Ꮡb, nint code, @string message, any model) {
    ref var b = ref Ꮡb.DerefOrNull();

    var err = new ResponseError(
        Code: code,
        Message: message,
        Model: model,
        IsDefault: false
    );
    if (b.errorMap == nil) {
        b.errorMap = new map<nint, ResponseError>{};
    }
    b.errorMap[code] = err;
    return Ꮡb;
}

internal static ж<RouteBuilder> ReturnsWithHeaders⁔(/*this*/ ж<RouteBuilder> Ꮡb, nint code, @string message, any model, map<@string, Header> headers) {
    ref var b = ref Ꮡb.DerefOrNull();

    Ꮡb.Returns(code, message, model);
    var err = b.errorMap[code];
    err.Headers = headers;
    b.errorMap[code] = err;
    return Ꮡb;
}

internal static ж<RouteBuilder> DefaultReturns⁔(/*this*/ ж<RouteBuilder> Ꮡb, @string message, any model) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.defaultResponse = Ꮡ(new ResponseError(
        Message: message,
        Model: model
    ));
    return Ꮡb;
}

internal static ж<RouteBuilder> Metadata⁔(/*this*/ ж<RouteBuilder> Ꮡb, @string key, any value) {
    ref var b = ref Ꮡb.DerefOrNull();

    if (b.metadata == nil) {
        b.metadata = new map<@string, any>{};
    }
    b.metadata[key] = value;
    return Ꮡb;
}

internal static ж<RouteBuilder> AddExtension⁔(/*this*/ ж<RouteBuilder> Ꮡb, @string key, any value) {
    ref var b = ref Ꮡb.DerefOrNull();

    if (b.extensions == nil) {
        b.extensions = new map<@string, any>{};
    }
    b.extensions[key] = value;
    return Ꮡb;
}

internal static ж<RouteBuilder> Deprecate⁔(/*this*/ ж<RouteBuilder> Ꮡb) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.deprecated = true;
    return Ꮡb;
}

internal static ж<RouteBuilder> AllowedMethodsWithoutContentType⁔(/*this*/ ж<RouteBuilder> Ꮡb, slice<@string> methods) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.allowedMethodsWithoutContentType = methods;
    return Ꮡb;
}

partial struct ResponseError {
    /*embed*/ public ExtensionProperties ExtensionProperties;
    public nint Code;
    public @string Message;
    public any Model;
    public map<@string, Header> Headers;
    public bool IsDefault;
}

partial struct Header {
    /*embed*/ public ж<Items> Items;
    public @string Description;
}

partial struct Items {
    public @string Type;
    public @string Format;
    public ж<Items> ΔItems;
    public @string CollectionFormat;
    public any Default;
}

internal static ж<RouteBuilder> servicePath⁔(/*this*/ ж<RouteBuilder> Ꮡb, @string path) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.rootPath = path;
    return Ꮡb;
}

internal static ж<RouteBuilder> Filter⁔(/*this*/ ж<RouteBuilder> Ꮡb, FilterFunction filter) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.filters = append(b.filters, filter);
    return Ꮡb;
}

internal static ж<RouteBuilder> If⁔(/*this*/ ж<RouteBuilder> Ꮡb, RouteSelectionConditionFunction condition) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.conditions = append(b.conditions, condition);
    return Ꮡb;
}

internal static ж<RouteBuilder> ContentEncodingEnabled⁔(/*this*/ ж<RouteBuilder> Ꮡb, bool enabledʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var enabled = ref heap(enabledʗp, out var Ꮡenabled);

    b.contentEncodingEnabled = Ꮡenabled;
    return Ꮡb;
}

internal static void copyDefaults⁔(/*this*/ ref RouteBuilder b, slice<@string> rootProduces, slice<@string> rootConsumes) {
    if (len(b.produces) == 0) {
        b.produces = rootProduces;
    }
    if (len(b.consumes) == 0) {
        b.consumes = rootConsumes;
    }
}

internal static ж<RouteBuilder> typeNameHandler⁔(/*this*/ ж<RouteBuilder> Ꮡb, TypeNameHandleFunction handler) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.typeNameHandleFunc = handler;
    return Ꮡb;
}

internal static Route Build⁔(/*this*/ ref RouteBuilder b) {
    var (pathExpr, err) = newPathExpression(b.currentPath);
    if (err != nil) {
        log.Printf("Invalid path:%s because:%v", b.currentPath, err);
        os.Exit(1);
    }
    if (b.function == nil) {
        log.Printf("No function specified for route:"u8 + b.currentPath);
        os.Exit(1);
    }
    @string operationName = b.operation;
    if (len(operationName) == 0 && b.function != nil) {
        operationName = nameOfFunction((b.function).OrTypedNilFunc());
    }
    var evalᴛ1 = concatPath(b.rootPath, b.currentPath);
    var route = new Route(
        Method: b.httpMethod,
        Path: evalᴛ1,
        Produces: b.produces,
        Consumes: b.consumes,
        Function: b.function,
        Filters: b.filters,
        If: b.conditions,
        relativePath: b.currentPath,
        pathExpr: pathExpr,
        Doc: b.doc,
        Notes: b.notes,
        Operation: operationName,
        ParameterDocs: b.parameters,
        ResponseErrors: b.errorMap,
        DefaultResponse: b.defaultResponse,
        ReadSample: b.readSample,
        WriteSamples: b.writeSamples,
        Metadata: b.metadata,
        Deprecated: b.deprecated,
        contentEncodingEnabled: b.contentEncodingEnabled,
        allowedMethodsWithoutContentType: b.allowedMethodsWithoutContentType
    );
    if (len(b.writeSamples) == 1) {
        route.WriteSample = b.writeSamples[0];
    }
    route.Extensions = b.extensions;
    route.postBuild();
    return route;
}

internal static @string concatPath(@string rootPath, @string routePath) {
    if (TrimRightSlashEnabled) {
        return strings.TrimRight(rootPath, "/") + "/"u8 + strings.TrimLeft(routePath, "/");
    } else {
        return path.Join(rootPath, routePath);
    }
}

internal static readonly ж<int32> ᏑanonymousFuncCount = new StaticBox<int32>(default(int32));
internal static ref int32 anonymousFuncCount => ref ((StaticBox<int32>)ᏑanonymousFuncCount).ValueSlot;

internal static @string nameOfFunction(any f) {
    var fun = runtime.FuncForPC(reflect.ValueOf(f).Pointer());
    var tokenized = strings.Split(fun.Name(), ".");
    @string last = tokenized[len(tokenized) - 1];
    last = strings.TrimSuffix(last, ")·fm");
    last = strings.TrimSuffix(last, ")-fm");
    last = strings.TrimSuffix(last, "·fm");
    last = strings.TrimSuffix(last, "-fm");
    if (last == "func1"u8) {
        var val = atomic.AddInt32(ᏑanonymousFuncCount, 1);
        last = "func"u8 + fmt.Sprintf("%d"u8, val);
        atomic.StoreInt32(ᏑanonymousFuncCount, val);
    }
    return last;
}

} // end restful_package
