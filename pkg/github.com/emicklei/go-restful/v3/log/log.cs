namespace go.github.com.emicklei.go_restful.v3;

using stdlog = go.log_package;
using os = os_package;
using io = io_package;
using log = go.log_package;
using ꓸꓸꓸany = variadic<any>;

partial class log_package {

partial interface StdLogger {
    void Print(params ꓸꓸꓸany vʗp);
    void Printf(@string format, params ꓸꓸꓸany vʗp);
}

public static StdLogger Logger;

internal static void init() {
    SetLogger(new log_LoggerжStdLogger(stdlog.New(new os.FileжWriter(os.Stderr), "[restful] ", (nint)((nint)stdlog.LstdFlags | (nint)stdlog.Lshortfile))));
}

public static void SetLogger(StdLogger customLogger) {
    Logger = customLogger;
}

public static partial void Print(params ꓸꓸꓸany vʗp) {
    var v = vʗp;

    Logger.Print(v.ꓸꓸꓸ);
}

public static partial void Printf(@string format, params ꓸꓸꓸany vʗp) {
    var v = vʗp;

    Logger.Printf(format, v.ꓸꓸꓸ);
}

} // end log_package
