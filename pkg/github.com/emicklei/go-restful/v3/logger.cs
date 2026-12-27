namespace go.github.com.emicklei.go_restful.v3;

using log = go.github.com.emicklei.go_restful.v3.log_package;
using go.github.com.emicklei.go_restful.v3;

partial class restful_package {

internal static bool trace = false;
internal static log.StdLogger traceLogger;

internal static void initΔ2() {
    traceLogger = log.Logger;
}

public static void TraceLogger(log.StdLogger logger) {
    traceLogger = logger;
    EnableTracing(logger != nil);
}

public static void SetLogger(log.StdLogger customLogger) {
    log.SetLogger(customLogger);
}

public static void EnableTracing(bool enabled) {
    trace = enabled;
}

} // end restful_package
