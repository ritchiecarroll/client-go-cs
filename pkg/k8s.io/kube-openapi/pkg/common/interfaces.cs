namespace go.k8s.io.kube_openapi.pkg;

partial class common_package {

partial interface RouteContainer {
    @string RootPath();
    slice<Parameter> PathParameters();
    slice<Route> Routes();
}

partial interface Route {
    @string Method();
    @string Path();
    @string OperationName();
    slice<Parameter> Parameters();
    @string Description();
    slice<@string> Consumes();
    slice<@string> Produces();
    map<@string, any> Metadata();
    any RequestPayloadSample();
    any ResponsePayloadSample();
    slice<StatusCodeResponse> StatusCodeResponses();
}

partial interface StatusCodeResponse {
    nint Code();
    @string Message();
    any Model();
}

partial interface Parameter {
    @string Name();
    @string Description();
    bool Required();
    ParameterKind Kind();
    @string DataType();
    bool AllowMultiple();
}

partial struct ParameterKind /*num:nint*/;

public static ParameterKind PathParameterKind => /* ParameterKind(iota) */ 0;
public static ParameterKind QueryParameterKind => 1;
public static ParameterKind BodyParameterKind => 2;
public static ParameterKind HeaderParameterKind => 3;
public static ParameterKind FormParameterKind => 4;
public static ParameterKind UnknownParameterKind => 5;

} // end common_package
