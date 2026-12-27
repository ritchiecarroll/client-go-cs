/*
Copyright 2021 The Kubernetes Authors.

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

namespace go.k8s.io.klog.v2;

using context = context_package;
using logr = github.com.go_logr.logr_package;
using github.com.go_logr;
using ꓸꓸꓸLoggerOption = variadic<klog_package.LoggerOption>;
using ꓸꓸꓸany = variadic<any>;

partial class klog_package {

internal static logr.Logger klogLogger = logr.New(new kloggerжLogSink(Ꮡ(new klogger())));

public static void SetLogger(logr.Logger logger) {
    SetLoggerWithOptions(logger);
}

public static void SetLoggerWithOptions(logr.Logger logger, params ꓸꓸꓸLoggerOption optsʗp) {
    var opts = optsʗp.sslice();

    logging.loggerOptions = new loggerOptions();
    foreach (var (_, opt) in range(opts)) {
        opt(Ꮡlogging.of(loggingT.ᏑloggerOptions));
    }
    logging.logger = Ꮡ(new logWriter(
        Logger: logger,
        writeKlogBuffer: logging.loggerOptions.writeKlogBuffer
    ));
}

public static LoggerOption ContextualLogger(bool enabled) {
    return [GoFunc("ContextualLogger.func1")] (ж<loggerOptions> o) => {
        o.contextualLogger = enabled;
    };
}

public static LoggerOption FlushLogger(Action flush) {
    return [GoFunc("FlushLogger.func1")] (ж<loggerOptions> o) => {
        o.flush = flush;
    };
}

public static LoggerOption WriteKlogBuffer(Action<slice<byte>> write) {
    return [GoFunc("WriteKlogBuffer.func1")] (ж<loggerOptions> o) => {
        o.writeKlogBuffer = write;
    };
}

public delegate void LoggerOption(ж<loggerOptions> o);

public partial struct loggerOptions {
    internal bool contextualLogger;
    internal Action flush;
    internal Action<slice<byte>> writeKlogBuffer;
}

partial struct logWriter {
    /*embed*/ public Logger Logger;
    internal Action<slice<byte>> writeKlogBuffer;
}

public static void ClearLogger() {
    logging.logger = default;
    logging.loggerOptions = new loggerOptions();
}

public static void EnableContextualLogging(bool enabled) {
    logging.contextualLoggingEnabled = enabled;
}

public static Logger FromContext(context.Context ctx) {
    if (logging.contextualLoggingEnabled) {
        var (logger, err) = logr.FromContext(ctx); if (err == nil) {
            return logger;
        }
    }

    return Background();
}

public static Logger TODO() {
    return Background();
}

public static Logger Background() {
    if (logging.loggerOptions.contextualLogger) {
        return logging.logger.Logger;
    }

    return klogLogger;
}

public static Logger LoggerWithValues(Logger logger, params ꓸꓸꓸany kvʗp) {
    var kv = kvʗp;

    if (logging.contextualLoggingEnabled) {
        return logger.WithValues(kv.ꓸꓸꓸ);
    }
    return logger;
}

public static Logger LoggerWithName(Logger logger, @string name) {
    if (logging.contextualLoggingEnabled) {
        return logger.WithName(name);
    }
    return logger;
}

public static context.Context NewContext(context.Context ctx, Logger logger) {
    if (logging.contextualLoggingEnabled) {
        return logr.NewContext(ctx, logger);
    }
    return ctx;
}

} // end klog_package
