namespace go.github.com.emicklei.go_restful.v3;

using fmt = fmt_package;
using http = go.net.http_package;
using go.net;

partial class restful_package {

partial struct ServiceError {
    public nint Code;
    public @string Message;
    public http.Header Header;
}

public static ServiceError NewError(nint code, @string message) {
    return new ServiceError(Code: code, Message: message);
}

public static ServiceError NewErrorWithHeader(nint code, @string message, http.Header header) {
    return new ServiceError(Code: code, Message: message, Header: header);
}

internal static @string Error⁔(/*this*/ ServiceError s) {
    return fmt.Sprintf("[ServiceError:%v] %v"u8, s.Code, s.Message);
}

} // end restful_package
